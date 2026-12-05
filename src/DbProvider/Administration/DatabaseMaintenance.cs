using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FlexiOject.DbProvider;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;

namespace FlexiObject.DbProvider.Administration;

public sealed class DatabaseMaintenance
{
    private readonly AppDbSettings settings;
    public string DatabaseName { get; }

    public DatabaseMaintenance(AppDbSettings settings)
    {
        this.settings = settings;
        DatabaseName = settings.DbType switch {
            DbTypes.MsSqlServer => new SqlConnectionStringBuilder(settings.ConnectionString).InitialCatalog,
            DbTypes.PostgreSql => new NpgsqlConnectionStringBuilder(settings.ConnectionString).Database,
            DbTypes.SQLight => SqlitePath(settings.ConnectionString),
            _ => throw new ArgumentException("Команда поддерживает только постоянные реляционные БД.") };
        if (string.IsNullOrWhiteSpace(DatabaseName)) throw new ArgumentException("В строке подключения обязательно укажите имя целевой БД.");
        if (settings.DbType != DbTypes.SQLight && new[] { "master", "model", "msdb", "tempdb", "postgres", "template0", "template1" }.Contains(DatabaseName.ToLowerInvariant()))
            throw new ArgumentException("Изменение служебной БД СУБД этой командой запрещено.");
    }

    private static string SqlitePath(string connectionString)
    {
        var builder = new SqliteConnectionStringBuilder(connectionString);
        if (string.IsNullOrWhiteSpace(builder.DataSource) || builder.DataSource == ":memory:" || builder.Mode == SqliteOpenMode.Memory)
            throw new ArgumentException("Укажите путь к постоянному файлу SQLite.");
        return Path.GetFullPath(builder.DataSource);
    }

    public async Task ClearAsync(string backupPath, bool noBackup, CancellationToken token = default)
    {
        if (noBackup == !string.IsNullOrWhiteSpace(backupPath))
            throw new ArgumentException("Укажите путь бэкапа или явно отключите бэкап.");
        await using var db = new DbContextFactory(settings).Create();
        if (!await db.GetService<IRelationalDatabaseCreator>().ExistsAsync(token))
            throw new InvalidOperationException("Целевая БД не существует.");
        if (!noBackup) await BackupAsync(backupPath, token);

        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
        var catalog = new DatabaseCatalog(db);
        var tables = await catalog.TablesAsync(token);
        var entities = db.Model.GetEntityTypes().ToArray();
        // Only tables of the mapped system schema are retained. Other application tables are removed.
        bool IsSystem(DatabaseCatalog.Table table) => entities.Any(e => e.GetTableName() == table.Name &&
            (e.GetSchema() ?? (db.Database.IsSqlServer() ? "dbo" : db.Database.IsNpgsql() ? "public" : null)) == table.Schema);
        foreach (var table in tables.Where(t => !IsSystem(t)))
        {
            await using var command = catalog.Command($"DROP TABLE {catalog.Quote(table)}");
            await command.ExecuteNonQueryAsync(token);
        }
        var visited = new HashSet<string>();
        async Task DeleteAsync(DatabaseCatalog.Table table)
        {
            if (!visited.Add(catalog.Quote(table))) return;
            foreach (var entity in entities.Where(e => e.GetTableName() == table.Name))
            foreach (var fk in entity.GetReferencingForeignKeys())
            {
                var child = tables.FirstOrDefault(t => IsSystem(t) && t.Name == fk.DeclaringEntityType.GetTableName());
                if (child != null && child != table) await DeleteAsync(child);
            }
            await using var command = catalog.Command($"DELETE FROM {catalog.Quote(table)}");
            await command.ExecuteNonQueryAsync(token);
        }
        foreach (var table in tables.Where(IsSystem)) await DeleteAsync(table);
        await transaction.CommitAsync(token);
    }

    public async Task BackupAsync(string path, CancellationToken token = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        if (settings.DbType == DbTypes.MsSqlServer)
        {
            await using var connection = new SqlConnection(settings.ConnectionString);
            await connection.OpenAsync(token);
            await using var command = connection.CreateCommand();
            command.CommandText = "DECLARE @exists int; EXEC master.dbo.xp_fileexist @path, @exists OUTPUT; IF @exists = 1 THROW 50001, 'Backup file already exists.', 1;";
            command.CommandTimeout = 0;
            command.Parameters.AddWithValue("@path", path);
            await command.ExecuteNonQueryAsync(token);
            command.CommandText = $"BACKUP DATABASE {new SqlCommandBuilder().QuoteIdentifier(DatabaseName)} TO DISK = @path WITH COPY_ONLY, CHECKSUM, NOINIT";
            await command.ExecuteNonQueryAsync(token);
            command.CommandText = "RESTORE VERIFYONLY FROM DISK = @path WITH CHECKSUM";
            await command.ExecuteNonQueryAsync(token);
            return;
        }
        path = Path.GetFullPath(path);
        // Reserve a new destination before any backup work. Existing files are never overwritten.
        await using (var reservation = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None)) { }
        if (settings.DbType == DbTypes.SQLight)
        {
            await using var source = new SqliteConnection(settings.ConnectionString);
            await using var destination = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ToString());
            await source.OpenAsync(token);
            await destination.OpenAsync(token);
            token.ThrowIfCancellationRequested();
            source.BackupDatabase(destination);
            await using var check = destination.CreateCommand();
            check.CommandText = "PRAGMA integrity_check";
            if (!string.Equals(await check.ExecuteScalarAsync(token) as string, "ok", StringComparison.Ordinal))
                throw new InvalidOperationException("Проверка резервной копии SQLite не пройдена; очистка отменена.");
            return;
        }
        var pg = new NpgsqlConnectionStringBuilder(settings.ConnectionString);
        var localExecutable = Path.Combine(AppContext.BaseDirectory, OperatingSystem.IsWindows() ? "pg_dump.exe" : "pg_dump");
        var start = new ProcessStartInfo(File.Exists(localExecutable) ? localExecutable : "pg_dump") {
            UseShellExecute = false, CreateNoWindow = true, RedirectStandardError = true, RedirectStandardOutput = true };
        // libpq parameters stay in the child environment, never in shell commands or diagnostics.
        start.Environment["PGHOST"] = pg.Host;
        start.Environment["PGPORT"] = pg.Port.ToString(System.Globalization.CultureInfo.InvariantCulture);
        start.Environment["PGDATABASE"] = pg.Database;
        start.Environment["PGUSER"] = pg.Username;
        start.Environment["PGPASSWORD"] = pg.Password ?? "";
        start.Environment["PGSSLMODE"] = pg.SslMode.ToString().ToLowerInvariant().Replace("verifyca", "verify-ca").Replace("verifyfull", "verify-full");
        if (!string.IsNullOrEmpty(pg.RootCertificate)) start.Environment["PGSSLROOTCERT"] = pg.RootCertificate;
        start.ArgumentList.Add("--format=custom");
        start.ArgumentList.Add("--no-password");
        start.ArgumentList.Add("--file");
        start.ArgumentList.Add(path);
        try
        {
            using var process = Process.Start(start) ?? throw new InvalidOperationException("Не удалось запустить pg_dump.");
            var errorTask = process.StandardError.ReadToEndAsync(token);
            var outputTask = process.StandardOutput.ReadToEndAsync(token);
            try { await process.WaitForExitAsync(token); }
            catch { if (!process.HasExited) process.Kill(true); throw; }
            await Task.WhenAll(errorTask, outputTask);
            if (process.ExitCode != 0 || new FileInfo(path).Length == 0)
                throw new InvalidOperationException("pg_dump не создал резервную копию. Проверьте его версию, подключение и права чтения всех данных. Очистка отменена.");
        }
        catch (System.ComponentModel.Win32Exception)
        {
            throw new InvalidOperationException("pg_dump не найден. Установите утилиту в PATH или рядом с AppServer. Очистка отменена.");
        }
    }
}

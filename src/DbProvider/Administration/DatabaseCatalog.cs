using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace FlexiObject.DbProvider.Administration;

/// <summary>Inspects physical tables, including application tables absent from the EF model.</summary>
public sealed class DatabaseCatalog(AppDbContext context)
{
    public record Table(string Schema, string Name);

    public string Quote(string identifier) => context.GetService<ISqlGenerationHelper>().DelimitIdentifier(identifier);
    public string Quote(Table table) => table.Schema == null ? Quote(table.Name) : $"{Quote(table.Schema)}.{Quote(table.Name)}";

    public async Task<List<Table>> TablesAsync(CancellationToken token)
    {
        var sql = context.Database.IsSqlite()
            ? "SELECT NULL, name FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%'"
            : context.Database.IsSqlServer()
                ? "SELECT s.name, t.name FROM sys.tables t JOIN sys.schemas s ON s.schema_id = t.schema_id WHERE t.is_ms_shipped = 0"
                : "SELECT schemaname, tablename FROM pg_catalog.pg_tables WHERE schemaname NOT IN ('pg_catalog', 'information_schema') AND schemaname NOT LIKE 'pg_toast%'";
        await context.Database.OpenConnectionAsync(token);
        await using var command = Command(sql);
        await using var reader = await command.ExecuteReaderAsync(token);
        var result = new List<Table>();
        while (await reader.ReadAsync(token))
        {
            var name = reader.GetString(1);
            if (name is "__EFMigrationsHistory" or "__EFMigrationsLock") continue;
            result.Add(new Table(reader.IsDBNull(0) ? null : reader.GetString(0), name));
        }
        return result;
    }

    public async Task EnsureEmptyAsync(CancellationToken token)
    {
        foreach (var table in await TablesAsync(token))
        {
            await using var command = Command($"SELECT CASE WHEN EXISTS (SELECT 1 FROM {Quote(table)}) THEN 1 ELSE 0 END");
            if (Convert.ToInt32(await command.ExecuteScalarAsync(token)) != 0)
                throw new InvalidOperationException("БД не пустая. Для очистки используйте отдельную команду clear-db.");
        }
    }

    public DbCommand Command(string sql)
    {
        var command = context.Database.GetDbConnection().CreateCommand();
        command.CommandText = sql;
        command.CommandTimeout = 60;
        command.Transaction = context.Database.CurrentTransaction?.GetDbTransaction();
        return command;
    }
}

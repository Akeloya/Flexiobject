using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using FlexiObject.DbProvider;
using FlexiOject.DbProvider;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Flexiobject.DbProvider.Test;

public sealed class SqlServerFactAttribute : FactAttribute
{
    public SqlServerFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("FLEXIOBJECT_TEST_SQLSERVER")))
            Skip = "Set FLEXIOBJECT_TEST_SQLSERVER to run against an isolated SQL Server test database.";
    }
}

public class LegacySqlServerMigrationTests
{
    [SqlServerFact]
    public async Task MigratesDocumentedLegacySchemaAndPreservesAllRowsAndImportObjects()
    {
        await using var database = await TestDatabase.CreateAsync();
        var tables = await database.DeployLegacyAsync(seed: true);
        await database.ExecuteAsync("ALTER TABLE dbo.ObjectTypes ADD ImportTag nvarchar(100) NULL;");
        await database.ExecuteAsync("UPDATE dbo.ObjectTypes SET ImportTag=N'preserved extra column';");
        await database.ExecuteAsync("""
            CREATE TABLE dbo.ImportAudit (Id int IDENTITY PRIMARY KEY, Payload nvarchar(100));
            CREATE TABLE dbo.UndocumentedImport (Id int PRIMARY KEY, FolderId int NOT NULL, Payload nvarchar(100), BinaryPayload varbinary(max), CONSTRAINT FK_Import_Folder FOREIGN KEY (FolderId) REFERENCES dbo.ObjectTypes(Id));
            CREATE INDEX IX_Import_Payload ON dbo.UndocumentedImport(Payload);
            """);
        await database.ExecuteAsync("CREATE TRIGGER dbo.ImportTrigger ON dbo.UndocumentedImport AFTER INSERT AS INSERT dbo.ImportAudit(Payload) SELECT Payload FROM inserted;");
        await database.ExecuteAsync("CREATE VIEW dbo.ImportView AS SELECT Id, Payload FROM dbo.UndocumentedImport;");
        await database.ExecuteAsync("INSERT dbo.UndocumentedImport VALUES (101, 1, N'данные импорта', 0x001122FF);");
        tables.AddRange(new[] { "UndocumentedImport", "ImportAudit" });
        var before = await database.SnapshotAsync(tables);
        var migrator = new DatabaseMigrator(database.Factory);
        await migrator.MigrateAsync();
        Assert.Equal(before, await database.SnapshotAsync(tables));
        await migrator.MigrateAsync();
        Assert.Equal(before, await database.SnapshotAsync(tables));
        await using (var context = database.Factory.Create())
        {
            Assert.Empty(await context.Database.GetPendingMigrationsAsync());
            Assert.Single(await context.Database.GetAppliedMigrationsAsync());
            Assert.Equal(1, await context.ObjectFolders.CountAsync());
            Assert.Equal(0, await context.ScriptHistory.CountAsync());
        }
        Assert.Equal(1, await database.ScalarAsync<int>("SELECT count(*) FROM dbo.ImportView"));
        await database.ExecuteAsync("INSERT dbo.UndocumentedImport VALUES (102, 1, N'после миграции', 0xFE);");
        Assert.Equal(2, await database.ScalarAsync<int>("SELECT count(*) FROM dbo.ImportAudit"));
        Assert.Equal(1, await database.ScalarAsync<int>("SELECT count(*) FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.UndocumentedImport') AND name=N'IX_Import_Payload'"));
        await Assert.ThrowsAsync<SqlException>(() => database.ExecuteAsync("INSERT dbo.UndocumentedImport VALUES (103, 999, N'invalid FK', NULL)"));
    }

    [SqlServerFact]
    public async Task IncompatibleLegacyColumnStopsBeforeChangingApplicationTables()
    {
        await using var database = await TestDatabase.CreateAsync();
        var tables = await database.DeployLegacyAsync(seed: true);
        await database.ExecuteAsync("ALTER TABLE dbo.Actions ALTER COLUMN Script nvarchar(max) NULL;");
        var before = await database.SnapshotAsync(tables);
        var exception = await Assert.ThrowsAsync<SqlException>(() => new DatabaseMigrator(database.Factory).MigrateAsync());
        Assert.Contains("Legacy schema mismatch", exception.Message);
        Assert.Equal(before, await database.SnapshotAsync(tables));
        Assert.Equal(0, await database.ScalarAsync<int>("SELECT count(*) FROM sys.tables WHERE name=N'ScriptHistory'"));
        await using var context = database.Factory.Create();
        Assert.Empty(await context.Database.GetAppliedMigrationsAsync());
    }

    [SqlServerFact]
    public async Task ForeignKeyFailureRollsBackSchemaChangesAndPreservesData()
    {
        await using var database = await TestDatabase.CreateAsync();
        var tables = await database.DeployLegacyAsync(seed: true);
        await database.ExecuteAsync("UPDATE dbo.SummaryAddFields SET SummaryDef = 999;");
        var before = await database.SnapshotAsync(tables);

        await Assert.ThrowsAsync<SqlException>(() => new DatabaseMigrator(database.Factory).MigrateAsync());

        Assert.Equal(before, await database.SnapshotAsync(tables));
        Assert.Equal(0, await database.ScalarAsync<int>("SELECT count(*) FROM sys.tables WHERE name IN (N'ScriptHistory', N'ImportColMappStps', N'ImportFldDestFld')"));
        await using var context = database.Factory.Create();
        Assert.Empty(await context.Database.GetAppliedMigrationsAsync());
    }

    [SqlServerFact]
    public async Task ConcurrentStartupAppliesLegacyMigrationOnlyOnce()
    {
        await using var database = await TestDatabase.CreateAsync();
        var tables = await database.DeployLegacyAsync(seed: true);
        var before = await database.SnapshotAsync(tables);
        await Task.WhenAll(new DatabaseMigrator(database.Factory).MigrateAsync(), new DatabaseMigrator(database.Factory).MigrateAsync());
        Assert.Equal(before, await database.SnapshotAsync(tables));
        await using var context = database.Factory.Create();
        Assert.Single(await context.Database.GetAppliedMigrationsAsync());
    }

    [SqlServerFact]
    public async Task EmptySqlServerDatabaseGetsTheCurrentSchema()
    {
        await using var database = await TestDatabase.CreateAsync();
        await new DatabaseMigrator(database.Factory).MigrateAsync();
        await using var context = database.Factory.Create();
        Assert.Equal(0, await context.ObjectFolders.CountAsync());
        Assert.Single(await context.Database.GetAppliedMigrationsAsync());
        Assert.False(context.Database.HasPendingModelChanges());
    }

    private sealed class TestDatabase : IAsyncDisposable
    {
        private readonly string _name = "FlexiObjectTests_" + Guid.NewGuid().ToString("N");
        private readonly SqlConnectionStringBuilder _master;
        public DbContextFactory Factory { get; private set; }
        private string ConnectionString => new SqlConnectionStringBuilder(_master.ConnectionString) { InitialCatalog = _name }.ConnectionString;

        private TestDatabase()
        {
            _master = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("FLEXIOBJECT_TEST_SQLSERVER"))
            { InitialCatalog = "master", Pooling = false, ConnectTimeout = 15 };
        }
        public static async Task<TestDatabase> CreateAsync()
        {
            var result = new TestDatabase();
            await using var connection = new SqlConnection(result._master.ConnectionString);
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = $"CREATE DATABASE [{result._name}]";
            await command.ExecuteNonQueryAsync();
            result.Factory = new DbContextFactory(new AppDbSettings { DbType = DbTypes.MsSqlServer, ConnectionString = result.ConnectionString });
            return result;
        }
        public async Task ExecuteAsync(string sql)
        {
            await using var connection = new SqlConnection(ConnectionString);
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = sql;
            await command.ExecuteNonQueryAsync();
        }
        public async Task<T> ScalarAsync<T>(string sql)
        {
            await using var connection = new SqlConnection(ConnectionString);
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = sql;
            return (T)await command.ExecuteScalarAsync();
        }
        public async Task<string[]> SnapshotAsync(IEnumerable<string> tables)
        {
            var result = new List<string>();
            foreach (var table in tables.OrderBy(x => x))
            {
                await using var connection = new SqlConnection(ConnectionString);
                await connection.OpenAsync();
                await using var command = connection.CreateCommand();
                command.CommandText = $"SELECT * FROM [dbo].[{table}] ORDER BY 1 FOR JSON PATH, INCLUDE_NULL_VALUES";
                await using var reader = await command.ExecuteReaderAsync();
                var json = new System.Text.StringBuilder();
                while (await reader.ReadAsync()) json.Append(reader.GetString(0));
                result.Add(table + ":" + json);
            }
            return result.ToArray();
        }
        public async Task<List<string>> DeployLegacyAsync(bool seed)
        {
            // Independent input copied from the old application's DBML, never from the EF model under test.
            var document = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Fixtures", "LegacySchema.dbml"));
            XNamespace ns = "http://schemas.microsoft.com/linqtosql/dbml/2007";
            var names = new List<string>();
            foreach (var table in document.Root.Elements(ns + "Table"))
            {
                var name = ((string)table.Attribute("Name")).Replace("dbo.", "").Trim('[', ']');
                var columns = table.Element(ns + "Type").Elements(ns + "Column").ToArray();
                string ColumnName(XElement c) => ((string)c.Attribute("Name")).Trim('[', ']');
                var declarations = columns.Select(c => $"[{ColumnName(c)}] {(string)c.Attribute("DbType")}").ToList();
                var keys = columns.Where(c => (string)c.Attribute("IsPrimaryKey") == "true").Select(c => $"[{ColumnName(c)}]");
                declarations.Add("PRIMARY KEY (" + string.Join(", ", keys) + ")");
                var createSql = $"CREATE TABLE [dbo].[{name}] (" + string.Join(", ", declarations) + ")";
                try { await ExecuteAsync(createSql); }
                catch (SqlException exception) { throw new InvalidOperationException(createSql, exception); }
                names.Add(name);
                if (!seed) continue;
                var inserted = columns.Where(c => !((string)c.Attribute("DbType")).Contains("IDENTITY", StringComparison.OrdinalIgnoreCase)).ToArray();
                string Value(XElement c)
                {
                    var type = ((string)c.Attribute("DbType")).ToLowerInvariant();
                    if (type.StartsWith("nvarchar") || type.StartsWith("nchar") || type.StartsWith("varchar")) return "N'old'";
                    if (type.StartsWith("varbinary") || type.StartsWith("binary")) return "0x001122FF";
                    if (type.StartsWith("datetime") || type.StartsWith("smalldatetime")) return "'2020-01-02T03:04:00'";
                    if (type.StartsWith("uniqueidentifier")) return "'12345678-1234-1234-1234-123456789abc'";
                    return "1";
                }
                await ExecuteAsync($"INSERT [dbo].[{name}] (" + string.Join(", ", inserted.Select(c => $"[{ColumnName(c)}]")) + ") VALUES (" + string.Join(", ", inserted.Select(Value)) + ")");
            }
            return names;
        }
        public async ValueTask DisposeAsync()
        {
            if (!_name.StartsWith("FlexiObjectTests_", StringComparison.Ordinal) || !Guid.TryParseExact(_name.Substring("FlexiObjectTests_".Length), "N", out _))
                throw new InvalidOperationException("Refusing to remove a non-test database.");
            await using var connection = new SqlConnection(_master.ConnectionString);
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = $"ALTER DATABASE [{_name}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{_name}];";
            await command.ExecuteNonQueryAsync();
        }
    }
}

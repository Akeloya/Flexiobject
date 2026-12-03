using System.Linq;
using System.Threading.Tasks;
using FlexiObject.DbProvider;
using FlexiObject.TestSupport;
using FlexiOject.DbProvider;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Xunit;

namespace Flexiobject.DbProvider.Test;

public class DatabaseMigrationTests
{
    [Fact]
    public async Task SqliteMigrationCanRunAgainWithoutLosingApplicationOrImportData()
    {
        using var directory = new TestDirectory();
        var factory = new DbContextFactory(new AppDbSettings
        {
            DbType = DbTypes.SqlLight,
            ConnectionString = $"Data Source={directory.FilePath("migration.db")};Pooling=False"
        });
        var migrator = new DatabaseMigrator(factory);
        await migrator.MigrateAsync();
        await using (var context = factory.Create())
        {
            await context.Database.ExecuteSqlRawAsync("INSERT INTO ObjectTypes (Id, Name) VALUES (41, 'preserved'); CREATE TABLE ImportExtra (Id INTEGER PRIMARY KEY, Payload TEXT); INSERT INTO ImportExtra VALUES (1, 'import');");
        }
        await migrator.MigrateAsync();
        await using var db = factory.Create();
        Assert.Equal("preserved", (await db.ObjectFolders.SingleAsync()).Name);
        Assert.Equal("import", await db.Database.SqlQueryRaw<string>("SELECT Payload AS Value FROM ImportExtra").SingleAsync());
        Assert.Single(await db.Database.GetAppliedMigrationsAsync());
        Assert.Empty(await db.Database.GetPendingMigrationsAsync());
    }

    [Theory]
    [InlineData(DbTypes.SqlLight, "Data Source=:memory:")]
    [InlineData(DbTypes.MsSqlServer, "Server=localhost;Database=DesignOnly;Integrated Security=True")]
    [InlineData(DbTypes.PostgreSql, "Host=localhost;Database=DesignOnly")]
    public void EachProviderHasItsOwnCompleteMigrationAndMatchingSnapshot(DbTypes provider, string connection)
    {
        using var context = new DbContextFactory(new AppDbSettings { DbType = provider, ConnectionString = connection }).Create();
        Assert.Single(context.Database.GetMigrations());
        Assert.False(context.Database.HasPendingModelChanges());
        var script = context.GetService<IMigrator>().GenerateScript();
        Assert.Contains("ObjectTypes", script);
        Assert.Contains("ScriptHistory", script);
        Assert.Contains("__EFMigrationsHistory", script);
    }
}

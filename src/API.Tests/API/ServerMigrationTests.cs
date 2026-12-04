using System.Threading.Tasks;
using FlexiObject.AppServer.Controllers;
using FlexiObject.AppServer.Services;
using FlexiObject.Core.Logging;
using FlexiObject.DbProvider;
using FlexiObject.TestSupport;
using FlexiOject.DbProvider;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FlexiObject.Tests.API;

public class ServerMigrationTests
{
    [Fact]
    public async Task CreateDatabaseRecordsMigrationsAndPreservesDataOnRepeat()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var directory = new TestDirectory();
        var factory = new DbContextFactory(new AppDbSettings
        {
            DbType = DbTypes.SQLight,
            ConnectionString = $"Data Source={directory.FilePath("server.db")};Pooling=False"
        });
        var migrator = new DatabaseMigrator(factory);
        var store = directory.CreateSettingsStore();
        var loggerFactory = new LoggerFactory();
        var startup = new DatabaseStartup(new ServerDbContextFactory(store), new DatabaseConnectionProbe(), migrator, loggerFactory);
        var controller = new DefaultController(migrator, store, loggerFactory, startup);

        await controller.CreateDatabase();
        await using (var context = factory.Create())
        {
            Assert.Single(await context.Database.GetAppliedMigrationsAsync(cancellationToken));
            await context.Database.ExecuteSqlRawAsync("INSERT INTO ObjectTypes (Id, Name) VALUES (41, 'preserved')", cancellationToken);
        }

        await controller.CreateDatabase();
        await migrator.MigrateAsync(cancellationToken); // The next server startup must also succeed.
        await using var db = factory.Create();
        Assert.Equal("preserved", (await db.ObjectFolders.SingleAsync(cancellationToken)).Name);
        Assert.Single(await db.Database.GetAppliedMigrationsAsync(cancellationToken));
        Assert.Empty(await db.Database.GetPendingMigrationsAsync(cancellationToken));
    }
}

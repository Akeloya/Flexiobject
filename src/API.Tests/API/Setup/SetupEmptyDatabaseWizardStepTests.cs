using FlexiObject.API.Setup;
using FlexiObject.Core.Logging;
using FlexiObject.DbProvider;
using FlexiObject.TestSupport;
using FlexiOject.DbProvider;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace FlexiObject.Tests.API.Setup;

public class SetupEmptyDatabaseWizardStepTests
{
    [Fact]
    public async Task CreatesSchemaAndInitialUsersInIsolatedDatabase()
    {
        using var directory = new TestDirectory();
        var factory = new DbContextFactory(new AppDbSettings
        {
            DbType = DbTypes.SqlLight,
            ConnectionString = $"Data Source={directory.FilePath("setup.db")};Pooling=False"
        });
        var step = new SetupEmptyDatabaseWizardStep(factory, new LoggerFactory(), new DatabaseMigrator(factory));
        await step.SetupAsync();
        await using var context = factory.Create();
        Assert.Equal(3, await context.ObjectFolders.CountAsync());
        Assert.Equal(new[] { "FlexiAdmin", "FlexiUser" }, await context.AppUsers.OrderBy(x => x.LoginName).Select(x => x.LoginName).ToArrayAsync());
        Assert.NotEmpty(await context.Database.GetAppliedMigrationsAsync());
    }
}

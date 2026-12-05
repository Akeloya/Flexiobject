using FlexiObject.DbProvider;
using FlexiObject.DbProvider.Administration;
using FlexiObject.Core.Utilities;

namespace FlexiObject.AppServer.Services;

// Compatibility entry point; all initialization paths share the same transaction and seed.
public class DatabaseCreatingService(IAppDbContextFactory factory, IDatabaseMigrator migrator)
{
    public void CreateEmptyDatabase(string adminPassword)
        => TaskHelper.RunSync(() => new DatabaseInitializer(factory, migrator).InitializeAsync(adminPassword ?? "Administrator"));
}

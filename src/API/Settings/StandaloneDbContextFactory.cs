using FlexiObject.Core.Config.SettingsStore;
using FlexiObject.DbProvider;

using FlexiOject.DbProvider;

namespace FlexiObject.API.Settings
{
    public class StandaloneDbContextFactory : DbContextFactory
    {
        public StandaloneDbContextFactory(IJsonSettingsStore jsonSettingsStore) : base(jsonSettingsStore)
        {
        }

        public override AppDbContext Create()
        {
            var connectionSettings = JsonSettingsStore.Load<ConnectionSettings>();
            var settings = connectionSettings.GetCurrent();
            if (settings is IAppDbSettings databaseSettings && settings.IsStandalone)
                return Create(databaseSettings);
            throw new System.InvalidOperationException("The selected connection is not a standalone database.");
        }
    }
}

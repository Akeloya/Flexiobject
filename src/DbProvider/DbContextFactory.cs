using FlexiObject.Core.Config.SettingsStore;
using FlexiObject.DbProvider;

namespace FlexiOject.DbProvider
{
    public class DbContextFactory
    {
        protected readonly IJsonSettingsStore JsonSettingsStore;
        private readonly IAppDbSettings _settings;
        public DbContextFactory(IAppDbSettings settings) { _settings = settings; }
        public DbContextFactory(IJsonSettingsStore jsonSettingsStore)
        {
            JsonSettingsStore = jsonSettingsStore;
        }
        public virtual AppDbContext Create()
        {
            var settings = _settings ?? JsonSettingsStore.Load<AppDbSettings>();
            return Create(settings);
        }

        public AppDbContext Create(IAppDbSettings settings)
        {
            return new AppDbContext(settings);
        }
    }
}

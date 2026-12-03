using FlexiObject.Core.Config.SettingsStore;
using FlexiObject.DbProvider;

namespace FlexiOject.DbProvider
{
    public class DbContextFactory : IAppDbContextFactory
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
            return settings.DbType switch
            {
                DbTypes.SqlLight => new SqliteAppDbContext(settings),
                DbTypes.MsSqlServer => new SqlServerAppDbContext(settings),
                DbTypes.PostgreSql => new PostgreSqlAppDbContext(settings),
                _ => new AppDbContext(settings)
            };
        }
    }
}

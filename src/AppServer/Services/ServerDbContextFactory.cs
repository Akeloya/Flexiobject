using System;
using FlexiObject.Core.Config.SettingsStore;
using FlexiObject.DbProvider;
using FlexiOject.DbProvider;
using Microsoft.EntityFrameworkCore;

namespace FlexiObject.AppServer.Services
{
    // Settings may be corrected while startup is waiting, but are fixed once the server is ready.
    internal sealed class ServerDbContextFactory : DbContextFactory
    {
        private AppDbSettings _settings;

        public ServerDbContextFactory(IJsonSettingsStore settingsStore) : base(settingsStore) { }

        public void ReloadSettings()
        {
            var settings = JsonSettingsStore.Load<AppDbSettings>();
            if (!Enum.IsDefined(settings.DbType))
                throw new ArgumentException("Unsupported database provider.");

            using var context = Create(settings);
            if (context.Database.IsRelational())
                _ = context.Database.GetDbConnection().ConnectionString;

            _settings = settings;
        }

        public override AppDbContext Create() => Create(_settings
            ?? throw new InvalidOperationException("Database settings have not been loaded yet."));
    }
}

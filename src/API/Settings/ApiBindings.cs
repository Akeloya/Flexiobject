
using FlexiObject.API.DataLayer;
using FlexiObject.API.Logging;
using FlexiObject.API.Model;
using FlexiObject.API.Repositories;
using FlexiObject.API.Transport;
using FlexiObject.Core.Config;
using FlexiObject.Core.Config.SettingsStore;
using FlexiObject.Core.Interfaces;
using FlexiObject.Core.Logging;
using FlexiObject.Core.Repository;
using FlexiObject.DbProvider;

using FlexiOject.DbProvider;

using Ninject;

namespace FlexiObject.API.Settings
{
    public class ApiBindings : DiBindings
    {
        private readonly bool _standalone;
        private readonly IJsonSettingsStore _settingsStore;
        private readonly IDatabaseMigrator _migrator;
        public ApiBindings(bool standalone, IJsonSettingsStore settingsStore = null, IDatabaseMigrator migrator = null)
        {
            _standalone = standalone;
            _settingsStore = settingsStore;
            _migrator = migrator;
        }
        public override void Load()
        {
            base.Load();
            if (_settingsStore != null)
                Rebind<IJsonSettingsStore>().ToConstant(_settingsStore);
            Rebind<AlogSetuper>().To<ClientLogSetup>().InSingletonScope();
            
            Bind<IApplication>().To<Application>().InSingletonScope();

            if(_standalone)
            {
                Bind<DbContextFactory>().To<StandaloneDbContextFactory>().InSingletonScope();
                Bind<IAppDbContextFactory>().ToMethod(ctx => ctx.Kernel.Get<DbContextFactory>());
                if (_migrator == null)
                    Bind<IDatabaseMigrator>().To<DatabaseMigrator>().InSingletonScope();
                else
                    Bind<IDatabaseMigrator>().ToConstant(_migrator);
                Bind<AppDbContext>().ToMethod(ctx => ctx.Kernel.Get<IAppDbContextFactory>().Create()).InSingletonScope();
                Rebind<ISessionRepository>().To<StandaloneSessionRepository>().InSingletonScope();
            }
            else
            {
                Bind<Client>().ToSelf().InTransientScope();
            }
        }        
    }
}

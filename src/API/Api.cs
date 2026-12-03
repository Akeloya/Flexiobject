using FlexiObject.API.Settings;
using FlexiObject.Core.Config.SettingsStore;
using FlexiObject.Core.Interfaces;
using FlexiObject.Core.Utilities;
using FlexiObject.DbProvider;
using Ninject;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace FlexiObject.API
{
    public class Api : IDisposable
    {
        private readonly IKernel kernel = new StandardKernel();
        private readonly bool _standalone;

        public Api(bool standalone = false, IJsonSettingsStore settingsStore = null, IDatabaseMigrator migrator = null)
        {
            _standalone = standalone;
            kernel.Load(new ApiBindings(standalone, settingsStore, migrator));
        }

        public IApplication Create() => TaskHelper.RunSync(() => CreateAsync());

        public async Task<IApplication> CreateAsync(CancellationToken cancellationToken = default)
        {
            if (_standalone)
                await kernel.Get<IDatabaseMigrator>().MigrateAsync(cancellationToken).ConfigureAwait(false);
            return kernel.Get<IApplication>();
        }

        public void Dispose() => kernel.Dispose();
    }
}

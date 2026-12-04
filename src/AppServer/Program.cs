using FlexiObject.API.Settings;
using FlexiObject.AppServer.Controllers;
using FlexiObject.AppServer.Model;
using FlexiObject.AppServer.Repositories;
using FlexiObject.AppServer.Settings;
using FlexiObject.AppServer.Services;
using FlexiObject.Core.Logging;
using FlexiObject.Core.Repository;
using FlexiObject.DbProvider;

using FlexiOject.DbProvider;

using Ninject;

using System.Threading;
using System.Threading.Tasks;
using System;

namespace FlexiObject.AppServer
{
    public class Program
    {
        private static readonly IKernel Kernel = new StandardKernel();
        public static async Task Main(string[] args)
        {
            var bindings = new ServerBindings();
            Kernel.Load(bindings);

            var logSetuper = Kernel.Get<AlogSetuper>();
            logSetuper.Setup();
            try
            {
                using var cts = new CancellationTokenSource();
                await using var server = Kernel.Get<Server>();
                await server.StartAsync(cts.Token);

                var consoleWorker = Kernel.Get<ConsoleWorker>();
                consoleWorker.Execute(cts.Token, cts.Cancel);

                var logger = Kernel.Get<ILogger>();
                try
                {
                    while (!cts.Token.IsCancellationRequested)
                    {
                        await Task.Delay(TimeSpan.FromMinutes(1), cts.Token);
                        logger.Info("Server is alive");
                    }
                }
                catch (OperationCanceledException) when (cts.IsCancellationRequested) { }
            }
            finally
            {
                Kernel.Dispose();
            }
        }
    }

    public class ServerBindings : ApiBindings
    {
        public ServerBindings() : base(false)
        {
        }

        public override void Load()
        {
            base.Load();

            Bind<ServerDbContextFactory>().ToSelf().InSingletonScope();
            Bind<DbContextFactory>().ToMethod(ctx => ctx.Kernel.Get<ServerDbContextFactory>());
            Bind<IAppDbContextFactory>().ToMethod(ctx => ctx.Kernel.Get<DbContextFactory>());
            Bind<IDatabaseMigrator>().To<DatabaseMigrator>().InSingletonScope();
            Bind<IDatabaseConnectionProbe>().To<DatabaseConnectionProbe>().InSingletonScope();
            Bind<DatabaseStartup>().ToSelf().InSingletonScope();

            Rebind<AppDbContext>().ToMethod((ctx)=> ctx.Kernel.Get<DbContextFactory>().Create()).InSingletonScope();
            Bind<ConsoleWorker>().ToSelf();
            Rebind<AlogSetuper>().To<ServerLogSetup>().InSingletonScope();

            Bind<DefaultController>().ToSelf().InSingletonScope();
            Bind<AppController>().ToSelf().InSingletonScope();
        }
    }
}

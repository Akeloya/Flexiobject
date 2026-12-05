using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
#if DEBUG
using Avalonia;
#endif

using FlexiObject.Core.Config;
using FlexiObject.Core.Wizard;

using PropertyChanged;

using System.Threading.Tasks;
using Avalonia.Threading;

using Application = Avalonia.Application;

namespace FlexiObject.AppClient
{
    [DoNotNotify]
    public class App : Application
    {
        private readonly IContainer _container;
        public App() { }
        public App(IContainer container)
        {
            _container = container;
            Core.AppServices.Container = container;
            DataTemplates.Add(new ViewLocator(container));
        }
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
#if DEBUG
            this.AttachDeveloperTools();
#endif
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.ShutdownMode = Avalonia.Controls.ShutdownMode.OnExplicitShutdown;
                desktop.Startup += DesktopStartup;
                desktop.Exit += DesktopExit;
                desktop.ShutdownRequested += DesktopShutdownRequested;
                //desktop.MainWindow = _container.Get<IWindowService>().CreateDefault<MainWindowViewModel>();
            }

            base.OnFrameworkInitializationCompleted();
            if (_container == null)
                return;

            var wizardExecutor = _container.Get<IWizardExecutor>();
            Dispatcher.UIThread.Post(async () =>
            {
                try
                {
                    await wizardExecutor.SetupAsync();
                    if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime lifetime)
                    {
                        if (lifetime.MainWindow == null) lifetime.Shutdown();
                        else lifetime.ShutdownMode = Avalonia.Controls.ShutdownMode.OnMainWindowClose;
                    }
                }
                catch (System.Exception error)
                {
                    _container.Get<FlexiObject.Core.Logging.LoggerFactory>().Create<App>().Error(error);
                    if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime lifetime)
                        lifetime.Shutdown();
                }
            });
        }

        private void DesktopShutdownRequested(object sender, ShutdownRequestedEventArgs e)
        {
        }

        private void DesktopExit(object sender, ControlledApplicationLifetimeExitEventArgs e)
        {
        }

        private void DesktopStartup(object sender, ControlledApplicationLifetimeStartupEventArgs e)
        {
        }
    }
}

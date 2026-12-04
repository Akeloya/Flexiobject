using FlexiObject.AppServer.Settings;
using FlexiObject.AppServer.Services;

using System;
using System.Threading;
using EmbedIO.Actions;
using EmbedIO;
using FlexiObject.AppServer.Controllers;
using FlexiObject.Core.Config;
using FlexiObject.Core.Logging;
using EmbedIO.WebApi;
using FlexiObject.Core.Config.SettingsStore;
using System.Threading.Tasks;

namespace FlexiObject.AppServer.Model
{
    internal class Server : IAsyncDisposable
    {
        private readonly ILogger _logger;
        private readonly IJsonSettingsStore _jsonSettingsStore;
        private ServerSettings _serverSettings;
        private WebServer _server;
        private readonly IContainer _container;
        private readonly DatabaseStartup _startup;
        private CancellationTokenSource _stopping;
        private Task _listenerTask;
        private Task _startupTask;
        public Server(IJsonSettingsStore jsonSettingsStore, LoggerFactory loggerFactory, IContainer container, DatabaseStartup startup)
        {
            _jsonSettingsStore = jsonSettingsStore;
            _logger = loggerFactory.Create(nameof(Server));
            _container = container;
            _startup = startup;
        }

        public async Task StartAsync(CancellationToken cts)
        {
            if (_server != null)
                throw new InvalidOperationException("The server has already been started.");

            cts.ThrowIfCancellationRequested();
            _serverSettings = _jsonSettingsStore.Load<ServerSettings>();
            _server = CreateWebServer($"http://{_serverSettings.HostName ?? "localhost"}:{_serverSettings.Port}/");
            _stopping = CancellationTokenSource.CreateLinkedTokenSource(cts);
            var listening = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            _server.StateChanged += (_, e) =>
            {
                if (e.NewState == WebServerState.Listening)
                    listening.TrySetResult();
            };
            _listenerTask = Task.Run(() => _server.RunAsync(_stopping.Token));
            var first = await Task.WhenAny(listening.Task, _listenerTask);
            await first;
            if (!listening.Task.IsCompletedSuccessfully)
                throw new InvalidOperationException("The HTTP listener stopped before starting.");

            _startupTask = Task.Run(() => _startup.RunAsync(_stopping.Token));
        }

        internal Task Initialization => _startupTask ?? Task.CompletedTask;

        public async ValueTask DisposeAsync()
        {
            if (_stopping != null)
            {
                await _stopping.CancelAsync();
                try
                {
                    await Task.WhenAll(_startupTask ?? Task.CompletedTask, _listenerTask ?? Task.CompletedTask);
                }
                catch (OperationCanceledException) when (_stopping.IsCancellationRequested) { }
                finally
                {
                    _server?.Dispose();
                    _stopping.Dispose();
                    _stopping = null;
                }
            }
        }

        // Create and configure our web server.
        private WebServer CreateWebServer(string url)
        {
            var server = new WebServer(o => o
                    .WithUrlPrefix(url)
                    .WithMode(HttpListenerMode.EmbedIO))
                .WithLocalSessionManager()
                .WithModule(new ReadinessModule(_startup))
                .WithWebApi("/api", m => m
                    .WithController(()=> _container.Get<AppController>()))
                .WithWebApi("/", m=> m
                    .WithController(()=> _container.Get<DefaultController>()))
                .WithModule(new WebSocketsSessionModule("/session"))
                .WithModule(new ActionModule("/", HttpVerbs.Any, ctx => ctx.SendDataAsync(new { Message = "Error" })));

            server.StateChanged += LogState;

            return server;
        }

        private void LogState(object s, WebServerStateChangedEventArgs e)
        {
            _logger.Trace($"WebServer New State - {e.NewState}");
        }
    }
}

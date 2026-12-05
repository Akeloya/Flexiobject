using EmbedIO.Routing;
using EmbedIO.WebApi;
using FlexiObject.Core.Config.SettingsStore;
using FlexiObject.Core.Logging;
using FlexiObject.Core.Transport.DataContracts;
using FlexiObject.DbProvider;
using FlexiObject.AppServer.Services;

using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace FlexiObject.AppServer.Controllers
{
    internal class DefaultController : WebApiController
    {
        private readonly IDatabaseMigrator _migrator;
        private readonly IJsonSettingsStore _jsonSettingsStore;
        private readonly ILogger _logger;
        private readonly DatabaseStartup _startup;
        public DefaultController(IDatabaseMigrator migrator, IJsonSettingsStore jsonSettingsStore, LoggerFactory loggerFactory,
            DatabaseStartup startup)
        {
            _migrator = migrator;
            _jsonSettingsStore = jsonSettingsStore;
            _logger = loggerFactory.Create<DefaultController>();
            _startup = startup;
        }
        [Route(EmbedIO.HttpVerbs.Get, "/ping")]
        public Task<PingDataContract> Ping()
        {
            var assembly = typeof(DefaultController).Assembly;

            return Task.FromResult(new PingDataContract
            {
                DateTime = DateTime.UtcNow,
                ServerInfo = $"{assembly.GetName().Name}; Host: {Environment.MachineName}; " +
                    $"OS: {RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture}); " +
                    $"Runtime: {RuntimeInformation.FrameworkDescription}; " +
                    $"Process architecture: {RuntimeInformation.ProcessArchitecture}; " +
                    $"Processors: {Environment.ProcessorCount}",
                Version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
                    ?? assembly.GetName().Version?.ToString()
                    ?? "unknown",
                Status = _startup.Status
            });
        }

        [Route(EmbedIO.HttpVerbs.Get, "/ready")]
        public ServerStatusDataContract Ready()
        {
            var status = _startup.Status;
            HttpContext.Response.StatusCode = status.IsReady ? 200 : 503;
            return status;
        }

        [Route(EmbedIO.HttpVerbs.Post, "/createdb")]
        public async Task CreateDatabase()
        {
            try
            {
                await _migrator.MigrateAsync();
                _logger.Trace("Database migrations applied");
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                throw;
            }
        }

        [Route(EmbedIO.HttpVerbs.Get, "/connection")]
        public async Task<AppDbSettings> GetConnection()
        {
            var connection = await _jsonSettingsStore.LoadAsync<AppDbSettings>();
            connection.UserPassword = string.Empty;
            connection.ConnectionString = null;
            return connection;
        }
    }
}

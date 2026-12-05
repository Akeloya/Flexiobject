using System;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using FlexiObject.Core.Config.SettingsStore;
using FlexiObject.Core.Logging;
using FlexiObject.Core.Transport.DataContracts;
using FlexiObject.DbProvider;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;

namespace FlexiObject.AppServer.Services
{
    internal sealed class DatabaseStartup
    {
        private readonly ServerDbContextFactory _factory;
        private readonly IDatabaseConnectionProbe _probe;
        private readonly IDatabaseMigrator _migrator;
        private readonly ILogger _logger;
        private ServerStatusDataContract _status = new() { ServerState = "Starting", DatabaseState = "Unknown" };
        private int _started;

        public DatabaseStartup(ServerDbContextFactory factory, IDatabaseConnectionProbe probe,
            IDatabaseMigrator migrator, LoggerFactory loggerFactory)
        {
            _factory = factory;
            _probe = probe;
            _migrator = migrator;
            _logger = loggerFactory.Create<DatabaseStartup>();
        }

        public ServerStatusDataContract Status => Volatile.Read(ref _status);
        internal TimeSpan RetryDelay { get; init; } = TimeSpan.FromSeconds(2);
        internal TimeSpan MaximumRetryDelay { get; init; } = TimeSpan.FromSeconds(30);
        internal TimeSpan ConnectionTimeout { get; init; } = TimeSpan.FromSeconds(5);

        public async Task RunAsync(CancellationToken cancellationToken)
        {
            if (Interlocked.Exchange(ref _started, 1) != 0)
                throw new InvalidOperationException("Database startup has already been started.");

            var delay = RetryDelay;
            try
            {
                while (true)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    bool databaseExists;
                    try
                    {
                        _factory.ReloadSettings();
                    }
                    catch (Exception ex) when (ex is SettingsLoadException or IOException or UnauthorizedAccessException
                        or ArgumentException or NotSupportedException)
                    {
                        SetStatus("ConfigurationError", "Unknown", "InvalidDatabaseSettings", ex);
                        await WaitForRetryAsync();
                        continue;
                    }

                    try
                    {
                        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                        timeout.CancelAfter(ConnectionTimeout);
                        databaseExists = await _probe.CheckAsync(_factory, timeout.Token);
                    }
                    catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                    {
                        SetStatus("WaitingForDatabase", "Unavailable", "DatabaseConnectionTimeout");
                        await WaitForRetryAsync();
                        continue;
                    }
                    catch (Exception ex) when (IsConnectionUnavailable(ex))
                    {
                        SetStatus("WaitingForDatabase", "Unavailable", "DatabaseUnavailable", ex);
                        await WaitForRetryAsync();
                        continue;
                    }
                    catch (DbException ex)
                    {
                        SetStatus("ConfigurationError", "Unavailable", "DatabaseConnectionRejected", ex);
                        await WaitForRetryAsync();
                        continue;
                    }

                    SetStatus("Initializing", databaseExists ? "Available" : "NotCreated", successfulCheck: databaseExists);
                    // Only connectivity is retried. A failed migration needs investigation and a server restart.
                    await _migrator.MigrateAsync(cancellationToken);
                    cancellationToken.ThrowIfCancellationRequested();
                    SetStatus("Ready", "Available", successfulCheck: true);
                    return;
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                SetStatus("Stopped", "Unknown");
            }
            catch (Exception ex)
            {
                SetStatus("InitializationFailed", "Unknown", "DatabaseInitializationFailed", ex);
            }

            async Task WaitForRetryAsync()
            {
                await Task.Delay(delay, cancellationToken);
                delay = TimeSpan.FromMilliseconds(Math.Min(delay.TotalMilliseconds * 2, MaximumRetryDelay.TotalMilliseconds));
            }
        }

        private void SetStatus(string serverState, string databaseState, string errorCode = null,
            Exception error = null, bool successfulCheck = false)
        {
            var previous = Status;
            var now = DateTime.UtcNow;
            Volatile.Write(ref _status, new ServerStatusDataContract
            {
                ServerState = serverState,
                DatabaseState = databaseState,
                LastCheckedAtUtc = now,
                LastSuccessfulCheckAtUtc = successfulCheck ? now : previous.LastSuccessfulCheckAtUtc,
                ErrorCode = errorCode
            });
            if (previous.ServerState != serverState || previous.ErrorCode != errorCode)
            {
                var message = $"Database startup: {serverState}, database: {databaseState}";
                if (!string.IsNullOrEmpty(errorCode))
                    message += $", error: {errorCode}";
                _logger.Info(message);
                if (error != null)
                    _logger.Error(error);
            }
        }

        private static bool IsConnectionUnavailable(Exception error)
        {
            if (error is TimeoutException or SocketException || error is DbException { IsTransient: true })
                return true;
            if (error is SqliteException sqlite && sqlite.SqliteErrorCode is 5 or 6 or 14)
                return true;
            if (error is SqlException sql && sql.Errors.Cast<SqlError>().Any(e => e.Number is
                -2 or 2 or 20 or 53 or 64 or 121 or 233 or 258 or 10053 or 10054 or 10060 or 10061 or 11001))
                return true;
            return error.InnerException != null && IsConnectionUnavailable(error.InnerException);
        }
    }
}

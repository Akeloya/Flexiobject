using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using FlexiObject.AppServer;
using FlexiObject.AppServer.Model;
using FlexiObject.AppServer.Services;
using FlexiObject.AppServer.Settings;
using FlexiObject.Core.Config.SettingsStore;
using FlexiObject.Core.Logging;
using FlexiObject.Core.Transport.DataContracts;
using FlexiObject.DbProvider;
using FlexiObject.TestSupport;
using Microsoft.EntityFrameworkCore;
using Ninject;
using Xunit;

namespace FlexiObject.Tests.API;

public class ServerStartupTests
{
    [Fact]
    public async Task UnavailableDatabaseIsRetriedBeforeMigratingOnce()
    {
        var available = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var probe = new DelegateProbe(_ => available.Task.IsCompleted
            ? Task.FromResult(true) : throw new TimeoutException());
        await using var fixture = new StartupFixture(probe);
        var run = fixture.Run;
        await WaitForStateAsync(fixture.Startup, "WaitingForDatabase");
        Assert.False(fixture.Startup.Status.IsReady);
        Assert.Equal(0, fixture.Migrator.Calls);

        available.SetResult();
        await run.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

        Assert.True(fixture.Startup.Status.IsReady);
        Assert.True(probe.Calls >= 2);
        Assert.Equal(1, fixture.Migrator.Calls);
        Assert.Null(fixture.Startup.Status.ErrorCode);
        Assert.NotNull(fixture.Startup.Status.LastSuccessfulCheckAtUtc);
    }

    [Fact]
    public async Task MissingSqliteDirectoryCanAppearWhileTheServerWaits()
    {
        await using var fixture = new StartupFixture();
        var folder = fixture.Directory.FilePath("offline");
        fixture.Settings.Save(new AppDbSettings
        {
            ConnectionString = $"Data Source={Path.Combine(folder, "database.db")};Pooling=False"
        });
        var run = fixture.Run;
        await WaitForStateAsync(fixture.Startup, "WaitingForDatabase");
        Assert.Equal(0, fixture.Migrator.Calls);

        Directory.CreateDirectory(folder);
        await run.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

        Assert.True(fixture.Startup.Status.IsReady);
        await using var db = fixture.Factory.Create();
        Assert.NotEmpty(await db.Database.GetAppliedMigrationsAsync(TestContext.Current.CancellationToken));
        Assert.Empty(await db.Database.GetPendingMigrationsAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task InvalidDatabaseSettingsStayIntactAndCanBeCorrectedBeforeStartup()
    {
        await using var fixture = new StartupFixture();
        var path = Path.Combine(fixture.Directory.CommonDataDirectory, "Settings", "AppDbSettings.json");
        const string invalid = "{\"DbType\":\"old-provider-name\",\"UserPassword\":\"keep-me\"}";
        File.WriteAllText(path, invalid);
        var run = fixture.Run;
        await WaitForStateAsync(fixture.Startup, "ConfigurationError");
        Assert.Equal(invalid, File.ReadAllText(path));
        Assert.Equal("InvalidDatabaseSettings", fixture.Startup.Status.ErrorCode);
        Assert.Equal(0, fixture.Migrator.Calls);

        fixture.SaveValidSettings();
        await run.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        Assert.True(fixture.Startup.Status.IsReady);
    }

    [Fact]
    public async Task ReadinessWaitsForMigrationCompletion()
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var fixture = new StartupFixture(migrate: ct => completion.Task.WaitAsync(ct));
        var run = fixture.Run;
        await WaitForStateAsync(fixture.Startup, "Initializing");
        Assert.False(fixture.Startup.Status.IsReady);

        completion.SetResult();
        await run.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        Assert.True(fixture.Startup.Status.IsReady);
    }

    [Fact]
    public async Task FailedMigrationIsReportedWithoutAutomaticReplay()
    {
        await using var fixture = new StartupFixture(migrate: _ => throw new InvalidOperationException("schema failure"));
        await fixture.Run.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

        Assert.Equal("InitializationFailed", fixture.Startup.Status.ServerState);
        Assert.Equal("DatabaseInitializationFailed", fixture.Startup.Status.ErrorCode);
        Assert.False(fixture.Startup.Status.IsReady);
        Assert.Equal(1, fixture.Migrator.Calls);
    }

    [Fact]
    public async Task ConnectionTimeoutAndShutdownDoNotStartMigrations()
    {
        var probe = new DelegateProbe(async ct =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, ct);
            return true;
        });
        await using var fixture = new StartupFixture(probe);
        var run = fixture.Run;
        await WaitForStateAsync(fixture.Startup, "WaitingForDatabase");
        Assert.Equal("DatabaseConnectionTimeout", fixture.Startup.Status.ErrorCode);
        fixture.Stop();
        await run.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
        Assert.Equal("Stopped", fixture.Startup.Status.ServerState);
        Assert.Equal(0, fixture.Migrator.Calls);
    }

    [Fact]
    public async Task ReadyServerKeepsTheInitializedDatabaseWhenSettingsChange()
    {
        await using var fixture = new StartupFixture();
        await fixture.Run.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        var replacement = fixture.Directory.FilePath("replacement.db");
        fixture.Settings.Save(new AppDbSettings { ConnectionString = $"Data Source={replacement};Pooling=False" });

        await using var db = fixture.Factory.Create();
        Assert.NotEmpty(await db.Database.GetAppliedMigrationsAsync(TestContext.Current.CancellationToken));
        Assert.False(File.Exists(replacement));
        Assert.Equal(1, fixture.Migrator.Calls);
    }

    [Fact]
    public async Task HttpDiagnosticsWorkWhileAllOtherRoutesWaitForDatabase()
    {
        using var directory = new TestDirectory();
        var settings = directory.CreateSettingsStore();
        settings.Save(new AppDbSettings { ConnectionString = $"Data Source={directory.FilePath("http.db")};Pooling=False" });
        var port = GetFreePort();
        settings.Save(new ServerSettings { HostName = "127.0.0.1", Port = port });
        var available = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var probe = new DelegateProbe(_ => available.Task.IsCompleted
            ? Task.FromResult(true) : throw new TimeoutException());
        using var kernel = new StandardKernel(new ServerBindings());
        kernel.Rebind<IJsonSettingsStore>().ToConstant(settings);
        kernel.Rebind<IDatabaseConnectionProbe>().ToConstant(probe);
        var startup = kernel.Get<DatabaseStartup>();
        await using var server = kernel.Get<Server>();
        await server.StartAsync(TestContext.Current.CancellationToken)
            .WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        await WaitForStateAsync(startup, "WaitingForDatabase");
        using var client = new HttpClient(new HttpClientHandler { UseProxy = false })
        { BaseAddress = new Uri($"http://127.0.0.1:{port}"), Timeout = TimeSpan.FromSeconds(5) };

        var ping = await client.GetFromJsonAsync<PingDataContract>("/ping", TestContext.Current.CancellationToken);
        Assert.False(ping.Status.IsReady);
        Assert.Equal("WaitingForDatabase", ping.Status.ServerState);
        Assert.False(string.IsNullOrWhiteSpace(ping.Version));
        foreach (var path in new[] { "/ready", "/api/OpenSession", "/connection", "/session" })
        {
            using var response = await client.GetAsync(path, TestContext.Current.CancellationToken);
            Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
            var status = await response.Content.ReadFromJsonAsync<ServerStatusDataContract>(TestContext.Current.CancellationToken);
            Assert.False(status.IsReady);
        }
        using (var create = await client.PostAsync("/createdb", null, TestContext.Current.CancellationToken))
            Assert.Equal(HttpStatusCode.ServiceUnavailable, create.StatusCode);

        available.SetResult();
        await server.Initialization.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        var ready = await client.GetFromJsonAsync<ServerStatusDataContract>("/ready", TestContext.Current.CancellationToken);
        Assert.True(ready.IsReady);
        using var connection = await client.GetAsync("/connection", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, connection.StatusCode);
    }

    private static async Task WaitForStateAsync(DatabaseStartup startup, string state)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(10));
        while (startup.Status.ServerState != state)
            await Task.Delay(5, timeout.Token);
    }

    private static int GetFreePort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }

    private sealed class DelegateProbe(Func<CancellationToken, Task<bool>> check) : IDatabaseConnectionProbe
    {
        public int Calls;
        public Task<bool> CheckAsync(IAppDbContextFactory factory, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref Calls);
            return check(cancellationToken);
        }
    }

    private sealed class CountingMigrator(Func<CancellationToken, Task> migrate) : IDatabaseMigrator
    {
        public int Calls;
        public Task MigrateAsync(CancellationToken cancellationToken = default)
        {
            Interlocked.Increment(ref Calls);
            return migrate(cancellationToken);
        }
    }

    private sealed class StartupFixture : IAsyncDisposable
    {
        private readonly CancellationTokenSource _stopping = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        private Task _run;
        public TestDirectory Directory { get; } = new();
        public JsonSettingsStore Settings { get; }
        public ServerDbContextFactory Factory { get; }
        public CountingMigrator Migrator { get; }
        public DatabaseStartup Startup { get; }
        public Task Run => _run ??= Startup.RunAsync(_stopping.Token);

        public StartupFixture(IDatabaseConnectionProbe probe = null, Func<CancellationToken, Task> migrate = null)
        {
            Settings = Directory.CreateSettingsStore();
            SaveValidSettings();
            Factory = new ServerDbContextFactory(Settings);
            Migrator = new CountingMigrator(migrate ?? new DatabaseMigrator(Factory).MigrateAsync);
            Startup = new DatabaseStartup(Factory, probe ?? new DatabaseConnectionProbe(), Migrator, new LoggerFactory())
            {
                RetryDelay = TimeSpan.FromMilliseconds(10), MaximumRetryDelay = TimeSpan.FromMilliseconds(20),
                ConnectionTimeout = TimeSpan.FromMilliseconds(100)
            };
        }

        public void SaveValidSettings() => Settings.Save(new AppDbSettings
        {
            ConnectionString = $"Data Source={Directory.FilePath("startup.db")};Pooling=False"
        });

        public void Stop() => _stopping.Cancel();

        public async ValueTask DisposeAsync()
        {
            await _stopping.CancelAsync();
            if (_run != null)
                await _run;
            _stopping.Dispose();
            Directory.Dispose();
        }
    }
}

using System;
using System.Threading;
using System.Threading.Tasks;
using FlexiObject.AppServer.Model;
using FlexiObject.Core.Config.SettingsStore;
using FlexiObject.Core.Logging;
using FlexiObject.DbProvider;
using Xunit;

namespace FlexiObject.Tests.API;

public class ServerMigrationTests
{
    [Fact]
    public async Task ServerWaitsForMigrationBeforeConfiguringTheListener()
    {
        var migration = new ControlledMigrator();
        var settings = new ListenerSettings();
        var server = new Server(settings, new LoggerFactory(), null, migration);
        using var cancellation = new CancellationTokenSource();
        var starting = server.StartAsync(cancellation.Token);

        Assert.False(starting.IsCompleted);
        Assert.False(settings.Read);
        Assert.Equal(cancellation.Token, migration.Token);
        migration.Completion.SetResult();
        await Assert.ThrowsAsync<ListenerConfigurationReached>(() => starting);
        Assert.True(settings.Read);
    }

    [Fact]
    public async Task FailedMigrationPreventsServerStartup()
    {
        var migration = new ControlledMigrator();
        var settings = new ListenerSettings();
        var server = new Server(settings, new LoggerFactory(), null, migration);
        var starting = server.StartAsync(CancellationToken.None);
        migration.Completion.SetException(new MigrationFailure());

        await Assert.ThrowsAsync<MigrationFailure>(() => starting);
        Assert.False(settings.Read);
    }

    private sealed class MigrationFailure : Exception { }
    private sealed class ListenerConfigurationReached : Exception { }
    private sealed class ControlledMigrator : IDatabaseMigrator
    {
        public TaskCompletionSource Completion { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public CancellationToken Token { get; private set; }
        public Task MigrateAsync(CancellationToken cancellationToken = default)
        {
            Token = cancellationToken;
            return Completion.Task;
        }
    }

    private sealed class ListenerSettings : IJsonSettingsStore
    {
        public bool Read { get; private set; }
        public T Load<T>()
        {
            Read = true;
            throw new ListenerConfigurationReached();
        }
        public Task<T> LoadAsync<T>() => throw new NotSupportedException();
        public void Save<T>(T settings) => throw new NotSupportedException();
        public Task SaveAsync<T>(T settings) => throw new NotSupportedException();
    }
}

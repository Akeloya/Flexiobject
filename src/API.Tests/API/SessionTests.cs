using FlexiObject.API;
using FlexiObject.API.Settings;
using FlexiObject.Core.Config.SettingsStore;
using FlexiObject.DbProvider;
using FlexiObject.TestSupport;
using FlexiOject.DbProvider;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace FlexiObject.Tests.API;

public class SessionTests
{
    [Fact]
    public async Task ServerClientDoesNotLoadLocalDatabaseSettingsOrRunMigrations()
    {
        using var api = new Api(false, new RejectSettingsStore(), new RejectMigrator());
        Assert.NotNull(await api.CreateAsync());
    }

    [Fact]
    public async Task StandaloneMigratesTheSelectedConnectionAndCanStartAgain()
    {
        using var directory = new TestDirectory();
        var settings = new StandaloneSettings
        {
            Name = "isolated", DbType = DbTypes.SqlLight,
            ConnectionString = $"Data Source={directory.FilePath("standalone.db")};Pooling=False", DatabaseName = "test"
        };
        var store = directory.CreateSettingsStore();
        store.Save(new ConnectionSettings { SelectedSettings = settings.Name, StandaloneSettings = new() { settings } });
        using (var api = new Api(true, store))
            Assert.NotNull(await api.CreateAsync());
        using (var api = new Api(true, store))
            Assert.NotNull(await api.CreateAsync());
        await using var db = new DbContextFactory(settings).Create();
        Assert.NotEmpty(await db.Database.GetAppliedMigrationsAsync());
        Assert.Empty(await db.Database.GetPendingMigrationsAsync());
        Assert.Equal(0, await db.ObjectFolders.CountAsync());
    }

    [Fact]
    public async Task StandaloneDoesNotStartWhenMigrationFails()
    {
        using var api = new Api(true, new RejectSettingsStore(), new RejectMigrator());
        await Assert.ThrowsAsync<MigrationFailure>(() => api.CreateAsync());
    }

    private sealed class MigrationFailure : Exception { }
    private sealed class RejectMigrator : IDatabaseMigrator
    {
        public Task MigrateAsync(CancellationToken cancellationToken = default) => throw new MigrationFailure();
    }
    private sealed class RejectSettingsStore : IJsonSettingsStore
    {
        public T Load<T>() => throw new InvalidOperationException("Settings access was not expected.");
        public Task<T> LoadAsync<T>() => throw new InvalidOperationException("Settings access was not expected.");
        public void Save<T>(T settings) => throw new InvalidOperationException("Settings access was not expected.");
        public Task SaveAsync<T>(T settings) => throw new InvalidOperationException("Settings access was not expected.");
    }
}

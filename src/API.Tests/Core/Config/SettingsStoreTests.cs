using FlexiObject.Core.Config.SettingsStore;
using FlexiObject.TestSupport;
using System;
using System.IO;
using System.Threading.Tasks;
using Xunit;

namespace FlexiObject.Tests.Core.Config;

public class SettingsStoreTests : IDisposable
{
    private readonly TestDirectory _directory = new();
    private class TestSettings : AJsonSettings
    {
        public string TestStr { get; set; } = "DefaultStr";
        public int TestInt { get; set; } = 56;
    }
    [JsonSettingSubFolder("Folder1")]
    private class FirstSettings : TestSettings { }
    [JsonSettingSubFolder("Folder2")]
    private class SecondSettings : TestSettings { }

    [Fact]
    public async Task SettingsRoundTripUsesOnlyInjectedDirectory()
    {
        var store = _directory.CreateSettingsStore();
        var value = await store.LoadAsync<TestSettings>();
        Assert.Equal("DefaultStr", value.TestStr);
        value.TestStr = "updated";
        value.TestInt = 112;
        await store.SaveAsync(value);
        var reloaded = _directory.CreateSettingsStore().Load<TestSettings>();
        Assert.Equal("updated", reloaded.TestStr);
        Assert.Equal(112, reloaded.TestInt);
        Assert.True(File.Exists(Path.Combine(_directory.CommonDataDirectory, "TestSettings.json")));
    }

    [Fact]
    public void SettingsWithSubfoldersUseInjectedDirectory()
    {
        var store = _directory.CreateSettingsStore();
        Assert.NotNull(store.Load<FirstSettings>());
        Assert.NotNull(store.Load<SecondSettings>());
        Assert.True(File.Exists(Path.Combine(_directory.CommonDataDirectory, "Folder1", "FirstSettings.json")));
        Assert.True(File.Exists(Path.Combine(_directory.CommonDataDirectory, "Folder2", "SecondSettings.json")));
    }

    [Fact]
    public void IndependentStoresDoNotReadOrOverwriteEachOther()
    {
        using var other = new TestDirectory();
        _directory.CreateSettingsStore().Save(new TestSettings { TestStr = "first" });
        other.CreateSettingsStore().Save(new TestSettings { TestStr = "second" });
        Assert.Equal("first", _directory.CreateSettingsStore().Load<TestSettings>().TestStr);
        Assert.Equal("second", other.CreateSettingsStore().Load<TestSettings>().TestStr);
    }

    public void Dispose() => _directory.Dispose();
}

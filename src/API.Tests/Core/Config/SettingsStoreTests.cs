using FlexiObject.Core.Config.SettingsStore;
using FlexiObject.TestSupport;
using System;
using System.IO;
using System.Text;
using System.Text.Json;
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

    [Theory]
    [InlineData("{invalid", false)]
    [InlineData("null", false)]
    [InlineData("{\"TestInt\":\"invalid\"}", false)]
    [InlineData("{invalid", true)]
    [InlineData("null", true)]
    [InlineData("{\"TestInt\":\"invalid\"}", true)]
    public async Task InvalidSettingsAreReportedAndPreservedExactly(string json, bool asynchronous)
    {
        Directory.CreateDirectory(_directory.CommonDataDirectory);
        var path = Path.Combine(_directory.CommonDataDirectory, "TestSettings.json");
        var original = Encoding.UTF8.GetBytes(json);
        File.WriteAllBytes(path, original);
        var store = _directory.CreateSettingsStore();

        var error = asynchronous
            ? await Assert.ThrowsAsync<SettingsLoadException>(() => store.LoadAsync<TestSettings>())
            : Assert.Throws<SettingsLoadException>(() => store.Load<TestSettings>());

        Assert.IsType<JsonException>(error.InnerException);
        Assert.Equal(path, error.SettingsPath);
        Assert.Equal(typeof(TestSettings), error.SettingsType);
        Assert.Equal(original, File.ReadAllBytes(path));
    }

    [Fact]
    public void LockedSettingsAreReportedWithoutWritingDefaults()
    {
        var store = _directory.CreateSettingsStore();
        store.Save(new TestSettings { TestStr = "keep this value" });
        var path = Path.Combine(_directory.CommonDataDirectory, "TestSettings.json");
        var original = File.ReadAllBytes(path);
        using (var locked = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            var error = Assert.Throws<SettingsLoadException>(() => store.Load<TestSettings>());
            Assert.IsAssignableFrom<IOException>(error.InnerException);
        }
        Assert.Equal(original, File.ReadAllBytes(path));
    }

    public void Dispose() => _directory.Dispose();
}

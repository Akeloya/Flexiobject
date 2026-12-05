using System;
using System.IO;
using FlexiObject.Core.Config;
using FlexiObject.Core.Config.SettingsStore;

namespace FlexiObject.TestSupport;

public sealed class TestDirectory : IApplicationPaths, IDisposable
{
    public string Root { get; } = Path.Combine(Path.GetTempPath(), "FlexiObject.Tests", Guid.NewGuid().ToString("N"));
    public string CommonDataDirectory => Path.Combine(Root, "common");
    public string UserDataDirectory => Path.Combine(Root, "user");

    public TestDirectory() => Directory.CreateDirectory(Root);
    public JsonSettingsStore CreateSettingsStore() => new(this);
    public string FilePath(string name) => Path.Combine(Root, name);

    public void Dispose()
    {
        if (Directory.Exists(Root))
            Directory.Delete(Root, recursive: true);
    }
}

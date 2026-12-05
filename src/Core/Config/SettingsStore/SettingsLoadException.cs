using System;

namespace FlexiObject.Core.Config.SettingsStore
{
    public sealed class SettingsLoadException : Exception
    {
        public Type SettingsType { get; }
        public string SettingsPath { get; }

        public SettingsLoadException(Type settingsType, string settingsPath, Exception innerException)
            : base($"Could not read {settingsType.Name} from '{settingsPath}'. The file has not been changed.", innerException)
        {
            SettingsType = settingsType;
            SettingsPath = settingsPath;
        }
    }
}

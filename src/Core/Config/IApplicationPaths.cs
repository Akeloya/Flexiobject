namespace FlexiObject.Core.Config
{
    public interface IApplicationPaths
    {
        string CommonDataDirectory { get; }
        string UserDataDirectory { get; }
    }

    public sealed class ApplicationPaths : IApplicationPaths
    {
        public string CommonDataDirectory => PathConfigs.GetCommongDataDirectory();
        public string UserDataDirectory => PathConfigs.GetDataDirectory();
    }
}

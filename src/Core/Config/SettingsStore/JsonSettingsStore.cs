using NLog;

using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FlexiObject.Core.Config.SettingsStore
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class JsonSettingSubFolderAttribute : Attribute
    {
        public string FolderName { get; set; }
        public JsonSettingSubFolderAttribute(string folderName)
        {
            FolderName = folderName;
        }
    }

    public class JsonSettingsStore : IJsonSettingsStore
    {
        private readonly IApplicationPaths _paths;

        public JsonSettingsStore() : this(new ApplicationPaths()) { }

        [Ninject.Inject]
        public JsonSettingsStore(IApplicationPaths paths)
        {
            _paths = paths ?? throw new ArgumentNullException(nameof(paths));
        }

        public T Load<T>()
        {
            var type = typeof(T);
            var path = GetSettingsFolderPath(type);
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
            path = Path.Combine(path, GetFileName(type));
            T result = (T)Activator.CreateInstance(type);
            if (!File.Exists(path))
            {
                Save(result);
                return result;
            }
            try
            {
                var text = File.ReadAllText(path);
                return JsonSerializer.Deserialize<T>(text, DefaultJsonSerializerOptions.Value)
                    ?? throw new JsonException("Settings must not be null.");
            }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException or NotSupportedException)
            {
                var error = new SettingsLoadException(type, path, ex);
                LogManager.GetCurrentClassLogger().Error(error);
                throw error;
            }
        }

        public Task<T> LoadAsync<T>()
        {
            return Task.Factory.StartNew(() => Load<T>());
        }

        public void Save<T>(T settings)
        {
            var path = GetSettingsFolderPath(typeof(T));
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
            var content = JsonSerializer.Serialize(settings, DefaultJsonSerializerOptions.Value);
            File.WriteAllText(Path.Combine(path, GetFileName(typeof(T))), content, Encoding.UTF8);
        }

        public Task SaveAsync<T>(T settings)
        {
            return Task.Factory.StartNew(() => Save(settings));
        }

        private static string GetFileName(Type type)
        {
            string jsonFileName = type.Name;
            if (!jsonFileName.EndsWith(".json"))
                jsonFileName += ".json";
            return jsonFileName;
        }

        private string GetSettingsFolderPath(Type type)
        {
            string path = _paths.CommonDataDirectory;
            Attribute[] attrs = Attribute.GetCustomAttributes(type);
            foreach (var attr in attrs)
            {
                if (attr is JsonSettingSubFolderAttribute attribute)
                {
                    path = Path.Combine(path, attribute.FolderName);
                }
            }
            return path;
        }
    }
}

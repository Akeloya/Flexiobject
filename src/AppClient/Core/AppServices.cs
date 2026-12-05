using FlexiObject.Core.Config;

namespace FlexiObject.AppClient.Core;

// The UI has its own container. Opening an API connection creates a second kernel,
// which must not replace the services used by view models and view templates.
internal static class AppServices
{
    internal static IContainer Container { get; set; }
    internal static T Get<T>() => Container.Get<T>();
}

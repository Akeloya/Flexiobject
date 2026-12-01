using FlexiObject.Core.Config.SettingsStore;
using FlexiOject.DbProvider;
using Microsoft.Extensions.DependencyInjection;

namespace FlexiObject.DbProvider;

public static class DbProviderServices
{
    public static IServiceCollection AddFlexiDatabase(this IServiceCollection services, IAppDbSettings settings)
    {
        services.AddSingleton(settings);
        services.AddSingleton<DbContextFactory>(sp => new DbContextFactory(sp.GetRequiredService<IAppDbSettings>()));
        services.AddScoped(sp => sp.GetRequiredService<DbContextFactory>().Create());
        return services;
    }

    public static IServiceCollection AddFlexiDatabaseFromJson(this IServiceCollection services, IJsonSettingsStore store)
    {
        services.AddSingleton(store);
        services.AddSingleton<DbContextFactory>(sp => new DbContextFactory(sp.GetRequiredService<IJsonSettingsStore>()));
        services.AddScoped(sp => sp.GetRequiredService<DbContextFactory>().Create());
        return services;
    }
}

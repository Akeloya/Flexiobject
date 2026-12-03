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
        services.AddSingleton<IAppDbContextFactory>(sp => sp.GetRequiredService<DbContextFactory>());
        services.AddSingleton<IDatabaseMigrator, DatabaseMigrator>();
        services.AddScoped(sp => sp.GetRequiredService<DbContextFactory>().Create());
        return services;
    }

    public static IServiceCollection AddFlexiDatabaseFromJson(this IServiceCollection services, IJsonSettingsStore store)
    {
        services.AddSingleton(store);
        services.AddSingleton<DbContextFactory>(sp => new DbContextFactory(sp.GetRequiredService<IJsonSettingsStore>()));
        services.AddSingleton<IAppDbContextFactory>(sp => sp.GetRequiredService<DbContextFactory>());
        services.AddSingleton<IDatabaseMigrator, DatabaseMigrator>();
        services.AddScoped(sp => sp.GetRequiredService<DbContextFactory>().Create());
        return services;
    }
}

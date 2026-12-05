using Microsoft.EntityFrameworkCore;
namespace FlexiObject.DbProvider;
public partial class AppDbContext
{
    public DbSet<global::FlexiObject.DbProvider.Entities.AppearRule> AppearRules => Set<global::FlexiObject.DbProvider.Entities.AppearRule>();
    public DbSet<global::FlexiObject.DbProvider.Entities.Permission> Permissions => Set<global::FlexiObject.DbProvider.Entities.Permission>();
    public DbSet<global::FlexiObject.DbProvider.Entities.StChUserField> StChUserFields => Set<global::FlexiObject.DbProvider.Entities.StChUserField>();
    public DbSet<global::FlexiObject.DbProvider.Entities.SysParamTable> SysParamTables => Set<global::FlexiObject.DbProvider.Entities.SysParamTable>();
    public DbSet<global::FlexiObject.DbProvider.Entities.SysParam> SysParams => Set<global::FlexiObject.DbProvider.Entities.SysParam>();
    public DbSet<global::FlexiObject.DbProvider.Entities.ScheduledTask> ScheduledTasks => Set<global::FlexiObject.DbProvider.Entities.ScheduledTask>();
    public DbSet<global::FlexiObject.DbProvider.Entities.Schedule> Schedules => Set<global::FlexiObject.DbProvider.Entities.Schedule>();
    public DbSet<global::FlexiObject.DbProvider.Entities.InfrastructureProperty> InfrastructureProperties => Set<global::FlexiObject.DbProvider.Entities.InfrastructureProperty>();
    public DbSet<global::FlexiObject.DbProvider.Entities.Notifications> Notifications => Set<global::FlexiObject.DbProvider.Entities.Notifications>();
}

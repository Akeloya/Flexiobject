using FlexiObject.Core.Config.SettingsStore;
using FlexiObject.Core.Enumes;

using FlexiObject.DbProvider.Entities;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

using System.Data.Common;

namespace FlexiObject.DbProvider
{

    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(params string[] args)
        {
            return new AppDbContext(DesignTimeSettings.Create(DbTypes.SqlLight, args));
        }
    }
    public partial class AppDbContext : DbContext
    {
        private readonly IAppDbSettings _settings;
        private DbConnection _connection;

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
        public AppDbContext(IAppDbSettings settings) : base()
        {
            _settings = settings;
        }

        public AppDbContext(DbConnection connection) : base()
        {
            _connection = connection;
            _settings = new AppDbSettings { DbType = connection switch
            {
                Microsoft.Data.SqlClient.SqlConnection => DbTypes.MsSqlServer,
                Npgsql.NpgsqlConnection => DbTypes.PostgreSql,
                SqliteConnection => DbTypes.SqlLight,
                _ => throw new System.NotSupportedException(connection.GetType().FullName)
            }};
        }

        public virtual DbSet<ModifyAction> Actions { get; set; }
        public virtual DbSet<AppFolderField> AppFolderFields { get; set; }
        public virtual DbSet<AppFolder> AppFolders { get; set; }
        public virtual DbSet<AppUser> AppUsers { get; set; }
        public virtual DbSet<AppUsersUserGroups> AppUsersUserGroups { get; set; }
        public virtual DbSet<AppearView> AppearView { get; set; }
        public virtual DbSet<Condition> Condition { get; set; }
        public virtual DbSet<ConditionParam> ConditionParams { get; set; }
        public virtual DbSet<ConditionStps> ConditionStps { get; set; }
        public virtual DbSet<ConditionValueFields> ConditionValueFlds { get; set; }
        public virtual DbSet<DefaultValue> DefaultValues { get; set; }
        public virtual DbSet<DeletionLog> DeletionLog { get; set; }
        public virtual DbSet<FieldDefinition> FieldDefinition { get; set; }
        public virtual DbSet<Form> Form { get; set; }
        public virtual DbSet<FormCondition> FormCondition { get; set; }
        public virtual DbSet<FormProperty> FormProperty { get; set; }
        public virtual DbSet<History> History { get; set; }
        public virtual DbSet<ImportCmSteps> ImportColMappStps { get; set; }
        public virtual DbSet<ImportColMapping> ImportColMapping { get; set; }
        public virtual DbSet<ImportFldDestFld> ImportFldDestFld { get; set; }
        public virtual DbSet<ImportFldIdFields> ImportFldIdFields { get; set; }
        public virtual DbSet<ImportFolderSettgs> ImportFolderSettgs { get; set; }
        public virtual DbSet<ImportSettings> ImportSettings { get; set; }
        public virtual DbSet<ListProperty> ListProperties { get; set; }
        public virtual DbSet<Numbering> Numbering { get; set; }
        public virtual DbSet<ObjectDef> ObjectDef { get; set; }
        public virtual DbSet<ObjectFolder> ObjectFolders { get; set; }
        public virtual DbSet<Picture> Picture { get; set; }
        public virtual DbSet<Privilege> Privilege { get; set; }
        public virtual DbSet<Rule> Rules { get; set; }
        public virtual DbSet<SchemaFieldDefinition> AppFieldDefinitions { get; set; }
        public virtual DbSet<SchemeTableDefinition> AppTableDefinitions { get; set; }
        public virtual DbSet<SchemaHistory> SchemaHistory { get; set; }
        public virtual DbSet<ScriptHistory> ScriptHistory { get; set; }
        public virtual DbSet<Script> Scripts { get; set; }
        public virtual DbSet<WfState> WfStates { get; set; }
        public virtual DbSet<WfStateTransition> WfStateTransitions { get; set; }
        public virtual DbSet<SummaryAddFields> SummaryAddFields { get; set; }
        public virtual DbSet<SummaryAddFieldsStps> SummaryAddFieldsStps { get; set; }
        public virtual DbSet<SummaryDefinition> SummaryDefinition { get; set; }
        public virtual DbSet<SummaryFieldSteps> SummaryFieldSteps { get; set; }
        public virtual DbSet<SummaryResultFields> SummaryResultFields { get; set; }
        public virtual DbSet<SynchRefFields> SynchRefFields { get; set; }
        public virtual DbSet<UserFieldProp> UserFieldProp { get; set; }
        public virtual DbSet<ViewLayoutTmp> ViewLayoutTmp { get; set; }
        public virtual DbSet<WindowLayout> WindowLayout { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured) return;
            if (!string.IsNullOrWhiteSpace(_settings.ConnectionString))
            {
                switch (_settings.DbType)
                {
                    case DbTypes.MsSqlServer: optionsBuilder.UseSqlServer(_settings.ConnectionString); return;
                    case DbTypes.PostgreSql: optionsBuilder.UseNpgsql(_settings.ConnectionString); return;
                    case DbTypes.SqlLight: optionsBuilder.UseSqlite(_settings.ConnectionString); return;
                }
            }
            if (_connection != null)
            {
                InitiateDbConnection(optionsBuilder);
                return;
            }
            switch (_settings.DbType)
            {
                case DbTypes.MsSqlServer:
                    MsSqlInitiate(optionsBuilder);
                    break;
                case DbTypes.PostgreSql:
                    optionsBuilder.UseNpgsql(new Npgsql.NpgsqlConnectionStringBuilder
                    {
                        Host = _settings.ServerName, Database = _settings.DatabaseName,
                        Username = _settings.UserName, Password = _settings.UserPassword
                    }.ConnectionString);
                    break;
                case DbTypes.Oracle:
                    throw new System.NotSupportedException("Oracle is not supported.");
                case DbTypes.SqlLight:
                    SqlLigntBuidlString(optionsBuilder);
                    break;
                case DbTypes.Memory:
                    optionsBuilder.UseInMemoryDatabase(_settings.DatabaseName);
                    break;
                default:
                    throw new System.NotSupportedException($"Unsupported database provider: {_settings.DbType}");
            }
        }

        private void SqlLigntBuidlString(DbContextOptionsBuilder optionsBuilder)
        {
            var builder = new SqliteConnectionStringBuilder
            {
                Mode = SqliteOpenMode.ReadWriteCreate,
                Password = _settings.UserPassword,
                DataSource = _settings.ServerName,
            };
            optionsBuilder.UseSqlite(builder.ToString());
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder) => ConfigureLegacySchema(modelBuilder);

        private void InitiateDbConnection(DbContextOptionsBuilder optionsBuilder)
        {
            switch (_settings.DbType)
            {
                case DbTypes.SqlLight:
                    optionsBuilder.UseSqlite(_connection);
                    break;
                case DbTypes.MsSqlServer:
                    optionsBuilder.UseSqlServer(_connection);
                    break;
                case DbTypes.PostgreSql:
                    optionsBuilder.UseNpgsql(_connection);
                    break;
                case DbTypes.Oracle:

                    break;
                default:
                    optionsBuilder.UseInMemoryDatabase("AppDbTest");
                    break;
            }
        }

        private void MsSqlInitiate(DbContextOptionsBuilder optionsBuilder)
        {
            var builder = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder
            {
                DataSource = _settings.ServerName,
                InitialCatalog = _settings.DatabaseName,
                IntegratedSecurity = string.IsNullOrEmpty(_settings.UserName) && string.IsNullOrEmpty(_settings.UserPassword)
            };
            if (!builder.IntegratedSecurity)
            {
                builder.UserID = _settings.UserName ?? string.Empty;
                builder.Password = _settings.UserPassword ?? string.Empty;
            }
            optionsBuilder.UseSqlServer(builder.ConnectionString);
        }
    }
}

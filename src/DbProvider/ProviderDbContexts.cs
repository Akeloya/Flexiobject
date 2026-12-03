using System;
using System.Data.Common;
using Microsoft.EntityFrameworkCore.Design;

namespace FlexiObject.DbProvider
{
    // Separate context types give each relational provider its own migration history/model snapshot.
    public sealed class SqliteAppDbContext : AppDbContext
    {
        public SqliteAppDbContext(IAppDbSettings settings) : base(settings) { }
        public SqliteAppDbContext(DbConnection connection) : base(connection) { }
    }

    public sealed class SqlServerAppDbContext : AppDbContext
    {
        public SqlServerAppDbContext(IAppDbSettings settings) : base(settings) { }
    }

    public sealed class PostgreSqlAppDbContext : AppDbContext
    {
        public PostgreSqlAppDbContext(IAppDbSettings settings) : base(settings) { }
    }

    internal static class DesignTimeSettings
    {
        public static AppDbSettings Create(DbTypes provider, string[] args)
        {
            var connection = provider switch
            {
                DbTypes.SqlLight => "Data Source=flexiobject-design.db",
                DbTypes.MsSqlServer => "Server=localhost;Database=FlexiObjectDesign;Integrated Security=true;TrustServerCertificate=true",
                DbTypes.PostgreSql => "Host=localhost;Database=FlexiObjectDesign",
                _ => throw new NotSupportedException()
            };
            for (var i = 0; i < args.Length; i++)
            {
                if (args[i] != "--connection" || ++i >= args.Length)
                    throw new ArgumentException("Use --connection <connection-string> to select a design-time database.");
                connection = args[i];
            }
            // Tooling must never read the installed application's settings.
            return new AppDbSettings { DbType = provider, ConnectionString = connection };
        }
    }

    public sealed class SqliteDesignTimeFactory : IDesignTimeDbContextFactory<SqliteAppDbContext>
    {
        public SqliteAppDbContext CreateDbContext(string[] args) => new(DesignTimeSettings.Create(DbTypes.SqlLight, args));
    }

    public sealed class SqlServerDesignTimeFactory : IDesignTimeDbContextFactory<SqlServerAppDbContext>
    {
        public SqlServerAppDbContext CreateDbContext(string[] args) => new(DesignTimeSettings.Create(DbTypes.MsSqlServer, args));
    }

    public sealed class PostgreSqlDesignTimeFactory : IDesignTimeDbContextFactory<PostgreSqlAppDbContext>
    {
        public PostgreSqlAppDbContext CreateDbContext(string[] args) => new(DesignTimeSettings.Create(DbTypes.PostgreSql, args));
    }
}

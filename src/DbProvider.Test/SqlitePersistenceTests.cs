using System;
using System.Linq;
using FlexiObject.DbProvider;
using FlexiObject.DbProvider.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Flexiobject.DbProvider.Test;

public class SqlitePersistenceTests
{
    [Fact]
    public void EntitiesRoundTripAndSqliteEnforcesForeignKey()
    {
        using var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
        connection.Open();
        using var db = new AppDbContext(connection);
        db.Database.EnsureCreated();
        db.SysParamTables.Add(new SysParamTable { Id = 1, TableName = "Settings" });
        db.SysParams.Add(new SysParam { Id = 2, TableId = 1, ParamName = "Locale", ValStr = "ru" });
        db.InfrastructureProperties.Add(new InfrastructureProperty { area = 1, type = 2, data = new byte[] { 1, 2, 3 } });
        db.ScriptHistory.Add(new ScriptHistory { Id = 1, Created = new DateTime(2026, 1, 1), Modified = new DateTime(2026, 1, 1) });
        db.SaveChanges();
        db.ChangeTracker.Clear();
        Assert.Equal("ru", db.SysParams.Single().ValStr);
        Assert.Equal(new byte[] { 1, 2, 3 }, db.InfrastructureProperties.Single().data);
        Assert.Single(db.ScriptHistory);
        db.SysParams.Add(new SysParam { Id = 3, TableId = 999, ParamName = "Invalid" });
        Assert.Throws<DbUpdateException>(() => db.SaveChanges());
    }
}

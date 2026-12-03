using System;
using FlexiObject.DbProvider;
using Microsoft.Data.Sqlite;
using Xunit;

namespace FlexiObject.Tests.DbProvider;

public class InitiateDb
{
    [Fact]
    public void OpenConnectionUsesExplicitInMemoryFactory()
    {
        using var sqlite = new SqliteConnection("Data Source=:memory:");
        sqlite.Open();
        using var item = SqlManager.Register(Guid.NewGuid(), () => new AppDbContext(sqlite));
        item.BeginTransaction();
        using var command = sqlite.CreateCommand();
        command.CommandText = "CREATE TABLE IsolatedProbe (Id INTEGER PRIMARY KEY)";
        command.ExecuteNonQuery();
        item.CommitTransaction();
        using var check = sqlite.CreateCommand();
        check.CommandText = "SELECT count(*) FROM sqlite_master WHERE name = 'IsolatedProbe'";
        Assert.Equal(1L, check.ExecuteScalar());
    }
}

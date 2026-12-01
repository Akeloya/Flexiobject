using System;
using System.Linq;
using FlexiObject.DbProvider;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Flexiobject.DbProvider.Test;
public class InitiateDb
{
    [Fact]
    public void InjectedSettingsFactoryDoesNotNeedJsonStore()
    {
        var factory = new FlexiOject.DbProvider.DbContextFactory(new AppDbSettings { DbType = DbTypes.Memory });
        using var db = factory.Create();
        Assert.True(db.Database.IsInMemory());
    }

    [Fact]
    public void LastParticipantDisposalRollsBack()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        using (var first = SqlManager.Register(Guid.NewGuid(), () => new AppDbContext(options)))
        {
            first.Context.Database.ExecuteSqlRaw("CREATE TABLE Probe (Id INTEGER)");
            first.BeginTransaction();
            using var second = SqlManager.Register(Guid.NewGuid());
            first.Close(); // automatic ownership transfer
            second.Context.Database.ExecuteSqlRaw("INSERT INTO Probe VALUES (1)");
        }
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT count(*) FROM Probe";
        Assert.Equal(0L, command.ExecuteScalar());
    }

    [Fact]
    public void InMemoryTransactionsFailExplicitly()
    {
        using var item = SqlManager.Register(Guid.NewGuid(), () => new AppDbContext(new AppDbSettings { DbType = DbTypes.Memory }));
        Assert.Throws<NotSupportedException>(() => item.BeginTransaction());
    }
    [Fact]
    public void InMemoryPersistsEntities()
    {
        var settings = new AppDbSettings { DbType = DbTypes.Memory, DatabaseName = Guid.NewGuid().ToString() };
        using (var db = new AppDbContext(settings))
        {
            db.Rules.Add(new FlexiObject.DbProvider.Entities.Rule { Id = 17, RefId = 1 });
            db.SaveChanges();
        }
        using var read = new AppDbContext(settings);
        Assert.Equal(17, read.Rules.Single().Id);
    }

    [Fact]
    public void SqliteCanCreateCompleteDatabase()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        using var db = new AppDbContext(connection);
        Assert.True(db.Database.EnsureCreated());
    }

    [Theory]
    [InlineData(DbTypes.Memory)]
    [InlineData(DbTypes.SqlLight)]
    [InlineData(DbTypes.MsSqlServer)]
    [InlineData(DbTypes.PostgreSql)]
    public void ModelBuilds(DbTypes provider)
    {
        using var db = new AppDbContext(new AppDbSettings { DbType = provider, ServerName = "localhost", DatabaseName = Guid.NewGuid().ToString() });
        Assert.NotEmpty(db.Model.GetEntityTypes());
        if (provider != DbTypes.Memory) Assert.NotEmpty(db.Database.GenerateCreateScript());
    }
    [Fact]
    public void NestedParticipantsShareTransactionAndTransferOwnership()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        using var first = SqlManager.Register(Guid.NewGuid(), () => new AppDbContext(options));
        first.Context.Database.ExecuteSqlRaw("CREATE TABLE Probe (Id INTEGER PRIMARY KEY)");
        first.BeginTransaction();
        using var second = SqlManager.Register(Guid.NewGuid());
        Assert.Same(first.Context, second.Context);
        second.BeginTransaction();
        second.Context.Database.ExecuteSqlRaw("INSERT INTO Probe VALUES (1)");
        second.CommitTransaction();
        Assert.NotNull(first.Context.Database.CurrentTransaction);
        first.TransferOwnership(second.Owner);
        first.Close();
        second.CommitTransaction();
        Assert.Null(second.Context.Database.CurrentTransaction);
        second.BeginTransaction();
        second.Context.Database.ExecuteSqlRaw("INSERT INTO Probe VALUES (2)");
        second.RollbackTransaction();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT count(*) FROM Probe";
        Assert.Equal(1L, command.ExecuteScalar());
    }
}

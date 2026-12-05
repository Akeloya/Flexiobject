using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using FlexiObject.API;
using FlexiObject.AppServer;
using FlexiObject.AppServer.Commands;
using FlexiObject.AppServer.Model;
using FlexiObject.AppServer.Settings;
using FlexiObject.Core.Config.SettingsStore;
using FlexiObject.Core.Exceptions;
using FlexiObject.Core.Interfaces;
using FlexiObject.Core.Transport.DataContracts;
using FlexiObject.DbProvider;
using FlexiObject.DbProvider.Administration;
using FlexiObject.DbProvider.Security;
using FlexiObject.TestSupport;
using FlexiOject.DbProvider;
using Microsoft.EntityFrameworkCore;
using Ninject;
using Xunit;
using InvalidOperationException = System.InvalidOperationException;

namespace FlexiObject.Tests.API;

public class DatabaseAdministrationTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;
    private static AppDbSettings Settings(TestDirectory directory, string name = "app.db") => new() {
        DbType = DbTypes.SQLight, ConnectionString = $"Data Source={directory.FilePath(name)};Pooling=False" };
    private static Task Initialize(AppDbSettings settings, string password = "Administrator")
    {
        var factory = new DbContextFactory(settings);
        return new DatabaseInitializer(factory, new DatabaseMigrator(factory)).InitializeAsync(password, Token);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task InitializationCreatesLinkedApplicationObjectsAndRejectsRepeat(bool existingSchema)
    {
        using var directory = new TestDirectory();
        var settings = Settings(directory);
        var factory = new DbContextFactory(settings);
        if (existingSchema) await new DatabaseMigrator(factory).MigrateAsync(Token);
        await Initialize(settings, "p@ss ' ; & Юникод");
        var user = await ApplicationAdministration.AuthenticateAsync(factory, "Administrator", "p@ss ' ; & Юникод", Token);
        Assert.True(user.IsAdministrator);
        Assert.Null(user.Password);
        await using var db = factory.Create();
        var admin = await db.AppUsers.SingleAsync(u => !u.IsGroup, Token);
        var group = await db.AppUsers.SingleAsync(u => u.IsGroup, Token);
        Assert.Equal("Administrators", group.DisplayName);
        Assert.Equal(PasswordStorage.Pbkdf2Format, admin.Pwd_enc_type);
        Assert.NotEqual("p@ss ' ; & Юникод", admin.Password);
        Assert.Equal(2, await db.ObjectDef.CountAsync(Token));
        Assert.Equal(2, await db.AppFolders.CountAsync(Token));
        Assert.Equal(12, await db.AppFolderFields.CountAsync(Token));
        Assert.Equal(admin.Id, (await db.AppUsersUserGroups.SingleAsync(Token)).UserId);
        Assert.Equal(group.Id, (await db.AppUsersUserGroups.SingleAsync(Token)).UserGroupId);
        Assert.True(await db.ObjectDef.AnyAsync(o => o.Id == admin.ObjectId, Token));
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => Initialize(settings, "changed"));
        Assert.Contains("не пустая", error.Message);
        await ApplicationAdministration.AuthenticateAsync(factory, "Administrator", "p@ss ' ; & Юникод", Token);
        await Assert.ThrowsAsync<UnauthorizedException>(() => ApplicationAdministration.AuthenticateAsync(factory, "Administrator", "changed", Token));
    }

    [Fact]
    public async Task InitializationRejectsDataOutsideTheEfModelBeforeMigrating()
    {
        using var directory = new TestDirectory();
        var settings = Settings(directory);
        await using var db = new DbContextFactory(settings).Create();
        await db.Database.OpenConnectionAsync(Token);
        await db.Database.ExecuteSqlRawAsync("CREATE TABLE ExternalData (Id INTEGER); INSERT INTO ExternalData VALUES (1)", Token);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Initialize(settings));
        var tables = await new DatabaseCatalog(db).TablesAsync(Token);
        Assert.Single(tables);
        Assert.Equal("ExternalData", tables[0].Name);
    }

    [Fact]
    public async Task ClearBacksUpThenRemovesDataAndApplicationTablesAndAllowsReinitialization()
    {
        using var directory = new TestDirectory();
        var settings = Settings(directory);
        await Initialize(settings);
        var backup = directory.FilePath("backup.db");
        await new DatabaseMaintenance(settings).ClearAsync(backup, false, Token);
        await using (var db = new DbContextFactory(settings).Create())
        {
            await new DatabaseCatalog(db).EnsureEmptyAsync(Token);
            Assert.DoesNotContain(await new DatabaseCatalog(db).TablesAsync(Token), t => t.Name.StartsWith("UserFields") || t.Name.StartsWith("ListReference"));
            Assert.Single(await db.Database.GetAppliedMigrationsAsync(Token));
        }
        var original = new DbContextFactory(Settings(directory, "backup.db"));
        await ApplicationAdministration.AuthenticateAsync(original, "Administrator", "Administrator", Token);
        await Initialize(settings, "new password");
        await ApplicationAdministration.AuthenticateAsync(new DbContextFactory(settings), "Administrator", "new password", Token);
    }

    [Fact]
    public async Task BackupFailureAndWrongConfirmationLeaveDataUntouched()
    {
        using var directory = new TestDirectory();
        var settings = Settings(directory);
        await Initialize(settings);
        var backup = directory.FilePath("existing.db");
        await File.WriteAllTextAsync(backup, "do not overwrite", Token);
        await Assert.ThrowsAsync<IOException>(() => new DatabaseMaintenance(settings).ClearAsync(backup, false, Token));
        Assert.Equal("do not overwrite", await File.ReadAllTextAsync(backup, Token));
        var result = await ServerCommands.RunAsync(new[] { "clear-db", "--provider", "Sqlite", "--connection-string", settings.ConnectionString, "--no-backup", "--confirm", "wrong" }, _ => throw new Exception("Server must not start"));
        Assert.NotEqual(0, result);
        await ApplicationAdministration.AuthenticateAsync(new DbContextFactory(settings), "Administrator", "Administrator", Token);
    }

    [Fact]
    public async Task CommandsRejectImplicitSystemAndVolatileTargetsBeforeConnecting()
    {
        Task NeverStart(CancellationToken _) => throw new Exception("Server must not start");
        foreach (var (provider, connection) in new[] {
            ("SqlServer", "Server=localhost;Integrated Security=True"),
            ("SqlServer", "Server=localhost;Database=master;Integrated Security=True"),
            ("PostgreSql", "Host=localhost;Database=postgres"),
            ("Sqlite", "Data Source=:memory:") })
        {
            Assert.NotEqual(0, await ServerCommands.RunAsync(new[] { "init-db", "--provider", provider, "--connection-string", connection }, NeverStart));
        }
    }

    [Fact]
    public async Task CommandsAreIsolatedAndNoBackupIsExplicit()
    {
        using var directory = new TestDirectory();
        var settings = Settings(directory);
        Task NeverStart(CancellationToken _) => throw new Exception("Server must not start");
        string[] Args(string command, params string[] tail) => new[] { command, "--provider", "Sqlite", "--connection-string", settings.ConnectionString }.Concat(tail).ToArray();
        Assert.Equal(0, await ServerCommands.RunAsync(Args("init-db"), NeverStart));
        Assert.NotEqual(0, await ServerCommands.RunAsync(Args("init-db"), NeverStart));
        Assert.NotEqual(0, await ServerCommands.RunAsync(Args("clear-db", "--confirm", directory.FilePath("app.db")), NeverStart));
        Assert.Equal(0, await ServerCommands.RunAsync(Args("clear-db", "--no-backup", "--confirm", directory.FilePath("app.db")), NeverStart));
        Assert.Equal(0, await ServerCommands.RunAsync(Args("init-db", "--admin-password", "custom"), NeverStart));
        await ApplicationAdministration.AuthenticateAsync(new DbContextFactory(settings), "Administrator", "custom", Token);
    }

    [Fact]
    public async Task ClientCanLogInAndCreateUsersGroupsAndFoldersOverHttp()
    {
        using var directory = new TestDirectory();
        var settings = Settings(directory);
        await Initialize(settings);
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        var store = directory.CreateSettingsStore();
        store.Save(settings);
        store.Save(new ServerSettings { HostName = "127.0.0.1", Port = port });
        using var kernel = new StandardKernel(new ServerBindings());
        kernel.Rebind<IJsonSettingsStore>().ToConstant(store);
        await using var server = kernel.Get<Server>();
        await server.StartAsync(Token);
        await server.Initialization.WaitAsync(TimeSpan.FromSeconds(15), Token);
        using var api = new Api(false);
        var application = await api.CreateAsync(Token);
        await Assert.ThrowsAsync<UnauthorizedException>(() => Task.Run(() => application.OpenSession("127.0.0.1", port, "Administrator", "wrong"), Token).WaitAsync(TimeSpan.FromSeconds(15), Token));
        var session = await Task.Run(() => application.OpenSession("127.0.0.1", port, "Administrator", "Administrator"), Token).WaitAsync(TimeSpan.FromSeconds(15), Token);
        Assert.Equal("Administrator", session.Username);
        Assert.True(session.ActiveUser.Administrator);
        Assert.Null(session.ActiveUser.Password);
        Assert.Same(session, ((FlexiObject.API.Model.Application)application).ActiveSession);
        var administration = Assert.IsAssignableFrom<IAdministrationSession>(session);
        var data = await administration.GetAdministrationAsync(Token);
        Assert.Equal(3, data.Folders.Count);
        var group = await administration.CreateAccountAsync(new CreateAccountRequest { IsGroup = true, DisplayName = "Operators" }, Token);
        var user = await administration.CreateAccountAsync(new CreateAccountRequest { Login = "operator", DisplayName = "Оператор", Password = "other", GroupId = group.Id }, Token);
        var folder = await administration.CreateFolderAsync(new CreateFolderRequest { Name = "Заказы", Alias = "Orders" }, Token);
        var child = await administration.CreateFolderAsync(new CreateFolderRequest { Name = "Входящие", Alias = "Incoming", ParentId = folder.Id }, Token);
        Assert.Equal(folder.Id, child.ParentId);
        await using (var db = new DbContextFactory(settings).Create())
        {
            Assert.True(await db.AppUsersUserGroups.AnyAsync(r => r.UserId == user.Id && r.UserGroupId == group.Id, Token));
            Assert.True(await db.ObjectDef.AnyAsync(o => o.Id == user.ObjectId, Token));
            Assert.True(await db.AppTableDefinitions.AnyAsync(t => t.Id == folder.Id, Token));
        }
        using var otherApi = new Api(false);
        var otherApp = await otherApi.CreateAsync(Token);
        var ordinary = otherApp.OpenSession("127.0.0.1", port, "operator", "other");
        Assert.False(ordinary.ActiveUser.Administrator);
        await Assert.ThrowsAsync<UnauthorizedException>(() => ((IAdministrationSession)ordinary).CreateFolderAsync(new CreateFolderRequest { Name = "Forbidden", Alias = "Forbidden" }, Token));
        session.Logoff();
        await Assert.ThrowsAsync<InvalidOperationException>(() => administration.GetAdministrationAsync(Token));
        using var http = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = new Uri($"http://127.0.0.1:{port}") };
        using var unauthorized = await http.GetAsync("/api/administration", Token);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    [Fact]
    public async Task DisabledLockedAndGroupAccountsCannotAuthenticate()
    {
        using var directory = new TestDirectory();
        var settings = Settings(directory);
        await Initialize(settings);
        var factory = new DbContextFactory(settings);
        await using var db = factory.Create();
        var user = await db.AppUsers.SingleAsync(u => !u.IsGroup, Token);
        user.IsLocked = true;
        await db.SaveChangesAsync(Token);
        await Assert.ThrowsAsync<UnauthorizedException>(() => ApplicationAdministration.AuthenticateAsync(factory, "Administrator", "Administrator", Token));
        user.IsLocked = false;
        user.IsActive = false;
        await db.SaveChangesAsync(Token);
        await Assert.ThrowsAsync<UnauthorizedException>(() => ApplicationAdministration.AuthenticateAsync(factory, "Administrator", "Administrator", Token));
        user.IsActive = true;
        user.IsGroup = true;
        await db.SaveChangesAsync(Token);
        await Assert.ThrowsAsync<UnauthorizedException>(() => ApplicationAdministration.AuthenticateAsync(factory, "Administrator", "Administrator", Token));
    }

    [Fact]
    public void LegacyEncryptedPasswordRemainsReadable()
    {
        // Fixed vector produced by the original CoaCrypt AES/UTF-16 representation.
        var stored = System.Text.Encoding.Unicode.GetString(Convert.FromBase64String("SH65Gtc2cuuEbKAQa/5lb9EB/f9ZTPY0amQi5z63rTU="));
        Assert.True(PasswordStorage.Verify("Administrator", stored.PadRight(254), 0));
        Assert.False(PasswordStorage.Verify("wrong", stored, 0));
    }

    [Fact]
    public async Task FailedSeedRollsBackAllApplicationRecords()
    {
        using var directory = new TestDirectory();
        var settings = Settings(directory);
        var factory = new DbContextFactory(settings);
        await new DatabaseMigrator(factory).MigrateAsync(Token);
        await using var db = factory.Create();
        await db.Database.ExecuteSqlRawAsync("CREATE TABLE UserFields2 (UniqueId bigint PRIMARY KEY)", Token);
        await Assert.ThrowsAsync<Microsoft.Data.Sqlite.SqliteException>(() => Initialize(settings));
        Assert.Empty(await db.ObjectFolders.ToListAsync(Token));
        Assert.Empty(await db.AppUsers.ToListAsync(Token));
        Assert.Empty(await db.AppTableDefinitions.ToListAsync(Token));
        Assert.DoesNotContain(await new DatabaseCatalog(db).TablesAsync(Token), t => t.Name == "UserFields1");
    }

    [Fact]
    public void PasswordHashesAreSaltedAndInvalidFormatsFailClosed()
    {
        var one = PasswordStorage.Hash("Administrator");
        var two = PasswordStorage.Hash("Administrator");
        Assert.NotEqual(one, two);
        Assert.True(PasswordStorage.Verify("Administrator", one.PadRight(254), PasswordStorage.Pbkdf2Format));
        Assert.False(PasswordStorage.Verify("wrong", one, PasswordStorage.Pbkdf2Format));
        Assert.False(PasswordStorage.Verify("Administrator", "PBKDF2-SHA256$600000$invalid$invalid", PasswordStorage.Pbkdf2Format));
        Assert.False(PasswordStorage.Verify("Administrator", "Administrator", 0));
        Assert.False(PasswordStorage.Verify("Administrator", one, 255));
    }
}


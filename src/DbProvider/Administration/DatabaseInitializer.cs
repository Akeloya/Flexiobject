using System.Data;
using System.Threading;
using System.Threading.Tasks;
using FlexiObject.Core.Enumes;
using FlexiObject.Core.Transport.DataContracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace FlexiObject.DbProvider.Administration;

public sealed class DatabaseInitializer(IAppDbContextFactory factory, IDatabaseMigrator migrator)
{
    public async Task InitializeAsync(string adminPassword = "Administrator", CancellationToken token = default)
    {
        System.ArgumentException.ThrowIfNullOrEmpty(adminPassword);
        await using (var existing = factory.Create())
        {
            if (await existing.GetService<IRelationalDatabaseCreator>().ExistsAsync(token))
                await new DatabaseCatalog(existing).EnsureEmptyAsync(token);
        }
        await migrator.MigrateAsync(token);
        await using var db = factory.Create();
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
        await new DatabaseCatalog(db).EnsureEmptyAsync(token);
        var writer = new ApplicationDataWriter(db);
        var root = await writer.CreateFolderAsync(new CreateFolderRequest { Name = "Пользователи и группы", Alias = "UsersAndGroups" }, token);
        var users = await writer.CreateFolderAsync(new CreateFolderRequest { Name = "Пользователи", Alias = "Users", ParentId = root.Id }, token);
        var groups = await writer.CreateFolderAsync(new CreateFolderRequest { Name = "Группы", Alias = "Groups", ParentId = root.Id }, token);
        await writer.CreateApplicationFieldsAsync(users, FlexiApplicationFolderTypes.UserAccounts, token);
        await writer.CreateApplicationFieldsAsync(groups, FlexiApplicationFolderTypes.UserGroups, token);
        var administrators = await writer.CreateAccountAsync(new CreateAccountRequest { IsGroup = true, DisplayName = "Administrators" }, token);
        await writer.CreateAccountAsync(new CreateAccountRequest { Login = "Administrator", DisplayName = "Administrator",
            Password = adminPassword, IsAdministrator = true, GroupId = administrators.Id }, token);
        await transaction.CommitAsync(token);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FlexiObject.Core.Enumes;
using FlexiObject.Core.Transport.DataContracts;
using FlexiObject.DbProvider.Entities;
using FlexiObject.DbProvider.Security;
using Microsoft.EntityFrameworkCore;

namespace FlexiObject.DbProvider.Administration;

/// <summary>Writes the legacy application model and its physical UserFields/ListReference tables.
/// The caller owns the serializable transaction.</summary>
public sealed class ApplicationDataWriter(AppDbContext db)
{
    private readonly DatabaseCatalog catalog = new(db);

    public async Task<ObjectFolder> CreateFolderAsync(CreateFolderRequest request, CancellationToken token)
    {
        ValidateText(request.Name, 100, "Название папки");
        ValidateText(request.Alias, 20, "Псевдоним папки");
        var parent = request.ParentId ?? int.MaxValue;
        if (parent != int.MaxValue && !await db.ObjectFolders.AnyAsync(f => f.Id == parent, token))
            throw new ArgumentException("Родительская папка не найдена.");
        if (await db.ObjectFolders.AnyAsync(f => f.Alias == request.Alias, token))
            throw new ArgumentException("Папка с таким псевдонимом уже существует.");
        var id = checked((await db.ObjectFolders.Where(f => f.Id < int.MaxValue - 7).MaxAsync(f => (int?)f.Id, token) ?? 0) + 1);
        var folder = new ObjectFolder { Id = id, Name = request.Name, Alias = request.Alias, ParentId = parent };
        db.ObjectFolders.Add(folder);
        await db.SaveChangesAsync(token);
        var tableName = $"UserFields{id}";
        db.AppTableDefinitions.Add(new SchemeTableDefinition { Id = id, TableName = tableName, Deleted = 0 });
        await db.SaveChangesAsync(token);
        await ExecuteAsync($"CREATE TABLE {catalog.Quote(tableName)} ({catalog.Quote("UniqueId")} bigint NOT NULL PRIMARY KEY)", token);
        return folder;
    }

    public async Task CreateApplicationFieldsAsync(ObjectFolder folder, FlexiApplicationFolderTypes type, CancellationToken token)
    {
        var appFolder = new AppFolder { FolderId = folder.Id, AppFolderId = type };
        db.AppFolders.Add(appFolder);
        await db.SaveChangesAsync(token);
        var fields = type == FlexiApplicationFolderTypes.UserAccounts
            ? new[] {
                ("Login", FlexiFieldTypes.String, FlexiApplicationFoldersProperties.UserLoginName),
                ("DisplayName", FlexiFieldTypes.String, FlexiApplicationFoldersProperties.UserDisplayName),
                ("Administrator", FlexiFieldTypes.Boolean, FlexiApplicationFoldersProperties.UserIsAdministrator),
                ("Password", FlexiFieldTypes.String, FlexiApplicationFoldersProperties.UserPassword),
                ("Active", FlexiFieldTypes.Boolean, FlexiApplicationFoldersProperties.UserActive),
                ("Authentication", FlexiFieldTypes.Int, FlexiApplicationFoldersProperties.UserAuthentication),
                ("Locked", FlexiFieldTypes.Boolean, FlexiApplicationFoldersProperties.UserLocked) }
            : new[] {
                ("Name", FlexiFieldTypes.String, FlexiApplicationFoldersProperties.GroupName),
                ("Email", FlexiFieldTypes.String, FlexiApplicationFoldersProperties.GroupEmailAddress),
                ("EmailBehavior", FlexiFieldTypes.Int, FlexiApplicationFoldersProperties.GroupEmailBehavior),
                ("Users", FlexiFieldTypes.ObjectList, FlexiApplicationFoldersProperties.GroupContainedUsers),
                ("Groups", FlexiFieldTypes.ObjectList, FlexiApplicationFoldersProperties.GroupContainedGroups) };
        short position = 0;
        foreach (var (name, fieldType, property) in fields)
        {
            var field = new FieldDefinition { FolderId = folder.Id, Name = name, Alias = name,
                Type = fieldType, MaxSize = 254, allow_mod = true };
            if (fieldType == FlexiFieldTypes.ObjectList)
            {
                var referenceType = property == FlexiApplicationFoldersProperties.GroupContainedUsers
                    ? FlexiApplicationFolderTypes.UserAccounts : FlexiApplicationFolderTypes.UserGroups;
                field.FolderReferenceId = await db.AppFolders.Where(f => f.AppFolderId == referenceType).Select(f => f.FolderId).SingleAsync(token);
            }
            db.FieldDefinition.Add(field);
            await db.SaveChangesAsync(token);
            var column = $"Field{++position}";
            db.AppFieldDefinitions.Add(new SchemaFieldDefinition { Id = field.Id, SchemaDefId = folder.Id,
                FieldName = column, FieldPosition = position, DataType = (int)fieldType });
            db.AppFolderFields.Add(new AppFolderField { AppFolderId = appFolder.Id, AppField = property, FolderFieldId = field.Id });
            var sqlType = fieldType == FlexiFieldTypes.String ? (db.Database.IsSqlServer() ? "nvarchar(254)" : "text")
                : fieldType == FlexiFieldTypes.Boolean ? (db.Database.IsSqlServer() ? "bit" : db.Database.IsNpgsql() ? "boolean" : "integer") : "integer";
            await ExecuteAsync($"ALTER TABLE {catalog.Quote($"UserFields{folder.Id}")} ADD {catalog.Quote(column)} {sqlType} NULL", token);
            if (fieldType == FlexiFieldTypes.ObjectList)
            {
                var identity = db.Database.IsSqlServer() ? "int IDENTITY(1,1) PRIMARY KEY" : db.Database.IsNpgsql()
                    ? "integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY" : "integer PRIMARY KEY AUTOINCREMENT";
                await ExecuteAsync($"CREATE TABLE {catalog.Quote($"ListReference{field.Id}")} ({catalog.Quote("id")} {identity}, {catalog.Quote("requestId")} bigint NOT NULL, {catalog.Quote("referenceId")} bigint NOT NULL)", token);
            }
            await db.SaveChangesAsync(token);
        }
    }

    public async Task<AppUser> CreateAccountAsync(CreateAccountRequest request, CancellationToken token)
    {
        ValidateText(request.DisplayName, 254, "Отображаемое имя");
        if (!request.IsGroup)
        {
            ValidateText(request.Login, 254, "Логин");
            if (string.IsNullOrEmpty(request.Password)) throw new ArgumentException("Пароль обязателен.");
            if (await db.AppUsers.AnyAsync(u => !u.IsGroup && u.LoginName == request.Login, token))
                throw new ArgumentException("Пользователь с таким логином уже существует.");
        }
        else if (await db.AppUsers.AnyAsync(u => u.IsGroup && u.DisplayName == request.DisplayName, token))
            throw new ArgumentException("Группа с таким именем уже существует.");
        AppUser group = null;
        if (request.GroupId.HasValue)
            group = await db.AppUsers.SingleOrDefaultAsync(u => u.Id == request.GroupId && u.IsGroup && u.IsActive, token)
                ?? throw new ArgumentException("Группа не найдена.");
        var type = request.IsGroup ? FlexiApplicationFolderTypes.UserGroups : FlexiApplicationFolderTypes.UserAccounts;
        var appFolder = await db.AppFolders.SingleAsync(f => f.AppFolderId == type, token);
        var objectId = checked((await db.ObjectDef.MaxAsync(o => (long?)o.Id, token) ?? 0) + 1);
        var id = checked((await db.AppUsers.Where(u => u.Id < int.MaxValue - 7).MaxAsync(u => (int?)u.Id, token) ?? 0) + 1);
        var account = new AppUser { Id = id, LoginName = request.IsGroup ? null : request.Login,
            DisplayName = request.DisplayName, IsGroup = request.IsGroup, IsActive = true,
            IsAdministrator = !request.IsGroup && request.IsAdministrator, ObjectId = objectId,
            LoginMode = request.IsGroup ? FlexiUserAuthTypes.NoAuth : FlexiUserAuthTypes.Internal,
            Password = request.IsGroup ? null : PasswordStorage.Hash(request.Password),
            Pwd_enc_type = request.IsGroup ? (byte)0 : PasswordStorage.Pbkdf2Format, Modified = DateTime.Now };
        db.ObjectDef.Add(new ObjectDef { Id = objectId, FolderId = appFolder.FolderId, Created = DateTime.Now });
        db.AppUsers.Add(account);
        await db.SaveChangesAsync(token);
        var fields = await (from binding in db.AppFolderFields
                            join field in db.AppFieldDefinitions on binding.FolderFieldId equals field.Id
                            where binding.AppFolderId == appFolder.Id
                            select new { binding.AppField, field.FieldName }).ToListAsync(token);
        var values = new Dictionary<FlexiApplicationFoldersProperties, object> {
            [FlexiApplicationFoldersProperties.UserLoginName] = account.LoginName,
            [FlexiApplicationFoldersProperties.UserDisplayName] = account.DisplayName,
            [FlexiApplicationFoldersProperties.UserIsAdministrator] = account.IsAdministrator,
            [FlexiApplicationFoldersProperties.UserPassword] = account.Password,
            [FlexiApplicationFoldersProperties.UserActive] = true,
            [FlexiApplicationFoldersProperties.UserAuthentication] = (int)account.LoginMode,
            [FlexiApplicationFoldersProperties.UserLocked] = false,
            [FlexiApplicationFoldersProperties.GroupName] = account.DisplayName,
            [FlexiApplicationFoldersProperties.GroupEmailBehavior] = 0 };
        var table = await db.AppTableDefinitions.SingleAsync(t => t.Id == appFolder.FolderId, token);
        var selected = fields.Where(f => values.ContainsKey(f.AppField)).ToList();
        await using (var command = catalog.Command($"INSERT INTO {catalog.Quote(table.TableName)} ({catalog.Quote("UniqueId")}{string.Concat(selected.Select(f => ", " + catalog.Quote(f.FieldName)))}) VALUES (@id{string.Concat(selected.Select((_, i) => $", @p{i}"))})"))
        {
            AddParameter(command, "@id", objectId);
            for (var i = 0; i < selected.Count; i++) AddParameter(command, $"@p{i}", values[selected[i].AppField]);
            await command.ExecuteNonQueryAsync(token);
        }
        if (group != null)
        {
            db.AppUsersUserGroups.Add(new AppUsersUserGroups { UserId = account.Id, UserGroupId = group.Id });
            var property = request.IsGroup ? FlexiApplicationFoldersProperties.GroupContainedGroups : FlexiApplicationFoldersProperties.GroupContainedUsers;
            var groupFolder = await db.AppFolders.SingleAsync(f => f.AppFolderId == FlexiApplicationFolderTypes.UserGroups, token);
            var fieldId = await db.AppFolderFields.Where(f => f.AppFolderId == groupFolder.Id && f.AppField == property).Select(f => f.FolderFieldId).SingleAsync(token);
            await using var command = catalog.Command($"INSERT INTO {catalog.Quote($"ListReference{fieldId}")} ({catalog.Quote("requestId")}, {catalog.Quote("referenceId")}) VALUES (@group, @user)");
            AddParameter(command, "@group", group.ObjectId);
            AddParameter(command, "@user", objectId);
            await command.ExecuteNonQueryAsync(token);
            await db.SaveChangesAsync(token);
        }
        return account;
    }

    private async Task ExecuteAsync(string sql, CancellationToken token)
    {
        await using var command = catalog.Command(sql);
        await command.ExecuteNonQueryAsync(token);
    }
    private static void AddParameter(System.Data.Common.DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }
    private static void ValidateText(string value, int max, string label)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > max)
            throw new ArgumentException($"{label}: требуется от 1 до {max} символов.");
    }
}

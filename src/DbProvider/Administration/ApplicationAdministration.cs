using System;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FlexiObject.Core.Enumes;
using FlexiObject.Core.Exceptions;
using FlexiObject.Core.Interfaces;
using FlexiObject.Core.Transport.DataContracts;
using FlexiObject.DbProvider.Entities;
using FlexiObject.DbProvider.Security;
using Microsoft.EntityFrameworkCore;

namespace FlexiObject.DbProvider.Administration;

public sealed class ApplicationAdministration(IAppDbContextFactory factory, int userId) : IAdministrationSession
{
    // Only for an in-process session: the OS identity comes from the current process,
    // never from an unauthenticated HTTP request.
    public static async Task<AppUser> AuthenticateLocalWindowsAsync(IAppDbContextFactory factory, CancellationToken token = default)
    {
        await using var db = factory.Create();
        var user = await db.AppUsers.SingleOrDefaultAsync(u => u.LoginName == Environment.UserName &&
            u.DomainName == Environment.UserDomainName && u.LoginMode == FlexiUserAuthTypes.Windows &&
            !u.IsGroup && u.IsActive && !u.IsLocked, token);
        if (user == null) throw new UnauthorizedException();
        user.Password = null;
        return user;
    }

    public static async Task<AppUser> AuthenticateAsync(IAppDbContextFactory factory, string login, string password, CancellationToken token = default)
    {
        await using var db = factory.Create();
        var user = await db.AppUsers.SingleOrDefaultAsync(u => u.LoginName == login && !u.IsGroup && u.IsActive && !u.IsLocked && u.LoginMode == FlexiUserAuthTypes.Internal, token);
        if (user == null || !PasswordStorage.Verify(password, user.Password, user.Pwd_enc_type)) throw new UnauthorizedException();
        // Password material never leaves the authentication boundary.
        user.Password = null;
        return user;
    }

    public async Task<AdministrationDataContract> GetAdministrationAsync(CancellationToken token = default)
    {
        await using var db = factory.Create();
        await RequireAdministratorAsync(db, token);
        var accounts = await db.AppUsers.AsNoTracking().Where(u => u.Id < int.MaxValue - 7).OrderBy(u => u.DisplayName)
            .Select(u => new AccountDataContract { Id = u.Id, Login = u.LoginName, DisplayName = u.DisplayName, IsGroup = u.IsGroup, IsAdministrator = u.IsAdministrator, ObjectId = u.ObjectId }).ToListAsync(token);
        var folders = await db.ObjectFolders.AsNoTracking().OrderBy(f => f.Id).Select(f => new FolderDataContract { Id = f.Id, Name = f.Name, Alias = f.Alias, ParentId = f.ParentId }).ToListAsync(token);
        return new AdministrationDataContract { Accounts = accounts, Folders = folders };
    }

    public async Task<AccountDataContract> CreateAccountAsync(CreateAccountRequest request, CancellationToken token = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await using var db = factory.Create();
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
        await RequireAdministratorAsync(db, token);
        var user = await new ApplicationDataWriter(db).CreateAccountAsync(request, token);
        await transaction.CommitAsync(token);
        return Contract(user);
    }

    public async Task<FolderDataContract> CreateFolderAsync(CreateFolderRequest request, CancellationToken token = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await using var db = factory.Create();
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
        await RequireAdministratorAsync(db, token);
        var folder = await new ApplicationDataWriter(db).CreateFolderAsync(request, token);
        await transaction.CommitAsync(token);
        return new FolderDataContract { Id = folder.Id, Name = folder.Name, Alias = folder.Alias, ParentId = folder.ParentId };
    }

    private async Task RequireAdministratorAsync(AppDbContext db, CancellationToken token)
    {
        if (!await db.AppUsers.AnyAsync(u => u.Id == userId && !u.IsGroup && u.IsActive && !u.IsLocked && u.IsAdministrator, token))
            throw new UnauthorizedException();
    }

    public static AccountDataContract Contract(AppUser u) => new() { Id = u.Id, Login = u.LoginName, DisplayName = u.DisplayName,
        IsGroup = u.IsGroup, IsAdministrator = u.IsAdministrator, ObjectId = u.ObjectId };
}

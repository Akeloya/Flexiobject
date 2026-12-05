using System;
using System.Collections.Generic;
using System.Linq;
using FlexiObject.API.Model;
using FlexiObject.Core.Interfaces;
using FlexiObject.Core.Repository.Database;
using FlexiObject.Core.Transport.DataContracts;
using FlexiObject.Core.Utilities;
using FlexiObject.DbProvider.Entities;

namespace FlexiObject.API.Repositories;

internal sealed class AdministrationUserRepository(IApplication app, IAdministrationSession administration) : IUserRepository
{
    private List<AccountDataContract> Accounts => TaskHelper.RunSync(() => administration.GetAdministrationAsync()).Accounts;
    internal static AppUser Entity(AccountDataContract a) => new() { Id = a.Id, DisplayName = a.DisplayName,
        LoginName = a.Login, IsGroup = a.IsGroup, IsAdministrator = a.IsAdministrator, IsActive = true,
        LoginMode = Core.Enumes.FlexiUserAuthTypes.Internal, ObjectId = a.ObjectId };
    private IUser User(AccountDataContract a, object parent) => new User(app, parent, this, null, Entity(a));
    private IGroup Group(AccountDataContract a, object parent) => new Group(app, parent, this, null, Entity(a));
    public IEnumerable<IUser> GetUsers(object requestor) => Accounts.Where(a => !a.IsGroup).Select(a => User(a, requestor));
    public IEnumerable<IGroup> GetGroups(object requestor) => Accounts.Where(a => a.IsGroup).Select(a => Group(a, requestor));
    public IUser GetUser(int id, object requestor) => User(Accounts.Single(a => a.Id == id && !a.IsGroup), requestor);
    public IUser GetUser(string login, object requestor) => User(Accounts.Single(a => a.Login == login && !a.IsGroup), requestor);
    public IGroup GetGroup(int id, object requestor) => Group(Accounts.Single(a => a.Id == id && a.IsGroup), requestor);
    public IUser Save(IUser user)
    {
        if (user.UniqueId != 0) throw new NotSupportedException("Редактирование существующих пользователей ещё не реализовано.");
        var created = TaskHelper.RunSync(() => administration.CreateAccountAsync(new CreateAccountRequest {
            Login = user.LoginName, DisplayName = user.DisplayName, Password = user.Password, IsAdministrator = user.Administrator }));
        return User(created, user.Parent);
    }
    public IGroup Save(IGroup group)
    {
        if (group.UniqueId != 0) throw new NotSupportedException("Редактирование существующих групп ещё не реализовано.");
        return Group(TaskHelper.RunSync(() => administration.CreateAccountAsync(new CreateAccountRequest { IsGroup = true, DisplayName = group.DisplayName })), group.Parent);
    }
    public void AddUser(IUser user) => Save(user);
    public void AddGroup(IGroup group) => Save(group);
    public IEnumerable<IGroup> GetGroupsByGroup(IGroup group, bool recursive) => throw new NotSupportedException();
    public IEnumerable<IGroup> GetGroupsByUser(IUser user, bool recursive) => throw new NotSupportedException();
    public void AddToGroup(IGroup group, IUser user) => throw new NotSupportedException();
    public void AddToGroup(IGroup group, IGroup other) => throw new NotSupportedException();
    public void RemoveFromGroup(IGroup group, IUser user) => throw new NotSupportedException();
    public void RemoveFromGroup(IGroup group, IGroup other) => throw new NotSupportedException();
    public bool IsInGroup(IUser user, string name, bool recursive) => throw new NotSupportedException();
    public bool IsInGroup(IGroup group, string name, bool recursive) => throw new NotSupportedException();
    public void Delete(int id) => throw new NotSupportedException();
    public bool TestLogin(string login, string password, string domain) => throw new NotSupportedException();
}

using System.Collections.Generic;

namespace FlexiObject.Core.Transport.DataContracts;

public sealed class LoginRequest
{
    public string Username { get; set; }
    public string Password { get; set; }
}
public sealed class SessionDataContract
{
    public string Token { get; set; }
    public AccountDataContract User { get; set; }
}
public sealed class AccountDataContract
{
    public int Id { get; set; }
    public string Login { get; set; }
    public string DisplayName { get; set; }
    public bool IsGroup { get; set; }
    public bool IsAdministrator { get; set; }
    public long? ObjectId { get; set; }
}
public sealed class CreateAccountRequest
{
    public string Login { get; set; }
    public string DisplayName { get; set; }
    public string Password { get; set; }
    public bool IsGroup { get; set; }
    public bool IsAdministrator { get; set; }
    public int? GroupId { get; set; }
}
public sealed class FolderDataContract
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Alias { get; set; }
    public int? ParentId { get; set; }
}
public sealed class CreateFolderRequest
{
    public string Name { get; set; }
    public string Alias { get; set; }
    public int? ParentId { get; set; }
}
public sealed class AdministrationDataContract
{
    public List<AccountDataContract> Accounts { get; set; } = new();
    public List<FolderDataContract> Folders { get; set; } = new();
}

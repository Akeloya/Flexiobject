using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Threading;
using System.Threading.Tasks;
using FlexiObject.Core.Interfaces;
using FlexiObject.Core.Transport.DataContracts;
using ReactiveUI;

namespace FlexiObject.AppClient.UI.ViewModels;

public partial class MainWindowViewModel
{
    private IAdministrationSession administration;
    public ObservableCollection<AccountDataContract> Users { get; } = new();
    public ObservableCollection<AccountDataContract> Groups { get; } = new();
    public ObservableCollection<FolderDataContract> Folders { get; } = new();
    public string CurrentUserName { get; private set; }
    public bool CanAdminister { get; private set; }
    public bool IsAdministrationIdle { get; private set; } = true;
    public string AdministrationMessage { get; private set; }
    public string NewUserLogin { get; set; }
    public string NewUserName { get; set; }
    public string NewUserPassword { get; set; }
    public bool NewUserAdministrator { get; set; }
    public AccountDataContract NewUserGroup { get; set; }
    public string NewGroupName { get; set; }
    public string NewFolderName { get; set; }
    public string NewFolderAlias { get; set; }
    public FolderDataContract NewFolderParent { get; set; }
    public ICommand RefreshAdministrationCommand { get; private set; }
    public ICommand CreateUserCommand { get; private set; }
    public ICommand CreateGroupCommand { get; private set; }
    public ICommand CreateFolderCommand { get; private set; }

    private void InitializeAdministration()
    {
        RefreshAdministrationCommand = ReactiveCommand.CreateFromTask(() => RunAdministrationAsync(RefreshAdministrationAsync));
        CreateUserCommand = ReactiveCommand.CreateFromTask(() => RunAdministrationAsync(async () =>
        {
            await administration.CreateAccountAsync(new CreateAccountRequest { Login = NewUserLogin,
                DisplayName = NewUserName, Password = NewUserPassword, IsAdministrator = NewUserAdministrator, GroupId = NewUserGroup?.Id });
            NewUserPassword = null;
            NewUserLogin = NewUserName = null;
            NewUserAdministrator = false;
            NewUserGroup = null;
            await RefreshAdministrationAsync();
            AdministrationMessage = "Пользователь создан.";
        }));
        CreateGroupCommand = ReactiveCommand.CreateFromTask(() => RunAdministrationAsync(async () =>
        {
            await administration.CreateAccountAsync(new CreateAccountRequest { IsGroup = true, DisplayName = NewGroupName });
            NewGroupName = null;
            await RefreshAdministrationAsync();
            AdministrationMessage = "Группа создана.";
        }));
        CreateFolderCommand = ReactiveCommand.CreateFromTask(() => RunAdministrationAsync(async () =>
        {
            await administration.CreateFolderAsync(new CreateFolderRequest { Name = NewFolderName, Alias = NewFolderAlias, ParentId = NewFolderParent?.Id });
            NewFolderName = NewFolderAlias = null;
            await RefreshAdministrationAsync();
            AdministrationMessage = "Папка создана.";
        }));
    }

    protected override async Task OnActivateAsync(CancellationToken cancellationToken)
    {
        var application = (FlexiObject.API.Model.Application)await ApiFactory.GetOrCreateApi().CreateAsync(cancellationToken);
        CurrentUserName = application.ActiveSession?.Username;
        CanAdminister = application.ActiveSession?.ActiveUser?.Administrator == true;
        administration = application.ActiveSession as IAdministrationSession;
        if (CanAdminister) await RunAdministrationAsync(RefreshAdministrationAsync);
    }

    private async Task RunAdministrationAsync(Func<Task> action)
    {
        if (!IsAdministrationIdle || administration == null) return;
        IsAdministrationIdle = false;
        AdministrationMessage = null;
        try { await action(); }
        catch (Exception ex) { await DialogService.ShowErrorAsync(ex); }
        finally { IsAdministrationIdle = true; }
    }

    private async Task RefreshAdministrationAsync()
    {
        var data = await administration.GetAdministrationAsync();
        Users.Clear();
        Groups.Clear();
        Folders.Clear();
        foreach (var item in data.Accounts.Where(u => !u.IsGroup)) Users.Add(item);
        foreach (var item in data.Accounts.Where(u => u.IsGroup)) Groups.Add(item);
        Folders.Add(new FolderDataContract { Id = int.MaxValue, Name = "Корень", Alias = "/" });
        foreach (var item in data.Folders) Folders.Add(item);
        NewFolderParent = Folders.First();
    }
}

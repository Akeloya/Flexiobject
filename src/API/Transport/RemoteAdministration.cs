using System.Threading;
using System.Threading.Tasks;
using FlexiObject.Core.Interfaces;
using FlexiObject.Core.Transport.DataContracts;

namespace FlexiObject.API.Transport;

internal sealed class RemoteAdministration(Client client) : IAdministrationSession
{
    public Task<AdministrationDataContract> GetAdministrationAsync(CancellationToken token = default)
        => client.GetDataAsync<AdministrationDataContract>("/api/administration", token);
    public Task<AccountDataContract> CreateAccountAsync(CreateAccountRequest request, CancellationToken token = default)
        => client.PostDataAsync<AccountDataContract>("/api/accounts", request, token);
    public Task<FolderDataContract> CreateFolderAsync(CreateFolderRequest request, CancellationToken token = default)
        => client.PostDataAsync<FolderDataContract>("/api/folders", request, token);
}

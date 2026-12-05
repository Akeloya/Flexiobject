using System.Threading;
using System.Threading.Tasks;
using FlexiObject.Core.Transport.DataContracts;

namespace FlexiObject.Core.Interfaces;

public interface IAdministrationSession
{
    Task<AdministrationDataContract> GetAdministrationAsync(CancellationToken token = default);
    Task<AccountDataContract> CreateAccountAsync(CreateAccountRequest request, CancellationToken token = default);
    Task<FolderDataContract> CreateFolderAsync(CreateFolderRequest request, CancellationToken token = default);
}

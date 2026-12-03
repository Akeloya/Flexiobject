using System.Threading;
using System.Threading.Tasks;

namespace FlexiObject.DbProvider
{
    public interface IDatabaseMigrator
    {
        Task MigrateAsync(CancellationToken cancellationToken = default);
    }
}

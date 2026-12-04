using System.Threading;
using System.Threading.Tasks;
using FlexiObject.DbProvider;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FlexiObject.AppServer.Services
{
    internal interface IDatabaseConnectionProbe
    {
        // False means the database does not exist yet; startup migrations may create it.
        Task<bool> CheckAsync(IAppDbContextFactory factory, CancellationToken cancellationToken);
    }

    internal sealed class DatabaseConnectionProbe : IDatabaseConnectionProbe
    {
        public async Task<bool> CheckAsync(IAppDbContextFactory factory, CancellationToken cancellationToken)
        {
            await using var context = factory.Create();
            if (!context.Database.IsRelational())
                return true;

            try
            {
                await context.Database.OpenConnectionAsync(cancellationToken);
                return true;
            }
            catch (SqlException ex) when (ex.Number == 4060)
            {
                // SQL Server also uses this code for denied access. Migration will report that failure.
                return false;
            }
            catch (PostgresException ex) when (ex.SqlState == "3D000")
            {
                return false;
            }
        }
    }
}

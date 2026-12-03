using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace FlexiObject.DbProvider
{
    public sealed class DatabaseMigrator : IDatabaseMigrator
    {
        private readonly IAppDbContextFactory _factory;

        public DatabaseMigrator(IAppDbContextFactory factory)
        {
            _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        }

        public async Task MigrateAsync(CancellationToken cancellationToken = default)
        {
            await using var context = _factory.Create();
            if (context.Database.IsInMemory())
            {
                await context.Database.EnsureCreatedAsync(cancellationToken);
                return;
            }

            await context.Database.MigrateAsync(cancellationToken);
        }
    }
}

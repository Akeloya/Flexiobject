using FlexiObject.Core.Logging;
using FlexiObject.DbProvider;

using System;

namespace FlexiOject.DbProvider
{
    public class BaseDbRepository
    {
        protected readonly AppDbContext _appDbContext;
        private readonly ILogger _logger;
        public BaseDbRepository(AppDbContext context, LoggerFactory loggerFactory)
        {
            _appDbContext = context;
            _logger = loggerFactory.Create<BaseDbRepository>();
        }

        protected void ExecuteInTransaction(Action action)
        {
            var existing = _appDbContext.Database.CurrentTransaction;
            using var transaction = existing == null ? _appDbContext.Database.BeginTransaction() : null;
            try
            {
                action();
                transaction?.Commit();
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                try
                {
                    (transaction ?? existing)?.Rollback();
                    _appDbContext.ChangeTracker.Clear();
                }
                catch(Exception ex2)
                {
                    _logger.Error(ex2);
                }
                throw;
            }
        }
    }
}

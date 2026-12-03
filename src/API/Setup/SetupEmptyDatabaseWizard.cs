using FlexiObject.API.Setup.Steps;
using FlexiObject.Core.Logging;
using FlexiObject.Core.Wizard;
using FlexiObject.DbProvider;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FlexiObject.API.Setup
{
    public class SetupEmptyDatabaseWizardStep : IWizardStep
    {
        private readonly IAppDbContextFactory _appDbContextFactory;
        private readonly IDatabaseMigrator _migrator;
        private readonly ILogger _logger;
        private readonly LoggerFactory _loggerFactory;
        public SetupEmptyDatabaseWizardStep(IAppDbContextFactory dbContextFactory, LoggerFactory loggerFactory, IDatabaseMigrator migrator)
        {
            _appDbContextFactory = dbContextFactory;
            _migrator = migrator;
            _loggerFactory = loggerFactory;
            _logger = loggerFactory.Create<SetupEmptyDatabaseWizardStep>();
        }
        public string Name => "Setup empty database";

        public bool IsBackground => false;

        public Delegate OnProgressChanged;
        public async Task SetupAsync()
        {
            await _migrator.MigrateAsync();
            await using var dbContext = _appDbContextFactory.Create();

            var steps = new List<IWizardStep>()
            {
                new CreateUserFoldersStep(dbContext),
                new AddUsersStep(dbContext)
            };
            //TODO: add building empty database for any saved schema to create different examples for users
            
            await using var transaction = await dbContext.Database.BeginTransactionAsync();

            try
            {
                if (await dbContext.ObjectFolders.AnyAsync() || await dbContext.AppUsers.AnyAsync())
                    throw new InvalidOperationException("Initial data can only be added to an empty database.");
                var wizardExecutor = new WizardExecutor(steps,_loggerFactory);
                await wizardExecutor.SetupAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                try
                {
                    await transaction.RollbackAsync();
                }
                catch (Exception ex2)
                {
                    _logger.Error(ex2);
                }

                throw;
            }
        }        
    }
}

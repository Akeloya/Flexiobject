using FlexiObject.Core.Logging;
using FlexiObject.Core.Wizard;
using FlexiObject.DbProvider;
using FlexiObject.DbProvider.Administration;
using System;
using System.Threading.Tasks;

namespace FlexiObject.API.Setup;

public class SetupEmptyDatabaseWizardStep : IWizardStep
{
    private readonly DatabaseInitializer initializer;
    public SetupEmptyDatabaseWizardStep(IAppDbContextFactory factory, LoggerFactory loggerFactory, IDatabaseMigrator migrator)
        => initializer = new DatabaseInitializer(factory, migrator);
    public string Name => "Setup empty database";
    public bool IsBackground => false;
    public Delegate OnProgressChanged;
    public Task SetupAsync() => initializer.InitializeAsync();
}

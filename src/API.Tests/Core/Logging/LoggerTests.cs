using System;
using NLog;
using NLog.Config;
using NLog.Targets;
using Xunit;

namespace FlexiObject.Tests.Core.Logging;

public class LoggerTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("Database initialization failed")]
    public void ErrorPreservesExceptionDetailsWithOrWithoutMessage(string message)
    {
        var target = new MemoryTarget { Layout = "${message}|${exception:format=tostring}" };
        using var factory = new LogFactory();
        var configuration = new LoggingConfiguration(factory);
        configuration.AddRule(LogLevel.Error, LogLevel.Fatal, target);
        factory.Configuration = configuration;
        var logger = new FlexiObject.Core.Logging.Logger(factory.GetLogger("exception-test"));

        try
        {
            throw new InvalidOperationException("Migration failed", new ArgumentException("Schema mismatch"));
        }
        catch (InvalidOperationException error)
        {
            logger.Error(error, message);
        }

        var entry = Assert.Single(target.Logs);
        Assert.Contains("InvalidOperationException: Migration failed", entry);
        Assert.Contains("ArgumentException: Schema mismatch", entry);
        Assert.Contains(nameof(ErrorPreservesExceptionDetailsWithOrWithoutMessage), entry);
        if (message != null)
            Assert.Contains(message, entry);
    }
}

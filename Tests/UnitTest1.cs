using Novice.Core;
using Serilog;

namespace Novice.Tests;

public class Tests
{
    private ILogger _logger;

    [SetUp]
    public void Setup()
    {
        _logger = LoggerConfig.CreateTestLogger();
        _logger.Debug("Setup tests");
    }

    [Test]
    public void Test1()
    {
        _logger.Debug("Test 1");
        Assert.Pass();
    }
}

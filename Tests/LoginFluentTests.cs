using Novice.Core;
using Novice.Business.PageObjects;
using Serilog;
using OpenQA.Selenium;

namespace Novice.Tests;

/// <summary>
/// Login tests using Fluent Interface pattern
/// Demonstrates how method chaining makes tests more readable and expressive
/// </summary>
public class LoginFluentTests
{
    private ILogger _logger = null!;
    private IWebDriver _driver = null!;
    private LoginPageFluent _loginPage = null!;
    private string _baseUrl = null!;
    private string _validUsername = null!;
    private string _validPassword = null!;

    [SetUp]
    public void Setup()
    {
        _logger = LoggerConfig.CreateLoggerFromConfiguration("Test");
        _logger.Information("=== Starting Fluent Test Setup ===");

        // Load configuration
        var config = ConfigurationHelper.BuildConfiguration("Test");
        _baseUrl = config["TestSettings:BaseUrl"] ?? "https://the-internet.herokuapp.com/login";
        _validUsername = ConfigurationHelper.GetValue("TestData:ValidUsername", "tomsmith", "Test");
        _validPassword = ConfigurationHelper.GetValue("TestData:ValidPassword", "SuperSecretPassword!", "Test");

        // Create WebDriver and Fluent Page Object
        _driver = WebDriverFactory.CreateDriver("Test");
        _loginPage = new LoginPageFluent(_driver, _logger);
        
        _logger.Information("Fluent test setup completed");
    }

    [Test]
    public void SuccessfulLogin_FluentStyle()
    {
        _logger.Information("=== Test: Successful Login (Fluent Style) ===");

        // Fluent interface allows beautiful method chaining
        _loginPage
            .NavigateTo(_baseUrl)
            .WithUsername(_validUsername)
            .WithPassword(_validPassword)
            .ClickLogin()
            .ShouldShowSuccessMessage()
            .ShouldContainSuccessText("You logged into a secure area!");
        
        _logger.Information("✓ Fluent login test passed");
    }

    [Test]
    public void SuccessfulLogin_FluentStyle_Alternative()
    {
        _logger.Information("=== Test: Successful Login (Alternative Fluent Style) ===");

        // Alternative: using Login() method which combines credentials and click
        _loginPage
            .NavigateTo(_baseUrl)
            .Login(_validUsername, _validPassword)
            .WaitForSuccessMessage()
            .ShouldContainSuccessText("secure area");
        
        _logger.Information("✓ Alternative fluent login test passed");
    }

    [Test]
    public void FailedLogin_FluentStyle()
    {
        _logger.Information("=== Test: Failed Login (Fluent Style) ===");

        _loginPage
            .NavigateTo(_baseUrl)
            .WithCredentials("invaliduser", "invalidpass")
            .ClickLogin()
            .ShouldShowErrorMessage()
            .ShouldContainErrorText("Your username is invalid!");
        
        _logger.Information("✓ Fluent failed login test passed");
    }

    [Test]
    public void Login_EmptyUsername_FluentStyle()
    {
        _logger.Information("=== Test: Empty Username (Fluent Style) ===");

        _loginPage
            .NavigateTo(_baseUrl)
            .WithUsername("")
            .WithPassword(_validPassword)
            .ClickLogin()
            .WaitForErrorMessage()
            .ShouldContainErrorText("invalid");
        
        _logger.Information("✓ Empty username fluent test passed");
    }

    [Test]
    public void Login_OnlyUsername_FluentStyle()
    {
        _logger.Information("=== Test: Only Username (Fluent Style) ===");

        // Demonstrates partial chaining - only username, no password
        _loginPage
            .NavigateTo(_baseUrl)
            .WithUsername(_validUsername)
            .ClickLogin()
            .ShouldShowErrorMessage();
        
        _logger.Information("✓ Only username fluent test passed");
    }

    [TearDown]
    public void TearDown()
    {
        _logger.Information("=== Fluent Test Teardown ===");
        
        if (_driver != null)
        {
            _driver.Quit();
            _driver.Dispose();
            _logger.Debug("WebDriver closed");
        }
        
        _logger.Information("Teardown completed");
    }
}

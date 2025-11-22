using Microsoft.Extensions.Configuration;
using Novice.Business.PageObjects;
using Novice.Core;
using OpenQA.Selenium;
using Serilog;

namespace Novice.Tests;

/// <summary>
/// Login tests using Page Object Model pattern
/// Demonstrates different ways to access configuration
/// </summary>
public class LoginPageObjectTests
{
    private ILogger _logger = null!;
    private IWebDriver _driver = null!;
    private LoginPage _loginPage = null!;
    private IConfiguration _config = null!;

    // Configuration values loaded in different ways
    private string _baseUrl = null!;
    private string _validUsername = null!;
    private string _validPassword = null!;
    private int _defaultTimeout;

    [SetUp]
    public void Setup()
    {
        _logger = LoggerConfig.CreateLoggerFromConfiguration("Test");
        _logger.Information("=== Starting test setup ===");

        // Method 1: Get full configuration object
        _config = ConfigurationHelper.BuildConfiguration("Test");
        _logger.Debug("Configuration loaded for Test environment");

        // Method 2: Direct access using indexer
        _baseUrl = _config["TestSettings:BaseUrl"] ?? "https://the-internet.herokuapp.com/login";
        _logger.Debug("Base URL from config: {BaseUrl}", _baseUrl);

        // Method 3: Using GetValue with type conversion
        _defaultTimeout = _config.GetValue<int>("TestSettings:DefaultTimeout", 30);
        _logger.Debug("Default timeout from config: {Timeout}s", _defaultTimeout);

        // Method 4: Using ConfigurationHelper.GetValue static method
        _validUsername = ConfigurationHelper.GetValue("TestData:ValidUsername", "tomsmith", "Test");
        _validPassword = ConfigurationHelper.GetValue("TestData:ValidPassword", "SuperSecretPassword!", "Test");
        _logger.Debug("Test credentials loaded from config");

        // Method 5: Using GetSection to access a configuration section
        var seleniumSection = ConfigurationHelper.GetSection("Selenium", "Test");
        var browser = seleniumSection["Browser"];
        var headless = seleniumSection.GetValue<bool>("Headless");
        _logger.Debug("Selenium config - Browser: {Browser}, Headless: {Headless}", browser, headless);

        // Create WebDriver and Page Object
        _driver = WebDriverFactory.CreateDriver("Test");
        _loginPage = new LoginPage(_driver, _logger);

        _logger.Information("Test setup completed successfully");
    }

    [Test]
    public void SuccessfulLogin_UsingPageObject()
    {
        _logger.Information("=== Test: Successful Login Using Page Object ===");

        // Navigate to login page
        _loginPage.NavigateTo(_baseUrl);

        // Perform login using Page Object
        _loginPage.Login(_validUsername, _validPassword);

        // Verify success
        Assert.That(_loginPage.IsSuccessMessageDisplayed(), Is.True, "Success message should be displayed");
        var successMessage = _loginPage.GetSuccessMessage();
        Assert.That(successMessage, Does.Contain("You logged into a secure area!"));

        _logger.Information("✓ Login test passed successfully");
    }

    [Test]
    public void FailedLogin_InvalidCredentials_UsingPageObject()
    {
        _logger.Information("=== Test: Failed Login Using Page Object ===");

        // Navigate to login page
        _loginPage.NavigateTo(_baseUrl);

        // Attempt login with invalid credentials
        _loginPage.Login("invaliduser", "invalidpassword");

        // Verify error
        Assert.That(_loginPage.IsErrorMessageDisplayed(), Is.True, "Error message should be displayed");
        var errorMessage = _loginPage.GetErrorMessage();
        Assert.That(errorMessage, Does.Contain("Your username is invalid!"));

        _logger.Information("✓ Failed login test passed successfully");
    }

    [Test]
    public void Login_WithEmptyUsername_UsingPageObject()
    {
        _logger.Information("=== Test: Login With Empty Username ===");

        _loginPage.NavigateTo(_baseUrl);
        _loginPage.Login("", _validPassword);

        Assert.That(_loginPage.IsErrorMessageDisplayed(), Is.True);
        var errorMessage = _loginPage.GetErrorMessage();
        Assert.That(errorMessage, Does.Contain("Your username is invalid!"));

        _logger.Information("✓ Empty username test passed successfully");
    }

    [TearDown]
    public void TearDown()
    {
        _logger.Information("=== Starting test teardown ===");

        if (_driver != null)
        {
            _driver.Quit();
            _driver.Dispose();
            _logger.Debug("WebDriver closed and disposed");
        }

        _logger.Information("Test teardown completed");
    }
}

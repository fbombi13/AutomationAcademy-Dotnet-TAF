using Novice.Core;
using OpenQA.Selenium;
using Serilog;

namespace Novice.Tests;

public class LoginTests
{
    private ILogger _logger = null!;
    private IWebDriver _driver = null!;
    private string _baseUrl = null!;

    [SetUp]
    public void Setup()
    {
        // Create logger from configuration
        _logger = LoggerConfig.CreateLoggerFromConfiguration("Test");
        _logger.Information("Starting test setup");

        // Create WebDriver from configuration
        _driver = WebDriverFactory.CreateDriver("Test");
        _logger.Debug("WebDriver created successfully");

        // Get base URL from configuration
        var config = ConfigurationHelper.BuildConfiguration("Test");
        _baseUrl = config["TestSettings:BaseUrl"] ?? "https://the-internet.herokuapp.com/login";

        _logger.Information("Test setup completed. Base URL: {BaseUrl}", _baseUrl);
    }

    [Test]
    public void SuccessfulLogin()
    {
        _logger.Information("Starting SuccessfulLogin test");

        try
        {
            // Navigate to login page
            _driver.Navigate().GoToUrl(_baseUrl);
            _logger.Debug("Navigated to: {Url}", _baseUrl);

            // Find and fill username
            var usernameField = _driver.FindElement(By.Id("username"));
            usernameField.SendKeys("tomsmith");
            _logger.Debug("Entered username");

            // Find and fill password
            var passwordField = _driver.FindElement(By.Id("password"));
            passwordField.SendKeys("SuperSecretPassword!");
            _logger.Debug("Entered password");

            // Click login button
            var loginButton = _driver.FindElement(By.CssSelector("button[type='submit']"));
            loginButton.Click();
            _logger.Debug("Clicked login button");

            // Verify successful login
            var successMessage = _driver.FindElement(By.CssSelector(".flash.success"));
            Assert.That(successMessage.Text, Does.Contain("You logged into a secure area!"));

            _logger.Information("Login test passed successfully");
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Login test failed");
            throw;
        }
    }

    [Test]
    public void FailedLogin_InvalidCredentials()
    {
        _logger.Information("Starting FailedLogin_InvalidCredentials test");

        try
        {
            // Navigate to login page
            _driver.Navigate().GoToUrl(_baseUrl);
            _logger.Debug("Navigated to: {Url}", _baseUrl);

            // Enter invalid credentials
            var usernameField = _driver.FindElement(By.Id("username"));
            usernameField.SendKeys("invaliduser");

            var passwordField = _driver.FindElement(By.Id("password"));
            passwordField.SendKeys("invalidpassword");

            // Click login button
            var loginButton = _driver.FindElement(By.CssSelector("button[type='submit']"));
            loginButton.Click();
            _logger.Debug("Clicked login button with invalid credentials");

            // Verify error message
            var errorMessage = _driver.FindElement(By.CssSelector(".flash.error"));
            Assert.That(errorMessage.Text, Does.Contain("Your username is invalid!"));

            _logger.Information("Failed login test passed successfully");
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed login test encountered an error");
            throw;
        }
    }

    [TearDown]
    public void TearDown()
    {
        _logger.Information("Starting test teardown");

        if (_driver != null)
        {
            _driver.Quit();
            _driver.Dispose();
            _logger.Debug("WebDriver closed and disposed");
        }

        _logger.Information("Test teardown completed");
    }
}

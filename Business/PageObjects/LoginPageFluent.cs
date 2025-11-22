using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Serilog;

namespace Novice.Business.PageObjects;

/// <summary>
/// Fluent Page Object for the Login page
/// Allows method chaining for more readable and expressive tests
/// </summary>
public class LoginPageFluent
{
    private readonly IWebDriver _driver;
    private readonly ILogger _logger;
    private readonly WebDriverWait _wait;

    // Locators
    private By UsernameField => By.Id("username");
    private By PasswordField => By.Id("password");
    private By LoginButton => By.CssSelector("button[type='submit']");
    private By SuccessMessage => By.CssSelector(".flash.success");
    private By ErrorMessage => By.CssSelector(".flash.error");

    public LoginPageFluent(IWebDriver driver, ILogger logger)
    {
        _driver = driver;
        _logger = logger;
        _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
    }

    /// <summary>
    /// Navigates to the login page
    /// </summary>
    /// <param name="url">URL of the login page</param>
    /// <returns>This LoginPageFluent instance for method chaining</returns>
    public LoginPageFluent NavigateTo(string url)
    {
        _driver.Navigate().GoToUrl(url);
        _logger.Debug("Navigated to login page: {Url}", url);
        return this;
    }

    /// <summary>
    /// Enters username in the username field
    /// </summary>
    /// <param name="username">Username to enter</param>
    /// <returns>This LoginPageFluent instance for method chaining</returns>
    public LoginPageFluent WithUsername(string username)
    {
        var element = _wait.Until(d => d.FindElement(UsernameField));
        element.Clear();
        element.SendKeys(username);
        _logger.Debug("Entered username: {Username}", username);
        return this;
    }

    /// <summary>
    /// Enters password in the password field
    /// </summary>
    /// <param name="password">Password to enter</param>
    /// <returns>This LoginPageFluent instance for method chaining</returns>
    public LoginPageFluent WithPassword(string password)
    {
        var element = _driver.FindElement(PasswordField);
        element.Clear();
        element.SendKeys(password);
        _logger.Debug("Entered password");
        return this;
    }

    /// <summary>
    /// Enters both username and password
    /// </summary>
    /// <param name="username">Username</param>
    /// <param name="password">Password</param>
    /// <returns>This LoginPageFluent instance for method chaining</returns>
    public LoginPageFluent WithCredentials(string username, string password)
    {
        return WithUsername(username).WithPassword(password);
    }

    /// <summary>
    /// Clicks the login button
    /// </summary>
    /// <returns>This LoginPageFluent instance for method chaining</returns>
    public LoginPageFluent ClickLogin()
    {
        var element = _driver.FindElement(LoginButton);
        element.Click();
        _logger.Debug("Clicked login button");
        return this;
    }

    /// <summary>
    /// Performs a complete login action (enters credentials and clicks login)
    /// </summary>
    /// <param name="username">Username</param>
    /// <param name="password">Password</param>
    /// <returns>This LoginPageFluent instance for method chaining</returns>
    public LoginPageFluent Login(string username, string password)
    {
        _logger.Information("Attempting login with username: {Username}", username);
        return WithCredentials(username, password).ClickLogin();
    }

    /// <summary>
    /// Waits for the success message to appear
    /// </summary>
    /// <returns>This LoginPageFluent instance for method chaining</returns>
    public LoginPageFluent WaitForSuccessMessage()
    {
        _wait.Until(d => d.FindElement(SuccessMessage));
        _logger.Debug("Success message appeared");
        return this;
    }

    /// <summary>
    /// Waits for the error message to appear
    /// </summary>
    /// <returns>This LoginPageFluent instance for method chaining</returns>
    public LoginPageFluent WaitForErrorMessage()
    {
        _wait.Until(d => d.FindElement(ErrorMessage));
        _logger.Debug("Error message appeared");
        return this;
    }

    /// <summary>
    /// Gets the success message text
    /// </summary>
    /// <returns>Success message text</returns>
    public string GetSuccessMessage()
    {
        var element = _wait.Until(d => d.FindElement(SuccessMessage));
        var message = element.Text;
        _logger.Debug("Success message: {Message}", message);
        return message;
    }

    /// <summary>
    /// Gets the error message text
    /// </summary>
    /// <returns>Error message text</returns>
    public string GetErrorMessage()
    {
        var element = _wait.Until(d => d.FindElement(ErrorMessage));
        var message = element.Text;
        _logger.Debug("Error message: {Message}", message);
        return message;
    }

    /// <summary>
    /// Verifies that the success message is displayed
    /// </summary>
    /// <returns>This LoginPageFluent instance for method chaining</returns>
    public LoginPageFluent ShouldShowSuccessMessage()
    {
        var isDisplayed = _wait.Until(d => d.FindElement(SuccessMessage).Displayed);
        if (!isDisplayed)
        {
            throw new AssertionException("Success message was not displayed");
        }
        _logger.Debug("Verified success message is displayed");
        return this;
    }

    /// <summary>
    /// Verifies that the error message is displayed
    /// </summary>
    /// <returns>This LoginPageFluent instance for method chaining</returns>
    public LoginPageFluent ShouldShowErrorMessage()
    {
        var isDisplayed = _wait.Until(d => d.FindElement(ErrorMessage).Displayed);
        if (!isDisplayed)
        {
            throw new AssertionException("Error message was not displayed");
        }
        _logger.Debug("Verified error message is displayed");
        return this;
    }

    /// <summary>
    /// Verifies that the success message contains expected text
    /// </summary>
    /// <param name="expectedText">Expected text in the message</param>
    /// <returns>This LoginPageFluent instance for method chaining</returns>
    public LoginPageFluent ShouldContainSuccessText(string expectedText)
    {
        var message = GetSuccessMessage();
        if (!message.Contains(expectedText))
        {
            throw new AssertionException($"Success message '{message}' does not contain '{expectedText}'");
        }
        _logger.Debug("Verified success message contains: {ExpectedText}", expectedText);
        return this;
    }

    /// <summary>
    /// Verifies that the error message contains expected text
    /// </summary>
    /// <param name="expectedText">Expected text in the message</param>
    /// <returns>This LoginPageFluent instance for method chaining</returns>
    public LoginPageFluent ShouldContainErrorText(string expectedText)
    {
        var message = GetErrorMessage();
        if (!message.Contains(expectedText))
        {
            throw new AssertionException($"Error message '{message}' does not contain '{expectedText}'");
        }
        _logger.Debug("Verified error message contains: {ExpectedText}", expectedText);
        return this;
    }
}

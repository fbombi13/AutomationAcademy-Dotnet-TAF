using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Serilog;

namespace Novice.Business.PageObjects;

/// <summary>
/// Page Object for the Login page
/// Encapsulates all elements and actions for the login functionality
/// </summary>
public class LoginPage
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

    public LoginPage(IWebDriver driver, ILogger logger)
    {
        _driver = driver;
        _logger = logger;
        _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
    }

    /// <summary>
    /// Navigates to the login page
    /// </summary>
    /// <param name="url">URL of the login page</param>
    public void NavigateTo(string url)
    {
        _driver.Navigate().GoToUrl(url);
        _logger.Debug("Navigated to login page: {Url}", url);
    }

    /// <summary>
    /// Enters username in the username field
    /// </summary>
    /// <param name="username">Username to enter</param>
    public void EnterUsername(string username)
    {
        var element = _wait.Until(d => d.FindElement(UsernameField));
        element.Clear();
        element.SendKeys(username);
        _logger.Debug("Entered username: {Username}", username);
    }

    /// <summary>
    /// Enters password in the password field
    /// </summary>
    /// <param name="password">Password to enter</param>
    public void EnterPassword(string password)
    {
        var element = _driver.FindElement(PasswordField);
        element.Clear();
        element.SendKeys(password);
        _logger.Debug("Entered password");
    }

    /// <summary>
    /// Clicks the login button
    /// </summary>
    public void ClickLogin()
    {
        var element = _driver.FindElement(LoginButton);
        element.Click();
        _logger.Debug("Clicked login button");
    }

    /// <summary>
    /// Performs a complete login action
    /// </summary>
    /// <param name="username">Username</param>
    /// <param name="password">Password</param>
    public void Login(string username, string password)
    {
        _logger.Information("Attempting login with username: {Username}", username);
        EnterUsername(username);
        EnterPassword(password);
        ClickLogin();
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
    /// Checks if the success message is displayed
    /// </summary>
    /// <returns>True if success message is visible</returns>
    public bool IsSuccessMessageDisplayed()
    {
        try
        {
            var element = _wait.Until(d => d.FindElement(SuccessMessage));
            return element.Displayed;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    /// <summary>
    /// Checks if the error message is displayed
    /// </summary>
    /// <returns>True if error message is visible</returns>
    public bool IsErrorMessageDisplayed()
    {
        try
        {
            var element = _wait.Until(d => d.FindElement(ErrorMessage));
            return element.Displayed;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }
}

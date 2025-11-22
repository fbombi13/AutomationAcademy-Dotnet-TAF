using Microsoft.Extensions.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace Novice.Core;

/// <summary>
/// Factory class for creating WebDriver instances based on configuration
/// </summary>
public static class WebDriverFactory
{
    /// <summary>
    /// Creates a WebDriver instance based on configuration settings
    /// </summary>
    /// <param name="environment">Environment name (Test, Development, Production)</param>
    /// <returns>Configured WebDriver instance</returns>
    public static IWebDriver CreateDriver(string environment = "Test")
    {
        var config = ConfigurationHelper.BuildConfiguration(environment);

        var browserName = config["Selenium:Browser"] ?? "Edge";
        var browser = ParseBrowserType(browserName);
        var headless = config.GetValue<bool>("Selenium:Headless");
        var implicitWait = config.GetValue<int>("Selenium:ImplicitWait", 10);
        var pageLoadTimeout = config.GetValue<int>("Selenium:PageLoadTimeout", 30);
        var scriptTimeout = config.GetValue<int>("Selenium:ScriptTimeout", 30);
        var windowWidth = config.GetValue<int>("Selenium:WindowSize:Width", 1920);
        var windowHeight = config.GetValue<int>("Selenium:WindowSize:Height", 1080);

        IWebDriver driver = browser switch
        {
            BrowserType.Chrome => CreateChromeDriver(headless),
            BrowserType.Firefox => CreateFirefoxDriver(headless),
            BrowserType.Edge => CreateEdgeDriver(headless),
            _ => throw new ArgumentException($"Unsupported browser: {browser}")
        };

        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(implicitWait);
        driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(pageLoadTimeout);
        driver.Manage().Timeouts().AsynchronousJavaScript = TimeSpan.FromSeconds(scriptTimeout);
        driver.Manage().Window.Size = new System.Drawing.Size(windowWidth, windowHeight);

        return driver;
    }

    /// <summary>
    /// Parses a browser name string to BrowserType enum
    /// </summary>
    /// <param name="browserName">Browser name (case-insensitive)</param>
    /// <returns>BrowserType enum value</returns>
    /// <exception cref="ArgumentException">Thrown when browser name is not recognized</exception>
    private static BrowserType ParseBrowserType(string browserName)
    {
        return browserName.ToLower() switch
        {
            "chrome" => BrowserType.Chrome,
            "firefox" => BrowserType.Firefox,
            "edge" => BrowserType.Edge,
            _ => throw new ArgumentException($"Unsupported browser: {browserName}. Supported browsers: Chrome, Firefox, Edge")
        };
    }

    /// <summary>
    /// Creates a Chrome WebDriver instance
    /// </summary>
    /// <param name="headless">Whether to run in headless mode</param>
    /// <returns>Chrome WebDriver instance</returns>
    private static IWebDriver CreateChromeDriver(bool headless)
    {
        var options = new ChromeOptions();

        if (headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument("--disable-gpu");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--disable-blink-features=AutomationControlled");
        options.AddExcludedArgument("enable-automation");
        options.AddAdditionalOption("useAutomationExtension", false);

        return new ChromeDriver(options);
    }

    /// <summary>
    /// Creates a Firefox WebDriver instance
    /// </summary>
    /// <param name="headless">Whether to run in headless mode</param>
    /// <returns>Firefox WebDriver instance</returns>
    private static IWebDriver CreateFirefoxDriver(bool headless)
    {
        var options = new FirefoxOptions();

        if (headless)
        {
            options.AddArgument("--headless");
        }

        return new FirefoxDriver(options);
    }

    /// <summary>
    /// Creates an Edge WebDriver instance
    /// </summary>
    /// <param name="headless">Whether to run in headless mode</param>
    /// <returns>Edge WebDriver instance</returns>
    private static EdgeDriver CreateEdgeDriver(bool headless)
    {
        var options = new EdgeOptions();

        if (headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument("--disable-gpu");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--disable-blink-features=AutomationControlled");
        options.AddExcludedArgument("enable-automation");
        options.AddAdditionalOption("useAutomationExtension", false);

        return new EdgeDriver(options);
    }
}

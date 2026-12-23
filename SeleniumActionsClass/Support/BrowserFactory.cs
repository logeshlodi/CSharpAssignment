using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace SeleniumActionsClass.Support;

/// <summary>
/// Creates the browser for these tests.
/// Set environment variables to change it without touching code:
///   BROWSER  = Chrome (default) | Firefox | Edge
///   HEADLESS = true  (no visible window; used in CI)
/// </summary>
public static class BrowserFactory
{
    public static bool Headless =>
        string.Equals(Environment.GetEnvironmentVariable("HEADLESS"), "true", StringComparison.OrdinalIgnoreCase);

    public static IWebDriver Create()
    {
        string browser = Environment.GetEnvironmentVariable("BROWSER") ?? "Chrome";
        bool headless = Headless;

        IWebDriver driver = browser.Trim().ToLowerInvariant() switch
        {
            "firefox" => new FirefoxDriver(Firefox(headless)),
            "edge" => new EdgeDriver(Edge(headless)),
            "chrome" => new ChromeDriver(Chrome(headless)),
            _ => throw new ArgumentException($"Unsupported BROWSER '{browser}'. Use Chrome, Firefox or Edge."),
        };

        if (!headless)
        {
            driver.Manage().Window.Maximize();
        }

        return driver;
    }

    private static ChromeOptions Chrome(bool headless)
    {
        var options = new ChromeOptions();
        if (headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");
        }
        return options;
    }

    private static EdgeOptions Edge(bool headless)
    {
        var options = new EdgeOptions();
        if (headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");
        }
        return options;
    }

    private static FirefoxOptions Firefox(bool headless)
    {
        var options = new FirefoxOptions();
        if (headless)
        {
            options.AddArgument("-headless");
            options.AddArgument("--width=1920");
            options.AddArgument("--height=1080");
        }
        return options;
    }
}

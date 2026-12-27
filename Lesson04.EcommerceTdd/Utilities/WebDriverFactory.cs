using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace SeleniumCSharp.Lesson04.EcommerceTdd;

/// <summary>
/// Factory pattern: tests ask for "a browser" and this class decides how to build it.
/// Changes from the original:
/// - Internet Explorer removed (retired by Microsoft in 2022); Edge added.
/// - Headless switch, so the same test runs on a laptop and on a CI server.
/// - No implicit wait: the page objects use explicit waits, and mixing both
///   makes timeouts unpredictable (Selenium documentation advises against it).
/// - No driver paths: Selenium Manager (built into Selenium 4.6+) downloads the
///   matching driver automatically.
/// </summary>
public static class WebDriverFactory
{
    public static IWebDriver CreateWebDriver(string browserType, bool headless = false)
    {
        IWebDriver driver = browserType.Trim().ToLowerInvariant() switch
        {
            "chrome" => new ChromeDriver(ChromeOptionsFor(headless)),
            "firefox" => new FirefoxDriver(FirefoxOptionsFor(headless)),
            "edge" => new EdgeDriver(EdgeOptionsFor(headless)),
            _ => throw new ArgumentException($"Unsupported browser type: {browserType}. Use Chrome, Firefox or Edge.", nameof(browserType)),
        };

        if (!headless)
        {
            driver.Manage().Window.Maximize();
        }

        return driver;
    }

    private static ChromeOptions ChromeOptionsFor(bool headless)
    {
        var options = new ChromeOptions();
        if (headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");
        }
        return options;
    }

    private static FirefoxOptions FirefoxOptionsFor(bool headless)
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

    private static EdgeOptions EdgeOptionsFor(bool headless)
    {
        var options = new EdgeOptions();
        if (headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");
        }
        return options;
    }
}

using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace SeleniumCSharp.Lesson09.WebControls.Support;

/// <summary>
/// Starts the browser named by BROWSER (Chrome, Firefox or Edge; Chrome by default), headless unless
/// HEADLESS=false. Selenium Manager finds the driver. A test that needs a special setting (a download
/// folder, notifications allowed) passes <c>configure</c>, which gets the options before the browser starts.
/// </summary>
public static class Browser
{
    public static bool Headless =>
        !string.Equals(Environment.GetEnvironmentVariable("HEADLESS"), "false", StringComparison.OrdinalIgnoreCase);

    public static IWebDriver Start(Action<DriverOptions>? configure = null)
    {
        string name = (Environment.GetEnvironmentVariable("BROWSER") ?? "Chrome").Trim().ToLowerInvariant();
        switch (name)
        {
            case "firefox":
                var firefox = new FirefoxOptions();
                if (Headless) firefox.AddArgument("-headless");
                firefox.AddArgument("--width=1280");
                firefox.AddArgument("--height=900");
                configure?.Invoke(firefox);
                return new FirefoxDriver(firefox);
            case "edge":
                var edge = new EdgeOptions();
                if (Headless) edge.AddArgument("--headless=new");
                edge.AddArgument("--window-size=1280,900");
                configure?.Invoke(edge);
                return new EdgeDriver(edge);
            case "chrome":
                var chrome = new ChromeOptions();
                if (Headless) chrome.AddArgument("--headless=new");
                chrome.AddArgument("--window-size=1280,900");
                configure?.Invoke(chrome);
                return new ChromeDriver(chrome);
            default:
                throw new ArgumentException($"Unsupported BROWSER '{name}'. Use Chrome, Firefox or Edge.");
        }
    }
}

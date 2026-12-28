using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace SeleniumCSharp.Lesson06.NUnitFramework.Support;

/// <summary>
/// Starts the browser named by BROWSER (Chrome, Firefox or Edge; Chrome by default), headless unless
/// HEADLESS=false. Selenium Manager finds the driver, so there is no driver path in the code.
/// </summary>
public static class Browser
{
    public static IWebDriver Start()
    {
        bool headless = !string.Equals(Environment.GetEnvironmentVariable("HEADLESS"), "false", StringComparison.OrdinalIgnoreCase);
        string name = Environment.GetEnvironmentVariable("BROWSER") ?? "Chrome";
        return name.Trim().ToLowerInvariant() switch
        {
            "firefox" => new FirefoxDriver(Firefox(headless)),
            "edge" => new EdgeDriver(Edge(headless)),
            "chrome" => new ChromeDriver(Chrome(headless)),
            _ => throw new ArgumentException($"Unsupported BROWSER '{name}'. Use Chrome, Firefox or Edge."),
        };
    }

    private static ChromeOptions Chrome(bool headless)
    {
        var options = new ChromeOptions();
        if (headless) options.AddArgument("--headless=new");
        options.AddArgument("--window-size=1280,900");
        return options;
    }

    private static EdgeOptions Edge(bool headless)
    {
        var options = new EdgeOptions();
        if (headless) options.AddArgument("--headless=new");
        options.AddArgument("--window-size=1280,900");
        return options;
    }

    private static FirefoxOptions Firefox(bool headless)
    {
        var options = new FirefoxOptions();
        if (headless) options.AddArgument("-headless");
        return options;
    }

    /// <summary>A page from the Site folder, as a file:// address next to the test assembly.</summary>
    public static string LocalPage(string name) =>
        new Uri(Path.Combine(TestContextFolder(), "Site", name)).AbsoluteUri;

    private static string TestContextFolder() => AppContext.BaseDirectory;
}

using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace SeleniumCSharp.Lesson10.XunitWebControls;

/// <summary>
/// xUnit's way to share one expensive object between the tests of a class: a class fixture. xUnit
/// makes it once, passes it to each test class constructor that asks for it, and disposes it at the end,
/// so one browser serves every test in <see cref="WebControlsXunitTests"/> (NUnit's [OneTimeSetUp]
/// does the same job). BROWSER and HEADLESS work as in the other lessons.
/// </summary>
public sealed class BrowserFixture : IDisposable
{
    public IWebDriver Driver { get; } = Start();

    public void Dispose() => Driver.Quit();

    private static IWebDriver Start()
    {
        bool headless = !string.Equals(Environment.GetEnvironmentVariable("HEADLESS"), "false", StringComparison.OrdinalIgnoreCase);
        string name = (Environment.GetEnvironmentVariable("BROWSER") ?? "Chrome").Trim().ToLowerInvariant();
        switch (name)
        {
            case "firefox":
                var firefox = new FirefoxOptions();
                if (headless) firefox.AddArgument("-headless");
                return new FirefoxDriver(firefox);
            case "edge":
                var edge = new EdgeOptions();
                if (headless) edge.AddArgument("--headless=new");
                edge.AddArgument("--window-size=1280,900");
                return new EdgeDriver(edge);
            case "chrome":
                var chrome = new ChromeOptions();
                if (headless) chrome.AddArgument("--headless=new");
                chrome.AddArgument("--window-size=1280,900");
                return new ChromeDriver(chrome);
            default:
                throw new ArgumentException($"Unsupported BROWSER '{name}'. Use Chrome, Firefox or Edge.");
        }
    }
}

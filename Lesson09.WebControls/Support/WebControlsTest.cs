using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumCSharp.Lesson09.WebControls.Support;

/// <summary>
/// The base class of lesson 9's fixtures: a fresh browser before each test, a screenshot attached
/// when a test fails, the browser always quit, and three small helpers (Open, Wait, Js).
///
/// The tests run one after another, not in parallel: they use public practice sites, and a crowd of
/// browsers at once is not polite to them.
/// </summary>
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
[Category("Browser")]
[Category("LiveSites")]
public abstract class WebControlsTest
{
    protected IWebDriver Driver { get; private set; } = null!;

    [SetUp]
    public void StartBrowser() => Driver = Browser.Start();

    [TearDown]
    public void StopBrowser()
    {
        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
            {
                string folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Screenshots");
                Directory.CreateDirectory(folder);
                string safeName = string.Concat(TestContext.CurrentContext.Test.Name.Select(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' ? c : '_'));
                string file = Path.Combine(folder, safeName + ".png");
                ((ITakesScreenshot)Driver).GetScreenshot().SaveAsFile(file);
                TestContext.AddTestAttachment(file, "Screen at the moment the test failed");
            }
        }
        finally
        {
            Driver.Quit();
        }
    }

    /// <summary>Quits the browser and starts another with special options, for the tests that need them.</summary>
    protected void RestartWith(Action<DriverOptions> configure)
    {
        Driver.Quit();
        Driver = Browser.Start(configure);
    }

    protected void Open(string url) => Driver.Navigate().GoToUrl(url);

    protected WebDriverWait Wait(int seconds = 10) => new(Driver, TimeSpan.FromSeconds(seconds));

    protected object? Js(string script, params object[] arguments) =>
        ((IJavaScriptExecutor)Driver).ExecuteScript(script, arguments);

    /// <summary>Scrolls the element to the middle of the window first, so a sticky header or an advert does not catch the click.</summary>
    protected void ClickInView(IWebElement element)
    {
        Js("arguments[0].scrollIntoView({block: 'center'});", element);
        try
        {
            element.Click();
        }
        catch (ElementClickInterceptedException)
        {
            Js("arguments[0].click();", element);
        }
    }
}

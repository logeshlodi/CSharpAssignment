using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;

namespace SeleniumCSharp.Lesson06.NUnitFramework.Support;

/// <summary>
/// The base class every UI test fixture extends: a fresh browser before each test, a screenshot
/// attached to the test result when it fails, and the browser always quit.
///
/// FixtureLifeCycle(InstancePerTestCase) gives every test its own fixture object, so the driver
/// field is never shared and the tests can run in parallel.
/// Idea from the bookmarked Selenium_CSharp_NUnit (BaseTest, screenshots of failures) and
/// LightPomFrameworkTutorial (a base test for page objects) repositories.
/// </summary>
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
[Parallelizable(ParallelScope.All)]
[Category("Browser")]
public abstract class BaseUiTest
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
                // A data-driven test's name holds its arguments (quotes, colons, slashes). Keep letters,
                // digits, '-' and '_' only, so the file name works on every OS and in CI artifacts.
                string safeName = string.Concat(TestContext.CurrentContext.Test.Name.Select(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' ? c : '_'));
                string file = Path.Combine(folder, safeName + ".png");
                ((ITakesScreenshot)Driver).GetScreenshot().SaveAsFile(file);
                // The picture shows up next to the failure in the test report (trx, IDE, Azure DevOps).
                TestContext.AddTestAttachment(file, "Screen at the moment the test failed");
            }
        }
        finally
        {
            Driver.Quit();
        }
    }
}

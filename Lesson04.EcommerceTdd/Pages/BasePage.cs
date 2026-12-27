using NUnit.Framework;
using OpenQA.Selenium;

namespace SeleniumCSharp.Lesson04.EcommerceTdd;

public class BasePage
{
    protected readonly IWebDriver driver;

    public BasePage(IWebDriver driver)
    {
        this.driver = driver;
    }

    public void NavigateToWebsite(string url)
    {
        driver.Navigate().GoToUrl(url);
    }

    public void VerifyTitle(string expectedTitle)
    {
        // NUnit constraint model: reads as a sentence and gives clearer failure messages.
        Assert.That(driver.Title, Is.EqualTo(expectedTitle));
    }

    /// <summary>
    /// Saves a PNG screenshot and attaches it to the NUnit result.
    /// Why changed: the old code switched the process's current directory to a fixed
    /// E:\ path (which also broke every other relative path) and returned nothing.
    /// Now the file goes under the test output folder and the path is returned so the
    /// report can link to it.
    /// </summary>
    public string TakeScreenshot(string screenshotName)
    {
        Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();

        string screenshotDirectory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Screenshots");
        Directory.CreateDirectory(screenshotDirectory);

        string screenshotPath = Path.Combine(screenshotDirectory, $"{screenshotName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
        screenshot.SaveAsFile(screenshotPath);

        TestContext.AddTestAttachment(screenshotPath, screenshotName);
        return screenshotPath;
    }
}

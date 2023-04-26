using OpenQA.Selenium;
using NUnit.Framework;
using System.Configuration;

namespace eCommerceTDD_Approach
{
    public class BasePage
    {
        protected IWebDriver driver;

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
            Assert.AreEqual(expectedTitle, driver.Title);
        }

        // Add other common methods and setup/teardown logic as needed
        public void TakeScreenshot(string screenshotName)
        {
            // Convert driver to ITakesScreenshot interface
            ITakesScreenshot screenshotDriver = driver as ITakesScreenshot;

            // Capture the screenshot
            Screenshot screenshot = screenshotDriver.GetScreenshot();

            // Set a new directory as the current working directory
            string newDirectory = @"E:\Udemy-Courses\Selenium C#\Assignment\eCommerceTDD_Approach\";
            Directory.SetCurrentDirectory(newDirectory);

            // Save the screenshot to a specific directory
            string screenshotDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Screenshots");
            Directory.CreateDirectory(screenshotDirectory);
            string screenshotPath = Path.Combine(screenshotDirectory, $"{screenshotName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
            screenshot.SaveAsFile(screenshotPath, ScreenshotImageFormat.Png);

            // Attach the screenshot to the test report
            TestContext.AddTestAttachment(screenshotPath, screenshotName);
        }
    }
}

using OpenQA.Selenium;
using NUnit.Framework;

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
    }
}

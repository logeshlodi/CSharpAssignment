using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace eCommerceTDD_Approach
{
    public class Utility
    {
        private IWebDriver driver;

        public Utility(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void WaitForElementToBeVisible(By by, int timeoutInSeconds)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
            wait.Until(ExpectedConditions.ElementIsVisible(by));
        }

        // Add other helper methods as needed
    }
}
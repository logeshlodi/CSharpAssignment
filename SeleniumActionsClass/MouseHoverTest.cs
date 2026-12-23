using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;


namespace SeleniumActionsClass
{
    [TestClass]
    public class MouseHoverTest
    {
        private IWebDriver driver = null!;

        [TestInitialize]
        public void TestInitialize()
        {
            // Initialize Chrome driver
            driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://www.spicejet.com/");

            // Maximize the browser window
            driver.Manage().Window.Maximize();
        }

        [TestMethod]
        public void TestMouseHoverAndClick()
        {
            // Find add-on menu and perform mouse hover action
            IWebElement addOnMenu = driver.FindElement(By.XPath("(//div[contains(.,'Add-ons')])[12]"));
            Actions actions = new Actions(driver);
            actions.MoveToElement(addOnMenu).Perform();

            // Find visa services and click on it
            IWebElement visaServices = driver.FindElement(By.XPath("(//div[contains(.,'Visa Services')])[18]"));
            visaServices.Click();
        }

        [TestCleanup]
        public void TestCleanup()
        {
            // Close the browser
            driver.Quit();
        }
    }
}

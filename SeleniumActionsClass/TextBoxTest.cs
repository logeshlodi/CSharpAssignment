using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;


namespace SeleniumActionsClass
{
    [TestClass]
    public class TextBoxTest
    {
        private IWebDriver driver = null!;

        [TestInitialize]
        public void TestInitialize()
        {
            // Initialize Chrome driver
            driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://demoqa.com/text-box");

            // Maximize the browser window
            driver.Manage().Window.Maximize();

            // Close dynamic ads by clicking on close button, if exists
            try
            {
                IWebElement closeButton = driver.FindElement(By.CssSelector(".dismiss-button"));
                closeButton.Click();
            }
            catch (NoSuchElementException)
            {
                // Dynamic ads not found, continue with test
            }
        }

        [TestMethod]
        public void TestTextBox()
        {
            // Find username, current address, and permanent address input fields
            IWebElement usernameField = driver.FindElement(By.Id("userName"));
            IWebElement currentAddressField = driver.FindElement(By.Id("currentAddress"));
            IWebElement permanentAddressField = driver.FindElement(By.Id("permanentAddress"));

            // Enter username and current address
            usernameField.SendKeys("Logesh");
            currentAddressField.SendKeys("Chennai");

            // Perform copy and paste action with keyboard events
            Actions actions = new Actions(driver);
            actions.KeyDown(Keys.Control).SendKeys("a").KeyUp(Keys.Control)
                .KeyDown(Keys.Control).SendKeys("c").KeyUp(Keys.Control)
                .MoveToElement(permanentAddressField).Click()
                .KeyDown(Keys.Control).SendKeys("v").KeyUp(Keys.Control)
                .Build().Perform();          

            // Click on submit button
            IWebElement submitButton = driver.FindElement(By.Id("submit"));
            submitButton.Click();

        }

        [TestCleanup]
        public void TestCleanup()
        {
            // Close the browser
            driver.Quit();
        }
    }
}

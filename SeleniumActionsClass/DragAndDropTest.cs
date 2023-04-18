using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using System;

namespace SeleniumActionsClass
{
    [TestClass]
    public class DragAndDropTest
    {
        private IWebDriver driver;

        [TestInitialize]
        public void TestInitialize()
        {
            // Initialize Chrome driver
            driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://jqueryui.com/droppable/");

            // Maximize the browser window
            driver.Manage().Window.Maximize();
        }

        [TestMethod]
        public void TestDragAndDrop()
        {
            // Switch to frame
            driver.SwitchTo().Frame(driver.FindElement(By.ClassName("demo-frame")));

            // Find source and target elements
            IWebElement sourceElement = driver.FindElement(By.Id("draggable"));
            IWebElement targetElement = driver.FindElement(By.Id("droppable"));

            // Perform drag and drop action
            Actions actions = new Actions(driver);
            actions.DragAndDrop(sourceElement, targetElement).Perform();
        }

        [TestCleanup]
        public void TestCleanup()
        {
            // Close the browser
            driver.Quit();
        }
    }
}
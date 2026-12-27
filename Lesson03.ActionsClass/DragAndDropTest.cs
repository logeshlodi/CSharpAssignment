using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using SeleniumCSharp.Lesson03.ActionsClass.Support;

namespace SeleniumCSharp.Lesson03.ActionsClass;

/// <summary>
/// Actions class: drag and drop inside an iframe (jQuery UI demo).
/// Change: the test now asserts the result. Before, it passed even if nothing moved.
/// </summary>
[TestClass]
public class DragAndDropTest
{
    private IWebDriver driver = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        driver = BrowserFactory.Create();
        driver.Navigate().GoToUrl("https://jqueryui.com/droppable/");
    }

    [TestMethod]
    public void TestDragAndDrop()
    {
        // The demo lives in an iframe: switch into it before finding elements.
        driver.SwitchTo().Frame(driver.FindElement(By.ClassName("demo-frame")));

        IWebElement sourceElement = driver.FindElement(By.Id("draggable"));
        IWebElement targetElement = driver.FindElement(By.Id("droppable"));

        new Actions(driver).DragAndDrop(sourceElement, targetElement).Perform();

        Assert.AreEqual("Dropped!", targetElement.Text);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        driver.Quit();
    }
}

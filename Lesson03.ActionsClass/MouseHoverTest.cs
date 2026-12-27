using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumCSharp.Lesson03.ActionsClass.Support;

namespace SeleniumCSharp.Lesson03.ActionsClass;

/// <summary>
/// Actions class: mouse hover reveals a hidden link, then click it.
/// Change: the 2023 version hovered over menus on spicejet.com, a real airline site.
/// Its menu and index-based XPaths ("(//div[contains(.,'Add-ons')])[12]") changed often
/// and the site blocks automated browsers. The Internet (a practice site made for this)
/// shows the same idea with stable locators.
/// </summary>
[TestClass]
public class MouseHoverTest
{
    private IWebDriver driver = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        driver = BrowserFactory.Create();
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/hovers");
    }

    [TestMethod]
    public void TestMouseHoverAndClick()
    {
        IWebElement firstAvatar = driver.FindElement(By.CssSelector(".figure"));
        IWebElement caption = firstAvatar.FindElement(By.CssSelector(".figcaption"));

        Assert.IsFalse(caption.Displayed, "The caption should be hidden before hovering.");

        new Actions(driver).MoveToElement(firstAvatar).Perform();

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        wait.Until(_ => caption.Displayed);
        StringAssert.Contains(caption.Text, "user1");

        caption.FindElement(By.LinkText("View profile")).Click();
        wait.Until(d => d.Url.Contains("/users/1", StringComparison.Ordinal));
    }

    [TestCleanup]
    public void TestCleanup()
    {
        driver.Quit();
    }
}

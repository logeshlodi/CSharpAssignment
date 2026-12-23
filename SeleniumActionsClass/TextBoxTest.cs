using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumActionsClass.Support;

namespace SeleniumActionsClass;

/// <summary>
/// Actions class: keyboard chords (select all, copy, paste) between two text areas.
/// Changes: asserts the submitted output; uses Cmd on macOS and Ctrl elsewhere;
/// scrolls the Submit button into view because ads on the page can cover it.
/// </summary>
[TestClass]
public class TextBoxTest
{
    private IWebDriver driver = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        driver = BrowserFactory.Create();
        driver.Navigate().GoToUrl("https://demoqa.com/text-box");
    }

    [TestMethod]
    public void TestTextBox()
    {
        IWebElement usernameField = driver.FindElement(By.Id("userName"));
        IWebElement currentAddressField = driver.FindElement(By.Id("currentAddress"));
        IWebElement permanentAddressField = driver.FindElement(By.Id("permanentAddress"));

        usernameField.SendKeys("Logesh");
        currentAddressField.SendKeys("Chennai");

        // Copy the current address and paste it into the permanent address with key chords.
        string modifier = OperatingSystem.IsMacOS() ? Keys.Command : Keys.Control;
        new Actions(driver)
            .Click(currentAddressField)
            .KeyDown(modifier).SendKeys("a").KeyUp(modifier)
            .KeyDown(modifier).SendKeys("c").KeyUp(modifier)
            .Click(permanentAddressField)
            .KeyDown(modifier).SendKeys("v").KeyUp(modifier)
            .Perform();

        IWebElement submitButton = driver.FindElement(By.Id("submit"));
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", submitButton);
        submitButton.Click();

        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        IWebElement output = wait.Until(d => d.FindElement(By.CssSelector("#output #permanentAddress")));
        StringAssert.Contains(output.Text, "Chennai");
    }

    [TestCleanup]
    public void TestCleanup()
    {
        driver.Quit();
    }
}

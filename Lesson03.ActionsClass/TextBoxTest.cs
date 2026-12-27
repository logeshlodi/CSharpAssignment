using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumCSharp.Lesson03.ActionsClass.Support;

namespace SeleniumCSharp.Lesson03.ActionsClass;

/// <summary>
/// Actions class: keyboard chords (select all, copy, paste) between two text areas.
/// Changes: asserts the submitted output; uses Cmd on macOS and Ctrl elsewhere;
/// scrolls the Submit button into view because ads on the page can cover it.
/// Dec 2026: the live run failed now and then because the paste never landed (the output
/// had no permanent address). Actions clicks at screen coordinates, so an advert or a late
/// layout shift can take the click and the chords go nowhere. The test now removes adverts,
/// scrolls each text area into view, waits until the paste shows in the permanent address
/// and tries the chords again (up to 3 times) before it submits.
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
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        var javaScript = (IJavaScriptExecutor)driver;

        IWebElement usernameField = wait.Until(d => d.FindElement(By.Id("userName")));
        IWebElement currentAddressField = driver.FindElement(By.Id("currentAddress"));
        IWebElement permanentAddressField = driver.FindElement(By.Id("permanentAddress"));
        RemoveAdverts();

        usernameField.SendKeys("Logesh");
        currentAddressField.SendKeys("Chennai");

        // Copy the current address and paste it into the permanent address with key chords.
        string modifier = OperatingSystem.IsMacOS() ? Keys.Command : Keys.Control;
        bool pasted = false;
        for (int attempt = 1; attempt <= 3 && !pasted; attempt++)
        {
            RemoveAdverts();
            permanentAddressField.Clear();
            javaScript.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", currentAddressField);

            new Actions(driver)
                .Click(currentAddressField)
                .KeyDown(modifier).SendKeys("a").KeyUp(modifier)
                .KeyDown(modifier).SendKeys("c").KeyUp(modifier)
                .Click(permanentAddressField)
                .KeyDown(modifier).SendKeys("v").KeyUp(modifier)
                .Perform();

            try
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(3))
                    .Until(_ => permanentAddressField.GetDomProperty("value") == "Chennai");
                pasted = true;
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine($"Paste attempt {attempt} did not reach the permanent address; trying again.");
            }
        }
        Assert.IsTrue(pasted, "Ctrl+A, Ctrl+C, Ctrl+V should copy the current address into the permanent address.");

        IWebElement submitButton = driver.FindElement(By.Id("submit"));
        javaScript.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", submitButton);
        submitButton.Click();

        IWebElement submittedOutput = wait.Until(d => d.FindElement(By.CssSelector("#output #permanentAddress")));
        StringAssert.Contains(submittedOutput.Text, "Chennai");
    }

    /// <summary>DEMOQA shows adverts that can sit on top of the form; remove them before clicking.</summary>
    private void RemoveAdverts()
    {
        ((IJavaScriptExecutor)driver).ExecuteScript(
            "document.querySelectorAll(\"#fixedban, #adplus-anchor, .adsbygoogle, iframe[id^='google_ads'], footer\")" +
            ".forEach(e => e.remove());");
    }

    [TestCleanup]
    public void TestCleanup()
    {
        driver.Quit();
    }
}

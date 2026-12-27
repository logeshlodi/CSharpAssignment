using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumCSharp.Lesson04.EcommerceTdd;

public class WaitUtils
{
    /// <summary>
    /// Default wait for the page objects. Dec 2026: raised from 5 seconds, because the live demo
    /// shop sometimes takes longer than that to answer from a CI runner.
    /// </summary>
    public const int DefaultTimeoutSeconds = 15;

    private readonly IWebDriver driver;

    public WaitUtils(IWebDriver driver)
    {
        this.driver = driver;
    }

    /// <summary>
    /// Explicit wait for an element to be displayed.
    /// Why changed: the SeleniumExtras.WaitHelpers package (ExpectedConditions) has not
    /// been maintained since 2018. A lambda passed to WebDriverWait.Until does the same
    /// job with no extra dependency, and is what the Selenium docs show today.
    /// </summary>
    public IWebElement WaitForElementToBeVisible(By by, int timeoutInSeconds)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
        return wait.Until(d =>
        {
            IWebElement element = d.FindElement(by);
            return element.Displayed ? element : null;
        })!;
    }
}

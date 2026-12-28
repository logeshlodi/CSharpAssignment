using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumCSharp.Lesson06.NUnitFramework.Pages;

/// <summary>
/// The login page as a page object: locators in one place, actions a user would do, and the
/// next page returned when an action leads there. No assertions: the tests decide what is right.
/// </summary>
public sealed class LoginPage(IWebDriver driver)
{
    private static readonly By Email = By.Id("email");
    private static readonly By Password = By.Id("password");
    private static readonly By Submit = By.Id("submit");
    private static readonly By Message = By.Id("message");

    public LoginPage Open(string url)
    {
        driver.Navigate().GoToUrl(url);
        return this;
    }

    public LoginPage TryLogIn(string email, string password)
    {
        driver.FindElement(Email).SendKeys(email);
        driver.FindElement(Password).SendKeys(password);
        driver.FindElement(Submit).Click();
        return this;
    }

    public AccountPage LogIn(string email, string password)
    {
        TryLogIn(email, password);
        return new AccountPage(driver);
    }

    public string MessageText =>
        new WebDriverWait(driver, TimeSpan.FromSeconds(5)).Until(d =>
        {
            string text = d.FindElement(Message).Text;
            return text.Length > 0 ? text : null;
        })!;
}

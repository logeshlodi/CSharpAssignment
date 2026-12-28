using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumCSharp.Lesson06.NUnitFramework.Pages;

public sealed class AccountPage(IWebDriver driver)
{
    public string Welcome =>
        new WebDriverWait(driver, TimeSpan.FromSeconds(5)).Until(d =>
        {
            IWebElement welcome = d.FindElement(By.Id("welcome"));
            return welcome.Displayed ? welcome.Text : null;
        })!;

    public LoginPage LogOut()
    {
        driver.FindElement(By.Id("logout")).Click();
        return new LoginPage(driver);
    }

    public bool LoginFormShown => driver.FindElement(By.Id("login")).Displayed;
}

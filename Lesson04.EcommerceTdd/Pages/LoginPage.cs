using OpenQA.Selenium;

namespace SeleniumCSharp.Lesson04.EcommerceTdd;

public class LoginPage
{
    private readonly IWebDriver driver;
    private readonly By loginLink = By.XPath("//a[@href='/login'][contains(.,'Log in')]");
    private readonly By usernameField = By.Id("Email");
    private readonly By passwordField = By.Id("Password");
    private readonly By loginButton = By.XPath("//input[@value='Log in']");

    public LoginPage(IWebDriver driver)
    {
        this.driver = driver;
    }

    public void ClickLoginLink()
    {
        driver.FindElement(loginLink).Click();
    }

    public void EnterUsername(string username)
    {
        driver.FindElement(usernameField).SendKeys(username);
    }

    public void EnterPassword(string password)
    {
        driver.FindElement(passwordField).SendKeys(password);
    }

    public void ClickLoginSubmitButton()
    {
        driver.FindElement(loginButton).Click();
    }

    /// <summary>
    /// True when the header shows the signed-in customer's e-mail.
    /// Replaces IsLoginSuccessMessageDisplayed: the site has no element with id
    /// "loginSuccessMessage", so that check could never pass (it was commented out).
    /// </summary>
    public bool IsLoggedInAs(string emailAddress)
    {
        return driver.FindElements(By.CssSelector(".header-links a.account"))
            .Any(link => link.Text.Equals(emailAddress, StringComparison.OrdinalIgnoreCase));
    }

    // Other methods for handling login page interactions and validations can be added here
}

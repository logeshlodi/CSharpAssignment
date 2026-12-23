using OpenQA.Selenium;

namespace eCommerceTDD_Approach;

public class LoginPage
{
    private readonly IWebDriver driver;
    private readonly By loginLink = By.XPath("//a[@href='/login'][contains(.,'Log in')]");
    private readonly By usernameField = By.Id("Email");
    private readonly By passwordField = By.Id("Password");
    private readonly By loginButton = By.XPath("//input[@value='Log in']");
    private readonly By loginSuccessMessage = By.XPath("//div[@id='loginSuccessMessage']");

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

    public bool IsLoginSuccessMessageDisplayed()
    {
        return driver.FindElement(loginSuccessMessage).Displayed;
    }

    // Other methods for handling login page interactions and validations can be added here
}

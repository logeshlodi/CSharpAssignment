using OpenQA.Selenium;

namespace eCommerceTDD_Approach;

/// <summary>
/// Registers a new customer on the Demo Web Shop.
/// Why: the test used to log in with one fixed personal account written into the code.
/// A fresh throwaway account per run keeps secrets out of the repository and makes the
/// test independent of any earlier run (test isolation): no old cart, no saved addresses.
/// </summary>
public class RegisterPage
{
    private readonly IWebDriver driver;
    private readonly Utility utility;

    private readonly By registerLink = By.CssSelector("a.ico-register");
    private readonly By genderMale = By.Id("gender-male");
    private readonly By firstName = By.Id("FirstName");
    private readonly By lastName = By.Id("LastName");
    private readonly By email = By.Id("Email");
    private readonly By password = By.Id("Password");
    private readonly By confirmPassword = By.Id("ConfirmPassword");
    private readonly By registerButton = By.Id("register-button");
    private readonly By result = By.CssSelector(".registration-result-page .result");

    public RegisterPage(IWebDriver driver)
    {
        this.driver = driver;
        utility = new Utility(driver);
    }

    public string RegisterNewCustomer(string emailAddress, string newPassword)
    {
        driver.FindElement(registerLink).Click();
        utility.WaitForElementToBeVisible(firstName, Utility.DefaultTimeoutSeconds);

        driver.FindElement(genderMale).Click();
        driver.FindElement(firstName).SendKeys("Test");
        driver.FindElement(lastName).SendKeys("User");
        driver.FindElement(email).SendKeys(emailAddress);
        driver.FindElement(password).SendKeys(newPassword);
        driver.FindElement(confirmPassword).SendKeys(newPassword);
        driver.FindElement(registerButton).Click();

        return utility.WaitForElementToBeVisible(result, Utility.DefaultTimeoutSeconds).Text;
    }

    /// <summary>Unique, obviously fake account details for one test run.</summary>
    public static (string Email, string Password) NewThrowawayAccount()
    {
        string id = Guid.NewGuid().ToString("N")[..12];
        return ($"qa.learner.{id}@example.com", $"Pw-{id}!");
    }
}

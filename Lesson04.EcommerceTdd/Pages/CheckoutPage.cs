using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumCSharp.Lesson04.EcommerceTdd;

public class CheckoutPage
{
    private readonly IWebDriver driver;
    private readonly WaitUtils waitUtils;

    public CheckoutPage(IWebDriver driver)
    {
        this.driver = driver;
        waitUtils = new WaitUtils(driver);
    }

    /// <summary>
    /// Chooses "New Address" when the customer already has saved addresses.
    /// A brand-new customer has none, and the site shows the address form straight away,
    /// so the drop-down is only used when it exists.
    /// </summary>
    public void NewAddress(string newAddress)
    {
        IReadOnlyCollection<IWebElement> addressDropdowns = driver.FindElements(By.Id("billing-address-select"));
        if (addressDropdowns.Count == 0)
        {
            return;
        }

        new SelectElement(addressDropdowns.First()).SelectByText(newAddress);
    }

    public void EnterShippingDetails(string firstName, string lastName, string emailAddress, string country, string city, string address, string postalCode, string phoneNumber)
    {
        // Enter shipping details in the checkout form
        waitUtils.WaitForElementToBeVisible(By.Id("BillingNewAddress_FirstName"), WaitUtils.DefaultTimeoutSeconds);
        driver.FindElement(By.Id("BillingNewAddress_FirstName")).Clear();
        driver.FindElement(By.Id("BillingNewAddress_FirstName")).SendKeys(firstName);
        driver.FindElement(By.Id("BillingNewAddress_LastName")).Clear();
        driver.FindElement(By.Id("BillingNewAddress_LastName")).SendKeys(lastName);
        driver.FindElement(By.Id("BillingNewAddress_Email")).Clear();
        driver.FindElement(By.Id("BillingNewAddress_Email")).SendKeys(emailAddress);

        IWebElement countryDropdown = driver.FindElement(By.Id("BillingNewAddress_CountryId"));
        SelectElement countrySelect = new SelectElement(countryDropdown);
        countrySelect.SelectByText(country);

        driver.FindElement(By.Id("BillingNewAddress_City")).SendKeys(city);
        driver.FindElement(By.Id("BillingNewAddress_Address1")).SendKeys(address);
        driver.FindElement(By.Id("BillingNewAddress_ZipPostalCode")).SendKeys(postalCode);
        driver.FindElement(By.Id("BillingNewAddress_PhoneNumber")).SendKeys(phoneNumber);
    }

    public void ClickBillingAddressContinueButton()
    {
        // Click on Continue button to proceed to payment step
        driver.FindElement(By.XPath("(//input[@title='Continue'])[1]")).Click();
        waitUtils.WaitForElementToBeVisible(By.XPath("//input[contains(@id,'PickUpInStore')]"), WaitUtils.DefaultTimeoutSeconds);
    }

    public void ClickShippingAddressContinueButton()
    {
        // Click on Continue button to proceed to payment step
        driver.FindElement(By.XPath("(//input[@title='Continue'])[2]")).Click();
        waitUtils.WaitForElementToBeVisible(By.XPath("//input[@id='shippingoption_0']"), WaitUtils.DefaultTimeoutSeconds);
    }

    public void SelectShippingMethod(string shippingMethod)
    {
        // Select the desired shipping method
        driver.FindElement(By.CssSelector($"input[name='shippingoption'][value='{shippingMethod}']")).Click();
        waitUtils.WaitForElementToBeVisible(By.XPath("(//input[@value='Continue'])[3]"), WaitUtils.DefaultTimeoutSeconds);
        driver.FindElement(By.XPath("(//input[@value='Continue'])[3]")).Click();
        waitUtils.WaitForElementToBeVisible(By.XPath("//input[@id='paymentmethod_0']"), WaitUtils.DefaultTimeoutSeconds);
    }

    public void SelectPaymentMethod(string paymentMethod)
    {
        // Select the desired payment method
        driver.FindElement(By.CssSelector($"input[name='paymentmethod'][value='{paymentMethod}']")).Click();
        waitUtils.WaitForElementToBeVisible(By.XPath("(//input[@value='Continue'])[4]"), WaitUtils.DefaultTimeoutSeconds);
        driver.FindElement(By.XPath("(//input[@value='Continue'])[4]")).Click();
        waitUtils.WaitForElementToBeVisible(By.XPath("(//input[@value='Continue'])[5]"), WaitUtils.DefaultTimeoutSeconds);
    }

    public void SelectPaymentInfoMethod()
    {
        // Select the desired payment information method
        driver.FindElement(By.XPath("(//input[@value='Continue'])[5]")).Click();
        waitUtils.WaitForElementToBeVisible(By.XPath("(//input[@type='button'])[7]"), WaitUtils.DefaultTimeoutSeconds);
    }

    public void ClickPlaceOrderButton()
    {
        // Click on Place Order button to complete the order
        driver.FindElement(By.XPath("(//input[@type='button'])[7]")).Click();
        waitUtils.WaitForElementToBeVisible(By.XPath("//div[@class='section order-completed']"), WaitUtils.DefaultTimeoutSeconds);
    }

    public string GetOrderNumber()
    {
        // Get the order number from the order confirmation page
        return driver.FindElement(By.XPath("//ul[@class='details']/li[1]")).Text;
    }

    public void ClickReviewOrderInfoLink()
    {
        // Verify the order details
        driver.FindElement(By.XPath("//a[contains(.,'Click here for order details.')]")).Click();
        waitUtils.WaitForElementToBeVisible(By.XPath("//h1[contains(.,'Order information')]"), WaitUtils.DefaultTimeoutSeconds);
    }

    public bool ReviewOrderInfo(string itemName)
    {
        // Verify the Item that ordered 
        return driver.FindElement(By.XPath($"//a[contains(.,'{itemName}')]")).Displayed;
    }
}

using OpenQA.Selenium;

namespace SeleniumCSharp.Lesson04.EcommerceTdd;

public class CartPage
{
    private readonly IWebDriver driver;
    private readonly WaitUtils waitUtils;

    public CartPage(IWebDriver driver)
    {
        this.driver = driver;
        waitUtils = new WaitUtils(driver);
    }

    public void EditCartItem(string itemName)
    {
        // Click on Edit link for the specific item in the cart
        driver.FindElement(By.CssSelector($"[data-productid='{itemName}'] .edit-item")).Click();
        waitUtils.WaitForElementToBeVisible(By.CssSelector(".page-title"), WaitUtils.DefaultTimeoutSeconds);
    }
    public void RemoveFromCart(string itemName)
    {
        // Click on Remove button for the specific item in the cart
        driver.FindElement(By.CssSelector($"[data-productid='{itemName}'] .remove-from-cart")).Click();
        waitUtils.WaitForElementToBeVisible(By.CssSelector($"[data-productid='{itemName}'] .remove-from-cart"), WaitUtils.DefaultTimeoutSeconds);
    }

    public bool IsItemPresentInCart(string itemName)
    {
        // Verify the Item is present or not
        return driver.FindElement(By.XPath($"(//a[contains(.,'{itemName}')])[2]")).Displayed;
    }

    public void ClickTermsCheckbox()
    {
        // Click on Terms & Condition checkbox
        driver.FindElement(By.XPath("//input[@id='termsofservice']")).Click();
        waitUtils.WaitForElementToBeVisible(By.CssSelector(".page-title"), WaitUtils.DefaultTimeoutSeconds);
    }
    public void ClickCheckoutButton()
    {
        // Click on Checkout button to proceed to checkout
        driver.FindElement(By.CssSelector(".checkout-button")).Click();
        waitUtils.WaitForElementToBeVisible(By.CssSelector(".page-title"), WaitUtils.DefaultTimeoutSeconds);
    }
}

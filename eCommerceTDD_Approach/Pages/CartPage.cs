using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;

namespace eCommerceTDD_Approach
{
    public class CartPage
    {
        private IWebDriver driver;
        private Utility utility;

        public CartPage(IWebDriver driver)
        {
            this.driver = driver;
            utility = new Utility(driver);
        }

        public void EditCartItem(string itemName)
        {
            // Click on Edit link for the specific item in the cart
            driver.FindElement(By.CssSelector($"[data-productid='{itemName}'] .edit-item")).Click();
            utility.WaitForElementToBeVisible(By.CssSelector(".page-title"), 5);
        }
        public void RemoveFromCart(string itemName)
        {
            // Click on Remove button for the specific item in the cart
            driver.FindElement(By.CssSelector($"[data-productid='{itemName}'] .remove-from-cart")).Click();
            utility.WaitForElementToBeVisible(By.CssSelector($"[data-productid='{itemName}'] .remove-from-cart"), 5);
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
            utility.WaitForElementToBeVisible(By.CssSelector(".page-title"), 5);
        }
        public void ClickCheckoutButton()
        {
            // Click on Checkout button to proceed to checkout
            driver.FindElement(By.CssSelector(".checkout-button")).Click();
            utility.WaitForElementToBeVisible(By.CssSelector(".page-title"), 5);
        }
    }
}
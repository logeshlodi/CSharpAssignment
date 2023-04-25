using OpenQA.Selenium;

namespace eCommerceTDD_Approach
{
    public class SearchPage
    {
        private IWebDriver driver;
        private Utility utility;

        public SearchPage(IWebDriver driver)
        {
            this.driver = driver;
            utility = new Utility(driver);
        }

        public void SearchItem(string itemName)
        {
            // Enter item name in search input
            driver.FindElement(By.Id("small-searchterms")).SendKeys(itemName);
        }

        public void ClickSearchButton()
        {
            // Click on Search button
            driver.FindElement(By.CssSelector("input[value='Search'")).Click();
        }

        public void ClickAddToCartButton()
        {
            // Click on Add to Cart button for the first item
            driver.FindElement(By.XPath("//input[contains(@class,'button-2 product-box-add-to-cart-button')]")).Click();
            utility.WaitForElementToBeVisible(By.CssSelector(".bar-notification.success"), 5);
        }

        public bool IsItemAddedToCart(string itemName)
        {
            // Verify Item added message
            return driver.FindElement(By.XPath($"//p[contains(.,'{itemName}')]")).Displayed;
        }
        public void ClickCartButton()
        {
            // Click on Shopping Cart link to go to cart page
            driver.FindElement(By.XPath("//span[contains(.,'Shopping cart')]")).Click();
            utility.WaitForElementToBeVisible(By.CssSelector(".page-title"), 5);
        }
    }
}

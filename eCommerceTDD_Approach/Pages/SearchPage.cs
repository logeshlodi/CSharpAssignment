using OpenQA.Selenium;

namespace eCommerceTDD_Approach;

/// <summary>
/// Dec 2026: the live run failed now and then with "no such element" for the Add to cart
/// button. The locator is still right (checked against the live page); the step looked for
/// the button straight after the Search click, before the slow demo shop had shown the
/// results. The search box is now cleared first (it holds the hint text "Search store"),
/// the step waits for the result's button, and a timeout says what the page showed.
/// </summary>
public class SearchPage
{
    private readonly IWebDriver driver;
    private readonly Utility utility;

    public SearchPage(IWebDriver driver)
    {
        this.driver = driver;
        utility = new Utility(driver);
    }

    public void SearchItem(string itemName)
    {
        // Enter item name in search input (clear the "Search store" hint text first)
        IWebElement searchBox = utility.WaitForElementToBeVisible(By.Id("small-searchterms"), Utility.DefaultTimeoutSeconds);
        searchBox.Clear();
        searchBox.SendKeys(itemName);
    }

    public void ClickSearchButton()
    {
        // Click on Search button
        driver.FindElement(By.CssSelector("input[value='Search']")).Click();
    }

    public void ClickAddToCartButton()
    {
        // Click on Add to Cart button for the first item, once the search results are shown
        By addToCart = By.XPath("//div[@class='search-results']//input[contains(@class,'product-box-add-to-cart-button')]");
        IWebElement button;
        try
        {
            button = utility.WaitForElementToBeVisible(addToCart, Utility.DefaultTimeoutSeconds);
        }
        catch (WebDriverTimeoutException e)
        {
            string shown = driver.FindElements(By.CssSelector(".search-page .page-body")).FirstOrDefault()?.Text ?? "(no search page)";
            throw new NoSuchElementException($"No Add to cart button in the search results at {driver.Url}. The page showed: {shown}", e);
        }
        button.Click();
        utility.WaitForElementToBeVisible(By.CssSelector(".bar-notification.success"), Utility.DefaultTimeoutSeconds);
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
        utility.WaitForElementToBeVisible(By.CssSelector(".page-title"), Utility.DefaultTimeoutSeconds);
    }
}

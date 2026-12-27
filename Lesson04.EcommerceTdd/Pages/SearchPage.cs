using OpenQA.Selenium;

namespace SeleniumCSharp.Lesson04.EcommerceTdd;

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
    private readonly WaitUtils waitUtils;

    public SearchPage(IWebDriver driver)
    {
        this.driver = driver;
        waitUtils = new WaitUtils(driver);
    }

    public void SearchItem(string itemName)
    {
        // Enter item name in search input (clear the "Search store" hint text first)
        IWebElement searchBox = waitUtils.WaitForElementToBeVisible(By.Id("small-searchterms"), WaitUtils.DefaultTimeoutSeconds);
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
        By addToCartLocator = By.XPath("//div[@class='search-results']//input[contains(@class,'product-box-add-to-cart-button')]");
        IWebElement addToCartButton;
        try
        {
            addToCartButton = waitUtils.WaitForElementToBeVisible(addToCartLocator, WaitUtils.DefaultTimeoutSeconds);
        }
        catch (WebDriverTimeoutException timeout)
        {
            string searchPageText = driver.FindElements(By.CssSelector(".search-page .page-body")).FirstOrDefault()?.Text ?? "(no search page)";
            throw new NoSuchElementException($"No Add to cart button in the search results at {driver.Url}. The page showed: {searchPageText}", timeout);
        }
        addToCartButton.Click();
        waitUtils.WaitForElementToBeVisible(By.CssSelector(".bar-notification.success"), WaitUtils.DefaultTimeoutSeconds);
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
        waitUtils.WaitForElementToBeVisible(By.CssSelector(".page-title"), WaitUtils.DefaultTimeoutSeconds);
    }
}

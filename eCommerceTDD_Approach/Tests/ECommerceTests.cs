using eCommerceTDD_Approach;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;


namespace eCommerceTDD_Approach
{
    [TestFixture]
    public class ECommerceTests
    {
        private IWebDriver driver;
        private LoginPage loginPage;
        private SearchPage searchPage;
        private CartPage cartPage;
        private CheckoutPage checkoutPage;

        [SetUp]
        public void SetUp()
        {
            // Initialize WebDriver and open the browser
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();

            // Initialize page objects
            loginPage = new LoginPage(driver);
            searchPage = new SearchPage(driver);
            cartPage = new CartPage(driver);
            checkoutPage = new CheckoutPage(driver);

            // Navigate to the demo e-commerce site
            driver.Navigate().GoToUrl("https://demowebshop.tricentis.com/");
        }

        [Test]
        public void Test_AddToCartAndCheckout()
        {
            // Red: Verify the title of the website
            Assert.AreEqual("Demo Web Shop", driver.Title);

            // Red: Click on login button and enter valid credentials
            loginPage.ClickLoginLink();
            loginPage.EnterUsername("logesh0793.v@gmail.com");
            loginPage.EnterPassword("Test@123");
            loginPage.ClickLoginSubmitButton();

            // Red: Verify that login is successful
            //Assert.IsTrue(loginPage.IsLoginSuccessMessageDisplayed());

            // Red: Search for an item
            searchPage.SearchItem("14.1-inch Laptop");
            searchPage.ClickSearchButton();

            // Red: Add the item to the cart
            searchPage.ClickAddToCartButton();

            // Red: Verify that item is added to the cart
            Assert.IsTrue(searchPage.IsItemAddedToCart("The product has been added to your shopping cart"));

            // Red: Go to the cart page
            searchPage.ClickCartButton();

            // Red: Verify that item is present in the cart
            Assert.IsTrue(cartPage.IsItemPresentInCart("14.1-inch Laptop"));

            // Red: Click on Terms checkbox
            cartPage.ClickTermsCheckbox();

            // Red: Proceed to checkout
            cartPage.ClickCheckoutButton();

            checkoutPage.NewAddress("New Address");

            // Red: Enter shipping details
            checkoutPage.EnterShippingDetails("Logesh", "V", "logesh0793.v@gmail.com", "India", "Chennai", "Tidal Park", "10001", "1234567890");

            // Red: Click continue button
            checkoutPage.ClickBillingAddressContinueButton();

            checkoutPage.ClickShippingAddressContinueButton();

            // Red: Select shipping method
            checkoutPage.SelectShippingMethod("Ground___Shipping.FixedRate");

            // Red: Select payment method
            checkoutPage.SelectPaymentMethod("Payments.CheckMoneyOrder");

            checkoutPage.SelectPaymentInfoMethod();

            // Red: Click place order button
            checkoutPage.ClickPlaceOrderButton();

            // Red: Get the order number
            string orderNumber = checkoutPage.GetOrderNumber();

            // Red: Verify that order is placed successfully
            Assert.IsTrue(orderNumber.Contains("Order"));

            // Green: All test steps passed

            // Refactor: Update the test data, test steps, and assertions as needed
        }

        [TearDown]
        public void TearDown()
        {
            // Close the browser and dispose the driver
            driver.Close();
            driver.Dispose();
        }
    }
}

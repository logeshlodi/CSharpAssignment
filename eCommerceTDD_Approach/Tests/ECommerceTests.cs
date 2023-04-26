using AventStack.ExtentReports;
using eCommerceTDD_Approach;
using NLog;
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
        private BasePage basePage;
        private TestData testData;

        private static Logger logger = LogManager.GetCurrentClassLogger();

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
            basePage = new BasePage(driver);

            // Navigate to the demo e-commerce site
            driver.Navigate().GoToUrl("https://demowebshop.tricentis.com/");

            // Create an object of TestData class
            testData = new TestData("logesh0793.v@gmail.com", "Test@123", "14.1-inch Laptop");

            // Create the Extent Report instance
            Report.InitializeReport();   

        }

        [Test]
        public void Test_AddToCartAndCheckout()
        {

            try
            {
                // Create a test in the Extent Report
                Report.CreateTest("MyTestMethod");

                // Red: Verify the title of the website
                Assert.AreEqual("Demo Web Shop", (driver.Title));

                // Red: Click on login button and enter valid credentials
                loginPage.ClickLoginLink();
                loginPage.EnterUsername(testData.Username);
                loginPage.EnterPassword(testData.Password);
                loginPage.ClickLoginSubmitButton();

                // Red: Verify that login is successful
                //Assert.IsTrue(loginPage.IsLoginSuccessMessageDisplayed());

                // Red: Search for an item
                searchPage.SearchItem(testData.SearchItem);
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
                checkoutPage.SelectShippingMethod("Ground___Shipping.FixedRate1");

                // Red: Select payment method
                checkoutPage.SelectPaymentMethod("Payments.CheckMoneyOrder");

                checkoutPage.SelectPaymentInfoMethod();

                // Red: Click place order button
                checkoutPage.ClickPlaceOrderButton();

                // Red: Get the order number
                string orderNumber = checkoutPage.GetOrderNumber();

                // Red: Verify that order is placed successfully
                Assert.IsTrue(orderNumber.Contains("Order"));

                checkoutPage.ClickReviewOrderInfoLink();

                checkoutPage.ReviewOrderInfo("14.1-inch Laptop");

                // Green: All test steps passed

                // Refactor: Update the test data, test steps, and assertions as needed

                // Log test steps with different statuses
                Report.Log(Status.Info, "Step 1", "Details of step 1");
                Report.Log(Status.Pass, "Step 2", "Details of step 2");
                Report.Log(Status.Fail, "Step 3", "Details of step 3");

                // End the test and flush the report
                Report.FlushReport();
            }
            catch (Exception ex)
            {
                // Capture screenshot
                string screenshotName = $"{TestContext.CurrentContext.Test.Name}_Failure";
                basePage.TakeScreenshot(screenshotName);

                // Load NLog configuration from nlog.config file
                LogManager.LoadConfiguration("nlog.config");

                // Log the exception
                logger.Error($"Test failed: {ex.Message}");

                // Rethrow the exception to mark the test as failed
                throw;
            }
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

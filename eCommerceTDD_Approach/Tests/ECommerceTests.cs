using AventStack.ExtentReports;
using AventStack.ExtentReports.MarkupUtils;
using AventStack.ExtentReports.Reporter;
using eCommerceTDD_Approach;
using NLog;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Configuration;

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

        private ExtentReports _extent;
        private ExtentTest _test;

        private static Logger logger = LogManager.GetCurrentClassLogger();

        [OneTimeSetUp]
        public void SetupReporting()
        {
            var htmlReporter = new ExtentHtmlReporter(@"E:/Udemy-Courses/Selenium C#/Assignment/eCommerceTDD_Approach/Reports/index.html");
            _extent = new ExtentReports();
            _extent.AttachReporter(htmlReporter);
        }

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

        }
        public void SetupTest()
        {
            _test = _extent.CreateTest(TestContext.CurrentContext.Test.Name);
        }

        [Test]
        public void Test_AddToCartAndCheckout()
        {

            try
            {
                _test = _extent.CreateTest("Selenium C# Assignment");
                _test.Log(Status.Info, "Starting test MyFirstTest");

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

                checkoutPage.ClickReviewOrderInfoLink();

                checkoutPage.ReviewOrderInfo("14.1-inch Laptop");

                _test.Log(Status.Pass, "Test MyFirstTest ended");

                // Green: All test steps passed

                // Refactor: Update the test data, test steps, and assertions as needed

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

                _test.Fail(ex.Message, MediaEntityBuilder.CreateScreenCaptureFromPath(GetLastScreenshot()).Build());
                //_test.AddScreenCaptureFromPath(@"C:\Screenshots\MyScreenshot.png");
                _test.AssignCategory("Demo Web Store");
                _test.AssignAuthor("Logesh V");
                _test.Log(Status.Fail, MarkupHelper.CreateLabel("Test Case Failed", ExtentColor.Red));

                // Rethrow the exception to mark the test as failed
                throw;
            }
        }

        private string GetLastScreenshot()
        {
            var directory = new DirectoryInfo(@"E:\Udemy-Courses\Selenium C#\Assignment\eCommerceTDD_Approach\Screenshots");
            var lastFile = directory.GetFiles("*.png").OrderByDescending(f => f.LastWriteTime).FirstOrDefault();
            return lastFile?.FullName ?? string.Empty;
        }

        [TearDown]
        public void TearDown()
        {
            // Close the browser and dispose the driver
            driver.Close();
            driver.Dispose();
        }

    [OneTimeTearDown]
    public void AfterTest()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status;
            var stacktrace = TestContext.CurrentContext.Result.StackTrace;
            var errorMessage = TestContext.CurrentContext.Result.Message;

            Status logstatus;

            switch (status)
            {
                case NUnit.Framework.Interfaces.TestStatus.Failed:
                    logstatus = Status.Fail;
                    _test.Log(logstatus, "Test ended with " + logstatus + " – " + errorMessage);
                    break;
                case NUnit.Framework.Interfaces.TestStatus.Inconclusive:
                    logstatus = Status.Warning;
                    _test.Log(logstatus, "Test ended with " + logstatus);
                    break;
                case NUnit.Framework.Interfaces.TestStatus.Skipped:
                    logstatus = Status.Skip;
                    _test.Log(logstatus, "Test ended with " + logstatus);
                    break;
                default:
                    logstatus = Status.Pass;
                    _test.Log(logstatus, "Test ended with " + logstatus);
                    break;
            }

            _extent.Flush();
        }
    }
}

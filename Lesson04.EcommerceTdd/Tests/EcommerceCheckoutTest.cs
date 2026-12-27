using AventStack.ExtentReports;
using AventStack.ExtentReports.MarkupUtils;
using AventStack.ExtentReports.Reporter;
using NLog;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;

namespace SeleniumCSharp.Lesson04.EcommerceTdd;

/// <summary>
/// End-to-end checkout on the Tricentis Demo Web Shop, written in TDD style
/// (each step was first written as a failing "Red" assertion, then made to pass).
///
/// Main changes from the 2023 version (see docs for the full list):
/// - Settings come from appsettings.json / environment variables (TestSettings), not
///   hardcoded strings; the login is never stored in the code. Without ECOM_Email and
///   ECOM_Password the test registers its own throwaway customer.
/// - The browser comes from WebDriverFactory (Chrome, Firefox or Edge, optional headless).
/// - Reports, screenshots and logs go to the test output folder instead of E:\.
/// - ExtentReports 5: ExtentSparkReporter replaces the removed ExtentHtmlReporter.
/// - The per-test result is written to the report in [TearDown] (it was in
///   [OneTimeTearDown], which only sees the fixture result).
/// </summary>
[TestFixture]
public class EcommerceCheckoutTest
{
    private static readonly Logger logger = LogManager.GetCurrentClassLogger();

    private TestSettings settings = null!;
    private ExtentReports extentReports = null!;

    private IWebDriver? driver;
    private ExtentTest? extentTest;
    private LoginPage loginPage = null!;
    private SearchPage searchPage = null!;
    private CartPage cartPage = null!;
    private CheckoutPage checkoutPage = null!;
    private BasePage basePage = null!;
    private RegisterPage registerPage = null!;
    private TestData testData = null!;
    private bool useExistingAccount;

    [OneTimeSetUp]
    public void SetupReporting()
    {
        settings = TestSettings.Load();

        string reportPath = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Reports", "index.html");
        Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);

        var sparkReporter = new ExtentSparkReporter(reportPath);
        sparkReporter.Config.DocumentTitle = "Demo Web Shop - Selenium C#";
        sparkReporter.Config.ReportName = "Automation Report";

        extentReports = new ExtentReports();
        extentReports.AttachReporter(sparkReporter);
        extentReports.AddSystemInfo("Browser", settings.Browser);
        extentReports.AddSystemInfo("Headless", settings.Headless.ToString());
        extentReports.AddSystemInfo(".NET", Environment.Version.ToString());

        logger.Info("Report will be written to {ReportPath}", reportPath);
    }

    [SetUp]
    public void SetUp()
    {
        extentTest = extentReports.CreateTest(TestContext.CurrentContext.Test.Name);
        extentTest.AssignCategory("Demo Web Store");
        extentTest.AssignAuthor("Logesh V");

        driver = WebDriverFactory.CreateWebDriver(settings.Browser, settings.Headless);

        loginPage = new LoginPage(driver);
        searchPage = new SearchPage(driver);
        cartPage = new CartPage(driver);
        checkoutPage = new CheckoutPage(driver);
        basePage = new BasePage(driver);
        registerPage = new RegisterPage(driver);

        // Use your own account when ECOM_Email and ECOM_Password are set; otherwise the test
        // registers a throwaway account. The password is never written to the code or the repo.
        useExistingAccount = settings.HasCredentials;
        (string email, string password) = useExistingAccount
            ? (settings.Email!, settings.Password!)
            : RegisterPage.NewThrowawayAccount();
        testData = new TestData(email, password, settings.SearchItem);

        driver.Navigate().GoToUrl(settings.BaseUrl);
    }

    [Test]
    public void Test_AddToCartAndCheckout()
    {
        ExtentTest report = extentTest!;
        IWebDriver browser = driver!;

        report.Log(Status.Info, $"Starting checkout for '{testData.SearchItem}'");

        // Red: Verify the title of the website
        Assert.That(browser.Title, Is.EqualTo("Demo Web Shop"));

        if (useExistingAccount)
        {
            // Red: Click on login button and enter valid credentials
            loginPage.ClickLoginLink();
            loginPage.EnterUsername(testData.Username);
            loginPage.EnterPassword(testData.Password);
            loginPage.ClickLoginSubmitButton();
        }
        else
        {
            // Red: Register a new customer (the site signs the new customer in)
            string registrationResult = registerPage.RegisterNewCustomer(testData.Username, testData.Password);
            Assert.That(registrationResult, Does.Contain("Your registration completed"));
            report.Log(Status.Info, $"Registered throwaway customer {testData.Username}");
        }

        // Red: Verify that the customer is signed in
        Assert.That(loginPage.IsLoggedInAs(testData.Username), Is.True);

        // Red: Search for an item
        searchPage.SearchItem(testData.SearchItem);
        searchPage.ClickSearchButton();

        // Red: Add the item to the cart
        searchPage.ClickAddToCartButton();

        // Red: Verify that item is added to the cart
        Assert.That(searchPage.IsItemAddedToCart("The product has been added to your shopping cart"), Is.True);

        // Red: Go to the cart page
        searchPage.ClickCartButton();

        // Red: Verify that item is present in the cart
        Assert.That(cartPage.IsItemPresentInCart(testData.SearchItem), Is.True);

        // Red: Click on Terms checkbox
        cartPage.ClickTermsCheckbox();

        // Red: Proceed to checkout
        cartPage.ClickCheckoutButton();

        checkoutPage.NewAddress("New Address");

        // Red: Enter shipping details (neutral sample data, not a real person)
        checkoutPage.EnterShippingDetails("Test", "User", testData.Username, "India", "Chennai", "Tidel Park", "600113", "9000000000");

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

        // Red: Get the order number and verify that the order is placed
        string orderNumber = checkoutPage.GetOrderNumber();
        Assert.That(orderNumber, Does.Contain("Order"));

        checkoutPage.ClickReviewOrderInfoLink();
        Assert.That(checkoutPage.ReviewOrderInfo(testData.SearchItem), Is.True);

        // Green: all steps passed.
        // Refactor: update the test data, steps and assertions as the site changes.
        report.Log(Status.Pass, $"Order placed: {orderNumber}");
    }

    [TearDown]
    public void TearDown()
    {
        TestContext.ResultAdapter result = TestContext.CurrentContext.Result;

        try
        {
            if (extentTest is not null)
            {
                switch (result.Outcome.Status)
                {
                    case TestStatus.Failed:
                        LogFailure(result);
                        break;
                    case TestStatus.Skipped:
                        extentTest.Log(Status.Skip, result.Message ?? "Skipped");
                        break;
                    case TestStatus.Inconclusive:
                        extentTest.Log(Status.Warning, "Test ended inconclusive");
                        break;
                    default:
                        extentTest.Log(Status.Pass, "Test passed");
                        break;
                }
            }
        }
        finally
        {
            // Quit() closes every window and ends the driver process; Dispose() releases the
            // .NET object (it is safe after Quit). The old code called Close(), which only
            // closes the current window and can leave the driver process running.
            driver?.Quit();
            driver?.Dispose();
            driver = null;
        }
    }

    [OneTimeTearDown]
    public void FlushReport()
    {
        extentReports.Flush();
    }

    private void LogFailure(TestContext.ResultAdapter result)
    {
        logger.Error("Test failed: {Message}", result.Message);

        if (driver is null)
        {
            extentTest!.Fail(result.Message);
            return;
        }

        string screenshotPath = basePage.TakeScreenshot($"{TestContext.CurrentContext.Test.Name}_Failure");
        extentTest!.Fail(result.Message, MediaEntityBuilder.CreateScreenCaptureFromPath(screenshotPath).Build());
        extentTest.Log(Status.Fail, MarkupHelper.CreateLabel("Test Case Failed", ExtentColor.Red));
    }
}

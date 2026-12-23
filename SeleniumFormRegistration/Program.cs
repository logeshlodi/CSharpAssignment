using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace SeleniumFormRegistration;

/// <summary>
/// Assignment 2: fill and submit a registration form with plain Selenium (no test framework).
/// Topics: locators (Id, XPath, CSS), text boxes, radio buttons, check boxes, drop-downs
/// (SelectElement), file upload, explicit waits and JavaScript execution.
/// </summary>
internal static class Program
{
    private static void Main()
    {
        // Selenium Manager (built into Selenium 4.6+) finds or downloads the right ChromeDriver.
        // Set HEADLESS=true to run without a visible window (used in CI).
        var options = new ChromeOptions();
        bool headless = string.Equals(Environment.GetEnvironmentVariable("HEADLESS"), "true", StringComparison.OrdinalIgnoreCase);
        if (headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");
        }
        IWebDriver driver = new ChromeDriver(options);

        // try/finally: the browser is closed even when a step throws.
        try
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            if (!headless)
            {
                driver.Manage().Window.Maximize();
            }
            driver.Navigate().GoToUrl("https://demo.automationtesting.in/Register.html");

            driver.FindElement(By.Id("basicBootstrapForm")).Click();

            driver.FindElement(By.XPath("//input[contains(@placeholder,'First Name')]")).SendKeys("Logesh");
            driver.FindElement(By.XPath("//input[contains(@ng-model,'LastName')]")).SendKeys("V");
            driver.FindElement(By.CssSelector("textarea[ng-model='Adress']")).SendKeys("Chennai");
            driver.FindElement(By.XPath("//input[contains(@type,'email')]")).SendKeys("learner@example.com");
            driver.FindElement(By.CssSelector("input[ng-model='Phone']")).SendKeys("1234567890");
            driver.FindElement(By.CssSelector("input[value='Male']")).Click();
            driver.FindElement(By.CssSelector("input[value='Cricket']")).Click();
            driver.FindElement(By.CssSelector("input[value='Movies']")).Click();

            // File upload: send the file's full path to the <input type="file"> element.
            // Why changed: the old code used an absolute E:\ path from one laptop. The sample
            // file is now copied next to the program, so the path works on any machine.
            // (Resources/file_upload.au3 shows the legacy AutoIt approach for native dialogs.)
            string uploadFile = Path.Combine(AppContext.BaseDirectory, "Resources", "sample-upload.jpg");
            IWebElement uploadInput = wait.Until(d => d.FindElement(By.Id("imagesrc")));
            uploadInput.SendKeys(uploadFile);

            // Drop-downs with SelectElement.
            var countrySelect = new SelectElement(driver.FindElement(By.Id("countries")));
            Console.WriteLine($"Country options available: {countrySelect.Options.Count}");

            new SelectElement(driver.FindElement(By.Id("yearbox"))).SelectByValue("1995");
            new SelectElement(driver.FindElement(By.XPath("//select[@placeholder='Month']"))).SelectByText("June");
            new SelectElement(driver.FindElement(By.Id("daybox"))).SelectByValue("30");

            // Demo-only password for a public practice form.
            driver.FindElement(By.CssSelector("input#firstpassword")).SendKeys("P@ssw0rd");
            driver.FindElement(By.CssSelector("input#secondpassword")).SendKeys("P@ssw0rd");

            // Explicit wait with a lambda (replaces the unmaintained SeleniumExtras ExpectedConditions).
            IWebElement submitButton = wait.Until(d =>
            {
                IWebElement element = d.FindElement(By.Name("signup"));
                return element.Displayed ? element : null;
            })!;

            // JavaScript execution: highlight the element before clicking (useful in demos and videos).
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].style.border='2px solid red'", submitButton);
            submitButton.Click();

            Console.WriteLine("Registration form submitted.");
        }
        finally
        {
            driver.Quit();
        }
    }
}

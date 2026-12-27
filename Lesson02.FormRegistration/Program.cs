using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace SeleniumCSharp.Lesson02.FormRegistration;

/// <summary>
/// Assignment 2: fill and submit a registration form with plain Selenium (no test framework).
/// Topics: locators (Id, XPath, CSS), text boxes, radio buttons, check boxes, drop-downs
/// (SelectElement), an autocomplete field, file upload, explicit waits and JavaScript execution.
///
/// Site change: the 2023 version used demo.automationtesting.in/Register.html. That page no
/// longer has the form (the "basicBootstrapForm" element is gone), so the program now uses the
/// DEMOQA practice form, which covers the same topics and is kept up for automation practice.
/// </summary>
internal static class Program
{
    private const string FormUrl = "https://demoqa.com/automation-practice-form";

    private static int Main()
    {
        // Selenium Manager (built into Selenium 4.6+) finds or downloads the right ChromeDriver.
        // Set HEADLESS=true to run without a visible window (used in CI).
        var options = new ChromeOptions();
        bool headless = string.Equals(Environment.GetEnvironmentVariable("HEADLESS"), "true", StringComparison.OrdinalIgnoreCase);
        if (headless)
        {
            options.AddArgument("--headless=new");
        }
        options.AddArgument("--window-size=1920,1080");
        IWebDriver driver = new ChromeDriver(options);

        // try/finally: the browser is closed even when a step throws.
        try
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            var javaScript = (IJavaScriptExecutor)driver;

            driver.Navigate().GoToUrl(FormUrl);

            // Text boxes: Id, CSS and XPath locators.
            driver.FindElement(By.Id("firstName")).SendKeys("Logesh");
            driver.FindElement(By.CssSelector("input#lastName")).SendKeys("V");
            driver.FindElement(By.XPath("//input[@id='userEmail']")).SendKeys("learner@example.com");
            driver.FindElement(By.Id("userNumber")).SendKeys("9000000000");

            // Radio button and check boxes: the real <input> is hidden behind a styled label,
            // so click the label (what a user clicks).
            ClickWithScroll(driver, By.CssSelector("label[for='gender-radio-1']"));
            ClickWithScroll(driver, By.CssSelector("label[for='hobbies-checkbox-1']"));
            ClickWithScroll(driver, By.CssSelector("label[for='hobbies-checkbox-3']"));

            // Drop-downs with SelectElement: the date picker uses native <select> elements.
            ClickWithScroll(driver, By.Id("dateOfBirthInput"));
            new SelectElement(wait.Until(d => d.FindElement(By.CssSelector(".react-datepicker__year-select")))).SelectByValue("1995");
            new SelectElement(driver.FindElement(By.CssSelector(".react-datepicker__month-select"))).SelectByText("June");
            driver.FindElement(By.CssSelector(".react-datepicker__day--030:not(.react-datepicker__day--outside-month)")).Click();

            // Autocomplete: type, then press Enter to pick the suggestion.
            IWebElement subjectsInput = driver.FindElement(By.Id("subjectsInput"));
            subjectsInput.SendKeys("Computer Science");
            wait.Until(d => d.FindElements(By.CssSelector(".subjects-auto-complete__option")).Count > 0);
            subjectsInput.SendKeys(Keys.Enter);

            // File upload: send the file's full path to the <input type="file"> element.
            // The sample file is copied next to the program, so the path works on any machine.
            // (Resources/file-upload.au3 shows the legacy AutoIt approach for native dialogs.)
            string uploadFilePath = Path.Combine(AppContext.BaseDirectory, "Resources", "sample-upload.jpg");
            driver.FindElement(By.Id("uploadPicture")).SendKeys(uploadFilePath);

            driver.FindElement(By.Id("currentAddress")).SendKeys("Chennai");

            // React drop-downs are not <select> elements: type into them and press Enter.
            IWebElement stateInput = driver.FindElement(By.Id("react-select-3-input"));
            stateInput.SendKeys("NCR");
            stateInput.SendKeys(Keys.Enter);
            IWebElement cityInput = driver.FindElement(By.Id("react-select-4-input"));
            cityInput.SendKeys("Delhi");
            cityInput.SendKeys(Keys.Enter);

            // JavaScript execution: highlight the button before clicking (useful in demos and videos).
            IWebElement submitButton = driver.FindElement(By.Id("submit"));
            javaScript.ExecuteScript("arguments[0].style.border='2px solid red'; arguments[0].scrollIntoView({block: 'center'});", submitButton);
            javaScript.ExecuteScript("arguments[0].click();", submitButton); // ads can cover the button

            // Explicit wait with a lambda (replaces the unmaintained SeleniumExtras ExpectedConditions).
            IWebElement confirmationTitle = wait.Until(d =>
            {
                IWebElement element = d.FindElement(By.Id("example-modal-sizes-title-lg"));
                return element.Displayed ? element : null;
            })!;

            if (!confirmationTitle.Text.Contains("Thanks for submitting the form", StringComparison.OrdinalIgnoreCase))
            {
                Console.Error.WriteLine($"Unexpected confirmation: {confirmationTitle.Text}");
                return 1;
            }

            Console.WriteLine($"Registration form submitted: {confirmationTitle.Text}");
            return 0;
        }
        finally
        {
            driver.Quit();
        }
    }

    private static void ClickWithScroll(IWebDriver driver, By locator)
    {
        IWebElement element = driver.FindElement(locator);
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
        element.Click();
    }
}

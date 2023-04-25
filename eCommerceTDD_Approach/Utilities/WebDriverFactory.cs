using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.IE;

namespace eCommerceTDD_Approach
{
    public class WebDriverFactory
    {
        public static IWebDriver CreateWebDriver(string browserType)
        {
            IWebDriver driver;

            switch (browserType.ToLower())
            {
                case "chrome":
                    // Set Chrome options if needed
                    ChromeOptions chromeOptions = new ChromeOptions();
                    // Add additional options as needed
                    driver = new ChromeDriver(chromeOptions);
                    break;

                case "firefox":
                    // Set Firefox options if needed
                    FirefoxOptions firefoxOptions = new FirefoxOptions();
                    // Add additional options as needed
                    driver = new FirefoxDriver(firefoxOptions);
                    break;

                case "ie":
                    // Set Internet Explorer options if needed
                    InternetExplorerOptions ieOptions = new InternetExplorerOptions();
                    // Add additional options as needed
                    driver = new InternetExplorerDriver(ieOptions);
                    break;

                // Add more cases for other browser types if needed

                default:
                    throw new WebDriverException($"Unsupported browser type: {browserType}");
            }

            // Set timeouts, window size, and other configurations as needed
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            driver.Manage().Window.Maximize();

            return driver;
        }
    }
}

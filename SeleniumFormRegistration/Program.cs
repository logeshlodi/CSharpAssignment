using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System.Diagnostics;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        // Set up ChromeDriver
        IWebDriver driver = new ChromeDriver();
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

        // Maximize the browser window
        driver.Manage().Window.Maximize();

        // Navigate to the registration form URL
        driver.Navigate().GoToUrl("http://demo.automationtesting.in/Register.html");

        // Fill the registration form
        driver.FindElement(By.Id("basicBootstrapForm")).Click();

        driver.FindElement(By.XPath("//input[contains(@placeholder,'First Name')]")).SendKeys("Logesh");
        driver.FindElement(By.XPath("//input[contains(@ng-model,'LastName')]")).SendKeys("V");
        driver.FindElement(By.CssSelector("textarea[ng-model='Adress']")).SendKeys("Chennai");
        driver.FindElement(By.XPath("//input[contains(@type,'email')]")).SendKeys("logesh@example.com");
        driver.FindElement(By.CssSelector("input[ng-model='Phone']")).SendKeys("1234567890");
        driver.FindElement(By.CssSelector("input[value='Male']")).Click();
        driver.FindElement(By.CssSelector("input[value='Cricket']")).Click();
        driver.FindElement(By.CssSelector("input[value='Movies']")).Click();

        string filePath = Path.Combine(Directory.GetCurrentDirectory(), "Photo.jpg");
        //string fileContents = File.ReadAllText(filePath);
        //Console.WriteLine("File Contents: " + fileContents);

        // Upload a photo
        //WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        IWebElement uploadButton = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@id='imagesrc']")));
        uploadButton.SendKeys("E:\\Udemy-Courses\\Selenium C#\\Assignment\\SeleniumFormRegistration\\Resources\\Photo.jpg");

        // Execute the AutoIt script to handle the file upload dialog
        //Process autoItProcess = new Process();
        //autoItProcess.StartInfo.FileName = @"C:\Users\HP\Downloads\file_upload.exe"; // Replace with the path to your compiled AutoIt script
        //autoItProcess.Start();
        //autoItProcess.WaitForExit();

        // Select Country from the dropdown list
        IWebElement countryDropdown = driver.FindElement(By.Id("countries"));
        SelectElement countrySelect = new SelectElement(countryDropdown);
        //countrySelect.SelectByText("United States");

        // Select Date of Birth from the dropdown lists
        IWebElement yearDropdown = driver.FindElement(By.Id("yearbox"));
        SelectElement yearSelect = new SelectElement(yearDropdown);
        yearSelect.SelectByValue("1995");

        IWebElement monthDropdown = driver.FindElement(By.XPath("//select[@placeholder='Month']"));
        SelectElement monthSelect = new SelectElement(monthDropdown);
        monthSelect.SelectByText("June");

        IWebElement dayDropdown = driver.FindElement(By.Id("daybox"));
        SelectElement daySelect = new SelectElement(dayDropdown);
        daySelect.SelectByValue("30");


        driver.FindElement(By.CssSelector("input#firstpassword")).SendKeys("P@ssw0rd");
        driver.FindElement(By.CssSelector("input#secondpassword")).SendKeys("P@ssw0rd");

        // Handle Windows based alert window
        //IAlert alert = wait.Until(ExpectedConditions.AlertIsPresent());
        //alert.Accept();

        // Highlight and click on Submit button
        IWebElement submitBtn = wait.Until(ExpectedConditions.ElementIsVisible(By.Name("signup")));
        IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
        js.ExecuteScript("arguments[0].style.border='2px solid red'", submitBtn);
        submitBtn.Click();
       
        // Close the browser
        driver.Quit();
    }
}

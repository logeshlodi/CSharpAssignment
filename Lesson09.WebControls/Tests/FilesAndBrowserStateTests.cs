using System.Globalization;
using System.Net;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chromium;
using OpenQA.Selenium.Firefox;
using SeleniumCSharp.Lesson09.WebControls.Support;

namespace SeleniumCSharp.Lesson09.WebControls.Tests;

/// <summary>
/// Lesson 9.5: files and what the browser keeps or asks. Upload, download (and check the file), a
/// login form, an HTTP Basic login, cookies, local and session storage, screenshots, broken images
/// and links, a made-up location and the notifications question. Sites: the-internet and Selenium's
/// download page. Only demo logins that the sites print on their own pages are used.
/// </summary>
[TestFixture]
public class FilesAndBrowserStateTests : WebControlsTest
{
    [Test]
    public void UploadAFile()
    {
        string file = Path.Combine(TestContext.CurrentContext.WorkDirectory, "practice-upload.txt");
        File.WriteAllText(file, "A practice file with nothing personal in it.");

        Open("https://the-internet.herokuapp.com/upload");
        // No OS dialog: send the file's path to the <input type="file">
        Driver.FindElement(By.Id("file-upload")).SendKeys(file);
        Driver.FindElement(By.Id("file-submit")).Click();

        Assert.That(Wait(20).Until(d => d.FindElement(By.Id("uploaded-files")))!.Text.Trim(), Is.EqualTo("practice-upload.txt"));
    }

    [Test]
    public void DownloadAFileAndCheckIt()
    {
        string folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Downloads", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        // Each browser takes the download folder in its own way
        RestartWith(options =>
        {
            if (options is ChromiumOptions chromium)
            {
                chromium.AddUserProfilePreference("download.default_directory", folder);
                chromium.AddUserProfilePreference("download.prompt_for_download", false);
            }
            else if (options is FirefoxOptions firefox)
            {
                firefox.SetPreference("browser.download.folderList", 2);
                firefox.SetPreference("browser.download.dir", folder);
                firefox.SetPreference("browser.helperApps.neverAsk.saveToDisk", "text/plain");
            }
        });

        Open("https://www.selenium.dev/selenium/web/downloads/download.html");
        Driver.FindElement(By.LinkText("File 1")).Click();

        string downloaded = Path.Combine(folder, "file_1.txt");
        Assert.That(Wait(20).Until(_ => File.Exists(downloaded) && new FileInfo(downloaded).Length > 0), Is.True);
        Assert.That(File.ReadAllText(downloaded), Is.Not.Empty);
    }

    [Test]
    public void LogInWithAFormAndOut()
    {
        Open("https://the-internet.herokuapp.com/login");
        // The demo login the page itself prints
        Driver.FindElement(By.Id("username")).SendKeys("tomsmith");
        Driver.FindElement(By.Id("password")).SendKeys("SuperSecretPassword!");
        Driver.FindElement(By.CssSelector("button[type='submit']")).Click();

        Assert.That(Wait().Until(d => d.FindElement(By.Id("flash")))!.Text, Does.Contain("You logged into a secure area!"));
        Driver.FindElement(By.LinkText("Logout")).Click();
        Assert.That(Wait().Until(d => d.FindElement(By.Id("flash")))!.Text, Does.Contain("You logged out of the secure area!"));
    }

    [Test]
    public void HttpBasicLogin()
    {
        // The browser's own login box cannot be clicked; put the demo login in the address instead.
        // (Chrome and Edge accept it for the page itself; for every request use Network.AddAuthenticationHandler.)
        Open("https://admin:admin@the-internet.herokuapp.com/basic_auth");
        Assert.That(Driver.FindElement(By.CssSelector(".example p")).Text, Does.Contain("Congratulations! You must have the proper credentials."));
    }

    [Test]
    public void CookiesAddReadDelete()
    {
        Open("https://the-internet.herokuapp.com/");
        ICookieJar cookies = Driver.Manage().Cookies;
        cookies.AddCookie(new Cookie("practice-theme", "dark"));

        Assert.That(cookies.GetCookieNamed("practice-theme")?.Value, Is.EqualTo("dark"));
        Driver.Navigate().Refresh();
        Assert.That(cookies.AllCookies.Select(c => c.Name), Does.Contain("practice-theme"));

        cookies.DeleteCookieNamed("practice-theme");
        Assert.That(cookies.GetCookieNamed("practice-theme"), Is.Null);
        cookies.DeleteAllCookies();
        Assert.That(cookies.AllCookies, Is.Empty);
    }

    [Test]
    public void LocalAndSessionStorage()
    {
        Open("https://the-internet.herokuapp.com/");
        Js("localStorage.setItem('practice-theme', 'dark'); sessionStorage.setItem('practice-step', '2');");
        Driver.Navigate().Refresh();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Js("return localStorage.getItem('practice-theme');"), Is.EqualTo("dark"));
            Assert.That(Js("return sessionStorage.getItem('practice-step');"), Is.EqualTo("2"));
        }

        // A new tab: local storage is shared by the site's tabs, session storage is not
        Driver.SwitchTo().NewWindow(WindowType.Tab);
        Open("https://the-internet.herokuapp.com/");
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Js("return localStorage.getItem('practice-theme');"), Is.EqualTo("dark"));
            Assert.That(Js("return sessionStorage.getItem('practice-step');"), Is.Null);
        }
    }

    [Test]
    public void ScreenshotsOfTheWindowAndOfOneElement()
    {
        Open("https://the-internet.herokuapp.com/tables");
        string folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Screenshots");
        Directory.CreateDirectory(folder);

        string page = Path.Combine(folder, "tables-page.png");
        ((ITakesScreenshot)Driver).GetScreenshot().SaveAsFile(page);
        string table = Path.Combine(folder, "tables-table1.png");
        ((ITakesScreenshot)Driver.FindElement(By.Id("table1"))).GetScreenshot().SaveAsFile(table);

        byte[] pngSignature = [0x89, 0x50, 0x4E, 0x47];
        using (Assert.EnterMultipleScope())
        {
            Assert.That(File.ReadAllBytes(page).Take(4), Is.EqualTo(pngSignature));
            Assert.That(File.ReadAllBytes(table).Take(4), Is.EqualTo(pngSignature));
            Assert.That(new FileInfo(table).Length, Is.LessThan(new FileInfo(page).Length), "one element is smaller than the window");
        }
        TestContext.AddTestAttachment(table, "Screenshot of one table");
    }

    [Test]
    public async Task BrokenImagesAndLinks()
    {
        Open("https://the-internet.herokuapp.com/broken_images");
        var broken = new List<string>();
        foreach (IWebElement image in Driver.FindElements(By.CssSelector(".example img")))
        {
            bool drawn = Js("return arguments[0].complete && arguments[0].naturalWidth > 0;", image) is true;
            if (!drawn)
            {
                broken.Add(image.GetDomProperty("src") ?? "");
            }
        }
        Assert.That(broken, Has.Count.EqualTo(2), "two of the three pictures are broken");

        // Selenium cannot see status codes: ask with HttpClient, without following redirects
        Open("https://the-internet.herokuapp.com/status_codes");
        using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(30) };
        var codes = new List<int>();
        foreach (IWebElement link in Driver.FindElements(By.CssSelector(".example ul li a")))
        {
            using HttpResponseMessage response = await http.GetAsync(new Uri(link.GetDomProperty("href") ?? ""));
            codes.Add((int)response.StatusCode);
        }
        Assert.That(codes, Is.EqualTo(new[] { (int)HttpStatusCode.OK, 301, 404, 500 }));
    }

    [Test]
    public void PretendToBeSomewhereElse()
    {
        Assume.That(Driver, Is.InstanceOf<ChromiumDriver>(), "the location is set through the DevTools protocol of Chrome and Edge");
        var chromium = (ChromiumDriver)Driver;
        chromium.ExecuteCdpCommand("Browser.grantPermissions", new Dictionary<string, object>
        {
            ["origin"] = "https://the-internet.herokuapp.com",
            ["permissions"] = new[] { "geolocation" },
        });
        chromium.ExecuteCdpCommand("Emulation.setGeolocationOverride", new Dictionary<string, object>
        {
            ["latitude"] = 13.0827,
            ["longitude"] = 80.2707,
            ["accuracy"] = 100,
        });

        Open("https://the-internet.herokuapp.com/geolocation");
        Driver.FindElement(By.XPath("//button[normalize-space()='Where am I?']")).Click();
        double latitude = double.Parse(Wait(15).Until(d => d.FindElement(By.Id("lat-value")))!.Text, CultureInfo.InvariantCulture);
        double longitude = double.Parse(Driver.FindElement(By.Id("long-value")).Text, CultureInfo.InvariantCulture);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(latitude, Is.EqualTo(13.0827).Within(0.0001));
            Assert.That(longitude, Is.EqualTo(80.2707).Within(0.0001));
        }
    }

    [TestCase(true, "granted")]
    [TestCase(false, "denied")]
    public void AnswerTheNotificationsQuestionBeforeItIsAsked(bool allow, string expected)
    {
        RestartWith(options =>
        {
            if (options is ChromiumOptions chromium)
            {
                // 1 allows, 2 blocks: the setting behind chrome://settings/content/notifications
                chromium.AddUserProfilePreference("profile.default_content_setting_values.notifications", allow ? 1 : 2);
            }
            else if (options is FirefoxOptions firefox)
            {
                firefox.SetPreference("permissions.default.desktop-notification", allow ? 1 : 2);
            }
        });

        Open("https://the-internet.herokuapp.com/");
        Assert.That(Js("return Notification.permission;"), Is.EqualTo(expected));
    }
}

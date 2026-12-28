using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace SeleniumCSharp.Lesson10.XunitWebControls;

/// <summary>
/// Lesson 10: the same kind of tests as lesson 9, written with xUnit instead of NUnit, so the two can
/// be compared. [Fact] is NUnit's [Test]; [Theory] with [InlineData] is [TestCase]; the constructor is
/// [SetUp]; IClassFixture shares one browser; ITestOutputHelper writes to the test's output.
/// Each test opens its own page, so the shared browser carries nothing from one test to the next
/// except cookies, which the constructor clears. Site: the-internet (Sauce Labs' practice site).
/// </summary>
public sealed class WebControlsXunitTests : IClassFixture<BrowserFixture>
{
    private readonly IWebDriver driver;
    private readonly ITestOutputHelper output;

    public WebControlsXunitTests(BrowserFixture browser, ITestOutputHelper output)
    {
        driver = browser.Driver;
        this.output = output;
        driver.Manage().Cookies.DeleteAllCookies();
    }

    private WebDriverWait Wait => new(driver, TimeSpan.FromSeconds(15));

    [Theory]
    [InlineData("Option 1", "1")]
    [InlineData("Option 2", "2")]
    public void ADropDownOptionAndItsValue(string text, string value)
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/dropdown");
        var dropDown = new SelectElement(driver.FindElement(By.Id("dropdown")));

        dropDown.SelectByText(text);

        Assert.Equal(value, dropDown.SelectedOption.GetDomProperty("value"));
        output.WriteLine($"Chose '{text}', value {value}");
    }

    [Fact]
    public void CheckBoxesToggleWhenClicked()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/checkboxes");
        var boxes = driver.FindElements(By.CssSelector("#checkboxes input"));
        bool[] before = boxes.Select(b => b.Selected).ToArray();

        foreach (IWebElement box in boxes)
        {
            box.Click();
        }

        Assert.Equal(before.Select(selected => !selected), boxes.Select(b => b.Selected));
    }

    [Theory]
    [InlineData("Click for JS Alert", true, "You successfully clicked an alert")]
    [InlineData("Click for JS Confirm", true, "You clicked: Ok")]
    [InlineData("Click for JS Confirm", false, "You clicked: Cancel")]
    public void AlertsAndConfirms(string button, bool accept, string expected)
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/javascript_alerts");
        driver.FindElement(By.XPath($"//button[.='{button}']")).Click();
        IAlert alert = Wait.Until(d =>
        {
            try
            {
                return d.SwitchTo().Alert();
            }
            catch (NoAlertPresentException)
            {
                return null;
            }
        })!;
        output.WriteLine($"The alert says: {alert.Text}");

        if (accept)
        {
            alert.Accept();
        }
        else
        {
            alert.Dismiss();
        }

        Assert.Equal(expected, driver.FindElement(By.Id("result")).Text);
    }

    [Fact]
    public void HoverShowsACaption()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/hovers");
        IWebElement figure = driver.FindElement(By.CssSelector(".figure"));
        IWebElement caption = figure.FindElement(By.CssSelector(".figcaption"));
        Assert.False(caption.Displayed);

        new Actions(driver).MoveToElement(figure).Perform();

        Assert.True(Wait.Until(_ => caption.Displayed));
        Assert.Contains("name: user1", caption.Text, StringComparison.Ordinal);
    }

    [Fact]
    public void WaitForContentThatIsRenderedLater()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/dynamic_loading/2");
        driver.FindElement(By.CssSelector("#start button")).Click();

        // On this page the text does not exist until it loads, so wait for the element itself
        IWebElement finish = Wait.Until(d => d.FindElement(By.CssSelector("#finish h4")))!;

        Assert.Equal("Hello World!", finish.Text);
    }
}

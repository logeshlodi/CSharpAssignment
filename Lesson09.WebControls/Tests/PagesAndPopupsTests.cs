using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using SeleniumCSharp.Lesson09.WebControls.Support;

namespace SeleniumCSharp.Lesson09.WebControls.Tests;

/// <summary>
/// Lesson 9.2: things that open over or inside the page. JavaScript alerts, confirms and prompts,
/// nested frames, a form field inside a frame, a new window, Shadow DOM, a modal window and a tooltip.
/// Sites: the-internet, Selenium's own test pages and jQuery UI's demos.
/// </summary>
[TestFixture]
public class PagesAndPopupsTests : WebControlsTest
{
    private IAlert WaitForAlert() => Wait().Until(d =>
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

    [TestCase("Click for JS Alert", true, null, "You successfully clicked an alert")]
    [TestCase("Click for JS Confirm", false, null, "You clicked: Cancel")]
    [TestCase("Click for JS Prompt", true, "Practice", "You entered: Practice")]
    public void AlertsConfirmsAndPrompts(string button, bool accept, string? typed, string expected)
    {
        Open("https://the-internet.herokuapp.com/javascript_alerts");
        Driver.FindElement(By.XPath($"//button[.='{button}']")).Click();
        IAlert alert = WaitForAlert();
        if (typed is not null)
        {
            alert.SendKeys(typed);
        }
        if (accept)
        {
            alert.Accept();
        }
        else
        {
            alert.Dismiss();
        }
        Assert.That(Driver.FindElement(By.Id("result")).Text, Is.EqualTo(expected));
    }

    [Test]
    public void NestedFrames()
    {
        Open("https://the-internet.herokuapp.com/nested_frames");
        Driver.SwitchTo().Frame("frame-top").SwitchTo().Frame("frame-middle");
        Assert.That(Driver.FindElement(By.Id("content")).Text, Is.EqualTo("MIDDLE"));

        Driver.SwitchTo().ParentFrame().SwitchTo().Frame("frame-left");
        Assert.That(Driver.FindElement(By.TagName("body")).Text.Trim(), Is.EqualTo("LEFT"));

        Driver.SwitchTo().DefaultContent().SwitchTo().Frame("frame-bottom");
        Assert.That(Driver.FindElement(By.TagName("body")).Text.Trim(), Is.EqualTo("BOTTOM"));
    }

    [Test]
    public void NewWindow()
    {
        Open("https://the-internet.herokuapp.com/windows");
        string first = Driver.CurrentWindowHandle;
        Driver.FindElement(By.LinkText("Click Here")).Click();
        Wait().Until(d => d.WindowHandles.Count == 2);

        string second = Driver.WindowHandles.Single(handle => handle != first);
        Driver.SwitchTo().Window(second);
        Wait().Until(d => d.Title == "New Window");
        Assert.That(Driver.FindElement(By.TagName("h3")).Text, Is.EqualTo("New Window"));

        Driver.Close();
        Driver.SwitchTo().Window(first);
        Assert.That(Driver.FindElement(By.TagName("h3")).Text, Is.EqualTo("Opening a new window"));

        // Selenium 4 opens a tab itself
        Driver.SwitchTo().NewWindow(WindowType.Tab);
        Assert.That(Driver.WindowHandles, Has.Count.EqualTo(2));
    }

    [Test]
    public void ShadowDom()
    {
        Open("https://www.selenium.dev/selenium/web/shadowRootPage.html");
        IWebElement host = Driver.FindElement(By.CssSelector("custom-checkbox-element"));
        ISearchContext shadowRoot = host.GetShadowRoot();
        IWebElement box = shadowRoot.FindElement(By.CssSelector("input[type='checkbox']"));

        box.Click();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(box.Selected, Is.True);
            // A normal search of the page cannot see inside the shadow root, so it finds no ticked box.
            // (Dec 2026: the old check looked for a light-DOM twin, which CI could not find on the live page.)
            Assert.That(Driver.FindElements(By.CssSelector("custom-checkbox-element input:checked")), Is.Empty);
        }
    }

    [Test]
    public void ModalWindow()
    {
        Open("https://the-internet.herokuapp.com/entry_ad");
        IWebElement modal = Driver.FindElement(By.Id("modal"));
        Wait().Until(_ => modal.Displayed);
        Assert.That(modal.FindElement(By.CssSelector(".modal-title")).Text, Does.Contain("this is a modal window").IgnoreCase);

        modal.FindElement(By.CssSelector(".modal-footer p")).Click();
        Assert.That(Wait().Until(_ => !modal.Displayed), Is.True);
    }

    [Test]
    public void TooltipAndAFieldInsideAFrame()
    {
        // jQuery UI shows each demo inside an iframe: switch to it first
        Open("https://jqueryui.com/tooltip/");
        Driver.SwitchTo().Frame(Driver.FindElement(By.CssSelector("iframe.demo-frame")));
        IWebElement age = Driver.FindElement(By.Id("age"));
        age.SendKeys("30");
        new Actions(Driver).MoveToElement(age).Perform();

        IWebElement tip = Wait().Until(d => d.FindElement(By.CssSelector(".ui-tooltip-content")))!;
        Assert.That(tip.Text, Is.EqualTo("We ask for your age only for statistical purposes."));
        Assert.That(age.GetDomProperty("value"), Is.EqualTo("30"));
        Driver.SwitchTo().DefaultContent();
    }
}

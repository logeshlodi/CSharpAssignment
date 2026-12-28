using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using SeleniumCSharp.Lesson09.WebControls.Support;

namespace SeleniumCSharp.Lesson09.WebControls.Tests;

/// <summary>
/// Lesson 9.3: the mouse, the keyboard and scrolling with the Actions class. Double-click,
/// right-click, hover, drag and drop, special keys, a shortcut, a held key, and a page that loads
/// more as you scroll. Lesson 3 has more drag and drop and hover. Sites: Selenium's mouse page and the-internet.
/// </summary>
[TestFixture]
public class MouseKeyboardAndScrollTests : WebControlsTest
{
    [Test]
    public void DoubleClickRightClickHoverAndDragAndDrop()
    {
        Open("https://www.selenium.dev/selenium/web/mouse_interaction.html");
        var actions = new Actions(Driver);
        IWebElement clickable = Driver.FindElement(By.Id("clickable"));

        actions.DoubleClick(clickable).Perform();
        Assert.That(Wait().Until(d => d.FindElement(By.Id("click-status")).Text == "double-clicked"), Is.True);

        actions.ContextClick(clickable).Perform();
        Assert.That(Wait().Until(d => d.FindElement(By.Id("click-status")).Text == "context-clicked"), Is.True);

        actions.MoveToElement(Driver.FindElement(By.Id("hover"))).Perform();
        Assert.That(Wait().Until(d => d.FindElement(By.Id("move-status")).Text == "hovered"), Is.True);

        actions.DragAndDrop(Driver.FindElement(By.Id("draggable")), Driver.FindElement(By.Id("droppable"))).Perform();
        Assert.That(Wait().Until(d => d.FindElement(By.Id("drop-status")).Text == "dropped"), Is.True);
    }

    [Test]
    public void RightClickOpensTheSitesAlert()
    {
        Open("https://the-internet.herokuapp.com/context_menu");
        new Actions(Driver).ContextClick(Driver.FindElement(By.Id("hot-spot"))).Perform();
        IAlert alert = Wait().Until(d =>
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
        Assert.That(alert.Text, Is.EqualTo("You selected a context menu"));
        alert.Accept();
    }

    [TestCase("Escape", "ESCAPE")]
    [TestCase("Space", "SPACE")]
    [TestCase("ArrowLeft", "LEFT")]
    [TestCase("q", "Q")]
    public void SpecialKeys(string key, string named)
    {
        Open("https://the-internet.herokuapp.com/key_presses");
        string toSend = key switch
        {
            "Escape" => Keys.Escape,
            "Space" => Keys.Space,
            "ArrowLeft" => Keys.ArrowLeft,
            _ => key,
        };
        Driver.FindElement(By.Id("target")).SendKeys(toSend);
        Assert.That(Wait().Until(d => d.FindElement(By.Id("result")).Text == "You entered: " + named), Is.True);
    }

    [Test]
    public void ShortcutAndAHeldKey()
    {
        Open("https://the-internet.herokuapp.com/key_presses");
        IWebElement field = Driver.FindElement(By.Id("target"));
        field.SendKeys("some old text");

        // Control stays pressed for the rest of this SendKeys, so this is Control+A, then "new" replaces the text
        field.SendKeys(Keys.Control + "a");
        field.SendKeys("new");
        Assert.That(field.GetDomProperty("value"), Is.EqualTo("new"));

        new Actions(Driver).Click(field).KeyDown(Keys.Shift).SendKeys("abc").KeyUp(Keys.Shift).SendKeys("d").Perform();
        Assert.That(field.GetDomProperty("value"), Is.EqualTo("newABCd"));
    }

    [Test]
    public void InfiniteScroll()
    {
        Open("https://the-internet.herokuapp.com/infinite_scroll");
        By blocks = By.CssSelector(".jscroll-added");
        Wait().Until(d => d.FindElements(blocks).Count > 0);
        int start = Driver.FindElements(blocks).Count;

        for (int round = 0; round < 3; round++)
        {
            int before = Driver.FindElements(blocks).Count;
            // Scroll again on every check: a scroll that lands while the previous block is still
            // loading is ignored by the page, and CI then waited forever (Dec 2026).
            Wait(15).Until(d =>
            {
                Js("window.scrollTo(0, document.body.scrollHeight);");
                return d.FindElements(blocks).Count > before;
            });
        }

        // The Actions wheel, Selenium 4's way to scroll without JavaScript
        int beforeWheel = Driver.FindElements(blocks).Count;
        Wait(15).Until(d =>
        {
            new Actions(Driver).ScrollByAmount(0, 5000).Perform();
            return d.FindElements(blocks).Count > beforeWheel;
        });

        Assert.That(Driver.FindElements(blocks), Has.Count.GreaterThanOrEqualTo(start + 4));
    }

    [Test]
    public void ScrollToAnElement()
    {
        Open("https://the-internet.herokuapp.com/large");
        IWebElement lastCell = Driver.FindElement(By.CssSelector("#large-table tbody tr:last-child td:last-child"));
        new Actions(Driver).ScrollToElement(lastCell).Perform();

        long scrolled = Convert.ToInt64(Js("return Math.round(window.scrollY);"), System.Globalization.CultureInfo.InvariantCulture);
        Assert.That(scrolled, Is.GreaterThan(0), "the window scrolled down to the last row");
    }
}

using System.Globalization;
using System.Text.RegularExpressions;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumCSharp.Lesson09.WebControls.Support;

namespace SeleniumCSharp.Lesson09.WebControls.Tests;

/// <summary>
/// Lesson 9.4: tables (sorting, a table in pages), a date picker, and waiting for things that appear,
/// change or go away. Sites: the-internet, DataTables' own demo and jQuery UI's date picker.
/// </summary>
[TestFixture]
public partial class TablesDatesAndWaitsTests : WebControlsTest
{
    [GeneratedRegex(@"Showing (\d+) to (\d+) of (\d+) entries")]
    private static partial Regex TableInfo();

    [Test]
    public void SortATableByClickingItsHeader()
    {
        Open("https://the-internet.herokuapp.com/tables");
        List<string> LastNames() => Driver.FindElements(By.CssSelector("#table2 tbody td.last-name")).Select(c => c.Text).ToList();
        List<string> original = LastNames();

        Driver.FindElement(By.CssSelector("#table2 thead .last-name")).Click();
        var ascending = original.OrderBy(n => n, StringComparer.Ordinal).ToList();
        Assert.That(Wait().Until(_ => LastNames().SequenceEqual(ascending)), Is.True, "A to Z after one click");

        Driver.FindElement(By.CssSelector("#table2 thead .last-name")).Click();
        var descending = original.OrderByDescending(n => n, StringComparer.Ordinal).ToList();
        Assert.That(Wait().Until(_ => LastNames().SequenceEqual(descending)), Is.True, "Z to A after a second click");
    }

    [Test]
    public void ReadEveryPageOfATableInPages()
    {
        Open("https://datatables.net/examples/core/basic_init/zero_configuration.html");
        By info = By.Id("example_info");
        Wait(15).Until(d => TableInfo().IsMatch(d.FindElement(info).Text));
        int total = int.Parse(TableInfo().Match(Driver.FindElement(info).Text).Groups[3].Value, CultureInfo.InvariantCulture);

        var names = new List<string>();
        while (true)
        {
            names.AddRange(Driver.FindElements(By.CssSelector("#example tbody tr td:first-child")).Select(c => c.Text));
            IWebElement next = Driver.FindElement(By.CssSelector("button.dt-paging-button.next"));
            if ((next.GetDomAttribute("class") ?? "").Contains("disabled", StringComparison.Ordinal))
            {
                break;
            }
            string before = Driver.FindElement(info).Text;
            ClickInView(next);
            Wait().Until(d => d.FindElement(info).Text != before);
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(names, Has.Count.EqualTo(total), "the pages add up to the total the table shows");
            Assert.That(names, Is.Unique);
        }

        // Back to page 1 first: DataTables keeps the current page when the size changes, so on the
        // last page "25 per page" would show 51 to 57 (CI caught this, Dec 2026).
        string last = Driver.FindElement(info).Text;
        ClickInView(Driver.FindElements(By.CssSelector("button.dt-paging-button")).First(b => b.Text.Trim() == "1"));
        Wait().Until(d => d.FindElement(info).Text != last);

        // The page size is a real <select>
        new SelectElement(Driver.FindElement(By.CssSelector("select.dt-input"))).SelectByValue("25");
        Wait().Until(d => d.FindElement(info).Text.StartsWith("Showing 1 to 25 ", StringComparison.Ordinal));
        Assert.That(Driver.FindElements(By.CssSelector("#example tbody tr")), Has.Count.EqualTo(25));
    }

    [Test]
    public void DatePickerInAFrame()
    {
        DateTime wanted = DateTime.Today.AddMonths(1);
        wanted = new DateTime(wanted.Year, wanted.Month, 15, 0, 0, 0, DateTimeKind.Local);

        Open("https://jqueryui.com/datepicker/");
        // jqueryui.com now and then serves the page without its demo frame (seen once on CI, Dec 2026),
        // so reload until the frame is there instead of failing at once.
        IWebElement frame = Wait(30).Until(d => d.FindElements(By.CssSelector("iframe.demo-frame")).FirstOrDefault() ?? Reloaded())!;
        Driver.SwitchTo().Frame(frame);
        Driver.FindElement(By.Id("datepicker")).Click();
        Wait().Until(d => d.FindElement(By.Id("ui-datepicker-div")).Displayed);
        Driver.FindElement(By.CssSelector(".ui-datepicker-next")).Click();

        string title = Driver.FindElement(By.CssSelector(".ui-datepicker-title")).Text;
        Assert.That(title, Is.EqualTo(wanted.ToString("MMMM yyyy", CultureInfo.InvariantCulture)));
        Driver.FindElement(By.XPath("//table[contains(@class,'ui-datepicker-calendar')]//a[normalize-space()='15']")).Click();

        Assert.That(Driver.FindElement(By.Id("datepicker")).GetDomProperty("value"),
            Is.EqualTo(wanted.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture)));
    }

    [Test]
    public void WaitForContentThatLoadsLater()
    {
        Open("https://the-internet.herokuapp.com/dynamic_loading/1");
        Driver.FindElement(By.CssSelector("#start button")).Click();
        IWebElement finish = Driver.FindElement(By.Id("finish"));
        Assert.That(Wait(15).Until(_ => finish.Displayed), Is.True);
        Assert.That(finish.Text, Is.EqualTo("Hello World!"));
    }

    [Test]
    public void WaitForAnElementToGoAwayAndAFieldToBeEnabled()
    {
        Open("https://the-internet.herokuapp.com/dynamic_controls");
        Driver.FindElement(By.XPath("//form[@id='checkbox-example']//button")).Click();
        Assert.That(Wait(15).Until(d => d.FindElements(By.Id("checkbox")).Count == 0), Is.True, "the check box is gone");
        Assert.That(Driver.FindElement(By.Id("message")).Text, Is.EqualTo("It's gone!"));

        IWebElement field = Driver.FindElement(By.CssSelector("#input-example input"));
        Assert.That(field.Enabled, Is.False);
        Driver.FindElement(By.XPath("//form[@id='input-example']//button")).Click();
        Wait(15).Until(_ => field.Enabled);
        field.SendKeys("now enabled");
        Assert.That(field.GetDomProperty("value"), Is.EqualTo("now enabled"));
    }

    [Test]
    public void AnElementThatIsThereOnlySometimes()
    {
        // FindElements returns an empty list instead of throwing, so it suits elements that may be missing
        Open("https://the-internet.herokuapp.com/disappearing_elements");
        var menu = Driver.FindElements(By.CssSelector("ul li a")).Select(a => a.Text).ToList();
        int gallery = Driver.FindElements(By.LinkText("Gallery")).Count;

        Assert.That(menu, Is.SupersetOf(new[] { "Home", "About", "Contact Us", "Portfolio" }));
        Assert.That(gallery, Is.InRange(0, 1));
    }

    private IWebElement? Reloaded()
    {
        Driver.Navigate().Refresh();
        return null;
    }
}

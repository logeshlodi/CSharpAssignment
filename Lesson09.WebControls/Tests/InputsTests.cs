using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumCSharp.Lesson09.WebControls.Support;

namespace SeleniumCSharp.Lesson09.WebControls.Tests;

/// <summary>
/// Lesson 9.1: the controls of a form. Text fields, a password field, a text area, read-only and
/// disabled fields, buttons, links, drop-downs (a real select, a multi-select and a React one),
/// check boxes, radio buttons and a slider. Sites: Selenium's own web form, the-internet and demoqa.
/// </summary>
[TestFixture]
public class InputsTests : WebControlsTest
{
    [Test]
    public void TextFieldsPasswordAndTextArea()
    {
        Open("https://www.selenium.dev/selenium/web/web-form.html");
        IWebElement text = Driver.FindElement(By.Id("my-text-id"));
        IWebElement password = Driver.FindElement(By.Name("my-password"));
        IWebElement area = Driver.FindElement(By.Name("my-textarea"));

        text.SendKeys("Practice learner");
        password.SendKeys("practice-only");
        // Keys.Enter in a text area is a new line, not a submit
        area.SendKeys("First line" + Keys.Enter + "Second line");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text.GetDomProperty("value"), Is.EqualTo("Practice learner"));
            Assert.That(password.GetDomAttribute("type"), Is.EqualTo("password"), "the browser hides what is typed");
            Assert.That(area.GetDomProperty("value"), Is.EqualTo("First line\nSecond line"));
            Assert.That(Driver.FindElement(By.Name("my-disabled")).Enabled, Is.False);
            Assert.That(Driver.FindElement(By.Name("my-readonly")).GetDomAttribute("readonly"), Is.Not.Null);
        }

        text.Clear();
        Assert.That(text.GetDomProperty("value"), Is.Empty);

        Driver.FindElement(By.CssSelector("button[type='submit']")).Click();
        Assert.That(Wait().Until(d => d.FindElement(By.Id("message")))!.Text, Is.EqualTo("Received!"));
    }

    [Test]
    public void ButtonsAddAndRemoveElements()
    {
        Open("https://the-internet.herokuapp.com/add_remove_elements/");
        IWebElement add = Driver.FindElement(By.XPath("//button[normalize-space()='Add Element']"));
        for (int i = 0; i < 3; i++)
        {
            add.Click();
        }
        By deleteButtons = By.CssSelector("#elements button");
        Assert.That(Driver.FindElements(deleteButtons), Has.Count.EqualTo(3));

        Driver.FindElements(deleteButtons)[0].Click();
        Assert.That(Driver.FindElements(deleteButtons), Has.Count.EqualTo(2));
    }

    [Test]
    public void LinksByTextAndPartialText()
    {
        Open("https://the-internet.herokuapp.com/status_codes");
        Driver.FindElement(By.LinkText("404")).Click();
        Assert.That(Driver.Url, Does.EndWith("/status_codes/404"));
        Assert.That(Driver.FindElement(By.CssSelector(".example p")).Text, Does.Contain("This page returned a 404 status code."));

        Driver.Navigate().Back();
        // Partial link text: any link whose text contains "50" (only the 500 link does)
        Driver.FindElement(By.PartialLinkText("50")).Click();
        Assert.That(Driver.Url, Does.EndWith("/status_codes/500"));
    }

    [Test]
    public void SelectDropDownSingleAndMultiple()
    {
        Open("https://the-internet.herokuapp.com/dropdown");
        var dropDown = new SelectElement(Driver.FindElement(By.Id("dropdown")));
        dropDown.SelectByText("Option 2");
        Assert.That(dropDown.SelectedOption.Text, Is.EqualTo("Option 2"));
        dropDown.SelectByValue("1");
        Assert.That(dropDown.SelectedOption.Text, Is.EqualTo("Option 1"));
        Assert.That(dropDown.Options.Select(o => o.Text), Is.EqualTo(new[] { "Please select an option", "Option 1", "Option 2" }));

        Open("https://www.selenium.dev/selenium/web/formPage.html");
        var multi = new SelectElement(Driver.FindElement(By.Id("multi")));
        Assert.That(multi.IsMultiple, Is.True);
        multi.DeselectAll();
        multi.SelectByText("Ham");
        multi.SelectByValue("onion gravy");
        Assert.That(multi.AllSelectedOptions.Select(o => o.Text), Is.EqualTo(new[] { "Ham", "Onion gravy" }));
    }

    [Test]
    public void ReactSelectDropDown()
    {
        // react-select is not a <select>: type, wait for the option, press Enter
        Open("https://demoqa.com/select-menu");
        IWebElement single = Wait(15).Until(d => d.FindElement(By.Id("react-select-2-input")))!;
        Js("arguments[0].scrollIntoView({block: 'center'});", single);
        single.SendKeys("A root");
        Wait().Until(d => d.FindElement(By.XPath("//div[starts-with(@id,'react-select-2-option')][.='A root option']")).Displayed);
        single.SendKeys(Keys.Enter);
        Assert.That(Driver.FindElement(By.CssSelector("#withOptGroup [class*='singleValue']")).Text, Is.EqualTo("A root option"));

        IWebElement multi = Driver.FindElement(By.Id("react-select-4-input"));
        foreach (string colour in new[] { "Blue", "Red" })
        {
            multi.SendKeys(colour);
            Wait().Until(d => d.FindElement(By.XPath($"//div[starts-with(@id,'react-select-4-option')][.='{colour}']")).Displayed);
            multi.SendKeys(Keys.Enter);
        }
        var chips = Driver.FindElements(By.CssSelector("[class*='multiValue'] > div:first-child")).Select(c => c.Text);
        Assert.That(chips, Is.EqualTo(new[] { "Blue", "Red" }));
    }

    [Test]
    public void CheckBoxesAndRadioButtons()
    {
        Open("https://the-internet.herokuapp.com/checkboxes");
        var boxes = Driver.FindElements(By.CssSelector("#checkboxes input[type='checkbox']"));
        Assert.That(boxes.Select(b => b.Selected), Is.EqualTo(new[] { false, true }));
        foreach (IWebElement box in boxes)
        {
            box.Click(); // Click toggles, so read the state first in real tests
        }
        Assert.That(boxes.Select(b => b.Selected), Is.EqualTo(new[] { true, false }));

        Open("https://www.selenium.dev/selenium/web/web-form.html");
        IWebElement first = Driver.FindElement(By.Id("my-radio-1"));
        IWebElement second = Driver.FindElement(By.Id("my-radio-2"));
        second.Click();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(second.Selected, Is.True);
            Assert.That(first.Selected, Is.False, "radio buttons of one group: choosing one clears the other");
        }
    }

    [Test]
    public void Slider()
    {
        Open("https://the-internet.herokuapp.com/horizontal_slider");
        IWebElement slider = Driver.FindElement(By.CssSelector("input[type='range']"));
        By shown = By.Id("range");

        slider.SendKeys(Keys.Home);
        slider.SendKeys(Keys.ArrowRight + Keys.ArrowRight + Keys.ArrowRight);
        Assert.That(Wait().Until(d => d.FindElement(shown).Text == "1.5"), Is.True, "three steps of 0.5");

        // Drag: press in the middle (2.5) and move half the width to the right (5)
        new Actions(Driver).ClickAndHold(slider).MoveByOffset(slider.Size.Width / 2, 0).Release().Perform();
        Assert.That(Wait().Until(d => d.FindElement(shown).Text == "5"), Is.True);
    }
}

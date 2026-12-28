using System.Text.RegularExpressions;
using NUnit.Framework;

namespace SeleniumCSharp.Lesson05.CSharpBasics;

/// <summary>
/// Lesson 5.5: delegates, events and regular expressions. A delegate is a method kept in a variable:
/// that is what you pass to <c>WebDriverWait.Until(...)</c> and to every LINQ method. A regular expression
/// takes a value out of a longer text, such as an order number on a confirmation page.
/// </summary>
[TestFixture]
[Category("Unit")]
public partial class DelegatesAndRegexTests
{
    // Your own delegate type: any method that takes a decimal and returns a decimal fits.
    private delegate decimal PriceRule(decimal price);

    private static decimal TenPercentOff(decimal price) => price * 0.9m;

    [Test]
    public void ADelegateHoldsAMethod()
    {
        PriceRule rule = TenPercentOff; // no brackets: the method itself, not its result
        Assert.That(rule(50m), Is.EqualTo(45m));

        rule = price => price - 5m; // a lambda: a short method without a name
        Assert.That(rule(50m), Is.EqualTo(45m));
    }

    [Test]
    public void FuncActionAndPredicateSaveYouTheTyping()
    {
        Func<string, int> length = text => text.Length; // takes a string, returns an int
        var log = new List<string>();
        Action<string> write = log.Add; // takes a string, returns nothing
        Predicate<int> isEven = number => number % 2 == 0; // returns true or false

        write("started");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(length("Selenium"), Is.EqualTo(8));
            Assert.That(log, Is.EqualTo(new[] { "started" }));
            Assert.That(new List<int> { 1, 2, 3, 4 }.FindAll(isEven), Is.EqualTo(new[] { 2, 4 }));
        }
    }

    /// <summary>The idea behind WebDriverWait.Until: run a question again until the answer is yes.</summary>
    private static int TriesUntil(Func<bool> condition, int maxTries)
    {
        for (int attempt = 1; attempt <= maxTries; attempt++)
        {
            if (condition())
            {
                return attempt;
            }
        }

        throw new TimeoutException($"Still not true after {maxTries} tries");
    }

    [Test]
    public void AWaitIsAMethodThatTakesAMethod()
    {
        int loaded = 0;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(TriesUntil(() => ++loaded == 3, maxTries: 5), Is.EqualTo(3));
            Assert.That(() => TriesUntil(() => false, maxTries: 5), Throws.TypeOf<TimeoutException>());
        }
    }

    private sealed class Download
    {
        // An event: others may add (+=) and remove (-=) a method; only this class may call it.
        public event EventHandler<string>? Finished;

        public void Complete(string file) => Finished?.Invoke(this, file);
    }

    [Test]
    public void AnEventTellsEverySubscriber()
    {
        var download = new Download();
        var seen = new List<string>();
        void OnFinished(object? sender, string file) => seen.Add(file);

        download.Finished += OnFinished;
        download.Complete("orders.csv");
        download.Finished -= OnFinished; // unsubscribe, or it keeps being called
        download.Complete("ignored.csv");

        Assert.That(seen, Is.EqualTo(new[] { "orders.csv" }));
    }

    // Checked and built when the project compiles. (?<id>...) gives the part you want a name.
    [GeneratedRegex(@"Order\s+#(?<id>\d+)")]
    private static partial Regex OrderNumber();

    [Test]
    public void TakeAnOrderNumberOutOfAMessage()
    {
        Match match = OrderNumber().Match("Thank you! Order #10452 is on its way.");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(match.Success, Is.True);
            Assert.That(match.Groups["id"].Value, Is.EqualTo("10452"));
            Assert.That(OrderNumber().IsMatch("Your cart is empty"), Is.False);
        }
    }

    [Test]
    public void FindAllAndReplace()
    {
        const string cart = "Coffee $12.50, Chai $8.00";

        List<string> prices = Regex.Matches(cart, @"\d+\.\d{2}").Select(m => m.Value).ToList();
        string masked = Regex.Replace("Card 4111 1111 1111 1234", @"\d{4}(?= )", "****"); // four digits before a space

        using (Assert.EnterMultipleScope())
        {
            Assert.That(prices, Is.EqualTo(new[] { "12.50", "8.00" }));
            Assert.That(masked, Is.EqualTo("Card **** **** **** 1234"));
        }
    }

    // ^ and $ mean the whole text must fit; without them "xx560001yy" would pass.
    [TestCase("560001", true)]
    [TestCase("5600", false)]
    [TestCase("xx560001yy", false)]
    [TestCase("060001", false)]
    public void CheckAFormatWithAnchors(string pinCode, bool valid) =>
        Assert.That(Regex.IsMatch(pinCode, "^[1-9][0-9]{5}$"), Is.EqualTo(valid));
}

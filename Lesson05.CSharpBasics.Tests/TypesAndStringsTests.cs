using NUnit.Framework;

namespace SeleniumCSharp.Lesson05.CSharpBasics;

/// <summary>
/// Lesson 5.1: the C# a tester needs every day, written as tests so every claim is checked.
/// Value and reference types, var, nullable values, strings and string interpolation.
/// The idea of learning C# through small NUnit tests follows the bookmarked CSharpLesons course by
/// Nikolay Advolodkin; the examples here are this repository's own.
/// </summary>
[TestFixture]
[Category("Unit")]
public class TypesAndStringsTests
{
    [Test]
    public void ValueTypesAreCopied_ReferenceTypesAreShared()
    {
        int price = 10;
        int copy = price;
        copy++;

        var cart = new List<string> { "tea" };
        var sameCart = cart;
        sameCart.Add("coffee");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(price, Is.EqualTo(10), "an int is copied");
            Assert.That(cart, Has.Count.EqualTo(2), "a List is shared through both variables");
        }
    }

    [Test]
    public void NullableValuesAndTheNullOperators()
    {
        int? discount = null;
        string? coupon = null;

        // ?? gives a default, ?. stops at null instead of throwing.
        using (Assert.EnterMultipleScope())
        {
            Assert.That(discount ?? 0, Is.Zero);
            Assert.That(coupon?.Length, Is.Null);
            Assert.That(discount.HasValue, Is.False);
        }
    }

    [Test]
    public void StringInterpolationAndFormatting()
    {
        string product = "Arabica";
        decimal price = 12.5m;

        string line = $"{product}: {price:0.00}";

        Assert.That(line, Is.EqualTo("Arabica: 12.50"));
    }

    [Test]
    public void StringMethodsTestersUseToCheckText()
    {
        string message = "  Order 1001 placed successfully  ";
        string trimmed = message.Trim();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(trimmed, Does.StartWith("Order"));
            Assert.That(trimmed.Contains("1001", StringComparison.Ordinal), Is.True);
            Assert.That(trimmed.Split(' ')[1], Is.EqualTo("1001"));
            Assert.That(trimmed.ToUpperInvariant(), Is.EqualTo("ORDER 1001 PLACED SUCCESSFULLY"));
            Assert.That("Order".Equals("ORDER", StringComparison.OrdinalIgnoreCase), Is.True);
        }
    }

    [TestCase("12.50", 12.5)]
    [TestCase("0", 0)]
    public void ParseTextFromThePageIntoNumbers(string text, decimal expected)
    {
        // TryParse never throws: it says whether the text was a number.
        bool ok = decimal.TryParse(text, System.Globalization.CultureInfo.InvariantCulture, out decimal value);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(ok, Is.True);
            Assert.That(value, Is.EqualTo(expected));
        }
    }

    [Test]
    public void TextThatIsNotANumberIsRefused()
    {
        Assert.That(int.TryParse("ten", out _), Is.False);
    }
}

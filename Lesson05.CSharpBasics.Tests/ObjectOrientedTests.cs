using NUnit.Framework;

namespace SeleniumCSharp.Lesson05.CSharpBasics;

/// <summary>
/// Lesson 5.3: classes, interfaces, inheritance and polymorphism, the building blocks of page objects.
/// A loan example: every loan has the same interface, each kind computes its interest its own way.
/// </summary>
[TestFixture]
[Category("Unit")]
public class ObjectOrientedTests
{
    private interface ILoan
    {
        string Kind { get; }

        decimal Interest(decimal amount, int years);
    }

    /// <summary>Shared behaviour lives in an abstract base class.</summary>
    private abstract class Loan : ILoan
    {
        protected abstract decimal RatePerYear { get; }

        public abstract string Kind { get; }

        public virtual decimal Interest(decimal amount, int years)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
            return Math.Round(amount * RatePerYear * years, 2);
        }
    }

    private sealed class HomeLoan : Loan
    {
        protected override decimal RatePerYear => 0.085m;

        public override string Kind => "home";
    }

    private sealed class CarLoan : Loan
    {
        protected override decimal RatePerYear => 0.095m;

        public override string Kind => "car";

        /// <summary>Overrides the base rule: car loans have a fixed processing fee.</summary>
        public override decimal Interest(decimal amount, int years) => base.Interest(amount, years) + 1000m;
    }

    [Test]
    public void EachLoanComputesItsOwnInterestThroughTheSameInterface()
    {
        ILoan[] loans = [new HomeLoan(), new CarLoan()];

        var interest = loans.ToDictionary(loan => loan.Kind, loan => loan.Interest(100_000m, 2));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(interest["home"], Is.EqualTo(17_000m));
            Assert.That(interest["car"], Is.EqualTo(20_000m));
        }
    }

    [Test]
    public void TheBaseClassGuardsItsRules()
    {
        Assert.That(() => new HomeLoan().Interest(0, 1), Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    /// <summary>Records: value equality and a readable ToString, ideal for test data.</summary>
    private sealed record Customer(string Name, string Email, string Country = "IN");

    [Test]
    public void RecordsCompareByValue()
    {
        var first = new Customer("Asha", "asha@example.test");
        var second = new Customer("Asha", "asha@example.test");
        var moved = first with { Country = "SG" };

        using (Assert.EnterMultipleScope())
        {
            Assert.That(first, Is.EqualTo(second));
            Assert.That(moved.Country, Is.EqualTo("SG"));
            Assert.That(first.ToString(), Does.Contain("Name = Asha"));
        }
    }

    [Test]
    public void PatternMatchingWithSwitchExpressions()
    {
        static string Describe(object value) => value switch
        {
            int n when n < 0 => "negative",
            int => "a number",
            string { Length: 0 } => "empty text",
            string s => $"text of {s.Length}",
            null => "nothing",
            _ => "something else",
        };

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Describe(-3), Is.EqualTo("negative"));
            Assert.That(Describe(""), Is.EqualTo("empty text"));
            Assert.That(Describe("chai"), Is.EqualTo("text of 4"));
            Assert.That(Describe(null!), Is.EqualTo("nothing"));
        }
    }
}

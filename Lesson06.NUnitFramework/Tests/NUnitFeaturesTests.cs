using NUnit.Framework;

namespace SeleniumCSharp.Lesson06.NUnitFramework.Tests;

/// <summary>
/// Lesson 6.1: the NUnit features a framework is built from, on plain code so they run in a second.
/// Data-driven attributes, categories, order, retries, assumptions and several asserts at once.
/// Run only these: dotnet test --filter "TestCategory=Unit"
/// </summary>
[TestFixture]
[Category("Unit")]
public class NUnitFeaturesTests
{
    private static decimal Shipping(string country, decimal orderTotal) => country switch
    {
        _ when orderTotal >= 50 => 0,
        "IN" => 2,
        "SG" => 9,
        _ => 15,
    };

    // One test method, one row per case: the report lists each row as its own test.
    [TestCase("IN", 10, 2)]
    [TestCase("SG", 10, 9)]
    [TestCase("DE", 10, 15)]
    [TestCase("DE", 50, 0, TestName = "Free shipping from 50")]
    public void ShippingByCountry(string country, decimal total, decimal expected) =>
        Assert.That(Shipping(country, total), Is.EqualTo(expected));

    // TestCaseSource: cases built in code, or read from a file (see LoginTests).
    private static IEnumerable<TestCaseData> Boundaries()
    {
        yield return new TestCaseData(49.99m).Returns(2m).SetName("Just under the limit");
        yield return new TestCaseData(50m).Returns(0m).SetName("Exactly at the limit");
    }

    [TestCaseSource(nameof(Boundaries))]
    public decimal BoundaryValues(decimal total) => Shipping("IN", total);

    // Combinatorial: every combination of the values, 2 x 3 = 6 tests.
    [Test]
    [Combinatorial]
    public void EveryCountryAndTotalHasAShippingPrice(
        [Values("IN", "SG")] string country,
        [Values(1, 25, 100)] int total) =>
        Assert.That(Shipping(country, total), Is.InRange(0m, 15m));

    [Test]
    public void SeveralChecksReportedTogether()
    {
        var order = new { Id = 1001, Items = new[] { "chai", "coffee" }, Total = 20.5m };

        // Every failure inside the scope is collected; the test stops at the end of it.
        using (Assert.EnterMultipleScope())
        {
            Assert.That(order.Id, Is.GreaterThan(1000));
            Assert.That(order.Items, Has.Exactly(2).Items);
            Assert.That(order.Items, Does.Contain("chai"));
            Assert.That(order.Total, Is.EqualTo(20.5m));
        }
    }

    [Test]
    [Description("An assumption that is not met marks the test Inconclusive instead of Failed.")]
    public void AssumptionsSkipATestWhenItCannotRunHere()
    {
        Assume.That(Environment.GetEnvironmentVariable("PAYMENT_SANDBOX_KEY"), Is.Not.Null.And.Not.Empty);
        Assert.Pass("would call the payment sandbox here");
    }

    private static int attempts;

    [Test]
    [Retry(3)]
    [Description("Retry re-runs a failed test; use it for known-flaky environments, never to hide a bug.")]
    public void RetryRunsAFailingTestAgain()
    {
        attempts++;
        Assert.That(attempts, Is.GreaterThanOrEqualTo(2), "fails the first time, passes on the retry");
    }
}

/// <summary>
/// Lesson 6.2: DependsOnTest runs a test after another one (NUnit 5 replaces the old Order attribute
/// with it). Use it only for a real sequence: most tests should not depend on each other.
/// </summary>
[TestFixture]
[Category("Unit")]
public class OrderedStepsTests
{
    private static readonly List<string> Steps = [];

    [Test]
    public void CreateTheOrder() => Steps.Add("create");

    [Test, DependsOnTest(nameof(CreateTheOrder))]
    public void PayForTheOrder() => Steps.Add("pay");

    [Test, DependsOnTest(nameof(PayForTheOrder))]
    public void TheStepsRanInOrder() => Assert.That(Steps, Is.EqualTo(new[] { "create", "pay" }));
}

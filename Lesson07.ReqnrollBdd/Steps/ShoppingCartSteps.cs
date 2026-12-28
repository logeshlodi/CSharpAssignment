using System.Globalization;
using NUnit.Framework;
using Reqnroll;
using SeleniumCSharp.Lesson07.ReqnrollBdd.Domain;

namespace SeleniumCSharp.Lesson07.ReqnrollBdd.Steps;

/// <summary>
/// Step definitions. Reqnroll matches each Gherkin line to a method by its Cucumber expression
/// ({int}, {string}, and {} for any other type, converted to the parameter). One instance of this class lives for one scenario, so the cart
/// field is the scenario's state; other step classes could share it by asking for the same
/// ScenarioState object in their constructor (context injection).
/// The idea of a SpecFlow layer on top of a C# framework follows the bookmarked
/// SampleSeleniumPOMFramework repository; Reqnroll replaced SpecFlow, which reached end of life.
/// </summary>
[Binding]
public sealed class ShoppingCartSteps(ScenarioState state)
{
    private ShoppingCart Cart => state.Cart;

    [Given("an empty cart")]
    public void GivenAnEmptyCart() => state.Cart = new ShoppingCart();

    [Given("I add {int} {string} at {}")]
    [When("I add {int} {string} at {}")]
    public void WhenIAdd(int quantity, string product, decimal price) => Cart.Add(product, price, quantity);

    [When("I add these products:")]
    public void WhenIAddTheseProducts(DataTable table)
    {
        foreach (var row in table.CreateSet<ProductRow>())
        {
            Cart.Add(row.Product, row.Price, row.Quantity);
        }
    }

    [When("I remove {string}")]
    public void WhenIRemove(string product) => Cart.Remove(product);

    [When("I apply the coupon {string}")]
    public void WhenIApplyTheCoupon(string code) => state.LastMessage = Cart.ApplyCoupon(code);

    [Then("the cart holds {int} {string}")]
    public void ThenTheCartHoldsOf(int quantity, string product) => Assert.That(Cart.Quantity(product), Is.EqualTo(quantity));

    [Then("the cart holds {int} items")]
    public void ThenTheCartHoldsItems(int count) => Assert.That(Cart.ItemCount, Is.EqualTo(count));

    [Then("the subtotal is {}")]
    public void ThenTheSubtotalIs(decimal subtotal) => Assert.That(Cart.Subtotal, Is.EqualTo(subtotal));

    [Then("the total is {}")]
    public void ThenTheTotalIs(decimal total) => Assert.That(Cart.Total, Is.EqualTo(total));

    [Then("I see the message {string}")]
    public void ThenISeeTheMessage(string message) => Assert.That(state.LastMessage, Is.EqualTo(message));

    /// <summary>One row of a products table; CreateSet fills it by column name.</summary>
    public sealed class ProductRow
    {
        public string Product { get; set; } = "";

        public decimal Price { get; set; }

        public int Quantity { get; set; }
    }
}

/// <summary>State shared by the step classes of one scenario. Reqnroll creates one per scenario.</summary>
public sealed class ScenarioState
{
    public ShoppingCart Cart { get; set; } = new();

    public string? LastMessage { get; set; }
}

/// <summary>Hooks run around scenarios; tags pick which ones.</summary>
[Binding]
public sealed class Hooks
{
    [BeforeScenario("@smoke")]
    public static void BeforeSmokeScenario(ScenarioContext scenario) =>
        TestContext.Progress.WriteLine($"Smoke scenario: {scenario.ScenarioInfo.Title}");

    [BeforeTestRun]
    public static void UseInvariantCulture()
    {
        // 8.00 must parse as eight on every machine, whatever its regional settings.
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
    }
}

namespace SeleniumCSharp.Lesson07.ReqnrollBdd.Domain;

/// <summary>
/// The system under test for lesson 7: a shopping cart with a coupon rule. BDD scenarios are about
/// behaviour, so they work the same against this class, an API or a page object.
/// </summary>
public sealed class ShoppingCart
{
    private readonly Dictionary<string, (decimal Price, int Quantity)> lines = [];

    public string? Coupon { get; private set; }

    public void Add(string product, decimal price, int quantity = 1)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        lines[product] = lines.TryGetValue(product, out var line) ? (price, line.Quantity + quantity) : (price, quantity);
    }

    public void Remove(string product) => lines.Remove(product);

    public int Quantity(string product) => lines.TryGetValue(product, out var line) ? line.Quantity : 0;

    public int ItemCount => lines.Values.Sum(line => line.Quantity);

    public decimal Subtotal => lines.Values.Sum(line => line.Price * line.Quantity);

    /// <summary>BEANS10 takes 10% off orders of 20 or more; any other code is refused.</summary>
    public string ApplyCoupon(string code)
    {
        if (code != "BEANS10")
        {
            return "This coupon does not exist";
        }
        if (Subtotal < 20)
        {
            return "This coupon needs an order of 20 or more";
        }
        Coupon = code;
        return "Coupon applied";
    }

    public decimal Total => Coupon is null ? Subtotal : Math.Round(Subtotal * 0.9m, 2);
}

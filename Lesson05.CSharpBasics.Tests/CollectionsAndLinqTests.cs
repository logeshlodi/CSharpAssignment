using NUnit.Framework;

namespace SeleniumCSharp.Lesson05.CSharpBasics;

/// <summary>
/// Lesson 5.2: collections and LINQ. A UI test often reads a list of elements and checks it:
/// LINQ does the filtering, sorting and counting in one readable line.
/// </summary>
[TestFixture]
[Category("Unit")]
public class CollectionsAndLinqTests
{
    private sealed record Product(string Name, decimal Price, string Category, bool InStock);

    private static readonly List<Product> Products =
    [
        new("Arabica coffee", 12.50m, "coffee", true),
        new("Masala chai", 8.00m, "tea", true),
        new("Green tea", 6.75m, "tea", false),
        new("Dark cocoa", 9.25m, "cocoa", true),
    ];

    [Test]
    public void WhereSelectAndOrderBy()
    {
        List<string> teaInStock = Products
            .Where(p => p.Category == "tea" && p.InStock)
            .Select(p => p.Name)
            .ToList();

        IEnumerable<decimal> pricesLowToHigh = Products.Select(p => p.Price).OrderBy(price => price);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(teaInStock, Is.EqualTo(new[] { "Masala chai" }));
            Assert.That(pricesLowToHigh, Is.Ordered);
        }
    }

    [Test]
    public void SumCountAnyAllAndMax()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Products.Sum(p => p.Price), Is.EqualTo(36.50m));
            Assert.That(Products.Count(p => !p.InStock), Is.EqualTo(1));
            Assert.That(Products.Any(p => p.Price > 12), Is.True);
            Assert.That(Products.All(p => p.Price > 0), Is.True);
            Assert.That(Products.MaxBy(p => p.Price)!.Name, Is.EqualTo("Arabica coffee"));
        }
    }

    [Test]
    public void GroupByCategory()
    {
        Dictionary<string, int> perCategory = Products
            .GroupBy(p => p.Category)
            .ToDictionary(group => group.Key, group => group.Count());

        Assert.That(perCategory, Is.EquivalentTo(new Dictionary<string, int> { ["coffee"] = 1, ["tea"] = 2, ["cocoa"] = 1 }));
    }

    [Test]
    public void DictionariesForTestData()
    {
        var users = new Dictionary<string, string> { ["admin"] = "Admin user", ["learner"] = "Practice learner" };

        using (Assert.EnterMultipleScope())
        {
            Assert.That(users.TryGetValue("learner", out string? name), Is.True);
            Assert.That(name, Is.EqualTo("Practice learner"));
            Assert.That(users.ContainsKey("guest"), Is.False);
        }
    }

    [Test]
    public void SetsFindDuplicatesAndDifferences()
    {
        string[] onPage = ["Home", "Deals", "Account", "Deals"];
        string[] expected = ["Home", "Deals", "Account", "Help"];

        var seen = new HashSet<string>();
        List<string> duplicates = onPage.Where(item => !seen.Add(item)).ToList();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(duplicates, Is.EqualTo(new[] { "Deals" }));
            Assert.That(expected.Except(onPage), Is.EqualTo(new[] { "Help" }), "the missing menu item");
        }
    }
}

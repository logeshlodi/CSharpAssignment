using NUnit.Framework;

namespace SeleniumCSharp.Lesson05.CSharpBasics;

/// <summary>
/// Lesson 5.4: exceptions and async code. Selenium throws when an element is missing; HttpClient
/// and Playwright are async. Both need to be read and tested correctly.
/// </summary>
[TestFixture]
[Category("Unit")]
public class ExceptionsAndAsyncTests
{
    private sealed class OutOfStockException(string product) : Exception($"{product} is out of stock")
    {
        public string Product { get; } = product;
    }

    private static void AddToCart(string product, int stock)
    {
        if (stock == 0)
        {
            throw new OutOfStockException(product);
        }
    }

    [Test]
    public void AssertThatAnExceptionIsThrownWithItsDetails()
    {
        var error = Assert.Throws<OutOfStockException>(() => AddToCart("Green tea", 0))!;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(error.Message, Is.EqualTo("Green tea is out of stock"));
            Assert.That(error.Product, Is.EqualTo("Green tea"));
        }
    }

    [Test]
    public void FinallyAlwaysRuns_LikeQuittingTheBrowser()
    {
        var steps = new List<string>();
        try
        {
            steps.Add("start browser");
            AddToCart("Green tea", 0);
        }
        catch (OutOfStockException)
        {
            steps.Add("handled");
        }
        finally
        {
            steps.Add("quit browser");
        }

        Assert.That(steps, Is.EqualTo(new[] { "start browser", "handled", "quit browser" }));
    }

    [Test]
    public void UsingDisposesEvenWhenSomethingFails()
    {
        var resource = new Resource();
        try
        {
            using (resource)
            {
                throw new InvalidOperationException("boom");
            }
        }
        catch (InvalidOperationException)
        {
        }

        Assert.That(resource.Disposed, Is.True);
    }

    private sealed class Resource : IDisposable
    {
        public bool Disposed { get; private set; }

        public void Dispose() => Disposed = true;
    }

    private static async Task<int> CountProductsAsync()
    {
        await Task.Delay(10); // stands for a network call
        return 4;
    }

    [Test]
    public async Task AwaitAnAsyncMethodInsideAnAsyncTest()
    {
        int count = await CountProductsAsync();

        Assert.That(count, Is.EqualTo(4));
    }

    [Test]
    public async Task RunCallsInParallelWithWhenAll()
    {
        int[] counts = await Task.WhenAll(CountProductsAsync(), CountProductsAsync(), CountProductsAsync());

        Assert.That(counts.Sum(), Is.EqualTo(12));
    }

    [Test]
    public async Task AsyncExceptionsAreCaughtWithThrowsAsync()
    {
        static async Task FailLater()
        {
            await Task.Yield();
            throw new TimeoutException("the page did not load");
        }

        // In NUnit 5, ThrowsAsync returns a Task: await it, or the check never finishes.
        await Assert.ThrowsAsync<TimeoutException>(FailLater);
    }
}

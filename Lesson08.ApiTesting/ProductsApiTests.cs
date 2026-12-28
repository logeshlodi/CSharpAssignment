using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using NUnit.Framework;

namespace SeleniumCSharp.Lesson08.ApiTesting;

/// <summary>
/// Lesson 8: API tests in C# with HttpClient and System.Text.Json, no extra library.
/// Status codes, headers, the body as a typed record, negative cases and auth.
/// The idea of an API layer next to the UI framework follows the bookmarked
/// SampleSeleniumPOMFramework repository (its API folder); this code is new.
/// </summary>
[TestFixture]
[Category("Unit")]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class ProductsApiTests
{
    private WebApplication app = null!;
    private HttpClient client = null!;

    [SetUp]
    public async Task StartTheApi()
    {
        app = await PracticeApi.StartAsync();
        client = app.GetTestClient();
    }

    [TearDown]
    public async Task StopTheApi()
    {
        client.Dispose();
        await app.DisposeAsync();
    }

    [Test]
    public async Task GetTheListAsTypedRecords()
    {
        HttpResponseMessage response = await client.GetAsync("/api/products");

        Product[]? products = await response.Content.ReadFromJsonAsync<Product[]>();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/json"));
            Assert.That(products, Has.Length.EqualTo(2));
            Assert.That(products![0], Is.EqualTo(new Product(1, "Arabica coffee", 12.50m)));
        }
    }

    [Test]
    public async Task CheckTheShapeOfTheJsonWithoutAType()
    {
        using JsonDocument json = JsonDocument.Parse(await client.GetStringAsync("/api/products/2"));
        JsonElement product = json.RootElement;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(product.GetProperty("name").GetString(), Is.EqualTo("Masala chai"));
            Assert.That(product.GetProperty("price").GetDecimal(), Is.EqualTo(8.00m));
            Assert.That(product.TryGetProperty("password", out _), Is.False, "no field that should not be there");
        }
    }

    [Test]
    public async Task CreateReadAndDelete()
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", PracticeApi.PracticeToken);

        HttpResponseMessage created = await client.PostAsJsonAsync("/api/products", new NewProduct("Cold brew", 5.50m));
        Product? product = await created.Content.ReadFromJsonAsync<Product>();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(created.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(created.Headers.Location?.ToString(), Is.EqualTo($"/api/products/{product!.Id}"));
        }

        HttpResponseMessage read = await client.GetAsync($"/api/products/{product.Id}");
        Assert.That(await read.Content.ReadFromJsonAsync<Product>(), Is.EqualTo(product));

        HttpResponseMessage deleted = await client.DeleteAsync($"/api/products/{product.Id}");
        HttpResponseMessage gone = await client.GetAsync($"/api/products/{product.Id}");
        using (Assert.EnterMultipleScope())
        {
            Assert.That(deleted.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
            Assert.That(gone.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }
    }

    [TestCase(null, 5.0, TestName = "No name")]
    [TestCase("", 5.0, TestName = "Empty name")]
    [TestCase("Free beans", 0.0, TestName = "Zero price")]
    [TestCase("Debt beans", -1.0, TestName = "Negative price")]
    public async Task InvalidProductsAreRefusedWith400(string? name, double price)
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", PracticeApi.PracticeToken);

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/products", new NewProduct(name, (decimal)price));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(await response.Content.ReadAsStringAsync(), Does.Contain("positive price"));
        }
    }

    [Test]
    public async Task WritingWithoutATokenIs401()
    {
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/products", new NewProduct("Tea", 3m));

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task AnUnknownIdIs404WithAnErrorMessage()
    {
        HttpResponseMessage response = await client.GetAsync("/api/products/999");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(await response.Content.ReadAsStringAsync(), Does.Contain("No product with that id"));
        }
    }
}

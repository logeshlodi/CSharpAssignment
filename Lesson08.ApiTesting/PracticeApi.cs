using System.Collections.Concurrent;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;

namespace SeleniumCSharp.Lesson08.ApiTesting;

public sealed record Product(int Id, string Name, decimal Price);

public sealed record NewProduct(string? Name, decimal Price);

/// <summary>
/// A small products API, started in memory by the tests with ASP.NET Core's TestServer: no port,
/// no network, nothing to install, and every test run starts from the same data. The same tests
/// would run against a deployed service by giving HttpClient its address instead.
/// </summary>
public static class PracticeApi
{
    /// <summary>The practice token for the write endpoints. Not a secret: it only works in memory.</summary>
    public const string PracticeToken = "practice-token";

    public static async Task<WebApplication> StartAsync()
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        WebApplication app = builder.Build();

        var products = new ConcurrentDictionary<int, Product>(new Dictionary<int, Product>
        {
            [1] = new(1, "Arabica coffee", 12.50m),
            [2] = new(2, "Masala chai", 8.00m),
        });
        int nextId = 2;

        app.MapGet("/api/products", () => products.Values.OrderBy(p => p.Id));

        app.MapGet("/api/products/{id:int}", (int id) =>
            products.TryGetValue(id, out Product? product) ? Results.Ok(product) : Results.NotFound(new { error = "No product with that id" }));

        app.MapPost("/api/products", (NewProduct input, HttpRequest request) =>
        {
            if (request.Headers.Authorization != $"Bearer {PracticeToken}")
            {
                return Results.Unauthorized();
            }
            if (string.IsNullOrWhiteSpace(input.Name) || input.Price <= 0)
            {
                return Results.BadRequest(new { error = "name and a positive price are required" });
            }
            var product = new Product(Interlocked.Increment(ref nextId), input.Name, input.Price);
            products[product.Id] = product;
            return Results.Created($"/api/products/{product.Id}", product);
        });

        app.MapDelete("/api/products/{id:int}", (int id) =>
            products.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound());

        await app.StartAsync();
        return app;
    }
}

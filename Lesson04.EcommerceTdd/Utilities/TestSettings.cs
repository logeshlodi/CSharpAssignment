using Microsoft.Extensions.Configuration;

namespace SeleniumCSharp.Lesson04.EcommerceTdd;

/// <summary>
/// Strongly typed test settings.
/// Why: the old App.config held absolute paths from one laptop, values from another
/// person's project and keys nothing read. Settings now come, in order of priority, from:
///   1. environment variables with the ECOM_ prefix (CI, secrets), e.g. ECOM_Browser=Firefox
///   2. appsettings.local.json (git-ignored, for your own machine)
///   3. appsettings.json (safe defaults, committed)
/// Never commit real usernames or passwords: put them in an environment variable or
/// appsettings.local.json.
/// </summary>
public sealed class TestSettings
{
    public string BaseUrl { get; init; } = "https://demowebshop.tricentis.com/";
    public string Browser { get; init; } = "Chrome";
    public bool Headless { get; init; }
    public int TimeoutSeconds { get; init; } = 10;
    public string SearchItem { get; init; } = "14.1-inch Laptop";
    public string? Email { get; init; }
    public string? Password { get; init; }

    public bool HasCredentials => !string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(Password);

    public static TestSettings Load()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.local.json", optional: true)
            .AddEnvironmentVariables(prefix: "ECOM_")
            .Build();

        return configuration.Get<TestSettings>() ?? new TestSettings();
    }
}

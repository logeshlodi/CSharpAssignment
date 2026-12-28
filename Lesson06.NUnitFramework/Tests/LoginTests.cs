using NUnit.Framework;
using SeleniumCSharp.Lesson06.NUnitFramework.Pages;
using SeleniumCSharp.Lesson06.NUnitFramework.Support;

namespace SeleniumCSharp.Lesson06.NUnitFramework.Tests;

/// <summary>
/// Lesson 6.3: UI tests on the framework: a base test, a page object, categories for suites, and
/// data-driven negative cases read from Data/invalid-logins.csv.
///   Smoke suite:  dotnet test --filter "TestCategory=Smoke"
///   Sanity suite: dotnet test --filter "TestCategory=Sanity"
/// The smoke and sanity split follows the bookmarked Selenium_CSharp_NUnit repository.
/// </summary>
[TestFixture]
[Category("Browser")]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
[Parallelizable(ParallelScope.All)]
public class LoginTests : BaseUiTest
{
    private const string PracticeEmail = "learner@example.test";

    // A practice password that only exists in the local page; a real one comes from the environment.
    private static string PracticePassword => Environment.GetEnvironmentVariable("PRACTICE_PASSWORD") ?? "practice-only";

    private LoginPage OpenLoginPage() => new LoginPage(Driver).Open(Browser.LocalPage("login.html"));

    [Test]
    [Category("Smoke")]
    public void ALearnerCanLogIn()
    {
        AccountPage account = OpenLoginPage().LogIn(PracticeEmail, PracticePassword);

        Assert.That(account.Welcome, Is.EqualTo("Welcome, Learner"));
    }

    [Test]
    [Category("Sanity")]
    public void LoggingOutShowsTheLoginFormAgain()
    {
        AccountPage account = OpenLoginPage().LogIn(PracticeEmail, PracticePassword);
        _ = account.Welcome;

        account.LogOut();

        Assert.That(account.LoginFormShown, Is.True);
    }

    private static IEnumerable<TestCaseData> InvalidLogins()
    {
        string file = Path.Combine(AppContext.BaseDirectory, "Data", "invalid-logins.csv");
        foreach (string line in File.ReadLines(file).Skip(1))
        {
            string[] cells = line.Split(',');
            yield return new TestCaseData(cells[0], cells[1], cells[2])
                .SetName($"Invalid login: '{cells[0]}' / '{(cells[1].Length == 0 ? "" : "***")}'");
        }
    }

    [TestCaseSource(nameof(InvalidLogins))]
    [Category("Sanity")]
    public void InvalidLoginsShowTheRightMessage(string email, string password, string expectedMessage)
    {
        LoginPage page = OpenLoginPage().TryLogIn(email, password);

        Assert.That(page.MessageText, Is.EqualTo(expectedMessage));
    }
}

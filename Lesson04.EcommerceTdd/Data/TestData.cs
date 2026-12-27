namespace SeleniumCSharp.Lesson04.EcommerceTdd;

/// <summary>
/// Test data for the checkout journey.
/// Why a record: the old class had read-only properties plus Get...() methods that
/// returned the same values. A positional record gives the properties and equality in one line.
/// ToString is overridden so the password never ends up in a log or report.
/// </summary>
public sealed record TestData(string Username, string Password, string SearchItem)
{
    public override string ToString() => $"TestData {{ Username = {Username}, SearchItem = {SearchItem} }}";
}

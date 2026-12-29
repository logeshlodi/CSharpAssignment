# Interview preparation

Questions are grouped by the topic each assignment teaches. Try to answer aloud first, then
check the short answer and the code it points to. Official references are at the end of each topic.

---

## How to explain this repo in an interview

**Two-minute answer**

"This is my Selenium with C# learning repository. It began as four assignments I wrote while taking a Udemy course in
2023, and I modernized it in December 2026 from .NET 6 to .NET 10 LTS, then added six more lessons. It uses
Selenium WebDriver 4.55.0, MSTest 4.5.3, NUnit 5.0.0, xUnit v3 3.2.2, Reqnroll 3.3.4, ExtentReports 5.0.4 and
NLog 6.2.2. There are ten lesson projects in one `.slnx` solution, in learning order: OOP with unit tests, a form,
the Actions class, a Page Object checkout framework, C# basics as tests, NUnit in depth, BDD with Reqnroll, API tests
against an in-memory ASP.NET Core API, every common web control, and the same tests in xUnit. Locally I run
`dotnet test learn-selenium-csharp.slnx`. GitHub Actions builds on Ubuntu and Windows with warnings as errors, runs
the unit, BDD and API lessons, then runs the browser lessons headless in Chrome. It also runs every Monday to catch
practice sites that change. It shows I can structure a .NET test solution the way teams do and keep secrets out of it."

**Design choices and why**

- **`Directory.Packages.props` (Central Package Management).** Every NuGet version lives in one file. The 2023
  projects mixed Selenium 4.8.2 and 4.9.0. Trade-off: a project that needs another version must say so
  (`Lesson07.ReqnrollBdd` uses `VersionOverride` to stay on NUnit 4, which Reqnroll is tested with).
- **Layered configuration in `Lesson04.EcommerceTdd/Utilities/TestSettings.cs`.** `appsettings.json`, then a
  git-ignored `appsettings.local.json`, then `ECOM_` environment variables. CI can override anything without a code change.
- **`WebDriverFactory` with no implicit wait.** Chrome, Firefox or Edge, headless or not, and only explicit waits in
  `WaitUtils`. Trade-off: every wait is written, but timing is predictable.
- **`Lesson06.NUnitFramework/Support/BaseUiTest.cs`.** A fresh browser per test and a screenshot attached on failure,
  so `[Parallelizable(ParallelScope.All)]` is safe. Trade-off: a base class couples the fixtures to it.
- **`Data/TestData.cs` overrides `ToString`.** The password never ends up in a log or report.
- **A pin for `System.Drawing.Common` 10.0.16.** ExtentReports 5 pulls version 5.0.0 indirectly, which has a
  critical advisory. Trade-off: the pin must be watched until ExtentReports drops that dependency.

**One problem I solved**

- **Situation:** the 2023 checkout test had a personal login hard-coded and wrote reports to absolute paths.
- **Task:** make it run on any machine and in CI with no secret at all.
- **Action:** settings moved to `TestSettings` and `ECOM_` variables, and with no `Email` and `Password` the test
  registers a throwaway customer through a new `RegisterPage`. Reports went to the output folder.
- **Result:** register, search, cart, checkout and order verified in headless Chrome on GitHub Actions
  (`docs/validation-report.md`).

**Follow-up questions to expect**

1. *Why one solution with many projects?* Each lesson builds and runs on its own, in order. `learn-selenium-csharp.slnx` lists them.
2. *NUnit or xUnit?* NUnit has richer attributes (`TestCaseSource`, `Retry`, categories); xUnit creates a new class per test and shares state through fixtures. Compare `Lesson06` and `Lesson10`.
3. *Why Reqnroll and not SpecFlow?* Reqnroll is SpecFlow's open-source successor. See `Lesson07.ReqnrollBdd/Features`.
4. *How do you test an API without a live server?* `Microsoft.AspNetCore.TestHost` runs the API in memory (`Lesson08.ApiTesting`).
5. *How do drivers get installed?* Selenium Manager downloads the matching driver the first time a test runs.

**If they ask what you would improve**

- Add Firefox and Edge to the CI browser job; the factories already support them.
- A Selenium Grid in Docker and a `RemoteWebDriver` option in the factory.
- A Playwright for .NET version of the checkout, for comparison.

---

## 1. C# and object-oriented programming (assignment 1)

**Beginner**
1. What is the difference between a class and an interface? *A class holds state and behaviour and supports single inheritance; an interface is a contract a type can implement many of. `MultiUnit : Car, IUnits` shows both.*
2. What do `virtual` and `override` do? *`virtual` lets a derived class replace a method; `override` replaces it. `Car.ProjectedRentalAmount` is virtual.*
3. What is polymorphism? *Calling the same member on a base type and getting the derived behaviour, as in the loop over `List<Car>`.*

**Intermediate**
4. Abstract class or interface: when do you pick each? *Abstract class for shared code and state; interface for a capability across unrelated types.*
5. Why is `decimal` used for money instead of `double`? *Base-10, no binary rounding surprises.*
6. Why did the currency output differ between machines? *`{x:C}` uses the current culture; the program now fixes `en-IN`.*
7. What does `string Name { get; set; } = string.Empty;` achieve with nullable reference types on? *A non-null default, so no CS8618 warning.*

**Advanced**
8. Should `Car` be abstract? What does Liskov substitution say about a base `Car` returning 0 rent?
9. How would you make the classes immutable, and what would change in the tests? *`init` setters or records.*
10. Compare records and classes for value objects.

**Scenario**: a new pricing rule must apply to every car type next quarter. *Strategy pattern: inject an `IPricingRule` instead of editing every subclass.*

**Common mistakes**: overriding `ToString` but not keeping it consistent; using `double` for money; testing only through console output.

References: [Inheritance](https://learn.microsoft.com/dotnet/csharp/fundamentals/object-oriented/inheritance), [Interfaces](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/interfaces), [Standard numeric format strings](https://learn.microsoft.com/dotnet/standard/base-types/standard-numeric-format-strings)

---

## 2. Unit testing with MSTest and NUnit (assignments 1, 3, 4)

**Beginner**
1. What are Arrange, Act, Assert?
2. Name the setup and teardown attributes in MSTest and NUnit. *`[TestInitialize]`/`[TestCleanup]`, `[SetUp]`/`[TearDown]`; once per class: `[ClassInitialize]`, `[OneTimeSetUp]`.*
3. What does `[DataRow]` do? *Runs one test method with several inputs (see `MultiUnit_ProjectsUnitsTimesRentTimesTwelve`).*

**Intermediate**
4. Classic asserts vs the NUnit constraint model (`Assert.That(x, Is.EqualTo(y))`): why move? *Readable, composable, better messages; NUnit 4+ moved classic asserts to `ClassicAssert`.*
5. Why should the report be updated in `[TearDown]` and not `[OneTimeTearDown]`? *Only `[TearDown]` sees each test's own result.*
6. What does `Assert.Ignore` / `Assert.Inconclusive` communicate?

**Advanced**
7. How do you run tests in parallel safely? *One driver per test, no static mutable state; MSTest `[Parallelize]`, NUnit `[Parallelizable]`.*
8. How do you collect code coverage in CI? *`coverlet.collector` + `--collect:"XPlat Code Coverage"`.*
9. MSTest vs NUnit vs xUnit: trade-offs.

**Common mistakes**: tests that never assert; shared state between tests; catching an exception in the test and forgetting to rethrow.

References: [MSTest](https://learn.microsoft.com/dotnet/core/testing/unit-testing-mstest-intro), [NUnit docs](https://docs.nunit.org/)

---

## 3. Selenium fundamentals (assignment 2)

**Beginner**
1. What is WebDriver? *A W3C standard API that drives a real browser through its driver.*
2. Name the locator strategies. Which do you prefer and why? *Id and meaningful CSS first; XPath when you must navigate by text or up the tree.*
3. How do you select from a drop-down? *`SelectElement` for native `<select>` (date picker here); type and press Enter for React drop-downs.*
4. How do you upload a file? *`SendKeys(fullPath)` on the `<input type="file">`; no OS dialog appears.*

**Intermediate**
5. Implicit vs explicit vs fluent waits; why not mix implicit and explicit?
6. Why click the label instead of the radio `<input>` on DEMOQA? *The input is visually hidden; the label is what users click.*
7. When is JavaScript execution acceptable? *Scrolling, highlighting, reading state; avoid using JS clicks to hide real usability bugs, and say so when you do.*
8. What is Selenium Manager? *Built into Selenium 4.6+, it finds or downloads the right driver.*

**Advanced**
9. How do you handle Shadow DOM? *`element.GetShadowRoot().FindElement(...)`.*
10. What is WebDriver BiDi and what does it add? *Two-way protocol: network interception, console logs, events.*
11. How would you test a native OS dialog? *Avoid it; AutoIt (`file-upload.au3`) is Windows-only and breaks headless and remote runs.*

**Scenario**: a test passes locally but fails in CI with `ElementClickInterceptedException`. *Headless window size, overlays or ads; set a window size, scroll into view, wait for overlays to disappear.*

**Common mistakes**: `Thread.Sleep`; absolute XPaths; absolute file paths; not quitting the driver.

References: [Selenium documentation](https://www.selenium.dev/documentation/), [Waits](https://www.selenium.dev/documentation/webdriver/waits/), [Selenium Manager](https://www.selenium.dev/documentation/selenium_manager/)

---

## 4. Actions class, frames and windows (assignment 3)

**Beginner**
1. What is the `Actions` class for? *Low-level mouse and keyboard: hover, drag, chords, right-click.*
2. Why switch to a frame first in the drag-and-drop test?

**Intermediate**
3. `Build().Perform()` vs `Perform()`? *`Perform()` builds for you since Selenium 3.*
4. How do you make keyboard shortcuts cross-platform? *Cmd on macOS, Ctrl elsewhere (see `TextBoxTest`).*
5. How do you verify a hover worked? *Assert the revealed element is displayed, as `MouseHoverTest` does.*

**Advanced**
6. Drag and drop fails on an HTML5 page. Why, and what can you do? *HTML5 DnD events are not fired by WebDriver actions in every browser; use JS to dispatch events or test via the API.*
7. Why was spicejet.com replaced? *Real production site: changes often, blocks bots, and testing it without permission is wrong.*

References: [Actions API](https://www.selenium.dev/documentation/webdriver/actions_api/), [Frames](https://www.selenium.dev/documentation/webdriver/interactions/frames/)

---

## 5. Framework design: POM, factory, configuration (assignment 4)

**Beginner**
1. What is the Page Object Model and what problem does it solve?
2. What belongs in a page object, and what does not? *Locators and actions yes; assertions mostly in tests.*

**Intermediate**
3. Why a `WebDriverFactory`? *One place to decide browser, options, headless, remote.*
4. How are settings layered here, and why are secrets in environment variables?
5. Why does the test register a throwaway account? *No secrets in the repo, and each run starts clean (test isolation).*
6. Page Object vs Page Component vs Screenplay pattern.

**Advanced**
7. How would you inject the driver with a DI container? Is it worth it at this size?
8. How do you create test data faster than through the UI? *API or database seeding, then UI only for the behaviour under test.*
9. How would you run this on Selenium Grid? *`new RemoteWebDriver(new Uri(gridUrl), options)` behind the factory.*

**Scenario**: 200 UI tests take 90 minutes. *Parallelize with a grid, move setup to APIs, push checks down to unit and API level, tag smoke vs regression.*

**Common mistakes**: page objects that return `IWebElement` everywhere; giant base classes; hardcoded URLs and credentials.

References: [Page object models](https://www.selenium.dev/documentation/test_practices/encouraged/page_object_models/), [Configuration in .NET](https://learn.microsoft.com/dotnet/core/extensions/configuration)

---

## 6. Reporting, logging and evidence (assignment 4)

1. What should a failure report contain? *Step, error, screenshot, browser and environment.*
2. ExtentReports 4 → 5: what changed? *`ExtentHtmlReporter` removed; use `ExtentSparkReporter`.*
3. Why log to the console as well as a file in CI?
4. Why was the NLog e-mail target removed? *It pointed to a private SMTP server: every failure tried to send mail and timed out elsewhere.*
5. Advanced: Allure vs ExtentReports vs TRX + CI summaries.

References: [NLog configuration](https://nlog-project.org/config/), [ExtentReports .NET](https://github.com/extent-framework/extentreports-csharp)

---

## 7. CI/CD and maintenance

1. What does the CI workflow run and in what order? Why build on Windows and Linux?
2. Why run the browser job weekly as well as on pull requests? *Practice sites change without warning.*
3. What does Central Package Management give you? *One version per package; Dependabot updates one file.*
4. Why does the build fail on vulnerable packages, and how was System.Drawing.Common handled? *NuGet audit; a transitive pin to the patched version.*
5. Advanced: how do you deal with flaky tests without hiding real bugs? *Find the cause; quarantine with an owner and a date; never add blind retries.*

References: [GitHub Actions for .NET](https://learn.microsoft.com/dotnet/devops/github-actions-overview), [Central Package Management](https://learn.microsoft.com/nuget/consume-packages/central-package-management), [NuGet audit](https://learn.microsoft.com/nuget/concepts/auditing-packages)

---

## Lessons 5 to 8: C#, NUnit, BDD and API tests
1. Value type or reference type: what happens when you copy each? *A value is copied; a reference points to the same object.* [`TypesAndStringsTests`]
2. What does LINQ give a tester? *Filtering, sorting and counting the elements or rows a test read, in one readable line.* [`CollectionsAndLinqTests`]
3. Why records for test data? *Value equality and a readable ToString, so assertions and failure messages are clear.* [`ObjectOrientedTests`]
4. `TestCase` versus `TestCaseSource`? *Constants in attributes versus cases built in code or read from a file.* [`NUnitFeaturesTests`, `LoginTests`]
5. How do you attach a screenshot to a failed NUnit test? *In `[TearDown]`, check the outcome, save it, call `TestContext.AddTestAttachment`.* [`BaseUiTest`]
6. How do tests run in parallel safely in NUnit? *`[Parallelizable]` plus `FixtureLifeCycle(InstancePerTestCase)`, so no driver field is shared.*
7. Reqnroll or SpecFlow? *Reqnroll: the maintained, open-source continuation of SpecFlow, which reached end of life.* [`Lesson07.ReqnrollBdd`]
8. How do step classes share state? *Context injection: a class asked for in several step constructors is one object per scenario.*
9. How do you test an API without a deployed service? *An in-memory server (ASP.NET Core TestServer) or a stub; for clients, a fake `HttpMessageHandler`.* [`ProductsApiTests`, `RetryingClientTests`]
10. What does HttpClient throw on a timeout? *`TaskCanceledException`.*

## Quick-fire questions
- `driver.Close()` vs `driver.Quit()`?
- `FindElement` vs `FindElements` when nothing matches?
- What is a `StaleElementReferenceException` and how do you avoid it?
- Headless: what can differ from a headed run?
- What does `global.json` do?
- What is LTS, and why target .NET 10 rather than .NET 11?

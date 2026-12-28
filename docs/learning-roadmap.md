# Learning roadmap

Work through the assignments in order. Each step lists what to read in the code, what to
try yourself, and where the topic leads next. Tick a step only when you can explain it
without looking at the code.

## Stage 0: set up (30 minutes)
1. Install the .NET 10 SDK and Chrome; run `dotnet --info`.
2. Clone, `dotnet build learn-selenium-csharp.slnx`, run `dotnet test Lesson01.CarRental.Tests/Lesson01.CarRental.Tests.csproj`.
3. Open `Directory.Build.props`, `Directory.Packages.props` and `global.json`: know what each controls.

## Stage 1: C# and object-oriented design (assignment 1)
- Read: `Lesson01.CarRental/Program.cs` (base class `Car`, `virtual ProjectedRentalAmount`, `IUnits`, `MultiUnit`, `SingleFamily`).
- Read: `Lesson01.CarRental.Tests/CarRentalTest.cs` (Arrange-Act-Assert, `[DataRow]`, `IsInstanceOfType`).
- Try: add a `Luxury` car with a 20% premium; write its test first (red), then make it pass (green).
- Try: change `Car` to `abstract`. What breaks, and why might that be better?
- Next: records, pattern matching, LINQ, `async`/`await`.

## Stage 2: Selenium basics (assignment 2)
- Read: `Lesson02.FormRegistration/Program.cs` top to bottom.
- Topics, in the order they appear: locators (Id, CSS, XPath) → text boxes → radio and check boxes (click the label) → `SelectElement` → date picker → autocomplete → file upload with `SendKeys` → React drop-downs → JavaScript execution → explicit wait on the confirmation.
- Try: rewrite every XPath as CSS and the reverse; which is clearer?
- Try: remove the explicit wait and run it ten times. What fails, and how often?
- Next: Shadow DOM (`GetShadowRoot()`), relative locators (`RelativeBy`), alerts, windows and tabs.

## Stage 3: Actions class and test frameworks (assignment 3)
- Read: `DragAndDropTest.cs` (frames), `MouseHoverTest.cs` (hover reveals content), `TextBoxTest.cs` (key chords).
- Read: `Support/BrowserFactory.cs` (environment switches, headless).
- Try: run with `BROWSER=Firefox` and `HEADLESS=true`.
- Try: add a right-click (`ContextClick`) test on `https://the-internet.herokuapp.com/context_menu` and handle the alert.
- Next: `[DataRow]`/`[DynamicData]` for data-driven tests, MSTest parallelization (`[assembly: Parallelize]`).

## Stage 4: framework design (assignment 4)
- Read in this order: `Utilities/TestSettings.cs` → `Utilities/WebDriverFactory.cs` → `Pages/*.cs` → `Tests/EcommerceCheckoutTest.cs` → `nlog.config`.
- Concepts: TDD (red-green-refactor comments), Page Object Model, factory pattern, configuration layering, secrets out of code, test isolation (throwaway account), reporting, logging, screenshots on failure.
- Try: give `ECOM_Browser=Edge`, then break a locator on purpose and open the report and screenshot.
- Try: move locators that are still inline (`CheckoutPage`) into `By` fields, like `LoginPage`.
- Try: add a second test that removes the item from the cart; reuse the page objects.
- Next: Page Component Model, fluent page objects, dependency injection for the driver, API setup for test data.

## Stage 5: C# as a tester writes it (lesson 5)
- Read the five test classes in `Lesson05.CSharpBasics.Tests`; each test states one fact about the language.
- Try: break a test on purpose (change an expected value) and read NUnit's failure message.
- Try: write a LINQ query that finds the cheapest product in stock, test first.
- Try: in `DelegatesAndRegexTests`, write a pattern that takes the total out of `"Total: $45.50"`.

## Stage 6: an NUnit framework (lesson 6)
- Read: `Tests/NUnitFeaturesTests.cs`, then `Support/BaseUiTest.cs`, `Pages/LoginPage.cs`, `Tests/LoginTests.cs`.
- Concepts: data-driven tests (`TestCase`, `TestCaseSource` from a CSV file), suites by category, a base test with a screenshot attached on failure, page objects that return pages, parallel fixtures with one instance per test.
- Try: add a row to `Data/invalid-logins.csv`; run `--filter "TestCategory=Sanity"`.

## Stage 7: BDD with Reqnroll (lesson 7)
- Read: `Features/ShoppingCart.feature`, then `Steps/ShoppingCartSteps.cs`.
- Concepts: Background, Rule, Scenario Outline, data tables with `CreateSet`, context injection, tagged hooks.
- Try: add a scenario for removing one of two products, reusing the existing steps only.

## Stage 8: API tests (lesson 8)
- Read: `PracticeApi.cs`, then `ProductsApiTests.cs` and `RetryingClientTests.cs`.
- Concepts: status codes, headers, typed bodies, JSON shape, auth, negative cases; fake handlers for errors and timeouts.
- Try: add a PUT endpoint and its tests, including a 404.

## Stage 9: every common control (lesson 9)
- Read: `Lesson09.WebControls/Support/WebControlsTest.cs`, then the five test files in `Tests/` in order: inputs, pages and pop-ups, mouse and keyboard, tables and waits, files and browser state.
- Concepts: `SelectElement` versus a React drop-down, `GetShadowRoot()`, frames, windows, `IAlert`, `Actions` (double-click, right-click, drag, keys, wheel), waiting for content that comes and goes, reading every page of a table, download folders, cookies and web storage, status codes with `HttpClient`, DevTools commands for location, browser preferences for notifications.
- Try: run with `BROWSER=Firefox`; which tests are skipped (inconclusive), and why?
- Try: add a test for the-internet's `/jqueryui/menu` (a menu with sub-menus).

## Stage 10: the same with xUnit (lesson 10)
- Read: `Lesson10.XunitWebControls/BrowserFixture.cs` and `WebControlsXunitTests.cs`; compare each attribute with lesson 9's NUnit version.
- Try: move the browser into the test constructor and `Dispose`; what changes in speed and isolation?

## Stage 5: CI/CD and enterprise practices
- Read: `.github/workflows/ci.yml`, `azure-pipelines.yml`, `.github/dependabot.yml`.
- Try: fork the repo and open a pull request; watch both jobs; download the artifact.
- Try: add a Firefox job to the matrix.
- Next: Selenium Grid in Docker (`selenium/standalone-chrome` + `RemoteWebDriver`), cloud grids, test sharding, flaky-test quarantine.

## Stage 6: interview preparation
- Work through [interview-prep.md](interview-prep.md) topic by topic; answer aloud, then check the code.
- Read [enterprise-notes.md](enterprise-notes.md) for the trade-offs interviewers probe.

## Where to go after this repository
| Goal | Next step |
|------|-----------|
| Modern UI automation in .NET | Microsoft Playwright for .NET (auto-waiting, tracing, parallel browsers) |
| API testing | `HttpClient` + NUnit, or RestSharp; contract tests with Pact |
| BDD | Reqnroll (the maintained successor to SpecFlow) |
| Scale | Selenium Grid 4 on Docker/Kubernetes, or a cloud grid |
| Quality gates | Code coverage with coverlet + ReportGenerator, static analysis |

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

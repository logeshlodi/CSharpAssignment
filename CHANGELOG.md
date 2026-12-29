# Changelog

## Unreleased
### Added
- Lesson 9 `Lesson09.WebControls` (NUnit): a test for every common web control (December 2026 coverage audit), on live practice sites: the-internet, Selenium's own test pages, jQuery UI's demos, demoqa and DataTables' demo. CI runs it in the browser job.
- Lesson 10 `Lesson10.XunitWebControls`: the same kind of tests with xUnit v3 (`[Fact]`, `[Theory]`, `IClassFixture`, `ITestOutputHelper`), to compare with NUnit. `xunit.v3` and `xunit.runner.visualstudio` added to `Directory.Packages.props`.
- Lesson 5 `Lesson05.CSharpBasics.Tests`: C# for testers as NUnit tests (types, strings, LINQ, OOP, records, pattern matching, exceptions, async).
- Lesson 5.5 `DelegatesAndRegexTests`: delegates, `Func`, `Action`, events and regular expressions, from the topic list of the Udemy course "Selenium WebDriver Masterclass with C#"; the code is new.
- `docs/topic-finder.md`: every topic and where to find it.
- Lesson 6 `Lesson06.NUnitFramework`: NUnit features (data-driven, categories, retry, order, assumptions, multiple-assert scopes) and a UI framework on a local page: base test, screenshots attached on failure, page objects, smoke and sanity suites, CSV test data.
- Lesson 7 `Lesson07.ReqnrollBdd`: BDD with Reqnroll 3 and NUnit 4 (Reqnroll is tested with NUnit 4, so this project overrides the NUnit version).
- Lesson 8 `Lesson08.ApiTesting`: API tests with HttpClient against an in-memory ASP.NET Core API, plus retry and timeout tests with fake handlers.
- Topics from the bookmarked CSharpLesons, LightPomFrameworkTutorial, Selenium_CSharp_NUnit and SampleSeleniumPOMFramework repositories, credited in the README; all code is new.
### Restored from the old version
- Run options from the 2023 `azure-pipelines.yml` that had been dropped: unit tests with code coverage
  (`dotnet test --collect:"XPlat Code Coverage"`) and `dotnet publish` of the console app, kept as
  artifacts. Both run in GitHub Actions (with a check that the coverage file exists and the published
  app starts) and are back in `azure-pipelines.yml`.
### Changed
- Shared naming convention across the learning repos: projects are now `Lesson01.CarRental`, `Lesson01.CarRental.Tests`, `Lesson02.FormRegistration`, `Lesson03.ActionsClass` and `Lesson04.EcommerceTdd` (folders, `.csproj` names and namespaces under `SeleniumCSharp.LessonNN...`).
- Solution `Assignment.slnx` → `learn-selenium-csharp.slnx`; CI, Azure pipeline, VS Code settings and docs point at the new paths.
- Classes: `CarOnRentTests` → `CarRentalTest`, `ECommerceTests` → `EcommerceCheckoutTest`, `Utility` → `WaitUtils`; method `ProjectedRentalAmt` → `ProjectedRentalAmount`; short variable names (`sf`, `js`, `test`, `extent`, `id`, ...) now say what they hold.
- Docs file names are lowercase kebab-case (`docs/learning-roadmap.md`, `docs/interview-prep.md`, ...); `file_upload.au3` → `file-upload.au3`.
- Same tests, same sites, same assertions and printed output.

### Interview notes (December 29, 2026)

- Added "How to explain this repo in an interview" to `docs/interview-prep.md`: a two-minute answer, design choices and their trade-offs, one problem solved (the checkout test no longer needs a hard-coded login), follow-up questions and what to improve next. The README links it.

## 2026-12 - Live-site fixes
- Every browser example still runs against its live practice site (DEMOQA, the-internet, jQuery UI, Tricentis Demo Web Shop); no site had to move.
- Assignment 3 copy/paste: removes adverts, scrolls into view and retries the chords until the paste lands, because the live run sometimes lost the paste.
- Assignment 4 checkout: clears the search box, waits for the search results before Add to cart, explains a missing button, and waits up to 15 seconds per step on the slow demo shop.

## 2026-12 - Modernization
### Phase 1: foundation
- .NET 6 → .NET 10 LTS; `Directory.Build.props`, Central Package Management, `global.json`, `.slnx`.
- Selenium 4.55, MSTest 4, NUnit 5, ExtentReports 5, NLog 6; redundant and unmaintained packages removed; vulnerable indirect dependency pinned.
- `appsettings.json` + `ECOM_` environment variables replace `App.config`; no credentials in code.
- Driver factory with Chrome, Firefox, Edge and headless; relative paths everywhere.
- Removed committed binary, generated reports, old screenshots and a personal photo.
- GitHub Actions CI, Dependabot, Azure pipeline updated.

### Phase 2: runnable examples
- Every example runs headless in CI and asserts its outcome.
- Dead or unsuitable sites replaced: registration form → DEMOQA practice form; hover → the-internet.
- Checkout registers a throwaway customer; CarOnRent unit tests added.

### Phase 3: documentation
- README, learning roadmap, interview preparation, enterprise notes, migration notes, validation report.
- MIT licence.
- Community files: contributing, security policy, code owners, issue and pull request templates, `.editorconfig`, VS Code recommendations.

## 2023-04 - Original assignments
- CarOnRent, Selenium form registration, Actions class, e-commerce TDD framework.

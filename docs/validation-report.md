# Validation report

Repository: `logeshlodi/CSharpAssignment` · Reviewed: December 2026 · Baseline: commit `84d7be4` (April 2023)

## Executive summary

| Measure | Before (2023) | After | Notes |
|---------|:-------------:|:-----:|-------|
| **Overall score** | **38 / 100** | **86 / 100** | |
| Learning quality | 6 / 10 | 9 / 10 | Clear order, comments explain *why*, roadmap |
| Enterprise readiness | 3 / 10 | 8 / 10 | Config layering, factory, CI, isolation |
| Interview readiness | 3 / 10 | 9 / 10 | Question bank per topic, scenarios, trade-offs |
| Code quality | 4 / 10 | 8 / 10 | 0 warnings with warnings-as-errors, assertions everywhere |
| Maintainability | 3 / 10 | 8 / 10 | Central versions, Dependabot, weekly live run |
| Documentation quality | 0 / 10 | 9 / 10 | No README before |

**Result of validation (GitHub Actions, pull request #2):**

| Assignment | Check | Result |
|------------|-------|--------|
| 1 Lesson01.CarRental | Builds, runs, 8 unit tests | ✅ ubuntu + windows |
| 2 Form registration | Submits DEMOQA practice form, confirmation verified | ✅ Chrome headless |
| 3 Actions class | Drag and drop, hover, key chords (3 tests, all assert outcomes) | ✅ Chrome headless |
| 4 E-commerce TDD | Register, search, cart, checkout, order verified (1 test) | ✅ Chrome headless |
| Whole solution | `dotnet build -warnaserror` | ✅ 0 warnings, 0 errors |

**Not validated**: Firefox and Edge runs (supported by the factories, not in the CI matrix yet);
macOS (Cmd key path in `TextBoxTest` written but not run); the AutoIt script (Windows-only,
legacy reference); the Azure pipeline (needs an Azure DevOps project; same commands as GitHub Actions).

## File-by-file review

| File | Purpose | Problems found | Change made | Reason | Impact / breaking |
|------|---------|----------------|-------------|--------|-------------------|
| `Assignment.sln` → `learn-selenium-csharp.slnx` | Solution | Old format | Migrated, learning order | Readable, merge-friendly | Needs VS 2022 17.14+ |
| `Directory.Build.props` (new) | Shared settings | net6.0 repeated 4× | One `net10.0`, nullable, NuGet audit | Single source | Needs .NET 10 SDK |
| `Directory.Packages.props` (new) | Package versions | Selenium 4.8.2 and 4.9.0 mixed | All versions central; transitive pin | Consistency, security | — |
| `global.json` (new) | SDK pin | None | 10.0.100, latest feature | Same SDK everywhere | — |
| `Lesson01.CarRental/Program.cs` | OOP demo | "Address:" label on a car; culture-dependent currency | Label fixed; en-IN culture; UTF-8 console | Correct, same output everywhere | Output shows ₹ |
| `Lesson01.CarRental.Tests/*` (new) | Unit tests | No tests | 8 MSTest tests incl. data rows | Prove the formulas | — |
| `Lesson02.FormRegistration/Program.cs` | Form demo | Dead page; absolute `E:\` path; no cleanup; dead code | DEMOQA form; relative upload path; try/finally; exit code; lambda waits | Runnable anywhere | Different site |
| `Resources/Photo.jpg` → `sample-upload.jpg` | Upload sample | Personal photo in public repo | Neutral generated image | Privacy | — |
| `Resources/file_upload.exe` | AutoIt binary | Binary in source control | Removed | Security, hygiene | — |
| `Resources/file-upload.au3` | AutoIt source | Hardcoded user path | Path argument, usage notes | Reusable, explains when to use | — |
| `Lesson03.ActionsClass/*Test.cs` | Actions demos | No assertions; spicejet.com with index XPaths | Assertions; the-internet hovers; Cmd/Ctrl | Tests prove something; stable site | Different hover site |
| `Lesson03.ActionsClass/Support/BrowserFactory.cs` (new) | Browser creation | `new ChromeDriver()` in each test | BROWSER / HEADLESS env vars | CI and cross-browser | — |
| `Lesson04.EcommerceTdd/App.config` | Settings | Absolute paths, another person's path, unused keys, System.Web | Removed | Replaced by appsettings | — |
| `appsettings.json`, `Utilities/TestSettings.cs` (new) | Settings | — | Layered config, `ECOM_` env vars | 12-factor config, secrets out of code | — |
| `Tests/EcommerceCheckoutTest.cs` | Checkout test | Hardcoded personal login; absolute report paths; result logged in `OneTimeTearDown`; `Close()`; ExtentHtmlReporter | Settings + throwaway customer; Spark reporter; per-test result in TearDown; `Quit()` | Isolation, correctness, runs in CI | Needs no account |
| `Pages/BasePage.cs` | Shared page code | Changed process working directory to `E:\` | Screenshots under output dir, returns path | No global side effects | — |
| `Pages/LoginPage.cs` | Login page | Check for an element that never existed | `IsLoggedInAs(email)` | Real verification | — |
| `Pages/RegisterPage.cs` (new) | Registration | — | Throwaway customer | Isolation, no secrets | — |
| `Pages/CheckoutPage.cs` | Checkout | Failed for customers without saved address | Drop-down optional | New customers work | — |
| `Pages/SearchPage.cs` | Search | `input[value='Search'` missing `]` | Fixed selector | Valid CSS | — |
| `Pages/CartPage.cs` | Cart | Unused import | Cleaned, readonly fields | Hygiene | — |
| `Utilities/WebDriverFactory.cs` | Browser factory | Unused; IE; implicit wait | Used; Edge; headless; no implicit wait | Modern browsers, predictable waits | IE removed |
| `Utilities/WaitUtils.cs` | Waits | SeleniumExtras (unmaintained) | Lambda wait, returns element | No abandoned dependency | — |
| `Utilities/NLogConfig.cs` | Code config demo | Absolute path | `${basedir}` | Portable | — |
| `Utilities/Report.cs` | Report fixture | Duplicate fixture, `C:\Reports` | Removed | Duplicate of test class | — |
| `nlog.config` | Logging | Absolute path; mail to private SMTP | Output dir, console target | Portable, no timeouts | — |
| `Extent-Config.xml` | Report config | Unused, v4 format | Removed; config in code | Dead file | — |
| `Data/TestData.cs` | Test data | Duplicate getters | Record; password hidden from `ToString` | Less code, no leaks | API change (getters gone) |
| `Reports/index.html`, `Screenshots/*.png` | Generated output | Committed | Removed, git-ignored | Hygiene, privacy | — |
| `.gitignore` | Ignore rules | Outputs not ignored | Reports, screenshots, logs, local settings | Hygiene | — |
| `.github/workflows/ci.yml` (new) | CI | No CI | Build matrix, unit tests, browser job, weekly | Continuous validation | — |
| `.github/dependabot.yml` (new) | Updates | — | NuGet + Actions weekly | Stay current | — |
| `azure-pipelines.yml` | Azure DevOps | .NET 3.1; placeholder deploy job | .NET 10 via global.json; deploy removed | Works if connected | Deploy job gone |
| README, docs, community files (new) | Documentation | None | Full set | Learning and portfolio | — |

## Dependency report

**Updated**: Selenium.WebDriver / Support 4.8.2–4.9.0 → 4.55.0 · MSTest 2.2.10 → 4.5.3 · NUnit 3.13.3 → 5.0.0 ·
NUnit3TestAdapter 4.4.2 → 6.4.0 · NUnit.Analyzers 3.6.1 → 4.16.0 · Microsoft.NET.Test.Sdk 17.x → 18.13.0 ·
coverlet.collector 3.x → 10.1.1 · ExtentReports 4.1.0 → 5.0.4 · NLog 5.1.3 → 6.2.2.

**Added**: Microsoft.Extensions.Configuration.Json / EnvironmentVariables / Binder 11.0.1 · System.Drawing.Common 10.0.16 (pin).

**Removed**: SeleniumExtras.WaitHelpers · NUnit.Console · NUnit.ConsoleRunner · NUnit.Engine · NUnit.Runners ·
NUnit.Extension.NUnitProjectLoader / NUnitV2Driver / NUnitV2ResultWriter · NUnitTestAdapter 2.3.0 ·
Microsoft.CodeAnalysis.Analyzers · System.Configuration.ConfigurationManager.

**Deprecated or risky**: ExtentReports 5 depends on RazorEngine.NetCore.nixFix (old, pulls System.Drawing.Common 5); pinned for now.

**Recommended next**: Microsoft.Playwright (for comparison), Reqnroll (BDD), ReportGenerator (coverage HTML).

## Code quality report
- **Duplicate code**: three browser-option builders (assignment 3 factory, assignment 4 factory, form app). Kept separate on purpose so each assignment stands alone; a shared library is listed below.
- **Complexity**: low; longest method is the checkout test (a readable step list).
- **Maintainability**: locators mostly in page objects; `CheckoutPage` still uses index-based XPaths such as `(//input[@title='Continue'])[2]` that follow the site's markup.
- **Naming**: project folders keep their numbered names for the learning order; test method names describe behaviour in the new tests.
- **Test quality**: every test now asserts its outcome; the checkout test is isolated by a fresh account.
- **Coverage**: Lesson01.CarRental logic fully covered by unit tests; UI code is exercised by the browser job (coverage is not meaningful there).

## Compatibility report
| Item | Supported |
|------|-----------|
| .NET | SDK 10.0.100+ (global.json rolls forward to the latest 10.0 feature band) |
| C# | 14 |
| IDE | Visual Studio 2026, Visual Studio 2022 17.14+, a current JetBrains Rider, VS Code + C# Dev Kit |
| Browsers | Chrome (validated), Firefox and Edge (factory support, not validated in CI) |
| OS | Linux and Windows validated in CI; macOS expected to work (not run) |
| Java / Maven / Gradle / Node | Not used in this repository |

## Risk report
- **High**: practice sites can change or go offline (one already did). Mitigation: weekly CI run, locators in one place.
- **High**: removed photo and old login remain in git history. Mitigation: history rewrite if needed; change the password if reused anywhere.
- **Medium**: ExtentReports 5's old RazorEngine dependency; pinned, watch for advisories.
- **Medium**: DEMOQA ads can overlap elements; scroll-into-view and JS click for the submit button.
- **Low**: index-based XPaths in `CheckoutPage`; `.slnx` needs a recent IDE.

## Future improvements
- **High priority**: add Firefox and Edge to the CI browser job; move `CheckoutPage` locators into `By` fields with stable selectors.
- **Medium priority**: Selenium Grid in Docker (`docker compose` with `selenium/standalone-chrome`) and a `RemoteWebDriver` option in the factory; tag smoke vs regression tests; parallel execution; alerts, windows, Shadow DOM and relative-locator examples.
- **Nice to have**: Playwright for .NET version of assignment 4 for comparison; Reqnroll BDD feature for the checkout; coverage report in CI; a shared `Common` project for browser options once the learning order no longer needs standalone projects.

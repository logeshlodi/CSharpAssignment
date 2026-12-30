# learn-selenium-csharp: Selenium C# learning assignments

[![CI](https://github.com/logeshlodi/learn-selenium-csharp/actions/workflows/ci.yml/badge.svg)](https://github.com/logeshlodi/learn-selenium-csharp/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10%20LTS-512BD4)
![Selenium 4](https://img.shields.io/badge/Selenium-4.55-43B02A)
![License: MIT](https://img.shields.io/badge/License-MIT-yellow)

Four assignments, from plain C# to a small Page Object Model framework, written while learning
Selenium with C# (Udemy course, 2023) and modernized in December 2026 to .NET 10 and current
tools, then four more lessons: C# basics as tests, an NUnit framework, BDD with Reqnroll and API
tests. Each lesson builds on the one before, so work through them in order.

| # | Project | What you learn | Framework |
|---|---------|----------------|-----------|
| 1 | `Lesson01.CarRental` (+ `Lesson01.CarRental.Tests`) | Classes, inheritance, `virtual`/`override`, interfaces, polymorphism, unit tests with data rows | Console + MSTest |
| 2 | `Lesson02.FormRegistration` | Locators, text boxes, radio buttons, check boxes, `SelectElement`, autocomplete, file upload, explicit waits, JavaScript execution | Console |
| 3 | `Lesson03.ActionsClass` | `Actions`: drag and drop in an iframe, mouse hover, keyboard chords | MSTest |
| 4 | `Lesson04.EcommerceTdd` | TDD, Page Object Model, factory pattern, configuration and secrets, ExtentReports, NLog, screenshots on failure | NUnit |
| 5 | `Lesson05.CSharpBasics.Tests` | The C# a tester uses daily, each fact a test: value and reference types, nullable values, strings, LINQ, records, interfaces and inheritance, pattern matching, exceptions, `async`/`await`, delegates, events, regular expressions | NUnit |
| 6 | `Lesson06.NUnitFramework` | NUnit in depth (`TestCase`, `TestCaseSource` from CSV, `Combinatorial`, `Retry`, `DependsOnTest`, `Assume`, multiple-assert scopes) and a UI framework: base test, screenshot attached on failure, page objects, smoke and sanity categories, parallel runs | NUnit |
| 7 | `Lesson07.ReqnrollBdd` | BDD with Reqnroll (SpecFlow's successor): Background, Rule, Scenario Outline, data tables, context injection, tagged hooks | Reqnroll + NUnit |
| 8 | `Lesson08.ApiTesting` | API tests with `HttpClient` and `System.Text.Json` against an in-memory ASP.NET Core API: status codes, headers, typed bodies, JSON shape, auth, negative cases, retries and timeouts with fake handlers | NUnit |
| 9 | `Lesson09.WebControls` | Every common web control on live practice sites: text fields, text area, buttons, links, drop-downs (select, multi-select, React), check boxes, radios, slider, alerts, nested frames, a field in a frame, windows and tabs, Shadow DOM, modal, tooltip, double-click, right-click, hover, drag and drop, keys, infinite scroll, sorting, a table in pages, date picker, waits, upload, download, login form, HTTP Basic login, cookies, web storage, screenshots, broken images and links, location, notifications | NUnit |
| 10 | `Lesson10.XunitWebControls` | The same kind of tests with xUnit v3: `[Fact]`, `[Theory]` with `[InlineData]`, a class fixture that shares one browser, `ITestOutputHelper` | xUnit |

Looking for one thing? [docs/topic-finder.md](docs/topic-finder.md) lists every topic and where it is.

## Learning objectives
- Write object-oriented C# and prove it with fast unit tests.
- Drive a browser with Selenium 4: find elements reliably, wait correctly, and handle frames, hovers, drag and drop, file uploads and drop-downs.
- Structure UI tests the way teams do: page objects, a driver factory, external configuration, reports, logs and CI.
- Prepare for interviews with the questions and scenarios in [docs/interview-prep.md](docs/interview-prep.md).

## Technology stack
| Area | Choice |
|------|--------|
| Runtime | .NET 10 (LTS, supported to November 2028), C# 14 |
| Browser automation | Selenium WebDriver 4.55 + Selenium Manager (drivers download automatically) |
| Test frameworks | MSTest 4 (assignments 1 and 3), NUnit 5 (assignment 4) |
| Reporting and logging | ExtentReports 5 (Spark), NLog 6 |
| Configuration | `appsettings.json` + environment variables (Microsoft.Extensions.Configuration) |
| Build | SDK-style projects, `Directory.Build.props`, Central Package Management, `.slnx` solution |
| CI | GitHub Actions (Linux + Windows), Azure Pipelines (manual), Dependabot |

## Folder structure
```
learn-selenium-csharp/
├── learn-selenium-csharp.slnx       # solution, projects in learning order
├── Directory.Build.props            # shared target framework and compiler settings
├── Directory.Packages.props         # every NuGet version, in one place
├── global.json                      # pins the .NET 10 SDK
├── Lesson01.CarRental/              # 1. OOP console app
├── Lesson01.CarRental.Tests/        # 1. unit tests for it
├── Lesson02.FormRegistration/       # 2. form automation console app
│   └── Resources/                   #    sample upload image + legacy AutoIt script
├── Lesson03.ActionsClass/           # 3. Actions class tests (MSTest)
│   └── Support/BrowserFactory.cs    #    BROWSER / HEADLESS switches
├── Lesson05.CSharpBasics.Tests/     # 5. C# basics as NUnit tests (no browser)
├── Lesson06.NUnitFramework/         # 6. NUnit features + base test, page objects, local Site/ and Data/
├── Lesson07.ReqnrollBdd/            # 7. Features/*.feature, Steps/, Domain/ShoppingCart.cs
├── Lesson08.ApiTesting/             # 8. PracticeApi (in-memory) and HttpClient tests
├── Lesson09.WebControls/            # 9. every common control on live practice sites (NUnit)
│   ├── Support/                     #    Browser (BROWSER / HEADLESS) and the base test
│   └── Tests/                       #    inputs, pop-ups, mouse and keyboard, tables and waits, files and browser state
├── Lesson10.XunitWebControls/       # 10. the same kind of tests with xUnit
├── Lesson04.EcommerceTdd/           # 4. POM framework (NUnit)
│   ├── Pages/                       #    page objects
│   ├── Tests/                       #    the checkout test
│   ├── Data/                        #    test data record
│   ├── Utilities/                   #    settings, driver factory, waits, NLog
│   ├── appsettings.json             #    safe defaults (no secrets)
│   └── nlog.config
├── docs/                            # roadmap, interview prep, enterprise notes, reports
└── .github/                         # CI, Dependabot, templates
```

## Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (`dotnet --version` shows 10.0.x)
- Google Chrome (Firefox or Edge also work for assignments 3 and 4)
- An IDE: Visual Studio 2026 (or 2022 17.14+), JetBrains Rider, or VS Code with the C# Dev Kit extension

No driver downloads are needed: Selenium Manager fetches the matching ChromeDriver, GeckoDriver or EdgeDriver the first time a test runs.

## Getting started
```bash
git clone https://github.com/logeshlodi/learn-selenium-csharp.git
cd learn-selenium-csharp
dotnet restore learn-selenium-csharp.slnx
dotnet build learn-selenium-csharp.slnx
```

## Running the examples
```bash
# 1. OOP console app and its unit tests (no browser)
dotnet run --project Lesson01.CarRental/Lesson01.CarRental.csproj
dotnet test Lesson01.CarRental.Tests/Lesson01.CarRental.Tests.csproj

# 2. Registration form (opens Chrome)
dotnet run --project Lesson02.FormRegistration/Lesson02.FormRegistration.csproj

# 3. Actions class tests
dotnet test Lesson03.ActionsClass/Lesson03.ActionsClass.csproj

# 4. E-commerce checkout (POM + reports)
dotnet test Lesson04.EcommerceTdd/Lesson04.EcommerceTdd.csproj

# 5 to 8: no browser needed (lesson 6's UI tests use a local page, so they need Chrome)
dotnet test Lesson05.CSharpBasics.Tests/Lesson05.CSharpBasics.Tests.csproj
dotnet test Lesson06.NUnitFramework/Lesson06.NUnitFramework.csproj --filter "TestCategory=Unit"
dotnet test Lesson06.NUnitFramework/Lesson06.NUnitFramework.csproj --filter "TestCategory=Smoke"
dotnet test Lesson07.ReqnrollBdd/Lesson07.ReqnrollBdd.csproj
dotnet test Lesson08.ApiTesting/Lesson08.ApiTesting.csproj

# 9 and 10: every common control, on live practice sites (needs Chrome and the internet)
dotnet test Lesson09.WebControls/Lesson09.WebControls.csproj
dotnet test Lesson10.XunitWebControls/Lesson10.XunitWebControls.csproj

# Everything
dotnet test learn-selenium-csharp.slnx
```

Run a single test with a filter:
```bash
dotnet test Lesson03.ActionsClass/Lesson03.ActionsClass.csproj --filter "Name=TestDragAndDrop"
```

### Headless and other browsers
| Setting | Assignments 2 and 3 | Assignment 4 |
|---------|--------------------|--------------|
| No visible window | `HEADLESS=true` | `ECOM_Headless=true` |
| Browser | `BROWSER=Firefox` or `Edge` (assignment 3) | `ECOM_Browser=Firefox` or `Edge` |

```bash
# Linux / macOS
HEADLESS=true dotnet test Lesson03.ActionsClass/Lesson03.ActionsClass.csproj
# Windows PowerShell
$env:HEADLESS="true"; dotnet test Lesson03.ActionsClass/Lesson03.ActionsClass.csproj
```

## Configuration (assignment 4)
Settings are read in this order, later ones winning:
1. `Lesson04.EcommerceTdd/appsettings.json` (committed defaults, no secrets)
2. `Lesson04.EcommerceTdd/appsettings.local.json` (git-ignored, for your machine)
3. Environment variables prefixed `ECOM_` (CI and secrets)

| Key | Default | Purpose |
|-----|---------|---------|
| `BaseUrl` | `https://demowebshop.tricentis.com/` | Site under test |
| `Browser` | `Chrome` | `Chrome`, `Firefox` or `Edge` |
| `Headless` | `false` | Run without a window |
| `TimeoutSeconds` | `10` | Explicit wait timeout |
| `SearchItem` | `14.1-inch Laptop` | Product to buy |
| `Email`, `Password` | empty | Optional existing account |

With no `Email` and `Password`, the checkout test registers a throwaway customer
(`qa.learner.<random>@example.com`) so it needs no secrets. Never commit a real password.

## Reports, screenshots and logs (assignment 4)
After `dotnet test`, look in `Lesson04.EcommerceTdd/bin/<Configuration>/net10.0/`:
- `Reports/index.html`: ExtentReports Spark report
- `Screenshots/`: PNG captured when a test fails (also linked from the report)
- `Logs/DemoShop_<date>.log`: NLog output

These folders are git-ignored. In CI they are uploaded as the `browser-example-results` artifact.

## CI/CD
- **GitHub Actions** ([ci.yml](.github/workflows/ci.yml)): builds on Ubuntu and Windows with warnings as errors, runs the unit tests (also with code coverage), publishes the lesson 1 console app with `dotnet publish`, then runs assignments 2, 3 and 4 headless in Chrome. It also runs every Monday to catch practice sites that change.
- **Azure Pipelines** ([azure-pipelines.yml](azure-pipelines.yml)): the same build for Azure DevOps, started by hand, with unit tests and code coverage, `dotnet publish` and a pipeline artifact as in the 2023 version.
- **Dependabot**: weekly pull requests for NuGet packages and GitHub Actions.

## IDE setup
- **Visual Studio**: open `learn-selenium-csharp.slnx`; run tests from Test Explorer.
- **Rider**: open `learn-selenium-csharp.slnx`; tests appear in the Unit Tests window.
- **VS Code**: install the recommended extensions when prompted (`.vscode/extensions.json`), then use the Testing panel.

## Troubleshooting
| Problem | Fix |
|---------|-----|
| `NETSDK1045: The current .NET SDK does not support targeting .NET 10.0` | Install the .NET 10 SDK; check `dotnet --list-sdks`. |
| Visual Studio cannot open `learn-selenium-csharp.slnx` | Update to Visual Studio 2022 17.14 or later, or use 2026. |
| `SessionNotCreatedException` / driver version mismatch | Update the browser; Selenium Manager then downloads a matching driver. Behind a proxy, set `HTTPS_PROXY`. |
| `ElementClickInterceptedException` on DEMOQA pages | Ads covered the element; the code scrolls it into view. Run headless or with a larger window. |
| Keyboard copy/paste test fails on macOS | The test uses Cmd on macOS automatically; check that the browser window has focus. |
| Copy/paste test says the paste never reached the permanent address | An advert or a layout shift took the click. The test removes adverts and tries the chords 3 times; keep the browser window in front while it runs. |
| Checkout test: "No Add to cart button in the search results" | The message shows what the search page said. Check `SearchItem` still exists on the shop; the demo shop is sometimes slow, so the page objects wait up to 15 seconds. |
| A practice site is down or changed | See the weekly CI run; update locators in one place (the page object or test). |

## Best practices shown here
- Explicit waits only; no `Thread.Sleep` and no mixing with implicit waits.
- Stable locators (ids and meaningful CSS) over index-based XPath.
- One driver per test, always closed in cleanup (`Quit()`).
- Settings and secrets outside the code.
- Tests that assert the outcome, not just perform clicks.
- Practice sites built for automation, never real production sites.

## Learning roadmap and interview preparation
- [docs/learning-roadmap.md](docs/learning-roadmap.md): the order to study, with what to try next.
- [docs/interview-prep.md](docs/interview-prep.md): beginner to advanced questions per topic, scenarios, mistakes and trade-offs.
- [How to explain this repo in an interview](docs/interview-prep.md#how-to-explain-this-repo-in-an-interview): a two-minute answer, design choices, one problem solved, follow-up questions and what to improve.
- [docs/enterprise-notes.md](docs/enterprise-notes.md): why teams use each approach, and when not to.
- [docs/migration-notes.md](docs/migration-notes.md): what changed from the 2023 version.
- [docs/validation-report.md](docs/validation-report.md): scores, file-by-file review, dependency and risk reports.

## Credits for lessons 5 to 8
The topics came from repositories bookmarked for learning; everything here is written fresh, nothing is copied:
[CSharpLesons](https://github.com/nadvolod/CSharpLesons) (C# through tests, lesson 5),
[LightPomFrameworkTutorial](https://github.com/nadvolod/LightPomFrameworkTutorial) (MIT; a base test for page objects, lesson 6),
[Selenium_CSharp_NUnit](https://github.com/nancytuli19/Selenium_CSharp_NUnit) (smoke and sanity suites, screenshots of failures, lesson 6) and
[SampleSeleniumPOMFramework](https://github.com/AmolLearning/SampleSeleniumPOMFramework) (MIT; SpecFlow and an API layer, lessons 7 and 8).

## Future enhancements
See the "Future improvements" section of the [validation report](docs/validation-report.md#future-improvements).

## Contributing and security
See [CONTRIBUTING.md](CONTRIBUTING.md) and [SECURITY.md](SECURITY.md).

## License
[MIT](LICENSE) © 2026 Logesh

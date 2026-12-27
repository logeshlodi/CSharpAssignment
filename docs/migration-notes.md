# Migration notes: 2023 → December 2026

## Platform
| Item | 2023 | Now | Why |
|------|------|-----|-----|
| Target framework | net6.0 (out of support since Nov 2024) | net10.0 (LTS to Nov 2028) | Supported runtime, C# 14 |
| SDK selection | none | `global.json` (10.0.100, roll forward to latest feature) | Same SDK on every machine |
| Solution | `Assignment.sln` | `learn-selenium-csharp.slnx` | Newer, readable XML format; needs VS 2022 17.14+ or VS 2026 |
| Package versions | in each `.csproj`, different Selenium versions | `Directory.Packages.props` | One version per package |

## Packages
| Package | Old | New | Notes |
|---------|-----|-----|-------|
| Selenium.WebDriver / Support | 4.8.2 and 4.9.0 | 4.55.0 | Selenium Manager handles drivers |
| SeleniumExtras.WaitHelpers | 1.0.2 | removed | Unmaintained; lambda waits instead |
| MSTest.TestAdapter / TestFramework | 2.2.10 | MSTest 4.5.3 (meta-package) | Brings adapter, test SDK and analyzers |
| NUnit | 3.13.3 | 5.0.0 | Classic asserts replaced by `Assert.That` |
| NUnit3TestAdapter | 4.4.2 | 6.4.0 | |
| NUnit.Console, ConsoleRunner, Engine, Runners, V2 extensions, NUnitTestAdapter 2.3 | present | removed | Not needed with `dotnet test` |
| ExtentReports | 4.1.0 | 5.0.4 | `ExtentHtmlReporter` → `ExtentSparkReporter` |
| NLog | 5.1.3 | 6.2.2 | Config loaded automatically from the output folder |
| System.Configuration.ConfigurationManager | 7.0.0 | removed | `appsettings.json` + Microsoft.Extensions.Configuration 11.0.1 |
| Microsoft.NET.Test.Sdk | 17.3.2 / 17.5.0 | 18.13.0 | |
| coverlet.collector | 3.1.2 / 3.2.0 | 10.1.1 | |
| System.Drawing.Common (indirect) | 5.0.0 | pinned 10.0.16 | Critical advisory GHSA-rxg9-xrhp-64gj |

## Code changes that affect how you run things
- Assignment 2 now uses the DEMOQA practice form; the old automationtesting.in page no longer has the form.
- Assignment 3 hover test uses the-internet; spicejet.com was a real airline site.
- Assignment 4 reads settings from `appsettings.json` and `ECOM_` variables, and registers a throwaway customer when no account is given. The old `App.config` is gone.
- Reports, screenshots and logs are written under `bin/<Configuration>/net10.0/` instead of `E:\...`.
- Set `HEADLESS=true` (assignments 2 and 3) or `ECOM_Headless=true` (assignment 4) to run without a window.

## Removed files
- `file_upload.exe` (compiled binary; the `.au3` source stays, now taking the path as an argument)
- `Photo.jpg` (personal photo) → `sample-upload.jpg`
- `Reports/index.html`, ten 2023 failure screenshots (generated output)
- `App.config`, `Extent-Config.xml`, `Utilities/Report.cs` (unused or duplicated)

## Note on git history
Removed files and the old hardcoded login still exist in earlier commits. Removing them from
history needs a history rewrite (for example `git filter-repo`) and a force push.

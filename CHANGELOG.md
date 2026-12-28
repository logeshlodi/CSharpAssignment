# Changelog

## Unreleased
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

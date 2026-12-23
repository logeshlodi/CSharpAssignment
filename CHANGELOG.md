# Changelog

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

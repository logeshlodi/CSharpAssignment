# Enterprise notes: why, when not, and trade-offs

For each significant module: why teams use the approach, when not to, and what it costs.

## Unit tests for domain logic (Lesson01.CarRental.Tests)
- **Why enterprises use it**: catches logic bugs in milliseconds, before any browser starts; the base of the test pyramid.
- **When not to**: trivial getters and setters, or code that is only glue around a framework.
- **Advantages**: fast, stable, runs everywhere. **Disadvantages**: says nothing about the UI.
- **Scalability**: thousands run in seconds. **Maintainability**: high if tests check behaviour, not implementation.
- **Performance**: negligible. **Security**: none.

## Plain Selenium scripts (Lesson02.FormRegistration)
- **Why**: the quickest way to learn the WebDriver API and to spike an automation idea.
- **When not to**: anything that must be maintained; scripts grow into copy-paste without page objects.
- **Advantages**: no framework to learn. **Disadvantages**: no reporting, no parallel runs, no structure.
- **Security**: keep demo passwords obviously fake; never automate real sign-ups.

## Actions class tests (Lesson03.ActionsClass)
- **Why**: hover menus, drag and drop and keyboard shortcuts are real user behaviour that simple clicks miss.
- **When not to**: if the same outcome can be checked through an API or a simpler interaction; Actions are slower and more fragile.
- **Performance**: each action is a round trip to the browser; keep chains short.
- **Cross-platform**: modifier keys differ (Cmd vs Ctrl); headless window sizes change layouts.

## Page Object Model (Lesson04.EcommerceTdd/Pages)
- **Why**: one place per page for locators and actions; a UI change means one edit, not fifty.
- **When not to**: a handful of throwaway checks; or very component-based UIs, where Page Component Model or Screenplay fits better.
- **Advantages**: readable tests, reuse. **Disadvantages**: can become "god objects"; keep pages small.
- **Scalability**: scales to hundreds of tests with a shared component layer.

## Driver factory (WebDriverFactory, BrowserFactory)
- **Why**: browser choice, options, headless and remote execution in one place; tests never `new` a driver.
- **When not to**: a single script.
- **Next step**: return `RemoteWebDriver` for Selenium Grid or a cloud provider from the same method.
- **Security**: grid URLs with keys come from environment variables, never code.

## Configuration and secrets (TestSettings, appsettings.json, ECOM_ variables)
- **Why**: the same tests run on laptops, CI and other environments without code changes.
- **When not to**: never skip it once more than one person or machine runs the tests.
- **Security**: secrets only in environment variables, CI secret stores or a vault; `appsettings.local.json` is git-ignored. Anything committed stays in git history.

## Throwaway test data (RegisterPage)
- **Why**: test isolation and no shared accounts or passwords.
- **When not to**: systems where creating users has side effects (real e-mails, billing). Then seed through an API into a test environment.
- **Trade-off**: slower than reusing one account; much more reliable.

## Reporting and logging (ExtentReports, NLog, screenshots)
- **Why**: a failure in CI must be diagnosable without rerunning it.
- **When not to**: adding several report tools that duplicate each other; pick one human report plus machine-readable TRX/JUnit for CI.
- **Performance**: screenshots only on failure; logs at Info by default.
- **Security**: reports can capture personal data on screen; use fake data and keep artifacts private where needed.

## CI/CD (GitHub Actions, Azure Pipelines, Dependabot)
- **Why**: every change is built and tested the same way; dependency updates arrive as reviewable pull requests.
- **When not to**: running live third-party sites on every commit at scale; prefer a staging environment you control, and keep live checks to a schedule.
- **Scalability**: matrix builds and parallel jobs; sharding for large UI suites.
- **Security**: least-privilege `permissions: contents: read`; secrets via the CI store; NuGet audit fails on vulnerable packages.

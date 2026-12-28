# Find a topic

Every topic in this repository, and where it is.

## C#

| I want to... | Look at |
| --- | --- |
| types, nullable values, strings | [`TypesAndStringsTests`](../Lesson05.CSharpBasics.Tests/TypesAndStringsTests.cs) |
| lists, dictionaries, LINQ | [`CollectionsAndLinqTests`](../Lesson05.CSharpBasics.Tests/CollectionsAndLinqTests.cs) |
| classes, interfaces, inheritance, records | [`ObjectOrientedTests`](../Lesson05.CSharpBasics.Tests/ObjectOrientedTests.cs), [lesson 1](../Lesson01.CarRental) |
| exceptions, `async` and `await` | [`ExceptionsAndAsyncTests`](../Lesson05.CSharpBasics.Tests/ExceptionsAndAsyncTests.cs) |
| delegates, `Func`, `Action`, events | [`DelegatesAndRegexTests`](../Lesson05.CSharpBasics.Tests/DelegatesAndRegexTests.cs) |
| regular expressions | [`DelegatesAndRegexTests`](../Lesson05.CSharpBasics.Tests/DelegatesAndRegexTests.cs) |

## Selenium

| I want to... | Look at |
| --- | --- |
| locators, drop-downs, check boxes, file upload | [lesson 2](../Lesson02.FormRegistration) |
| waits | [lesson 2](../Lesson02.FormRegistration), [`WaitUtils`](../Lesson04.EcommerceTdd/Utilities/WaitUtils.cs) |
| drag and drop, hover, keys, a frame | [lesson 3](../Lesson03.ActionsClass) |
| text fields, text area, buttons, links, drop-downs (also React), check boxes, radios, slider | [`InputsTests`](../Lesson09.WebControls/Tests/InputsTests.cs) |
| alerts, nested frames, a field in a frame, windows and tabs, Shadow DOM, modal, tooltip | [`PagesAndPopupsTests`](../Lesson09.WebControls/Tests/PagesAndPopupsTests.cs) |
| double-click, right-click, hover, drag and drop, keys, scrolling, infinite scroll | [`MouseKeyboardAndScrollTests`](../Lesson09.WebControls/Tests/MouseKeyboardAndScrollTests.cs) |
| sorting a table, a table in pages, a date picker, waits for content that comes and goes | [`TablesDatesAndWaitsTests`](../Lesson09.WebControls/Tests/TablesDatesAndWaitsTests.cs) |
| upload, download, login form, HTTP Basic login, cookies, web storage, screenshots, broken links, location, notifications | [`FilesAndBrowserStateTests`](../Lesson09.WebControls/Tests/FilesAndBrowserStateTests.cs) |

## Test frameworks

| I want to... | Look at |
| --- | --- |
| MSTest | [lesson 1 tests](../Lesson01.CarRental.Tests), [lesson 3](../Lesson03.ActionsClass) |
| NUnit: data rows, CSV, categories, retry, order | [`NUnitFeaturesTests`](../Lesson06.NUnitFramework/Tests/NUnitFeaturesTests.cs) |
| xUnit: facts, theories, a class fixture, test output | [lesson 10](../Lesson10.XunitWebControls) |
| Gherkin with Reqnroll | [lesson 7](../Lesson07.ReqnrollBdd) |
| API tests | [lesson 8](../Lesson08.ApiTesting) |

## Build a framework

| I want to... | Look at |
| --- | --- |
| page objects | [lesson 6](../Lesson06.NUnitFramework/Pages), [lesson 4](../Lesson04.EcommerceTdd/Pages) |
| a screenshot when a test fails | [`BaseUiTest`](../Lesson06.NUnitFramework/Support/BaseUiTest.cs) |
| reports, logging, settings and secrets | [lesson 4](../Lesson04.EcommerceTdd) |
| run it in CI | [ci.yml](../.github/workflows/ci.yml), [azure-pipelines.yml](../azure-pipelines.yml) |

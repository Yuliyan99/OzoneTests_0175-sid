# OzoneTests_0175-сид

QA Automation task – Selenium WebDriver + C# + NUnit + FluentAssertions, Page Object Model, Chrome.

Tests for the online store **Ozone.bg** (https://www.ozone.bg/).

## Structure

```
Pages/
  BasePage.cs                – shared driver, waits, safe click, page-loaded check
  OzoneHomePage.cs           – Ozone home page: open, accept cookies, search
  OzoneSearchResultsPage.cs  – search results page
Tests/
  BaseTest.cs                – starts / closes Chrome for every test, screenshot on failure
  OzoneSearchTests.cs        – the 2 test cases
```

## Test cases

1. **NavigateToOzone_PageShouldBeLoaded** – opens https://www.ozone.bg/ and verifies the page is loaded (URL, title, search field).
2. **SearchForMonopoly_ShouldShowMonopolyProducts** – types "Monopoly" in the search field, clicks the Search button and verifies that Monopoly products are shown.

## Run

Open `OzoneTests_0175-сид.sln` in Visual Studio → **Test → Run All Tests** (Google Chrome must be installed).

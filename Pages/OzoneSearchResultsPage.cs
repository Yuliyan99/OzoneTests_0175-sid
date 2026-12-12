using OpenQA.Selenium;

namespace OzoneTests.Pages;

/// <summary>
/// Page object for the Ozone.bg search results page.
/// </summary>
public class OzoneSearchResultsPage : BasePage
{
    // Locators
    private readonly By _resultsTitle = By.Id("algolia-results-title");   // "Резултати за Monopoly"
    private readonly By _products = By.CssSelector("div.algolia-hit");

    public OzoneSearchResultsPage(IWebDriver driver) : base(driver)
    {
        Wait.Until(d => d.Url.Contains("q="));
        IsPageLoaded();
    }

    public string GetResultsTitle() => WaitUntilVisible(_resultsTitle).Text.Trim();

    public int GetProductsCount()
    {
        WaitUntilVisible(_products);
        return Driver.FindElements(_products).Count(p => p.Displayed);
    }
}

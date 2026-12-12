using OpenQA.Selenium;

namespace OzoneTests.Pages;

/// <summary>
/// Page object for the Ozone.bg home page (https://www.ozone.bg/).
/// </summary>
public class OzoneHomePage : BasePage
{
    public const string Url = "https://www.ozone.bg/";

    // Locators
    private readonly By _backToSiteLink = By.CssSelector("#back-to-site .clever-link");   // seasonal landing page -> real home page
    private readonly By _acceptCookiesButton = By.CssSelector("a.cookiepopup-button_1");   // "Приемам"
    private readonly By _promoPopupClose = By.CssSelector(".ins-element-close-button");    // advertising pop-up "X"
    private readonly By _searchInput = By.CssSelector("input.aa-Input");                   // "Какво ще търсиш днес?"
    private readonly By _searchButton = By.CssSelector("button.aa-SubmitButton");          // magnifier button

    public OzoneHomePage(IWebDriver driver) : base(driver) { }

    public OzoneHomePage Open()
    {
        Driver.Navigate().GoToUrl(Url);
        IsPageLoaded();

        // Sometimes ozone.bg first shows a campaign page with a "Към сайта" button
        if (IsVisible(_backToSiteLink, 3))
        {
            SafeClick(WaitUntilVisible(_backToSiteLink));
            IsPageLoaded();
        }

        CloseIfShown(_acceptCookiesButton);
        CloseIfShown(_promoPopupClose);
        return this;
    }

    public bool IsSearchBoxDisplayed() => IsVisible(_searchInput, 10);

    public OzoneSearchResultsPage SearchFor(string text)
    {
        var input = WaitUntilVisible(_searchInput);
        input.Clear();
        input.SendKeys(text);

        SafeClick(WaitUntilVisible(_searchButton));

        return new OzoneSearchResultsPage(Driver);
    }

    /// <summary>Clicks a cookie / pop-up button if it is shown; ignores it otherwise.</summary>
    private void CloseIfShown(By locator)
    {
        try
        {
            if (IsVisible(locator, 3))
            {
                SafeClick(WaitUntilVisible(locator));
            }
        }
        catch (WebDriverException)
        {
            // Pop-ups are not part of the test - ignore if they cannot be closed
        }
    }
}

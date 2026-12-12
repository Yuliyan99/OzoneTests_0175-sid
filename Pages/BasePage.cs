using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace OzoneTests.Pages;

/// <summary>
/// Common base for all page objects: holds the driver and an explicit wait.
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    /// <summary>Waits until a visible element matching the locator exists, then returns it.</summary>
    protected IWebElement WaitUntilVisible(By locator)
    {
        return Wait.Until(d => d.FindElements(locator).FirstOrDefault(e => e.Displayed));
    }

    /// <summary>Returns true if a visible element shows up within a short time.</summary>
    protected bool IsVisible(By locator, int seconds = 5)
    {
        try
        {
            var shortWait = new WebDriverWait(Driver, TimeSpan.FromSeconds(seconds));
            shortWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            return shortWait.Until(d => d.FindElements(locator).Any(e => e.Displayed));
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    /// <summary>Normal click; if something covers the element, click it via JavaScript.</summary>
    protected void SafeClick(IWebElement element)
    {
        try
        {
            element.Click();
        }
        catch (WebDriverException)
        {
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", element);
        }
    }

    /// <summary>True when the browser reports the document as fully loaded.</summary>
    public bool IsPageLoaded()
    {
        return Wait.Until(d =>
            ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")?.ToString() == "complete");
    }
}

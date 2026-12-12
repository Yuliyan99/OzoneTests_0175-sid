using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace OzoneTests.Tests;

/// <summary>
/// Starts a fresh Chrome browser before every test and closes it afterwards.
/// </summary>
public abstract class BaseTest
{
    protected IWebDriver Driver;

    [SetUp]
    public void SetUp()
    {
        var options = new ChromeOptions();
        options.AddArgument("--start-maximized");
        options.AddArgument("--lang=en-US");
        options.AddArgument("--disable-notifications");
        // Makes websites less likely to show a "verify you are human" page
        options.AddArgument("--disable-blink-features=AutomationControlled");
        options.AddExcludedArgument("enable-automation");

        // Selenium Manager downloads the matching ChromeDriver automatically
        Driver = new ChromeDriver(options);
        Driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);
    }

    [TearDown]
    public void TearDown()
    {
        // On failure: save a screenshot of the browser and attach it to the test result
        if (Driver != null &&
            TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
        {
            var file = Path.Combine(TestContext.CurrentContext.WorkDirectory,
                $"{TestContext.CurrentContext.Test.Name}.png");
            ((ITakesScreenshot)Driver).GetScreenshot().SaveAsFile(file);
            TestContext.AddTestAttachment(file);
        }

        Driver?.Quit();
        Driver?.Dispose();
    }
}

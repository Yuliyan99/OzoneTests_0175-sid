using OzoneTests.Pages;
using FluentAssertions;

namespace OzoneTests.Tests;

[TestFixture]
public class OzoneSearchTests : BaseTest
{
    [Test, Order(1)]
    [Description("Navigate to https://www.ozone.bg/ and verify that the page is loaded")]
    public void NavigateToOzone_PageShouldBeLoaded()
    {
        var homePage = new OzoneHomePage(Driver).Open();

        homePage.IsPageLoaded().Should().BeTrue("the page should finish loading");
        Driver.Url.Should().Contain("ozone.bg");
        Driver.Title.Should().ContainEquivalentOf("ozone");
        homePage.IsSearchBoxDisplayed().Should().BeTrue("the search field should be visible");
    }

    [Test, Order(2)]
    [Description("Type Monopoly in the Search field, click Search and verify that Monopoly products are shown")]
    public void SearchForMonopoly_ShouldShowMonopolyProducts()
    {
        var homePage = new OzoneHomePage(Driver).Open();

        var resultsPage = homePage.SearchFor("Monopoly");

        Driver.Url.Should().Contain("q=Monopoly");
        resultsPage.GetResultsTitle().Should().Contain("Monopoly");
        resultsPage.GetProductsCount().Should().BeGreaterThan(0, "products for Monopoly should be listed");
    }
}

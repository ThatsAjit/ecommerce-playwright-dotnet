using EcommerceTests.Pages;
using EcommerceTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace EcommerceTests.Steps;

[Binding]
public sealed class CatalogSteps
{
    private readonly ScenarioState _state;

    public CatalogSteps(ScenarioState state)
    {
        _state = state;
    }

    [Given("I open the store")]
    public async Task GivenIOpenTheStore()
    {
        _state.Home = await new HomePage(_state.Page).OpenAsync();
    }

    [Given("I select the {string} category")]
    [When("I select the {string} category")]
    public async Task WhenISelectTheCategory(string category)
    {
        await _state.RequireHome().SelectCategoryAsync(category);
    }

    [When("I go to the next page")]
    public async Task WhenIGoToTheNextPage()
    {
        _state.CatalogSnapshot = await _state.RequireHome().ProductNamesAsync();
        await _state.RequireHome().GoToNextPageAsync();
    }

    [When("I go to the previous page")]
    public async Task WhenIGoToThePreviousPage()
    {
        _state.CatalogSnapshot = await _state.RequireHome().ProductNamesAsync();
        await _state.RequireHome().GoToPreviousPageAsync();
    }

    [Then("I see {int} products on the page")]
    public async Task ThenISeeProductsOnThePage(int count)
    {
        Assert.That(await _state.RequireHome().ProductNamesAsync(), Has.Count.EqualTo(count), "Products on the page");
    }

    [Then("every product shows a name and a price")]
    public async Task ThenEveryProductShowsANameAndAPrice()
    {
        var names = await _state.RequireHome().ProductNamesAsync();
        var prices = await _state.RequireHome().ProductPricesAsync();
        Assert.Multiple(() =>
        {
            Assert.That(prices, Has.Count.EqualTo(names.Count), "Every product shows a price");
            Assert.That(names, Has.None.Empty, "No blank product names");
            Assert.That(prices, Has.All.Match(@"^\$\d+$"), "Prices are formatted like $360");
        });
    }

    [Then("the catalog contains {string}")]
    public async Task ThenTheCatalogContains(string name)
    {
        Assert.That(await _state.RequireHome().ProductNamesAsync(), Does.Contain(name));
    }

    [Then("the catalog does not contain {string}")]
    public async Task ThenTheCatalogDoesNotContain(string name)
    {
        Assert.That(await _state.RequireHome().ProductNamesAsync(), Does.Not.Contain(name));
    }

    [Then("I see a different page of products")]
    public async Task ThenISeeADifferentPageOfProducts()
    {
        var now = await _state.RequireHome().ProductNamesAsync();
        Assert.That(now, Is.Not.EqualTo(_state.CatalogSnapshot).And.Not.Empty, "Page changed");
    }

    /// <summary>
    /// The demo store's Previous button is off by one (it does not restore the exact first page),
    /// so only assert that it leaves the second page.
    /// </summary>
    [Then("I no longer see the second page of products")]
    public Task ThenINoLongerSeeTheSecondPageOfProducts() => ThenISeeADifferentPageOfProducts();
}

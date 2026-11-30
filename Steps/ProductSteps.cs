using EcommerceTests.Pages;
using EcommerceTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace EcommerceTests.Steps;

[Binding]
public sealed class ProductSteps
{
    private readonly ScenarioState _state;

    public ProductSteps(ScenarioState state)
    {
        _state = state;
    }

    [When("I open the first product")]
    public async Task WhenIOpenTheFirstProduct()
    {
        var home = _state.RequireHome();
        _state.CatalogCardName = (await home.ProductNamesAsync())[0];
        _state.CatalogCardPrice = (await home.ProductPricesAsync())[0].Replace("$", "");
        _state.Product = await home.OpenProductAsync(_state.CatalogCardName);
    }

    [When("I open the product {string}")]
    public async Task WhenIOpenTheProduct(string name)
    {
        _state.Product = await _state.RequireHome().OpenProductAsync(name);
    }

    [When("I add it to the cart")]
    public async Task WhenIAddItToTheCart()
    {
        var product = _state.RequireProduct();
        _state.AddedProducts[await product.NameAsync()] = await product.PriceAsync();
        await _state.ExpectAlertAsync(() => product.AddToCartAsync());
    }

    /// <summary>Opens the store front, opens the named product and adds it, remembering its price for cart checks.</summary>
    [Given("I add the product {string} to the cart")]
    [When("I add the product {string} to the cart")]
    public async Task WhenIAddTheProductToTheCart(string name)
    {
        _state.Home = await new HomePage(_state.Page).OpenAsync();
        await WhenIOpenTheProduct(name);
        await WhenIAddItToTheCart();
    }

    [Then("the product name and price match the catalog card")]
    public async Task ThenTheProductNameAndPriceMatchTheCatalogCard()
    {
        var product = _state.RequireProduct();
        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await product.NameAsync(), Is.EqualTo(_state.CatalogCardName), "Product name");
            Assert.That(await product.PriceAsync(), Is.EqualTo(_state.CatalogCardPrice), "Product price");
            Assert.That(product.Url, Does.Contain("prod.html?idp_="));
        });
    }

    [Then("the product description is shown")]
    public async Task ThenTheProductDescriptionIsShown()
    {
        Assert.That(await _state.RequireProduct().DescriptionAsync(), Is.Not.Empty, "Description is shown");
    }

    [Then("I see the alert {string}")]
    public void ThenISeeTheAlert(string expected)
    {
        Assert.That(_state.LastAlert, Is.EqualTo(expected), "Alert text");
    }
}

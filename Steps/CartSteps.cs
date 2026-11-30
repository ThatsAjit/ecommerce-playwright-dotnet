using EcommerceTests.Pages;
using EcommerceTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace EcommerceTests.Steps;

[Binding]
public sealed class CartSteps
{
    private readonly ScenarioState _state;

    public CartSteps(ScenarioState state)
    {
        _state = state;
    }

    [Given("I open the cart")]
    [When("I open the cart")]
    public async Task WhenIOpenTheCart()
    {
        var cart = _state.Product is not null
            ? await _state.Product.OpenCartAsync()
            : await new HomePage(_state.Page).OpenCartAsync();
        await cart.WaitForItemsAsync(_state.AddedProducts.Count);
        _state.Cart = cart;
        if (_state.AddedProducts.Count > 0)
        {
            _state.CartTotal = await cart.TotalAsync();
        }
    }

    [When("I delete {string} from the cart")]
    public async Task WhenIDeleteFromTheCart(string name)
    {
        await _state.RequireCart().DeleteItemAsync(name);
        _state.AddedProducts.Remove(name);
    }

    [Then("the cart contains only {string}")]
    public async Task ThenTheCartContainsOnly(string name)
    {
        Assert.That(await _state.RequireCart().ItemNamesAsync(), Is.EqualTo(new[] { name }), "Cart rows");
    }

    [Then("the cart has {int} items")]
    public async Task ThenTheCartHasItems(int count)
    {
        Assert.That(await _state.RequireCart().Rows.CountAsync(), Is.EqualTo(count), "Cart rows");
    }

    [Then("the cart is empty")]
    public async Task ThenTheCartIsEmpty()
    {
        Assert.That(await _state.RequireCart().Rows.CountAsync(), Is.Zero, "Cart rows");
    }

    [Then("each cart row shows the product's listed price")]
    public async Task ThenEachCartRowShowsTheProductsListedPrice()
    {
        var cart = _state.RequireCart();
        var expected = (await cart.ItemNamesAsync()).Select(n => _state.AddedProducts[n]).ToList();
        Assert.That(await cart.ItemPricesAsync(), Is.EqualTo(expected), "Row prices");
    }

    [Then("the cart total equals the sum of the item prices")]
    public async Task ThenTheCartTotalEqualsTheSumOfTheItemPrices()
    {
        Assert.That(int.Parse(await _state.RequireCart().TotalAsync()), Is.EqualTo(_state.ExpectedCartTotal), "Cart total");
    }
}

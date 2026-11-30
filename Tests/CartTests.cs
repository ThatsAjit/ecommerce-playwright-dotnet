using EcommerceTests.Pages;
using EcommerceTests.Support;

namespace EcommerceTests.Tests;

public class CartTests : BaseTest
{
    [Test(Description = "A product added from its detail page appears in the cart with the right price and total")]
    public async Task AddedProductAppearsInCart()
    {
        var home = await OpenStoreAsync();
        var product = await home.OpenProductAsync("Samsung galaxy s6");
        var price = await product.PriceAsync();
        await ExpectAlertAsync(() => product.AddToCartAsync());

        var cart = await product.OpenCartAsync();
        await cart.WaitForItemsAsync(1);

        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await cart.ItemNamesAsync(), Is.EqualTo(new[] { "Samsung galaxy s6" }));
            Assert.That(await cart.ItemPricesAsync(), Is.EqualTo(new[] { price }));
            Assert.That(await cart.TotalAsync(), Is.EqualTo(price), "Total equals the single item price");
        });
    }

    [Test(Description = "Cart total is the sum of all items added")]
    public async Task CartTotalIsSumOfItems()
    {
        var (cart, prices) = await CartWithAsync("Samsung galaxy s6", "Nokia lumia 1520");

        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await cart.Rows.CountAsync(), Is.EqualTo(2));
            Assert.That(int.Parse(await cart.TotalAsync()), Is.EqualTo(prices.Sum()), "Total = sum of items");
        });
    }

    [Test(Description = "Deleting an item removes it from the cart and updates the total")]
    public async Task DeleteItemUpdatesCart()
    {
        var (cart, prices) = await CartWithAsync("Samsung galaxy s6", "Nokia lumia 1520");

        await cart.DeleteItemAsync("Samsung galaxy s6");

        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await cart.ItemNamesAsync(), Is.EqualTo(new[] { "Nokia lumia 1520" }));
            Assert.That(await cart.TotalAsync(), Is.EqualTo(prices[1].ToString()), "Total after delete");
        });
    }

    [Test(Description = "A fresh session has an empty cart")]
    public async Task NewSessionHasEmptyCart()
    {
        var home = await OpenStoreAsync();
        var cart = await home.OpenCartAsync();
        await cart.WaitForItemsAsync(0);

        Assert.That(await cart.Rows.CountAsync(), Is.Zero);
    }

    /// <summary>Adds each named product from its detail page and lands on the cart with all rows rendered.</summary>
    private async Task<(CartPage Cart, List<int> Prices)> CartWithAsync(params string[] productNames)
    {
        var prices = new List<int>();
        ProductPage? product = null;
        foreach (var name in productNames)
        {
            var home = await OpenStoreAsync();
            product = await home.OpenProductAsync(name);
            prices.Add(int.Parse(await product.PriceAsync()));
            await ExpectAlertAsync(() => product.AddToCartAsync());
        }
        var cart = await product!.OpenCartAsync();
        await cart.WaitForItemsAsync(productNames.Length);
        return (cart, prices);
    }
}

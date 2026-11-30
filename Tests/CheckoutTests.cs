using EcommerceTests.Pages;
using EcommerceTests.Support;
using static Microsoft.Playwright.Assertions;

namespace EcommerceTests.Tests;

public class CheckoutTests : BaseTest
{
    [Test(Description = "Place Order modal shows the cart total")]
    public async Task OrderModalShowsTotal()
    {
        var cart = await CartWithOneItemAsync("Nexus 6");
        var total = await cart.TotalAsync();

        await cart.OpenOrderModalAsync();

        Assert.That(await cart.ModalTotalAsync(), Is.EqualTo(total), "Modal total matches cart total");
    }

    [Test(Description = "Completing the order form shows a purchase confirmation with the right amount")]
    public async Task SuccessfulPurchaseShowsConfirmation()
    {
        var cart = await CartWithOneItemAsync("Nexus 6");
        var total = await cart.TotalAsync();

        await cart.OpenOrderModalAsync();
        await cart.FillOrderFormAsync("Test User", "USA", "Austin", "4111111111111111", "12", "2027");
        await cart.ClickPurchaseAsync();

        await Expect(cart.Confirmation).ToBeVisibleAsync();
        await Expect(cart.ConfirmationTitle).ToHaveTextAsync("Thank you for your purchase!");
        var details = await cart.ConfirmationDetails.InnerTextAsync();
        Assert.Multiple(() =>
        {
            Assert.That(details, Does.Contain($"Amount: {total} USD"));
            Assert.That(details, Does.Contain("Name: Test User"));
            Assert.That(details, Does.Contain("Card Number: 4111111111111111"));
        });

        var home = await cart.ConfirmPurchaseAsync();
        Assert.That(home.Url, Does.Contain("index.html"), "Back on the store front after OK");
    }

    [Test(Description = "Purchase without name and card is rejected")]
    public async Task PurchaseWithoutRequiredFieldsIsRejected()
    {
        var cart = await CartWithOneItemAsync("Nexus 6");

        await cart.OpenOrderModalAsync();
        var alert = await ExpectAlertAsync(() => cart.ClickPurchaseAsync());

        Assert.That(alert, Is.EqualTo("Please fill out Name and Creditcard."));
    }

    private async Task<CartPage> CartWithOneItemAsync(string productName)
    {
        var home = await OpenStoreAsync();
        var product = await home.OpenProductAsync(productName);
        await ExpectAlertAsync(() => product.AddToCartAsync());
        var cart = await product.OpenCartAsync();
        return await cart.WaitForItemsAsync(1);
    }
}

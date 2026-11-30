using EcommerceTests.Support;
using NUnit.Framework;
using Reqnroll;
using static Microsoft.Playwright.Assertions;

namespace EcommerceTests.Steps;

[Binding]
public sealed class CheckoutSteps
{
    private readonly ScenarioState _state;

    public CheckoutSteps(ScenarioState state)
    {
        _state = state;
    }

    [When("I click Place Order")]
    public async Task WhenIClickPlaceOrder()
    {
        await _state.RequireCart().OpenOrderModalAsync();
    }

    [When("I fill the order form with:")]
    public async Task WhenIFillTheOrderFormWith(DataTable table)
    {
        // Reqnroll treats the first row as a header; this table is vertical key/value pairs, so include it.
        var form = table.Rows.ToDictionary(r => r[0], r => r[1]);
        form[table.Header.ElementAt(0)] = table.Header.ElementAt(1);
        await _state.RequireCart().FillOrderFormAsync(
            form["name"], form["country"], form["city"], form["card"], form["month"], form["year"]);
    }

    /// <summary>Either a confirmation dialog (valid form) or a JS alert (missing fields) follows the click.</summary>
    [When("I click Purchase")]
    public async Task WhenIClickPurchase()
    {
        var cart = _state.RequireCart();
        var alertsBefore = _state.Alerts.Count;
        await cart.ClickPurchaseAsync();

        var deadline = DateTime.UtcNow.AddSeconds(10);
        while (DateTime.UtcNow < deadline)
        {
            if (_state.Alerts.Count > alertsBefore)
            {
                _state.LastAlert = _state.Alerts[^1];
                return;
            }
            if (await cart.Confirmation.IsVisibleAsync())
            {
                return;
            }
            await Task.Delay(100);
        }
        throw new TimeoutException("Neither a purchase confirmation nor an alert appeared after clicking Purchase");
    }

    [When("I confirm the purchase")]
    public async Task WhenIConfirmThePurchase()
    {
        _state.Home = await _state.RequireCart().ConfirmPurchaseAsync();
    }

    [Then("the order form shows the cart total")]
    public async Task ThenTheOrderFormShowsTheCartTotal()
    {
        Assert.That(await _state.RequireCart().ModalTotalAsync(), Is.EqualTo(_state.CartTotal), "Modal total");
    }

    [Then("I see the purchase confirmation {string}")]
    public async Task ThenISeeThePurchaseConfirmation(string title)
    {
        var cart = _state.RequireCart();
        await Expect(cart.Confirmation).ToBeVisibleAsync();
        await Expect(cart.ConfirmationTitle).ToHaveTextAsync(title);
    }

    [Then("the confirmation shows the cart total, {string} and card {string}")]
    public async Task ThenTheConfirmationShowsTheCartTotalNameAndCard(string name, string card)
    {
        var details = await _state.RequireCart().ConfirmationDetails.InnerTextAsync();
        Assert.Multiple(() =>
        {
            Assert.That(details, Does.Contain($"Amount: {_state.CartTotal} USD"));
            Assert.That(details, Does.Contain($"Name: {name}"));
            Assert.That(details, Does.Contain($"Card Number: {card}"));
        });
    }

    [Then("I am back on the store front")]
    public void ThenIAmBackOnTheStoreFront()
    {
        Assert.That(_state.RequireHome().Url, Does.Contain("index.html"));
    }
}

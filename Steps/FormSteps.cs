using EcommerceTests.Pages;
using EcommerceTests.Support;
using Microsoft.Playwright;
using Reqnroll;
using static Microsoft.Playwright.Assertions;

namespace EcommerceTests.Steps;

/// <summary>The pop-up forms: their titles and labels, blank submissions, the Close button, and the cart after a purchase.</summary>
[Binding]
public sealed class FormSteps
{
    private readonly ScenarioState _state;

    public FormSteps(ScenarioState state)
    {
        _state = state;
    }

    private AccountBar Bar => new(_state.Page);

    [When("I open the {string} form")]
    public async Task WhenIOpenTheForm(string form)
    {
        await Bar.OpenFormAsync(form);
    }

    [When("I submit the {string} form blank")]
    public async Task WhenISubmitTheFormBlank(string form)
    {
        await _state.ExpectAlertAsync(() => Bar.SubmitFormBlankAsync(form));
    }

    [When("I close the {string} form")]
    public async Task WhenICloseTheForm(string form)
    {
        await Bar.CloseFormAsync(form);
    }

    [Then("the form is titled {string} and asks for:")]
    public async Task ThenTheFormIsTitledAndAsksFor(string title, DataTable table)
    {
        // The opener's name and the title differ for Contact ("New message"), so find the form by its title.
        var form = title == "New message" ? "Contact" : title;
        var expected = new List<string> { table.Header.First() };
        expected.AddRange(table.Rows.Select(r => r[0]));
        await Expect(Bar.FormTitle(form)).ToHaveTextAsync(title);
        Assert.That(await Bar.FormLabelsAsync(form), Is.EqualTo(expected), "Form labels");
    }

    [Then("the {string} form is hidden")]
    public async Task ThenTheFormIsHidden(string form)
    {
        await Expect(Bar.Form(form)).ToBeHiddenAsync();
    }

    /// <summary>
    /// The cart fills in after the page has loaded, so an empty table straight after opening proves nothing:
    /// wait for the cart request to finish, then give the rows a moment to render before counting them.
    /// </summary>
    [Then("my cart is empty when I open it again")]
    public async Task ThenMyCartIsEmptyWhenIOpenItAgain()
    {
        var cart = await new HomePage(_state.Page).OpenCartAsync();
        await _state.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _state.Page.WaitForTimeoutAsync(1500);
        Assert.That(await cart.Rows.CountAsync(), Is.Zero, "Cart rows after the purchase");
    }
}

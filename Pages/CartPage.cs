using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace EcommerceTests.Pages;

/// <summary>Shopping cart (cart.html) including the Place Order modal and purchase confirmation.</summary>
public class CartPage : BasePage
{
    public CartPage(IPage page) : base(page)
    {
    }

    public ILocator Rows => Page.Locator("#tbodyid tr.success");
    public ILocator RowNames => Page.Locator("#tbodyid tr.success td:nth-child(2)");
    public ILocator RowPrices => Page.Locator("#tbodyid tr.success td:nth-child(3)");
    public ILocator Total => Page.Locator("#totalp");
    private ILocator PlaceOrderButton => Page.Locator("button[data-target='#orderModal']");

    public ILocator OrderModal => Page.Locator("#orderModal");
    private ILocator NameInput => Page.Locator("#name");
    private ILocator CountryInput => Page.Locator("#country");
    private ILocator CityInput => Page.Locator("#city");
    private ILocator CardInput => Page.Locator("#card");
    private ILocator MonthInput => Page.Locator("#month");
    private ILocator YearInput => Page.Locator("#year");
    public ILocator ModalTotal => Page.Locator("#totalm");
    private ILocator PurchaseButton => Page.Locator("#orderModal button.btn-primary");

    public ILocator Confirmation => Page.Locator(".sweet-alert.visible");
    public ILocator ConfirmationTitle => Confirmation.Locator("h2");
    public ILocator ConfirmationDetails => Confirmation.Locator("p");
    private ILocator ConfirmationOk => Confirmation.Locator("button.confirm");

    /// <summary>The cart is populated asynchronously; wait until the expected number of rows is rendered.</summary>
    public async Task<CartPage> WaitForItemsAsync(int expectedCount)
    {
        await Expect(Rows).ToHaveCountAsync(expectedCount);
        if (expectedCount > 0)
        {
            await Expect(Total).Not.ToBeEmptyAsync();
        }
        return this;
    }

    public async Task<IReadOnlyList<string>> ItemNamesAsync() =>
        (await RowNames.AllInnerTextsAsync()).Select(t => t.Trim()).ToList();

    public async Task<IReadOnlyList<string>> ItemPricesAsync() =>
        (await RowPrices.AllInnerTextsAsync()).Select(t => t.Trim()).ToList();

    public async Task<string> TotalAsync() => (await Total.InnerTextAsync()).Trim();

    public async Task<CartPage> DeleteItemAsync(string name)
    {
        var before = await Rows.CountAsync();
        await Rows.Filter(new() { HasText = name }).GetByRole(AriaRole.Link, new() { Name = "Delete" }).ClickAsync();
        await Expect(Rows).ToHaveCountAsync(before - 1);
        return this;
    }

    public async Task<CartPage> OpenOrderModalAsync()
    {
        await PlaceOrderButton.ClickAsync();
        await Expect(OrderModal).ToBeVisibleAsync();
        await Expect(NameInput).ToBeVisibleAsync();
        return this;
    }

    public async Task<string> ModalTotalAsync() =>
        (await ModalTotal.InnerTextAsync()).Replace("Total:", "").Trim();

    public async Task<CartPage> FillOrderFormAsync(string name, string country, string city, string card, string month, string year)
    {
        await NameInput.FillAsync(name);
        await CountryInput.FillAsync(country);
        await CityInput.FillAsync(city);
        await CardInput.FillAsync(card);
        await MonthInput.FillAsync(month);
        await YearInput.FillAsync(year);
        return this;
    }

    public async Task<CartPage> ClickPurchaseAsync()
    {
        await PurchaseButton.ClickAsync();
        return this;
    }

    public async Task<HomePage> ConfirmPurchaseAsync()
    {
        await ConfirmationOk.ClickAsync();
        await Page.WaitForURLAsync("**/index.html");
        var home = new HomePage(Page);
        await home.WaitForProductsAsync();
        return home;
    }
}

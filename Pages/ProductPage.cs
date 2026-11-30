using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace EcommerceTests.Pages;

/// <summary>Product detail page (prod.html?idp_=N).</summary>
public partial class ProductPage : BasePage
{
    public ProductPage(IPage page) : base(page)
    {
    }

    public ILocator Name => Page.Locator("#tbodyid h2.name");
    public ILocator Price => Page.Locator("#tbodyid h3.price-container");
    public ILocator AddToCartButton => Page.Locator("#tbodyid a.btn-success");
    public ILocator Description => Page.Locator("#more-information");

    public async Task<ProductPage> WaitForLoadAsync()
    {
        await Name.WaitForAsync();
        await AddToCartButton.WaitForAsync();
        return this;
    }

    public async Task<string> NameAsync() => (await Name.InnerTextAsync()).Trim();

    /// <summary>Numeric price only, e.g. "360" from "$360 *includes tax".</summary>
    public async Task<string> PriceAsync() => NonDigits().Replace(await Price.InnerTextAsync(), "");

    public async Task<string> DescriptionAsync() => (await Description.InnerTextAsync()).Trim();

    /// <summary>Clicks Add to cart. The confirmation alert is captured by BaseTest.Alerts.</summary>
    public async Task AddToCartAsync()
    {
        await AddToCartButton.ClickAsync();
    }

    [GeneratedRegex("[^0-9]")]
    private static partial Regex NonDigits();
}

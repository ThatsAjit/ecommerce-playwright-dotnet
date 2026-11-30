using Microsoft.Playwright;

namespace EcommerceTests.Pages;

/// <summary>Store front: product catalog, category filter and pagination.</summary>
public class HomePage : BasePage
{
    public HomePage(IPage page) : base(page)
    {
    }

    public ILocator ProductCards => Page.Locator("#tbodyid .card");
    public ILocator ProductTitles => Page.Locator("#tbodyid .card-title a");
    public ILocator ProductPrices => Page.Locator("#tbodyid .card-block h5");
    private ILocator NextButton => Page.Locator("#next2");
    private ILocator PreviousButton => Page.Locator("#prev2");

    public async Task<HomePage> OpenAsync()
    {
        await Page.GotoAsync("/index.html");
        await WaitForProductsAsync();
        return this;
    }

    public async Task<HomePage> WaitForProductsAsync()
    {
        await ProductCards.First.WaitForAsync();
        return this;
    }

    public async Task<IReadOnlyList<string>> ProductNamesAsync() =>
        (await ProductTitles.AllInnerTextsAsync()).Select(t => t.Trim()).ToList();

    public async Task<IReadOnlyList<string>> ProductPricesAsync() =>
        (await ProductPrices.AllInnerTextsAsync()).Select(t => t.Trim()).ToList();

    /// <summary>Category link text as shown in the sidebar: Phones, Laptops or Monitors.</summary>
    public async Task<HomePage> SelectCategoryAsync(string category)
    {
        var before = await ProductNamesAsync();
        await Page.Locator("#itemc", new() { HasText = category }).ClickAsync();
        await WaitForCatalogChangeAsync(before);
        return this;
    }

    public async Task<HomePage> GoToNextPageAsync() => await PageAsync(NextButton);

    public async Task<HomePage> GoToPreviousPageAsync() => await PageAsync(PreviousButton);

    private async Task<HomePage> PageAsync(ILocator button)
    {
        var before = await ProductNamesAsync();
        await button.ScrollIntoViewIfNeededAsync();
        await button.ClickAsync();
        await WaitForCatalogChangeAsync(before);
        return this;
    }

    private async Task WaitForCatalogChangeAsync(IReadOnlyList<string> before)
    {
        await Page.WaitForFunctionAsync(
            @"prev => {
                const now = [...document.querySelectorAll('#tbodyid .card-title a')].map(a => a.textContent.trim());
                return now.length > 0 && JSON.stringify(now) !== JSON.stringify(prev);
            }",
            before.ToArray());
    }

    public async Task<ProductPage> OpenProductAsync(string name)
    {
        await Page.Locator("a.hrefch", new() { HasText = name }).First.ClickAsync();
        var product = new ProductPage(Page);
        await product.WaitForLoadAsync();
        return product;
    }

    public async Task<ProductPage> OpenFirstProductAsync() =>
        await OpenProductAsync((await ProductNamesAsync())[0]);
}

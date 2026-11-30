using Microsoft.Playwright;

namespace EcommerceTests.Pages;

public abstract class BasePage
{
    protected BasePage(IPage page)
    {
        Page = page;
    }

    public IPage Page { get; }

    public string Url => Page.Url;

    protected ILocator CartLink => Page.Locator("#cartur");

    public async Task<CartPage> OpenCartAsync()
    {
        await CartLink.ClickAsync();
        return new CartPage(Page);
    }
}

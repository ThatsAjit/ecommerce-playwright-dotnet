using Microsoft.Playwright;

namespace EcommerceTests.Pages;

/// <summary>The parts of the store front around the catalog: category menu, carousel, navigation bar, footer and About us modal.</summary>
public class StoreFront : BasePage
{
    public StoreFront(IPage page) : base(page)
    {
    }

    public async Task<string> CategoryHeaderAsync() => (await Page.Locator("#cat").InnerTextAsync()).Trim();

    public async Task<IReadOnlyList<string>> CategoriesAsync()
    {
        await Page.Locator("#itemc").First.WaitForAsync();
        return (await Page.Locator("#itemc").AllInnerTextsAsync()).Select(t => t.Trim()).ToList();
    }

    /// <summary>The alt text of every carousel slide, in order, whether or not the slide is currently showing.</summary>
    public async Task<IReadOnlyList<string>> CarouselSlidesAsync()
    {
        var slides = new List<string>();
        foreach (var img in await Page.Locator("#carouselExampleIndicators .carousel-item img").AllAsync())
        {
            slides.Add(await img.GetAttributeAsync("alt") ?? "");
        }
        return slides;
    }

    public async Task<IReadOnlyList<string>> VisibleNavLinksAsync()
    {
        await Page.Locator("#login2").WaitForAsync();
        var links = new List<string>();
        foreach (var link in await Page.Locator("#navbarExample a.nav-link").AllAsync())
        {
            if (!await link.IsVisibleAsync())
            {
                continue;
            }
            var text = (await link.InnerTextAsync()).Replace("(current)", "").Trim();
            if (text.Length > 0)
            {
                links.Add(text);
            }
        }
        return links;
    }

    public Task<string> TitleAsync() => Page.TitleAsync();

    /// <summary>The footer's text: the About Us and Get in Touch columns plus the copyright line.</summary>
    public async Task<string> FooterTextAsync()
    {
        var info = Page.Locator("#fotcont");
        await info.ScrollIntoViewIfNeededAsync();
        return await info.InnerTextAsync() + "\n" + await Page.Locator("footer").InnerTextAsync();
    }

    /// <summary>Clicks Home in the navigation bar and waits for the catalog to load again.</summary>
    public async Task<HomePage> FollowHomeLinkAsync()
    {
        await Page.Locator("#navbarExample a.nav-link[href='index.html']").ClickAsync();
        await Page.WaitForURLAsync("**/index.html");
        return await new HomePage(Page).WaitForProductsAsync();
    }

    public async Task OpenAboutUsAsync()
    {
        await Page.Locator("a[data-target='#videoModal']").ClickAsync();
        await Page.Locator("#videoModalLabel").WaitForAsync();
    }

    public async Task<string> AboutUsTitleAsync() => (await Page.Locator("#videoModalLabel").InnerTextAsync()).Trim();

    public async Task<bool> HasVideoPlayerAsync() => await Page.Locator("#videoModal video").CountAsync() > 0;

    public async Task<IReadOnlyList<string>> CartHeadersAsync()
    {
        await Page.Locator("table thead th").First.WaitForAsync();
        return (await Page.Locator("table thead th").AllInnerTextsAsync()).Select(t => t.Trim()).ToList();
    }
}

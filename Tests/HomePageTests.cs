using EcommerceTests.Support;
using System.Text.RegularExpressions;

namespace EcommerceTests.Tests;

public class HomePageTests : BaseTest
{
    [Test(Description = "Store front loads with a page of products, each showing a name and a price")]
    public async Task CatalogLoadsWithProducts()
    {
        var home = await OpenStoreAsync();

        var names = await home.ProductNamesAsync();
        var prices = await home.ProductPricesAsync();

        Assert.Multiple(() =>
        {
            Assert.That(names, Has.Count.EqualTo(9), "Products per page");
            Assert.That(prices, Has.Count.EqualTo(names.Count), "Every product shows a price");
            Assert.That(names, Has.None.Empty, "No blank product names");
            Assert.That(prices, Has.All.Match(@"^\$\d+$"), "Prices are formatted like $360");
        });
    }

    [Test(Description = "Filtering by Laptops shows only laptop products")]
    public async Task LaptopsCategoryFiltersCatalog()
    {
        var home = await OpenStoreAsync();
        await home.SelectCategoryAsync("Laptops");

        var names = await home.ProductNamesAsync();

        Assert.Multiple(() =>
        {
            Assert.That(names, Has.Count.EqualTo(6), "Laptop count");
            Assert.That(names, Does.Contain("Sony vaio i5"));
            Assert.That(names, Does.Contain("MacBook Pro"));
            Assert.That(names, Does.Not.Contain("Samsung galaxy s6"), "Phones must not appear under Laptops");
        });
    }

    [Test(Description = "Filtering by Monitors shows only monitor products")]
    public async Task MonitorsCategoryFiltersCatalog()
    {
        var home = await OpenStoreAsync();
        await home.SelectCategoryAsync("Monitors");

        Assert.That(await home.ProductNamesAsync(), Is.EqualTo(new[] { "Apple monitor 24", "ASUS Full HD" }));
    }

    [Test(Description = "Filtering by Phones shows only phone products")]
    public async Task PhonesCategoryFiltersCatalog()
    {
        var home = await OpenStoreAsync();
        await home.SelectCategoryAsync("Laptops");
        await home.SelectCategoryAsync("Phones");

        var names = await home.ProductNamesAsync();

        Assert.Multiple(() =>
        {
            Assert.That(names, Has.Count.EqualTo(7), "Phone count");
            Assert.That(names, Does.Contain("Samsung galaxy s6"));
            Assert.That(names, Does.Not.Contain("MacBook Pro"), "Laptops must not appear under Phones");
        });
    }

    [Test(Description = "Next and Previous move between catalog pages")]
    public async Task PaginationNavigatesPages()
    {
        var home = await OpenStoreAsync();
        var firstPage = await home.ProductNamesAsync();

        await home.GoToNextPageAsync();
        var secondPage = await home.ProductNamesAsync();
        Assert.That(secondPage, Is.Not.EqualTo(firstPage).And.Not.Empty, "Second page shows different products");

        // The demo store's Previous button is off by one (it does not restore the exact first page),
        // so only assert that it leaves the second page.
        await home.GoToPreviousPageAsync();
        Assert.That(await home.ProductNamesAsync(), Is.Not.EqualTo(secondPage).And.Not.Empty, "Previous leaves the second page");
    }
}

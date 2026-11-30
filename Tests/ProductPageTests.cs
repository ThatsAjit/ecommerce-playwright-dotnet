using EcommerceTests.Support;

namespace EcommerceTests.Tests;

public class ProductPageTests : BaseTest
{
    [Test(Description = "Product page shows the same name and price as the catalog card")]
    public async Task ProductDetailsMatchCatalog()
    {
        var home = await OpenStoreAsync();
        var expectedName = (await home.ProductNamesAsync())[0];
        var expectedPrice = (await home.ProductPricesAsync())[0].Replace("$", "");

        var product = await home.OpenProductAsync(expectedName);

        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await product.NameAsync(), Is.EqualTo(expectedName), "Product name");
            Assert.That(await product.PriceAsync(), Is.EqualTo(expectedPrice), "Product price");
            Assert.That(await product.DescriptionAsync(), Is.Not.Empty, "Description is shown");
            Assert.That(product.Url, Does.Contain("prod.html?idp_="));
        });
    }

    [Test(Description = "Adding a product shows a confirmation alert")]
    public async Task AddToCartShowsConfirmation()
    {
        var home = await OpenStoreAsync();
        var product = await home.OpenProductAsync("Nexus 6");

        var alert = await ExpectAlertAsync(() => product.AddToCartAsync());

        Assert.That(alert, Is.EqualTo("Product added"));
    }
}

using EcommerceTests.Pages;
using EcommerceTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace EcommerceTests.Steps;

/// <summary>Category menu, carousel, navigation bar, footer, About us modal and the cart's column headings.</summary>
[Binding]
public sealed class StoreFrontSteps
{
    private readonly ScenarioState _state;

    public StoreFrontSteps(ScenarioState state)
    {
        _state = state;
    }

    private StoreFront Front => new(_state.Page);

    [When("I follow the Home link")]
    public async Task WhenIFollowTheHomeLink() => _state.Home = await Front.FollowHomeLinkAsync();

    [When("I open the About us modal")]
    public Task WhenIOpenTheAboutUsModal() => Front.OpenAboutUsAsync();

    [Then("the category menu is headed {string} and lists:")]
    public async Task ThenTheCategoryMenuIsHeadedAndLists(string header, DataTable table)
    {
        Assert.That(await Front.CategoryHeaderAsync(), Is.EqualTo(header), "Category menu header");
        Assert.That(await Front.CategoriesAsync(), Is.EqualTo(Column(table)), "Categories");
    }

    [Then("the carousel has the slides:")]
    public async Task ThenTheCarouselHasTheSlides(DataTable table) =>
        Assert.That(await Front.CarouselSlidesAsync(), Is.EqualTo(Column(table)), "Carousel slides");

    [Then("the visible navigation links are:")]
    public async Task ThenTheVisibleNavigationLinksAre(DataTable table) =>
        Assert.That(await Front.VisibleNavLinksAsync(), Is.EqualTo(Column(table)), "Navigation links");

    [Then("the page title is {string}")]
    public async Task ThenThePageTitleIs(string title) => Assert.That(await Front.TitleAsync(), Is.EqualTo(title), "Page title");

    [Then("the footer shows:")]
    public async Task ThenTheFooterShows(DataTable table)
    {
        var footer = await Front.FooterTextAsync();
        foreach (var line in Column(table))
        {
            Assert.That(footer, Does.Contain(line), "Footer line");
        }
    }

    [Then("the modal is titled {string} and holds a video player")]
    public async Task ThenTheModalIsTitledAndHoldsAVideoPlayer(string title)
    {
        Assert.That(await Front.AboutUsTitleAsync(), Is.EqualTo(title), "About us modal title");
        Assert.That(await Front.HasVideoPlayerAsync(), Is.True, "No video player in the About us modal");
    }

    [Then("the cart table has the columns:")]
    public async Task ThenTheCartTableHasTheColumns(DataTable table) =>
        Assert.That(await Front.CartHeadersAsync(), Is.EqualTo(Column(table)), "Cart columns");

    private static List<string> Column(DataTable table)
    {
        var list = new List<string> { table.Header.First() };
        list.AddRange(table.Rows.Select(r => r[0]));
        return list;
    }
}

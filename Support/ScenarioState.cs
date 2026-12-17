using EcommerceTests.Pages;
using Microsoft.Playwright;

namespace EcommerceTests.Support;

/// <summary>
/// State shared between step classes within one scenario. Reqnroll's context injection creates
/// a fresh instance per scenario and passes it to every binding class that takes it in its constructor.
/// </summary>
public class ScenarioState
{
    public IPage Page { get; set; } = null!;
    public HomePage? Home { get; set; }
    public ProductPage? Product { get; set; }
    public CartPage? Cart { get; set; }

    /// <summary>Product name to numeric price for everything added to the cart in this scenario, in order.</summary>
    public Dictionary<string, string> AddedProducts { get; } = new();

    /// <summary>Messages from every JS alert raised during the scenario, most recent last.</summary>
    public List<string> Alerts { get; } = new();

    public IReadOnlyList<string> CatalogSnapshot { get; set; } = Array.Empty<string>();
    public string? CatalogCardName { get; set; }
    public string? CatalogCardPrice { get; set; }
    public string? LastAlert { get; set; }
    /// <summary>Username registered by "I sign up as a new user" in this scenario.</summary>
    public string? Username { get; set; }
    public string? CartTotal { get; set; }

    public int ExpectedCartTotal => AddedProducts.Values.Sum(int.Parse);

    public HomePage RequireHome() => Home ?? throw new InvalidOperationException("The store has not been opened in this scenario.");
    public ProductPage RequireProduct() => Product ?? throw new InvalidOperationException("No product page is open in this scenario.");
    public CartPage RequireCart() => Cart ?? throw new InvalidOperationException("The cart has not been opened in this scenario.");

    /// <summary>
    /// Runs an action that is expected to raise a JS alert and returns the alert text.
    /// The baseline is taken before the action, so an alert raised synchronously by the click is not missed.
    /// </summary>
    public async Task<string> ExpectAlertAsync(Func<Task> action, int timeoutMs = 10000)
    {
        var count = Alerts.Count;
        await action();
        var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
        while (Alerts.Count == count && DateTime.UtcNow < deadline)
        {
            await Task.Delay(100);
        }
        if (Alerts.Count == count)
        {
            throw new TimeoutException($"No alert appeared within {timeoutMs} ms");
        }
        LastAlert = Alerts[^1];
        return LastAlert;
    }
}

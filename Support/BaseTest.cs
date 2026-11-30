using EcommerceTests.Pages;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace EcommerceTests.Support;

/// <summary>
/// Every test gets its own browser context (fresh cookies, so a fresh server-side cart).
/// Records a Playwright trace and keeps it, plus a screenshot, when the test fails.
/// </summary>
[TestFixture]
public abstract class BaseTest : PageTest
{
    private static readonly string ArtifactsDir =
        Path.Combine(TestContext.CurrentContext.WorkDirectory, "test-artifacts");

    /// <summary>Messages from every JS alert raised during the test, most recent last.</summary>
    protected List<string> Alerts { get; } = new();

    public override BrowserNewContextOptions ContextOptions() => new()
    {
        BaseURL = TestConfig.BaseUrl,
        ViewportSize = new ViewportSize { Width = 1366, Height = 900 },
        IgnoreHTTPSErrors = true,
    };

    [SetUp]
    public async Task BaseSetUp()
    {
        Page.SetDefaultTimeout(TestConfig.ActionTimeoutMs);
        Page.SetDefaultNavigationTimeout(TestConfig.NavigationTimeoutMs);
        SetDefaultExpectTimeout(TestConfig.ExpectTimeoutMs);

        // Auto-accept JS alerts and remember what they said.
        Page.Dialog += async (_, dialog) =>
        {
            Alerts.Add(dialog.Message.Trim());
            await dialog.AcceptAsync();
        };

        if (TraceMode != "off")
        {
            await Context.Tracing.StartAsync(new()
            {
                Title = TestContext.CurrentContext.Test.Name,
                Screenshots = true,
                Snapshots = true,
                Sources = true,
            });
        }
    }

    [TearDown]
    public async Task BaseTearDown()
    {
        var failed = TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed;
        var safeName = string.Concat(TestContext.CurrentContext.Test.Name.Split(Path.GetInvalidFileNameChars()));

        if (TraceMode != "off")
        {
            var keep = TraceMode == "on" || failed;
            await Context.Tracing.StopAsync(new()
            {
                Path = keep ? Path.Combine(ArtifactsDir, "traces", $"{safeName}.zip") : null,
            });
        }

        if (failed && !Page.IsClosed)
        {
            var shot = Path.Combine(ArtifactsDir, "screenshots", $"{safeName}.png");
            Directory.CreateDirectory(Path.GetDirectoryName(shot)!);
            await Page.ScreenshotAsync(new() { Path = shot, FullPage = true });
            TestContext.AddTestAttachment(shot);
        }
    }

    protected async Task<HomePage> OpenStoreAsync()
    {
        var home = new HomePage(Page);
        await home.OpenAsync();
        return home;
    }

    /// <summary>
    /// Runs an action that is expected to raise a JS alert and returns the alert text.
    /// The baseline is taken before the action, so an alert raised synchronously by the click is not missed.
    /// </summary>
    protected async Task<string> ExpectAlertAsync(Func<Task> action, int timeoutMs = 10000)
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
        return Alerts[^1];
    }

    private static string TraceMode =>
        (Environment.GetEnvironmentVariable("PW_TRACE") ?? "retain-on-failure").Trim().ToLowerInvariant();
}

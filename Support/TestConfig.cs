using System.Text.Json;

namespace EcommerceTests.Support;

/// <summary>
/// Settings from appsettings.json, each overridable by an environment variable
/// (BASE_URL, ACTION_TIMEOUT_MS, NAVIGATION_TIMEOUT_MS, EXPECT_TIMEOUT_MS).
/// </summary>
public static class TestConfig
{
    private static readonly Lazy<JsonElement> Root = new(Load);

    public static string BaseUrl => Env("BASE_URL") ?? Root.Value.GetProperty("BaseUrl").GetString()!;

    public static float ActionTimeoutMs => Timeout("ACTION_TIMEOUT_MS", "ActionMs");

    public static float NavigationTimeoutMs => Timeout("NAVIGATION_TIMEOUT_MS", "NavigationMs");

    public static float ExpectTimeoutMs => Timeout("EXPECT_TIMEOUT_MS", "ExpectMs");

    private static float Timeout(string envName, string jsonName)
    {
        var env = Env(envName);
        return env is not null
            ? float.Parse(env)
            : Root.Value.GetProperty("Timeouts").GetProperty(jsonName).GetSingle();
    }

    private static string? Env(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static JsonElement Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        return doc.RootElement.Clone();
    }
}

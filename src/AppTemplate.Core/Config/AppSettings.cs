namespace AppTemplate.Core.Config;

/// <summary>
/// Runtime configuration (the appsettings.json of the app). Values are chosen per build in
/// <c>src/AppTemplate/Config/AppEnvironment.cs</c> and registered as a singleton.
/// </summary>
public sealed record AppSettings
{
    /// <summary>Base URL of your separate backend, ending with a slash, e.g. https://api.example.com/api/</summary>
    public required string ApiBaseUrl { get; init; }

    /// <summary>When true, repositories return fake data so the UI can be built before the API exists.</summary>
    public bool UseMockApi { get; init; }

    public TimeSpan RequestTimeout { get; init; } = TimeSpan.FromSeconds(30);

    /// <summary>How long cached read models (dashboard, lists) are considered fresh.</summary>
    public TimeSpan CacheDuration { get; init; } = TimeSpan.FromMinutes(1);

    /// <summary>Opened by Settings → Help &amp; support (in-app browser). Replace with your help center.</summary>
    public Uri SupportUrl { get; init; } = new("https://example.com/support");

    /// <summary>Custom URL scheme for deep links (<c>apptemplate://settings</c>). Must match MainActivity's
    /// IntentFilter and Info.plist CFBundleURLSchemes (new-app.ps1 renames all three).</summary>
    public string DeepLinkScheme { get; init; } = "apptemplate";

    /// <summary>https links under this base open the app once the domain is verified (Android App Links / iOS Universal
    /// Links, docs/architecture.md §6d). Null = custom scheme only.</summary>
    public Uri? WebLinkBase { get; init; } = new("https://example.com/app/");

    /// <summary>Shared by Settings → Share app (store page or landing page).</summary>
    public Uri ShareUrl { get; init; } = new("https://example.com/app");
}

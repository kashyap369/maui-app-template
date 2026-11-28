using System.Globalization;

namespace AppTemplate.Core.Localization;

/// <summary>A language the app ships translations for. <see cref="NativeName"/> is shown in its own language.</summary>
public sealed record AppLanguage(string Code, string NativeName);

/// <summary>
/// Which languages exist and how the UI culture is chosen. Pure logic (no MAUI), so it is unit-tested.
/// <para>To add a language: add <c>Resources/Strings.&lt;code&gt;.resx</c> with every key, then one line in <see cref="Supported"/>.</para>
/// </summary>
public static class Languages
{
    /// <summary>The "follow the device" choice. Stored as an empty code.</summary>
    public const string SystemCode = "";

    /// <summary>The neutral language: Resources/Strings.resx. Used when the device language isn't supported.</summary>
    public const string FallbackCode = "en";

    public static IReadOnlyList<AppLanguage> Supported { get; } =
    [
        new("en", "English"),
        new("hi", "हिन्दी"), // sample second language
        // Right-to-left languages work too (FlowDirection + IconMirroring), e.g. new("ur", "اردو") with Strings.ur.resx.
    ];

    public static bool IsSupported(string? code) =>
        !string.IsNullOrEmpty(code) && Supported.Any(l => string.Equals(l.Code, code, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// The culture to use. An explicit supported choice wins; otherwise the device culture when its language is
    /// supported (keeps the region, e.g. hi-IN); otherwise the fallback (English).
    /// </summary>
    public static CultureInfo Resolve(string? selectedCode, CultureInfo deviceCulture)
    {
        if (IsSupported(selectedCode)) return CultureInfo.GetCultureInfo(selectedCode!);
        if (IsSupported(deviceCulture.TwoLetterISOLanguageName)) return deviceCulture;
        return CultureInfo.GetCultureInfo(FallbackCode);
    }

    /// <summary>Makes <paramref name="culture"/> current for resources (UI) and formatting, on every thread.</summary>
    public static void Apply(CultureInfo culture)
    {
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        // Strings.Culture stays null on purpose: lookups follow CurrentUICulture, which is per async flow (test-friendly).
    }
}

/// <summary>
/// The app's language setting. The app implementation persists the choice and rebuilds the UI on change
/// (translated text is read once, when a page is created).
/// </summary>
public interface ILocalizationService
{
    /// <summary>The stored choice: a supported code, or <see cref="Languages.SystemCode"/>.</summary>
    string SelectedCode { get; }

    /// <summary>The culture in use after resolving "System".</summary>
    CultureInfo Culture { get; }

    bool IsRightToLeft { get; }

    /// <summary>Applies the saved language. Call once at startup, before the first page is created.</summary>
    void Initialize();

    /// <summary>Switches language (<see cref="Languages.SystemCode"/> = follow the device), persists it, raises <see cref="LanguageChanged"/>.</summary>
    void SetLanguage(string code);

    event EventHandler? LanguageChanged;
}

using System.Globalization;
using AppTemplate.Core.Localization;
using Microsoft.Extensions.Logging;

namespace AppTemplate.Services;

/// <summary>
/// <see cref="ILocalizationService"/> for the app: persists the choice in Preferences and applies it with
/// <see cref="Languages.Apply"/>. Pages read translations once (<c>{x:Static res:Strings.Key}</c>), so on a change
/// <see cref="App"/> rebuilds the Shell (fresh pages, right-to-left applied) and returns to Settings.
/// </summary>
public sealed class LocalizationService(IPreferences preferences, ILogger<LocalizationService> log) : ILocalizationService
{
    private const string PreferenceKey = "app.language";

    // The device culture as the OS reported it, captured before we overwrite CurrentUICulture.
    private readonly CultureInfo _device = CultureInfo.CurrentUICulture;

    public string SelectedCode { get; private set; } = Languages.SystemCode;

    public CultureInfo Culture { get; private set; } = CultureInfo.CurrentUICulture;

    public bool IsRightToLeft => Culture.TextInfo.IsRightToLeft;

    public event EventHandler? LanguageChanged;

    public void Initialize()
    {
        var saved = preferences.Get(PreferenceKey, Languages.SystemCode);
        Apply(Languages.IsSupported(saved) ? saved : Languages.SystemCode);
    }

    public void SetLanguage(string code)
    {
        code = Languages.IsSupported(code) ? code : Languages.SystemCode;
        if (code == SelectedCode) return;

        preferences.Set(PreferenceKey, code);
        Apply(code);
        log.LogInformation("Language changed to {Code} ({Culture})", code == "" ? "system" : code, Culture.Name);
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }

    private void Apply(string code)
    {
        SelectedCode = code;
        Culture = Languages.Resolve(code, _device);
        Languages.Apply(Culture);
    }
}

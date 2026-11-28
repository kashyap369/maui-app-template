using AppTemplate.Resources.Styles.Themes;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppTemplate.Services;

public enum ThemeMode { System, Light, Dark }

/// <summary>
/// Owns light/dark switching. Swaps the semantic token dictionary (index 0 of
/// Application.Resources.MergedDictionaries) so every {DynamicResource} updates live,
/// and persists the user's choice.
/// To add a brand/high-contrast theme: create another ResourceDictionary with the same keys
/// and return it from <see cref="CreateDictionary"/>.
/// </summary>
public sealed partial class ThemeService(IPreferences preferences) : ObservableObject
{
    private const string PreferenceKey = "app.theme";
    private Application? _app;

    [ObservableProperty]
    public partial ThemeMode Mode { get; private set; } = ThemeMode.System;

    /// <summary>The theme actually on screen after resolving System.</summary>
    public AppTheme EffectiveTheme => _app?.RequestedTheme == AppTheme.Dark ? AppTheme.Dark : AppTheme.Light;

    public void Initialize(Application app)
    {
        _app = app;
        app.RequestedThemeChanged += (_, _) => ApplyDictionary();
        var saved = preferences.Get(PreferenceKey, nameof(ThemeMode.System));
        SetMode(Enum.TryParse<ThemeMode>(saved, out var mode) ? mode : ThemeMode.System);
    }

    public void SetMode(ThemeMode mode)
    {
        Mode = mode;
        preferences.Set(PreferenceKey, mode.ToString());
        if (_app is null) return;

        _app.UserAppTheme = mode switch
        {
            ThemeMode.Light => AppTheme.Light,
            ThemeMode.Dark => AppTheme.Dark,
            _ => AppTheme.Unspecified,
        };
        ApplyDictionary();
    }

    /// <summary>Re-applies OS-level chrome (status/navigation bar icons). Also called once the window exists.</summary>
    public void ApplySystemBars() => SystemBars.Apply(EffectiveTheme == AppTheme.Dark);

    private void ApplyDictionary()
    {
        if (_app is null) return;
        ApplySystemBars();
        var merged = _app.Resources.MergedDictionaries;
        var wanted = CreateDictionary(EffectiveTheme);
        var current = merged.FirstOrDefault(d => d is LightTheme or DarkTheme);
        if (current?.GetType() == wanted.GetType()) return;

        if (current is not null) merged.Remove(current);
        merged.Add(wanted); // every {DynamicResource} re-resolves against the new dictionary
        OnPropertyChanged(nameof(EffectiveTheme));
        Components.Tokens.RaiseThemeChanged(); // for components that draw with resolved colors
    }

    private static ResourceDictionary CreateDictionary(AppTheme theme) =>
        theme == AppTheme.Dark ? new DarkTheme() : new LightTheme();
}

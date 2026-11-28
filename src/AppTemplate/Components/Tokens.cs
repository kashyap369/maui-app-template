namespace AppTemplate.Components;

/// <summary>
/// Read design tokens from C# (for components that build visuals in code).
/// XAML should keep using {StaticResource} / {DynamicResource}.
/// </summary>
public static class Tokens
{
    /// <summary>
    /// Raised after the theme dictionary is swapped. Only components that DRAW with resolved colors
    /// (GraphicsView, e.g. ProgressRing) need it; everything using DynamicResource updates by itself.
    /// </summary>
    public static event EventHandler? ThemeChanged;

    public static void RaiseThemeChanged() => ThemeChanged?.Invoke(null, EventArgs.Empty);

    public static T Get<T>(string key, T fallback)
    {
        if (Application.Current?.Resources.TryGetValue(key, out var value) == true && value is T typed)
            return typed;
        return fallback;
    }

    public static double Double(string key, double fallback = 0) => Get(key, fallback);

    public static Color Color(string key) => Get(key, Colors.Gray);
}

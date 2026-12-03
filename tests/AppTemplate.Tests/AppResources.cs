using System.Text.RegularExpressions;
using Microsoft.Maui.Controls.Xaml;

namespace AppTemplate.Tests;

/// <summary>
/// Loads the app's REAL design tokens (Palette, Tokens, LightTheme, Styles) into Application.Current, for components
/// whose XAML uses {StaticResource} (sizes, spacing, styles). Call <see cref="Ensure"/> at the start of such a test.
/// The files are copied next to the test assembly (see the .csproj), so a token change is tested as it ships.
/// </summary>
internal static partial class AppResources
{
    private static readonly Lock Gate = new();

    public static void Ensure()
    {
        lock (Gate)
        {
            if (Application.Current is not null) return;
            var app = new Application();
            Application.Current = app;   // StaticResource falls back to Application.Current while loading Styles
            foreach (var file in new[] { "Palette.xaml", "Tokens.xaml", "LightTheme.xaml", "Styles.xaml" })
                app.Resources.MergedDictionaries.Add(Load(file));
        }
    }

    public static string ReadToken(string file) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Tokens", file));

    private static ResourceDictionary Load(string file)
    {
        var xaml = ReadToken(file);
        // Code-behind classes and Source= merges only work inside the app; the files are merged here in order instead.
        xaml = ClassAttribute().Replace(xaml, string.Empty);
        xaml = MergedBlock().Replace(xaml, string.Empty);
        return new ResourceDictionary().LoadFromXaml(xaml);
    }

    [GeneratedRegex("x:Class=\"[^\"]+\"")]
    private static partial Regex ClassAttribute();

    [GeneratedRegex(@"<ResourceDictionary\.MergedDictionaries>.*?</ResourceDictionary\.MergedDictionaries>", RegexOptions.Singleline)]
    private static partial Regex MergedBlock();
}

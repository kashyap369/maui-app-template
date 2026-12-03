using System.Globalization;
using System.Xml.Linq;

namespace AppTemplate.Tests;

/// <summary>
/// WCAG 2.2 contrast of every text/background pair the kit actually uses, in BOTH themes, read from the real token
/// files (Palette.xaml + Light/DarkTheme.xaml). A token change that makes text unreadable fails CI.
/// 4.5 = AA for normal text; 3.0 = AA for large text and for non-text UI (borders, focus rings, icons).
/// </summary>
public class TokenContrastTests
{
    public static TheoryData<string, string, string, double> Pairs()
    {
        // (theme, foreground token, background token, minimum ratio)
        var pairs = new (string Fg, string Bg, double Min)[]
        {
            // Body text
            ("TextPrimary", "Background", 4.5), ("TextPrimary", "Surface", 4.5), ("TextPrimary", "SurfaceMuted", 4.5),
            ("TextSecondary", "Background", 4.5), ("TextSecondary", "Surface", 4.5),
            ("TextMuted", "Surface", 3.0),                       // placeholders / disabled hints: large-text rule
            ("TextInverse", "SurfaceInverse", 4.5),              // toasts
            // Brand
            ("OnPrimary", "Primary", 4.5), ("OnPrimarySoft", "PrimarySoft", 4.5), ("Primary", "Surface", 4.5), // links
            // Tones: soft (badges, alerts) and solid (solid badges, IsSolid alerts, danger button)
            ("Success", "SuccessSoft", 4.5), ("Warning", "WarningSoft", 4.5), ("Danger", "DangerSoft", 4.5), ("Info", "InfoSoft", 4.5),
            ("TextInverse", "Success", 4.5), ("TextInverse", "Warning", 4.5), ("TextInverse", "Danger", 4.5), ("TextInverse", "Info", 4.5),
            ("Danger", "Surface", 4.5),                          // field error text
            // Non-text UI
            ("BorderStrong", "Surface", 3.0), ("Focus", "Surface", 3.0),
        };
        var data = new TheoryData<string, string, string, double>();
        foreach (var theme in new[] { "LightTheme", "DarkTheme" })
            foreach (var (fg, bg, min) in pairs) data.Add(theme, fg, bg, min);
        return data;
    }

    [Theory]
    [MemberData(nameof(Pairs))]
    public void Text_is_readable_on_its_background(string theme, string foreground, string background, double minimum)
    {
        var colors = Resolve(theme);
        var ratio = Contrast(colors[foreground], colors[background]);

        Assert.True(ratio >= minimum,
            $"{theme}: {foreground} on {background} = {ratio:0.00}:1, needs {minimum}:1 (WCAG AA). Adjust the token in {theme}.xaml.");
    }

    [Fact]
    public void Light_and_dark_define_the_same_keys()
    {
        Assert.Equal(Resolve("LightTheme").Keys.Order(), Resolve("DarkTheme").Keys.Order());
    }

    // ── token resolution ────────────────────────────────────────────────
    private static readonly XNamespace X = "http://schemas.microsoft.com/winfx/2009/xaml";

    private static Dictionary<string, string> Entries(string file)
    {
        var doc = XDocument.Parse(AppResources.ReadToken(file));
        var map = new Dictionary<string, string>();
        foreach (var e in doc.Root!.Elements())
        {
            var key = (string?)e.Attribute(X + "Key");
            if (key is null) continue;
            map[key] = e.Name.LocalName == "StaticResource" ? "@" + (string)e.Attribute("Key")! : e.Value.Trim();
        }
        return map;
    }

    private static Dictionary<string, (double R, double G, double B, double A)> Resolve(string theme)
    {
        var palette = Entries("Palette.xaml");
        var result = new Dictionary<string, (double, double, double, double)>();
        foreach (var (key, raw) in Entries(theme + ".xaml"))
        {
            var value = raw;
            for (var guard = 0; value.StartsWith('@') && guard < 5; guard++)
                value = palette.TryGetValue(value[1..], out var next) ? next : value;
            if (TryParse(value, out var color)) result[key] = color;
        }
        return result;
    }

    private static bool TryParse(string text, out (double R, double G, double B, double A) color)
    {
        color = default;
        if (!text.StartsWith('#')) return false;
        var hex = text[1..];
        if (hex.Length == 6) hex = "FF" + hex;
        if (hex.Length != 8 || !uint.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var v)) return false;
        color = (((v >> 16) & 0xFF) / 255d, ((v >> 8) & 0xFF) / 255d, (v & 0xFF) / 255d, (v >> 24) / 255d);
        return true;
    }

    // ── WCAG math ───────────────────────────────────────────────────────
    private static double Contrast((double R, double G, double B, double A) fg, (double R, double G, double B, double A) bg)
    {
        // A translucent foreground is seen blended over its background.
        var blended = (fg.R * fg.A + bg.R * (1 - fg.A), fg.G * fg.A + bg.G * (1 - fg.A), fg.B * fg.A + bg.B * (1 - fg.A));
        double l1 = Luminance(blended), l2 = Luminance((bg.R, bg.G, bg.B));
        return (Math.Max(l1, l2) + 0.05) / (Math.Min(l1, l2) + 0.05);
    }

    private static double Luminance((double R, double G, double B) c)
    {
        static double Lin(double v) => v <= 0.04045 ? v / 12.92 : Math.Pow((v + 0.055) / 1.055, 2.4);
        return 0.2126 * Lin(c.R) + 0.7152 * Lin(c.G) + 0.0722 * Lin(c.B);
    }
}

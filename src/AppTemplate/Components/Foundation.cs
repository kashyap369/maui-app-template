namespace AppTemplate.Components;

// ─────────────────────────────────────────────────────────────────────────────
// The customization contract shared by every component in the kit.
//
//   1. Tone     → a semantic, theme-aware color set   Tone="Success"
//   2. *Color   → per-instance override (null = token) AccentColor="#FF6B00"
//   3. Size     → Sm / Md / Lg scale                   Size="Lg"
//      + numeric overrides where it matters            CornerRadius="4"  IconSize="28"
//
// Global look = tokens (Palette/Themes/Tokens.xaml). One instance = properties.
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>Semantic color family. Maps to theme tokens, so it follows light/dark automatically.</summary>
public enum Tone { Neutral, Primary, Success, Warning, Danger, Info }

/// <summary>The one size scale used by every sizable component.</summary>
public enum ControlSize { Sm, Md, Lg }

/// <summary>Shape for tiles, images and avatars.</summary>
public enum TileShape { Rounded, Circle }

/// <summary>Token keys for a tone: Soft background + OnSoft content, Solid background + OnSolid content.</summary>
public readonly record struct ToneKeys(string Soft, string OnSoft, string Solid, string OnSolid);

public static class ToneExtensions
{
    public static ToneKeys Keys(this Tone tone) => tone switch
    {
        Tone.Primary => new("PrimarySoft", "OnPrimarySoft", "Primary", "OnPrimary"),
        Tone.Success => new("SuccessSoft", "Success", "Success", "TextInverse"),
        Tone.Warning => new("WarningSoft", "Warning", "Warning", "TextInverse"),
        Tone.Danger => new("DangerSoft", "Danger", "Danger", "TextInverse"),
        Tone.Info => new("InfoSoft", "Info", "Info", "TextInverse"),
        _ => new("SurfaceMuted", "TextSecondary", "TextSecondary", "TextInverse"),
    };
}

public static class ComponentExtensions
{
    /// <summary>The page this element currently sits on (null while detached).</summary>
    public static Page? GetParentPage(this Element element)
    {
        var parent = element.Parent;
        while (parent is not null and not Page) parent = parent.Parent;
        return parent as Page;
    }

    /// <summary>
    /// Applies a per-instance color override when set, otherwise the live theme token.
    /// Every component uses this so "custom color or token" behaves the same everywhere.
    /// </summary>
    public static void SetColor(this Element element, BindableProperty property, Color? custom, string token)
    {
        if (custom is null) element.SetDynamicResource(property, token);
        else if (property.ReturnType == typeof(Brush)) element.SetValue(property, new SolidColorBrush(custom));
        else element.SetValue(property, custom);
    }

    /// <summary>Pick a value from the Sm/Md/Lg scale.</summary>
    public static T Pick<T>(this ControlSize size, T sm, T md, T lg) => size switch
    {
        ControlSize.Sm => sm,
        ControlSize.Lg => lg,
        _ => md,
    };

    /// <summary>Runs a command if it can execute.</summary>
    public static void TryExecute(this System.Windows.Input.ICommand? command, object? parameter)
    {
        if (command?.CanExecute(parameter) == true) command.Execute(parameter);
    }
}

/// <summary>Screen-reader announcements for the whole kit (form errors, toasts, sheets).</summary>
public static class ScreenReader
{
    /// <summary>
    /// Speaks <paramref name="text"/> with TalkBack / VoiceOver / Narrator. One place, so the test-only net10.0 build
    /// (tests/AppTemplate.Tests) can skip it: the platform API does not exist there.
    /// </summary>
    public static void Announce(string? text)
    {
#if ANDROID || IOS || MACCATALYST || WINDOWS
        if (!string.IsNullOrWhiteSpace(text)) SemanticScreenReader.Announce(text);
#endif
    }
}

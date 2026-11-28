namespace AppTemplate.Components.Atoms.Iconography;

/// <summary>
/// Right-to-left support for glyph icons. Layout mirrors by itself in RTL (FlowDirection), but a glyph is just a
/// character: a chevron-right stays pointing right. Directional icons must be flipped so "forward"/"back" keep meaning.
/// <para>Used by <see cref="AppIcon"/> and <c>IconButton</c>: directional glyphs flip automatically;
/// set <c>MirrorInRtl</c> to force it on (e.g. a "send" arrow) or off.</para>
/// </summary>
public static class IconMirroring
{
    private static readonly HashSet<string> Directional =
    [
        Icons.ChevronLeft, Icons.ChevronRight, Icons.ChevronsLeft, Icons.ChevronsRight,
        Icons.ArrowLeft, Icons.ArrowRight, Icons.Undo2, Icons.Redo2,
    ];

    public static bool IsDirectional(string? glyph) => glyph is not null && Directional.Contains(glyph);

    /// <summary>Flips <paramref name="element"/> horizontally when it shows a (directional) glyph inside RTL layout.</summary>
    /// <param name="mirrorInRtl">null = automatic (directional glyphs only), true/false = force.</param>
    public static void Apply(VisualElement element, string? glyph, bool? mirrorInRtl)
    {
        var rtl = ((IVisualElementController)element).EffectiveFlowDirection.HasFlag(EffectiveFlowDirection.RightToLeft);
        element.ScaleX = rtl && (mirrorInRtl ?? IsDirectional(glyph)) ? -1 : 1;
    }

    /// <summary>
    /// Re-applies when the element is attached (its effective direction is known only then) or its FlowDirection changes.
    /// </summary>
    public static void Track(VisualElement element, Func<string?> glyph, Func<bool?> mirrorInRtl)
    {
        element.Loaded += (_, _) => Apply(element, glyph(), mirrorInRtl());
        element.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == VisualElement.FlowDirectionProperty.PropertyName)
                Apply(element, glyph(), mirrorInRtl());
        };
    }
}

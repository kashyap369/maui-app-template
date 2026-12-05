using AppTemplate.Components.Organisms.Overlays;

namespace AppTemplate.Layouts;

/// <summary>
/// A layout that can show things above the page: in-app toasts and sheets (ConfirmSheet, ActionSheet).
/// <see cref="ScreenLayout"/> and <see cref="AuthLayout"/> implement it, so <c>IToastService</c> and
/// <c>IDialogService</c> show branded UI on every page without the page placing anything. Pages without one
/// fall back to the native toast / alert.
/// </summary>
public interface IOverlayHost
{
    /// <summary>The layout's toast host, created on first use.</summary>
    ToastHost Toasts { get; }

    /// <summary>Adds a full-screen overlay (a sheet) above the layout.</summary>
    void AddOverlay(View overlay);

    void RemoveOverlay(View overlay);
}

/// <summary>Shared overlay plumbing: a root grid for sheets + a lazily created toast host placed by the layout.</summary>
internal sealed class OverlayLayer(Grid root, Action<ToastHost> attach)
{
    private ToastHost? _toasts;

    public ToastHost Toasts
    {
        get
        {
            if (_toasts is null) { _toasts = new ToastHost(); attach(_toasts); }
            return _toasts;
        }
    }

    /// <summary>Put the toast host back after the layout rebuilt its content grid.</summary>
    public void Reattach()
    {
        if (_toasts is null) return;
        (_toasts.Parent as Layout)?.Remove(_toasts);
        attach(_toasts);
    }

    public void Add(View overlay)
    {
        if (root.Contains(overlay)) return;
        Grid.SetColumnSpan(overlay, Math.Max(1, root.ColumnDefinitions.Count)); // above a sidebar column too
        root.Add(overlay);
    }

    public void Remove(View overlay) => root.Remove(overlay);
}

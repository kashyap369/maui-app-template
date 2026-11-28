using AppTemplate.Components.Atoms.Iconography;

namespace AppTemplate.Components.Molecules.Feedback;

/// <summary>
/// MOLECULE - "you're offline" strip: an <see cref="InlineAlert"/> preset (Warning tone, wifi-off icon, default text)
/// that shows only while <see cref="IsOffline"/> is true. Bind it to the ViewModel; the component never asks the
/// connectivity service itself (components hold no services).
/// <code>
/// &lt;ui:OfflineBanner IsOffline="{Binding IsOffline}" /&gt;
/// &lt;ui:OfflineBanner IsOffline="True" Message="Changes will sync when you're back online." /&gt;
/// </code>
/// Customization: everything InlineAlert has (Tone · Icon · AccentColor · CornerRadius · Title · Message).
/// </summary>
public class OfflineBanner : InlineAlert
{
    public const string DefaultMessage = "You're offline. Showing saved data.";

    public static readonly BindableProperty IsOfflineProperty = BindableProperty.Create(
        nameof(IsOffline), typeof(bool), typeof(OfflineBanner), false,
        propertyChanged: (b, _, _) => ((OfflineBanner)b).UpdateVisibility());

    public OfflineBanner()
    {
        Tone = Tone.Warning;
        Icon = Icons.WifiOff;
        Message = DefaultMessage;
        UpdateVisibility();
    }

    public bool IsOffline { get => (bool)GetValue(IsOfflineProperty); set => SetValue(IsOfflineProperty, value); }

    protected override bool ShouldShow(bool hasText) => hasText && IsOffline;
}

namespace AppTemplate.Components.Atoms.Feedback;

/// <summary>
/// ATOM - loading indicator for small, unknown-duration waits (inside buttons, inline "loading more").
/// For content areas prefer skeletons (StateView).
/// <code>&lt;ui:AppSpinner Size="Sm" /&gt;   &lt;ui:AppSpinner AccentColor="White" /&gt;</code>
/// Customization: Size (Sm 16 / Md 24 / Lg 36) · AccentColor.
/// </summary>
public class AppSpinner : ActivityIndicator
{
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(AppSpinner), ControlSize.Md,
        propertyChanged: (b, _, _) => ((AppSpinner)b).ApplySize());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(AppSpinner), null,
        propertyChanged: (b, _, n) => ((AppSpinner)b).SetColor(ColorProperty, (Color?)n, "Primary"));

    public AppSpinner()
    {
        IsRunning = true;
        HorizontalOptions = LayoutOptions.Center;
        VerticalOptions = LayoutOptions.Center;
        SetDynamicResource(ColorProperty, "Primary");
        SemanticProperties.SetDescription(this, "Loading");
        ApplySize();
    }

    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }

    private void ApplySize() => WidthRequest = HeightRequest = Size.Pick(16d, 24d, 36d);
}

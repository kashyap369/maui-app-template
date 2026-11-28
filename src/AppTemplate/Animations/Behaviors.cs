namespace AppTemplate.Animations;

/// <summary>
/// Animates an element in the first time it appears. Add it in XAML, no code-behind needed:
/// <code>
/// &lt;ui:StatCard&gt;
///     &lt;ui:StatCard.Behaviors&gt;&lt;ui:FadeInBehavior Delay="80" /&gt;&lt;/ui:StatCard.Behaviors&gt;
/// &lt;/ui:StatCard&gt;
/// </code>
/// </summary>
public sealed class FadeInBehavior : Behavior<VisualElement>
{
    public uint Delay { get; set; }
    public uint Duration { get; set; } = Motion.Normal;
    public double Offset { get; set; } = 12;

    protected override void OnAttachedTo(VisualElement view)
    {
        base.OnAttachedTo(view);
        if (Motion.IsEnabled) view.Opacity = 0; // hide before first frame to avoid a flash
        view.Loaded += OnLoaded;
    }

    protected override void OnDetachingFrom(VisualElement view)
    {
        view.Loaded -= OnLoaded;
        base.OnDetachingFrom(view);
    }

    private async void OnLoaded(object? sender, EventArgs e)
    {
        if (sender is not VisualElement view) return;
        view.Loaded -= OnLoaded; // first appearance only
        await view.FadeInUpAsync(Duration, Offset, Delay);
    }
}

/// <summary>
/// Scale-down-on-press feedback for any native Button (AppButton already includes it).
/// </summary>
public sealed class PressFeedbackBehavior : Behavior<Button>
{
    public double Scale { get; set; } = 0.97;

    protected override void OnAttachedTo(Button button)
    {
        base.OnAttachedTo(button);
        button.Pressed += OnPressed;
        button.Released += OnReleased;
    }

    protected override void OnDetachingFrom(Button button)
    {
        button.Pressed -= OnPressed;
        button.Released -= OnReleased;
        base.OnDetachingFrom(button);
    }

    private void OnPressed(object? sender, EventArgs e) => _ = ((VisualElement)sender!).PressAsync(Scale);
    private void OnReleased(object? sender, EventArgs e) => _ = ((VisualElement)sender!).ReleaseAsync();
}

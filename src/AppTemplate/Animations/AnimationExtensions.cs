namespace AppTemplate.Animations;

/// <summary>
/// Reusable animations built on MAUI's ViewExtensions. They animate only Opacity, Scale,
/// Translation and Rotation, which run on the compositor and never trigger a layout pass.
/// <code>await card.FadeInUpAsync();   await field.ShakeAsync();</code>
/// </summary>
public static class AnimationExtensions
{
    /// <summary>Fade in while sliding up a little. The standard entrance.</summary>
    public static async Task FadeInUpAsync(this VisualElement view, uint duration = Motion.Normal, double offset = 16, uint delay = 0)
    {
        if (!Motion.IsEnabled) { view.Opacity = 1; view.TranslationY = 0; return; }
        view.Opacity = 0;
        view.TranslationY = offset;
        if (delay > 0) await Task.Delay((int)delay);
        await Task.WhenAll(
            view.FadeToAsync(1, duration, Motion.Enter),
            view.TranslateToAsync(0, 0, duration, Motion.Enter));
    }

    public static Task FadeInAsync(this VisualElement view, uint duration = Motion.Normal)
    {
        if (!Motion.IsEnabled) { view.Opacity = 1; return Task.CompletedTask; }
        view.Opacity = 0;
        return view.FadeToAsync(1, duration, Motion.Enter);
    }

    public static Task FadeOutAsync(this VisualElement view, uint duration = Motion.Fast)
    {
        if (!Motion.IsEnabled) { view.Opacity = 0; return Task.CompletedTask; }
        return view.FadeToAsync(0, duration, Motion.Exit);
    }

    /// <summary>Pop in from 90% scale: dialogs, badges, success marks.</summary>
    public static async Task PopInAsync(this VisualElement view, uint duration = Motion.Normal)
    {
        if (!Motion.IsEnabled) { view.Opacity = 1; view.Scale = 1; return; }
        view.Opacity = 0;
        view.Scale = 0.9;
        await Task.WhenAll(
            view.FadeToAsync(1, duration, Motion.Enter),
            view.ScaleToAsync(1, duration, Motion.Spring));
    }

    /// <summary>Horizontal shake: invalid input, wrong password.</summary>
    public static async Task ShakeAsync(this VisualElement view)
    {
        if (!Motion.IsEnabled) return;
        const uint step = 50;
        await view.TranslateToAsync(-10, 0, step);
        await view.TranslateToAsync(10, 0, step);
        await view.TranslateToAsync(-6, 0, step);
        await view.TranslateToAsync(6, 0, step);
        await view.TranslateToAsync(0, 0, step);
    }

    /// <summary>One gentle pulse to draw attention (new item, updated value).</summary>
    public static async Task PulseAsync(this VisualElement view)
    {
        if (!Motion.IsEnabled) return;
        await view.ScaleToAsync(1.06, Motion.Fast, Motion.Enter);
        await view.ScaleToAsync(1, Motion.Fast, Motion.Exit);
    }

    /// <summary>Press-down feedback; pair with <see cref="ReleaseAsync"/>.</summary>
    public static Task PressAsync(this VisualElement view, double scale = 0.97) =>
        Motion.IsEnabled ? view.ScaleToAsync(scale, Motion.Instant, Motion.Exit) : Task.CompletedTask;

    public static Task ReleaseAsync(this VisualElement view) =>
        Motion.IsEnabled ? view.ScaleToAsync(1, Motion.Fast, Motion.Enter) : Task.CompletedTask;

    /// <summary>
    /// Endless opacity breathing (skeletons). Returns a handle; ALWAYS stop it when the view
    /// unloads, or it keeps the CPU awake. Skeleton does this for you.
    /// </summary>
    public static void StartBreathing(this VisualElement view, string name = "breathe", uint period = 1200)
    {
        if (!Motion.IsEnabled) return;
        var animation = new Animation
        {
            { 0, 0.5, new Animation(v => view.Opacity = v, 1, 0.45, Easing.SinInOut) },
            { 0.5, 1, new Animation(v => view.Opacity = v, 0.45, 1, Easing.SinInOut) },
        };
        animation.Commit(view, name, length: period, repeat: () => true);
    }

    public static void StopBreathing(this VisualElement view, string name = "breathe")
    {
        view.AbortAnimation(name);
        view.Opacity = 1;
    }
}

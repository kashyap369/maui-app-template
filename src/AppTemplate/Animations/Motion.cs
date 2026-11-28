namespace AppTemplate.Animations;

/// <summary>
/// Motion tokens. Same idea as color tokens: no magic numbers for durations or easing in pages.
/// Guideline: feedback 100-150ms, element transitions 200-300ms, page-level 300-400ms.
/// </summary>
public static class Motion
{
    public const uint Instant = 100;
    public const uint Fast = 150;
    public const uint Normal = 250;
    public const uint Slow = 400;

    /// <summary>Delay between items when staggering a list entrance.</summary>
    public const uint Stagger = 40;

    /// <summary>Entering elements decelerate.</summary>
    public static readonly Easing Enter = Easing.CubicOut;

    /// <summary>Leaving elements accelerate.</summary>
    public static readonly Easing Exit = Easing.CubicIn;

    /// <summary>Moving between two states.</summary>
    public static readonly Easing Standard = Easing.SinInOut;

    /// <summary>Playful overshoot for confirmations (use sparingly).</summary>
    public static readonly Easing Spring = Easing.SpringOut;

    /// <summary>
    /// Global switch: set false to disable decorative motion (e.g. from a "Reduce motion" setting).
    /// Every helper in <see cref="AnimationExtensions"/> respects it.
    /// </summary>
    public static bool IsEnabled { get; set; } = true;
}

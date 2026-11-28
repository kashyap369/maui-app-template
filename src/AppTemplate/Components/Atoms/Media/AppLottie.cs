using AppTemplate.Animations;
using SkiaSharp.Extended.UI.Controls;

namespace AppTemplate.Components.Atoms.Media;

/// <summary>
/// ATOM - plays a Lottie (After Effects JSON) animation from Resources/Raw.
/// Free animations: https://lottiefiles.com (download "Lottie JSON", drop into Resources/Raw/Lottie/).
/// <code>&lt;ui:AppLottie File="Lottie/empty.json" HeightRequest="140" /&gt;</code>
/// Keep Lottie for empty states, onboarding and success moments; use MAUI animations for UI motion.
/// </summary>
public class AppLottie : SKLottieView
{
    public static readonly BindableProperty FileProperty = BindableProperty.Create(
        nameof(File), typeof(string), typeof(AppLottie), null,
        propertyChanged: (b, _, n) =>
            ((AppLottie)b).Source = string.IsNullOrEmpty((string?)n) ? null : new SKFileLottieImageSource { File = (string)n! });

    public AppLottie()
    {
        RepeatCount = -1; // loop forever
        HeightRequest = 140;
        IsAnimationEnabled = Motion.IsEnabled;
        AutomationProperties.SetIsInAccessibleTree(this, false);
    }

    /// <summary>Path relative to Resources/Raw, e.g. "Lottie/empty.json".</summary>
    public string? File { get => (string?)GetValue(FileProperty); set => SetValue(FileProperty, value); }
}

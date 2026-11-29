using AppTemplate.Animations;
using AppTemplate.Components.Atoms.Iconography;
using AppTemplate.Components.Atoms.Typography;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Organisms.Overlays;

/// <summary>
/// ORGANISM - in-app toasts / snackbars: short messages that slide in at the bottom of the screen and leave by
/// themselves, optionally with one action ("Undo"). Token-styled and identical on every platform (the native
/// Toolkit toast is unavailable for unpackaged Windows apps).
/// You normally don't place it: ScreenLayout / AuthLayout create one on first use and
/// <see cref="Services.ToastService"/> shows messages in it, so ViewModels keep calling <c>IToastService</c>.
/// <code>
/// await toast.ShowAsync("Saved");
/// await toast.ShowAsync("Order deleted", Tone.Danger, "Undo", () => Restore(order));
/// </code>
/// Customization: MaxVisible (3) · per message: Tone (icon), action text, duration.
/// </summary>
public class ToastHost : VerticalStackLayout
{
    public static readonly BindableProperty MaxVisibleProperty = BindableProperty.Create(
        nameof(MaxVisible), typeof(int), typeof(ToastHost), 3);

    public ToastHost()
    {
        Spacing = 8;
        Padding = new Thickness(16, 0, 16, 16);
        VerticalOptions = LayoutOptions.End;
        InputTransparent = true;          // taps pass through the empty host…
        CascadeInputTransparent = false;  // …but reach the toasts' action links
        ZIndex = 200;
        MaximumWidthRequest = 560;
    }

    public int MaxVisible { get => (int)GetValue(MaxVisibleProperty); set => SetValue(MaxVisibleProperty, value); }

    /// <summary>Shows a toast; completes when it has left (timeout, action tapped or close).</summary>
    public async Task ShowAsync(string message, Tone tone = Tone.Neutral, string? actionText = null, Action? action = null, TimeSpan? duration = null)
    {
        while (Children.Count >= Math.Max(1, MaxVisible)) Children.RemoveAt(0);

        var done = new TaskCompletionSource();
        View? toast = null;
        async Task Close()
        {
            if (toast is null || !Children.Contains(toast)) { done.TrySetResult(); return; }
            await toast.FadeOutAsync();
            Children.Remove(toast);
            done.TrySetResult();
        }

        toast = Build(message, tone, actionText, action is null ? null : () => { action(); _ = Close(); });
        Children.Add(toast);
        SemanticScreenReader.Announce(message);
        await toast.FadeInUpAsync();

        // Longer when there is something to tap.
        var wait = duration ?? TimeSpan.FromSeconds(actionText is null ? 3 : 5);
        _ = Task.Delay(wait).ContinueWith(_ => Dispatcher.Dispatch(() => _ = Close()), TaskScheduler.Default);
        await done.Task;
    }

    private static Border Build(string message, Tone tone, string? actionText, Action? onAction)
    {
        var grid = new Grid { ColumnSpacing = 10, ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Star), new(GridLength.Auto)] };
        if (tone != Tone.Neutral)
        {
            var icon = new AppIcon
            {
                IconSize = 18,
                VerticalOptions = LayoutOptions.Center,
                Glyph = tone switch
                {
                    Tone.Success => Icons.CircleCheck,
                    Tone.Warning => Icons.TriangleAlert,
                    Tone.Danger => Icons.CircleAlert,
                    _ => Icons.Info,
                },
            };
            // Soft tone colors read well on the inverse surface in both themes.
            icon.SetDynamicResource(Label.TextColorProperty, tone.Keys().Soft);
            grid.Add(icon, 0);
        }
        var text = new Label { Text = message, VerticalOptions = LayoutOptions.Center, LineBreakMode = LineBreakMode.WordWrap };
        text.SetDynamicResource(StyleProperty, "TextBody");
        text.SetDynamicResource(Label.TextColorProperty, "TextInverse");
        grid.Add(text, 1);
        if (!string.IsNullOrEmpty(actionText) && onAction is not null)
        {
            var link = new AppLink { Text = actionText, IsUnderlined = false, VerticalOptions = LayoutOptions.Center };
            link.SetDynamicResource(Label.FontFamilyProperty, "FontSemibold");
            link.SetDynamicResource(Label.TextColorProperty, "PrimarySoft");
            link.Clicked += (_, _) => onAction();
            grid.Add(link, 2);
        }

        var toast = new Border
        {
            Content = grid,
            Padding = new Thickness(16, 12),
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = 12 },
            Opacity = 0,
            Shadow = new Shadow { Brush = new SolidColorBrush(Colors.Black), Opacity = 0.2f, Radius = 12, Offset = new Point(0, 4) },
        };
        toast.SetDynamicResource(BackgroundColorProperty, "SurfaceInverse");
        return toast;
    }
}

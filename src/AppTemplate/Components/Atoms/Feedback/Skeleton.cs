using AppTemplate.Animations;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Atoms.Feedback;

/// <summary>
/// ATOM - loading placeholder with a breathing animation. Size it like the content it stands in for,
/// so nothing jumps when the real data arrives (no layout shift).
/// The animation starts on Loaded and stops on Unloaded (no hidden CPU drain).
/// <code>&lt;ui:Skeleton HeightRequest="14" WidthRequest="160" /&gt;</code>
/// </summary>
public class Skeleton : Border
{
    public static readonly BindableProperty RadiusProperty = BindableProperty.Create(
        nameof(Radius), typeof(double), typeof(Skeleton), 8d,
        propertyChanged: (b, _, n) => ((Skeleton)b).StrokeShape = new RoundRectangle { CornerRadius = (double)n });

    public Skeleton()
    {
        StrokeThickness = 0;
        HeightRequest = 14;
        StrokeShape = new RoundRectangle { CornerRadius = Radius };
        SetDynamicResource(BackgroundColorProperty, "Skeleton");
        AutomationProperties.SetIsInAccessibleTree(this, false);
        Loaded += (_, _) => this.StartBreathing();
        Unloaded += (_, _) => this.StopBreathing();
    }

    /// <summary>Corner radius. Use half the height for a circle (avatars).</summary>
    public double Radius { get => (double)GetValue(RadiusProperty); set => SetValue(RadiusProperty, value); }
}

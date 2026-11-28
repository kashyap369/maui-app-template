using AppTemplate.Components.Atoms.Avatars;

namespace AppTemplate.Components.Molecules.Data;

/// <summary>
/// MOLECULE - overlapping avatars with a "+N" bubble (team members, attendees, likes).
/// <code>&lt;ui:AvatarGroup Names="{Binding Members}" MaxVisible="4" Size="Sm" /&gt;</code>
/// Customization: MaxVisible · Size · Overlap.
/// </summary>
public class AvatarGroup : ContentView
{
    public static readonly BindableProperty NamesProperty = BindableProperty.Create(
        nameof(Names), typeof(IEnumerable<string>), typeof(AvatarGroup), null,
        propertyChanged: (b, _, _) => ((AvatarGroup)b).Build());

    public static readonly BindableProperty MaxVisibleProperty = BindableProperty.Create(
        nameof(MaxVisible), typeof(int), typeof(AvatarGroup), 4,
        propertyChanged: (b, _, _) => ((AvatarGroup)b).Build());

    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(AvatarGroup), ControlSize.Md,
        propertyChanged: (b, _, _) => ((AvatarGroup)b).Build());

    /// <summary>How much each avatar overlaps the previous one, in points.</summary>
    public static readonly BindableProperty OverlapProperty = BindableProperty.Create(
        nameof(Overlap), typeof(double), typeof(AvatarGroup), 10d,
        propertyChanged: (b, _, _) => ((AvatarGroup)b).Build());

    private readonly HorizontalStackLayout _row = new();

    public AvatarGroup()
    {
        HorizontalOptions = LayoutOptions.Start;
        Content = _row;
    }

    public IEnumerable<string>? Names { get => (IEnumerable<string>?)GetValue(NamesProperty); set => SetValue(NamesProperty, value); }
    public int MaxVisible { get => (int)GetValue(MaxVisibleProperty); set => SetValue(MaxVisibleProperty, value); }
    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    public double Overlap { get => (double)GetValue(OverlapProperty); set => SetValue(OverlapProperty, value); }

    private void Build()
    {
        _row.Children.Clear();
        var names = Names?.ToList() ?? [];
        var shown = names.Take(MaxVisible).ToList();
        for (var i = 0; i < shown.Count; i++)
        {
            _row.Add(new AppAvatar
            {
                Name = shown[i],
                Size = Size,
                ShowRing = true,
                Margin = new Thickness(i == 0 ? 0 : -Overlap, 0, 0, 0),
                ZIndex = shown.Count - i,
            });
        }

        var extra = names.Count - shown.Count;
        if (extra > 0)
        {
            var more = new AppAvatar { Size = Size, ShowRing = true, Margin = new Thickness(-Overlap, 0, 0, 0) };
            more.Initials = $"+{extra}";
            SemanticProperties.SetDescription(more, $"{extra} more");
            _row.Add(more);
        }
        SemanticProperties.SetDescription(this, $"{names.Count} people");
    }
}

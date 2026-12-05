using AppTemplate.Components.Atoms.Iconography;
using System.Windows.Input;

namespace AppTemplate.Components.Organisms.Navigation;

/// <summary>One row of a <see cref="SideNav"/>: a key passed to the command, a label and a Lucide icon.</summary>
public sealed record SideNavItem(string Key, string Title, string Icon);

/// <summary>
/// ORGANISM - the sidebar of an area: header (area name + user), menu items, footer items (switch area, sign out).
/// <code>
/// &lt;ui:SideNav Title="Manager" Subtitle="Maya Manager" Items="{Binding Menu}" SelectedKey="manager-team"
///              ItemCommand="{Binding OpenCommand}" /&gt;
/// </code>
/// Usually you do not place this yourself: <c>AreaShell</c> builds one for every menu page of a sidebar area and
/// hands it to the page's <c>ScreenLayout.Sidebar</c> (docs/roles-and-areas.md).
/// Tapping a row runs <see cref="ItemCommand"/> with the row's key and raises <see cref="ItemSelected"/>.
/// Customization: NavColor (background) · SelectedColor (selected row) · SelectedTextColor · NavWidth (264).
/// </summary>
public class SideNav : ContentView
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(SideNav), null,
        propertyChanged: (b, _, n) => ((SideNav)b)._title.Text = (string?)n);

    public static readonly BindableProperty SubtitleProperty = BindableProperty.Create(
        nameof(Subtitle), typeof(string), typeof(SideNav), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (SideNav)b;
            self._subtitle.Text = (string?)n;
            self._subtitle.IsVisible = !string.IsNullOrEmpty((string?)n);
        });

    public static readonly BindableProperty ItemsProperty = BindableProperty.Create(
        nameof(Items), typeof(IEnumerable<SideNavItem>), typeof(SideNav), null,
        propertyChanged: (b, _, _) => ((SideNav)b).BuildRows());

    public static readonly BindableProperty FooterItemsProperty = BindableProperty.Create(
        nameof(FooterItems), typeof(IEnumerable<SideNavItem>), typeof(SideNav), null,
        propertyChanged: (b, _, _) => ((SideNav)b).BuildRows());

    public static readonly BindableProperty SelectedKeyProperty = BindableProperty.Create(
        nameof(SelectedKey), typeof(string), typeof(SideNav), null,
        propertyChanged: (b, _, _) => ((SideNav)b).ApplySelection());

    public static readonly BindableProperty ItemCommandProperty = BindableProperty.Create(
        nameof(ItemCommand), typeof(ICommand), typeof(SideNav));

    public static readonly BindableProperty NavColorProperty = BindableProperty.Create(
        nameof(NavColor), typeof(Color), typeof(SideNav), null,
        propertyChanged: (b, _, n) => ((SideNav)b).SetColor(BackgroundColorProperty, (Color?)n, "Surface"));

    public static readonly BindableProperty SelectedColorProperty = BindableProperty.Create(
        nameof(SelectedColor), typeof(Color), typeof(SideNav), null,
        propertyChanged: (b, _, _) => ((SideNav)b).ApplySelection());

    public static readonly BindableProperty SelectedTextColorProperty = BindableProperty.Create(
        nameof(SelectedTextColor), typeof(Color), typeof(SideNav), null,
        propertyChanged: (b, _, _) => ((SideNav)b).ApplySelection());

    public static readonly BindableProperty NavWidthProperty = BindableProperty.Create(
        nameof(NavWidth), typeof(double), typeof(SideNav), 264d,
        propertyChanged: (b, _, n) => ((SideNav)b).WidthRequest = (double)n);

    private readonly Label _title = new() { LineBreakMode = LineBreakMode.TailTruncation, MaxLines = 1 };
    private readonly Label _subtitle = new() { IsVisible = false, LineBreakMode = LineBreakMode.TailTruncation, MaxLines = 1 };
    private readonly VerticalStackLayout _items = new() { Spacing = 2 };
    private readonly VerticalStackLayout _footer = new() { Spacing = 2 };
    private readonly List<(SideNavItem Item, Border Row, AppIcon Icon, Label Label)> _rows = [];

    public SideNav()
    {
        WidthRequest = NavWidth;
        this.SetColor(BackgroundColorProperty, null, "Surface");
        _title.SetDynamicResource(StyleProperty, "TextTitle3");
        _subtitle.SetDynamicResource(StyleProperty, "TextSecondary");
        SemanticProperties.SetHeadingLevel(_title, SemanticHeadingLevel.Level2);

        var header = new VerticalStackLayout { Spacing = 2, Padding = new Thickness(12, 4, 12, 16), Children = { _title, _subtitle } };
        var divider = new BoxView { HeightRequest = 1, Margin = new Thickness(0, 8) };
        divider.SetDynamicResource(BoxView.ColorProperty, "Border");

        var layout = new Grid
        {
            Padding = new Thickness(12, 16),
            RowDefinitions = [new(GridLength.Auto), new(GridLength.Star), new(GridLength.Auto), new(GridLength.Auto)],
        };
        layout.Add(header, 0, 0);
        layout.Add(new ScrollView { Content = _items }, 0, 1);
        layout.Add(divider, 0, 2);
        layout.Add(_footer, 0, 3);

        // The right edge: a 1px border between the sidebar and the page.
        var edge = new BoxView { WidthRequest = 1, HorizontalOptions = LayoutOptions.End };
        edge.SetDynamicResource(BoxView.ColorProperty, "Border");
        Content = new Grid { Children = { layout, edge } };
    }

    /// <summary>Raised with the row's key after a tap (after <see cref="ItemCommand"/>). Layouts use it to close a drawer.</summary>
    public event EventHandler<string>? ItemSelected;

    public string? Title { get => (string?)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Subtitle { get => (string?)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public IEnumerable<SideNavItem>? Items { get => (IEnumerable<SideNavItem>?)GetValue(ItemsProperty); set => SetValue(ItemsProperty, value); }
    public IEnumerable<SideNavItem>? FooterItems { get => (IEnumerable<SideNavItem>?)GetValue(FooterItemsProperty); set => SetValue(FooterItemsProperty, value); }
    public string? SelectedKey { get => (string?)GetValue(SelectedKeyProperty); set => SetValue(SelectedKeyProperty, value); }
    public ICommand? ItemCommand { get => (ICommand?)GetValue(ItemCommandProperty); set => SetValue(ItemCommandProperty, value); }
    public Color? NavColor { get => (Color?)GetValue(NavColorProperty); set => SetValue(NavColorProperty, value); }
    public Color? SelectedColor { get => (Color?)GetValue(SelectedColorProperty); set => SetValue(SelectedColorProperty, value); }
    public Color? SelectedTextColor { get => (Color?)GetValue(SelectedTextColorProperty); set => SetValue(SelectedTextColorProperty, value); }
    public double NavWidth { get => (double)GetValue(NavWidthProperty); set => SetValue(NavWidthProperty, value); }

    private void BuildRows()
    {
        _rows.Clear();
        _items.Clear();
        _footer.Clear();
        foreach (var item in Items ?? []) _items.Add(CreateRow(item));
        foreach (var item in FooterItems ?? []) _footer.Add(CreateRow(item));
        _footer.IsVisible = _footer.Count > 0;
        ApplySelection();
    }

    private Border CreateRow(SideNavItem item)
    {
        var icon = new AppIcon { Glyph = item.Icon, IconSize = Tokens.Double("IconMd", 20), VerticalOptions = LayoutOptions.Center };
        var label = new Label { Text = item.Title, VerticalOptions = LayoutOptions.Center, LineBreakMode = LineBreakMode.TailTruncation, MaxLines = 1 };
        label.SetDynamicResource(StyleProperty, "TextBody");

        var grid = new Grid { ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Star)], ColumnSpacing = 12, VerticalOptions = LayoutOptions.Center };
        grid.Add(icon, 0, 0);
        grid.Add(label, 1, 0);
        var row = new Border
        {
            Content = grid,
            StrokeThickness = 0,
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = Tokens.Double("RadiusMd", 10) },
            Padding = new Thickness(12, 0),
            MinimumHeightRequest = Tokens.Double("TouchTarget", 44),
        };
        row.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => Select(item.Key)) });

        // Screen readers: one button per row, read as its label.
        SemanticProperties.SetDescription(row, item.Title);
        AutomationProperties.SetIsInAccessibleTree(row, true);
        AutomationProperties.SetIsInAccessibleTree(icon, false);
        AutomationProperties.SetIsInAccessibleTree(label, false);

        _rows.Add((item, row, icon, label));
        return row;
    }

    private void Select(string key)
    {
        ItemCommand.TryExecute(key);
        ItemSelected?.Invoke(this, key);
    }

    private void ApplySelection()
    {
        foreach (var (item, row, icon, label) in _rows)
        {
            var selected = item.Key == SelectedKey;
            if (selected)
            {
                row.SetColor(BackgroundColorProperty, SelectedColor, "PrimarySoft");
                label.SetColor(Label.TextColorProperty, SelectedTextColor, "OnPrimarySoft");
                icon.SetColor(Label.TextColorProperty, SelectedTextColor, "OnPrimarySoft");
                label.SetDynamicResource(StyleProperty, "TextBodyStrong");
            }
            else
            {
                row.BackgroundColor = Colors.Transparent;
                label.SetDynamicResource(Label.TextColorProperty, "TextPrimary");
                icon.SetDynamicResource(Label.TextColorProperty, "TextSecondary");
                label.SetDynamicResource(StyleProperty, "TextBody");
            }
            SemanticProperties.SetHint(row, selected ? "Current page" : null);
        }
    }
}

using System.Globalization;
using System.Windows.Input;
using AppTemplate.Animations;
using AppTemplate.Components.Atoms.Buttons;
using AppTemplate.Components.Atoms.Iconography;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Molecules.Navigation;

/// <summary>
/// MOLECULE - a horizontal day selector (week view): weekday + day number per cell, a dot on marked days,
/// optional month header with previous / next buttons. Up to 7 days fill the width; more days scroll.
/// Weekday and month names follow the current culture (Hindi works out of the box).
/// <code>
/// &lt;ui:CalendarStrip SelectedDate="{Binding Day}" MarkedDates="{Binding DaysWithEvents}" /&gt;
/// &lt;ui:CalendarStrip DayCount="14" ShowHeader="False" AccentColor="#0EA5E9" Size="Sm" /&gt;
/// </code>
/// Customization: Size (cell height) · AccentColor (selected fill, today and dots) · ShowHeader · DayCount ·
/// StartDate (null = the week that contains SelectedDate, starting on the culture's first weekday).
/// </summary>
public class CalendarStrip : VerticalStackLayout
{
    public static readonly BindableProperty SelectedDateProperty = BindableProperty.Create(
        nameof(SelectedDate), typeof(DateTime), typeof(CalendarStrip), DateTime.Today, BindingMode.TwoWay,
        propertyChanged: (b, _, _) => ((CalendarStrip)b).OnSelectedDateChanged());

    public static readonly BindableProperty StartDateProperty = BindableProperty.Create(
        nameof(StartDate), typeof(DateTime?), typeof(CalendarStrip), null,
        propertyChanged: (b, _, n) => ((CalendarStrip)b).ResetWindow());

    public static readonly BindableProperty DayCountProperty = BindableProperty.Create(
        nameof(DayCount), typeof(int), typeof(CalendarStrip), 7,
        propertyChanged: (b, _, _) => ((CalendarStrip)b).ResetWindow());

    /// <summary>Days that get a dot (events, deliveries…). Only the date part is compared.</summary>
    public static readonly BindableProperty MarkedDatesProperty = BindableProperty.Create(
        nameof(MarkedDates), typeof(IEnumerable<DateTime>), typeof(CalendarStrip), null,
        propertyChanged: (b, _, _) => ((CalendarStrip)b).Build());

    public static readonly BindableProperty SelectionChangedCommandProperty = BindableProperty.Create(
        nameof(SelectionChangedCommand), typeof(ICommand), typeof(CalendarStrip));

    public static readonly BindableProperty ShowHeaderProperty = BindableProperty.Create(
        nameof(ShowHeader), typeof(bool), typeof(CalendarStrip), true,
        propertyChanged: (b, _, n) => ((CalendarStrip)b)._header.IsVisible = (bool)n);

    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(CalendarStrip), ControlSize.Md,
        propertyChanged: (b, _, _) => ((CalendarStrip)b).Build());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(CalendarStrip), null,
        propertyChanged: (b, _, _) => ((CalendarStrip)b).ApplySelection());

    private readonly Grid _header = new() { ColumnDefinitions = [new(GridLength.Star), new(GridLength.Auto), new(GridLength.Auto)] };
    private readonly Label _month = new() { VerticalOptions = LayoutOptions.Center };
    private readonly ContentView _days = new();
    private readonly List<(DateTime Date, Border Cell, Label Weekday, Label Day, BoxView Dot)> _cells = [];
    private DateTime _start;

    public CalendarStrip()
    {
        Spacing = 8;
        _month.SetDynamicResource(StyleProperty, "TextTitle3");
        var prev = new IconButton { Icon = Icons.ChevronLeft, Size = ControlSize.Sm, Description = "Previous days" };
        var next = new IconButton { Icon = Icons.ChevronRight, Size = ControlSize.Sm, Description = "Next days" };
        prev.Clicked += (_, _) => Shift(-1);
        next.Clicked += (_, _) => Shift(1);
        _header.Add(_month, 0);
        _header.Add(prev, 1);
        _header.Add(next, 2);
        Children.Add(_header);
        Children.Add(_days);
        ResetWindow();
    }

    public DateTime SelectedDate { get => (DateTime)GetValue(SelectedDateProperty); set => SetValue(SelectedDateProperty, value); }
    public DateTime? StartDate { get => (DateTime?)GetValue(StartDateProperty); set => SetValue(StartDateProperty, value); }
    public int DayCount { get => (int)GetValue(DayCountProperty); set => SetValue(DayCountProperty, value); }
    public IEnumerable<DateTime>? MarkedDates { get => (IEnumerable<DateTime>?)GetValue(MarkedDatesProperty); set => SetValue(MarkedDatesProperty, value); }
    public ICommand? SelectionChangedCommand { get => (ICommand?)GetValue(SelectionChangedCommandProperty); set => SetValue(SelectionChangedCommandProperty, value); }
    public bool ShowHeader { get => (bool)GetValue(ShowHeaderProperty); set => SetValue(ShowHeaderProperty, value); }
    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }

    private int Days => Math.Max(1, DayCount);

    /// <summary>First day of the window that contains <paramref name="date"/>.</summary>
    private DateTime WindowStartFor(DateTime date)
    {
        if (StartDate is { } start) return start.Date.AddDays(Math.Floor((date.Date - start.Date).TotalDays / Days) * Days);
        var first = CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;
        var week = date.Date.AddDays(-(((int)date.DayOfWeek - (int)first + 7) % 7));
        return Days == 7 ? week : date.Date;
    }

    private void ResetWindow()
    {
        _start = WindowStartFor(SelectedDate);
        Build();
    }

    private void Shift(int direction)
    {
        _start = _start.AddDays(direction * Days);
        Build();
    }

    private void OnSelectedDateChanged()
    {
        var date = SelectedDate.Date;
        if (date < _start || date >= _start.AddDays(Days)) { _start = WindowStartFor(date); Build(); }
        else { ApplySelection(); _month.Text = date.ToString("Y", CultureInfo.CurrentCulture); }
    }

    private void Build()
    {
        _cells.Clear();
        var marked = MarkedDates?.Select(d => d.Date).ToHashSet() ?? [];
        var names = CultureInfo.CurrentCulture.DateTimeFormat.AbbreviatedDayNames;
        var fill = Days <= 7;
        var grid = new Grid { ColumnSpacing = 6 };
        var row = new HorizontalStackLayout { Spacing = 6 };

        for (var i = 0; i < Days; i++)
        {
            var date = _start.AddDays(i);
            var weekday = new Label { Text = names[(int)date.DayOfWeek], HorizontalTextAlignment = TextAlignment.Center, FontSize = Size.Pick(11d, 12d, 13d) };
            var day = new Label { Text = date.Day.ToString(CultureInfo.CurrentCulture), HorizontalTextAlignment = TextAlignment.Center, FontSize = Size.Pick(15d, 17d, 20d) };
            day.SetDynamicResource(Label.FontFamilyProperty, "FontSemibold");
            var dot = new BoxView { WidthRequest = 5, HeightRequest = 5, CornerRadius = 2.5, HorizontalOptions = LayoutOptions.Center, Opacity = marked.Contains(date) ? 1 : 0 };
            var cell = new Border
            {
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 12 },
                HeightRequest = Size.Pick(56d, 64d, 72d),
                WidthRequest = fill ? -1 : Size.Pick(44d, 50d, 56d),
                Padding = new Thickness(0, 6),
                Content = new VerticalStackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center, Children = { weekday, day, dot } },
            };
            cell.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => Select(date, cell)) });
            _cells.Add((date, cell, weekday, day, dot));

            if (fill) { grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star)); grid.Add(cell, i); }
            else row.Children.Add(cell);
        }

        _days.Content = fill ? grid : new ScrollView { Orientation = ScrollOrientation.Horizontal, HorizontalScrollBarVisibility = ScrollBarVisibility.Never, Content = row };
        // "November 2026" (current culture): the selected day's month while it is in view, else the window's first day.
        var selected = SelectedDate.Date;
        var shown = selected >= _start && selected < _start.AddDays(Days) ? selected : _start;
        _month.Text = shown.ToString("Y", CultureInfo.CurrentCulture);
        ApplySelection();
    }

    private void Select(DateTime date, Border cell)
    {
        _ = cell.PulseAsync();
        if (date == SelectedDate.Date) return;
        SelectedDate = date;
        SelectionChangedCommand.TryExecute(date);
    }

    private void ApplySelection()
    {
        var accent = AccentColor;
        var onAccent = accent is null ? null : AppButton.ReadableOn(accent);
        foreach (var (date, cell, weekday, day, dot) in _cells)
        {
            var selected = date == SelectedDate.Date;
            var today = date == DateTime.Today;
            if (selected)
            {
                cell.SetColor(BackgroundColorProperty, accent, "Primary");
                weekday.SetColor(Label.TextColorProperty, onAccent, "OnPrimary");
                day.SetColor(Label.TextColorProperty, onAccent, "OnPrimary");
                dot.SetColor(BoxView.ColorProperty, onAccent, "OnPrimary");
            }
            else
            {
                cell.BackgroundColor = Colors.Transparent;
                weekday.SetDynamicResource(Label.TextColorProperty, "TextSecondary");
                if (today) day.SetColor(Label.TextColorProperty, accent, "Primary");
                else day.SetDynamicResource(Label.TextColorProperty, "TextPrimary");
                dot.SetColor(BoxView.ColorProperty, accent, "Primary");
            }
            var parts = new List<string> { date.ToString("D", CultureInfo.CurrentCulture) };
            if (today) parts.Add("today");
            if (dot.Opacity > 0) parts.Add("has events");
            if (selected) parts.Add("selected");
            SemanticProperties.SetDescription(cell, string.Join(", ", parts));
        }
    }
}

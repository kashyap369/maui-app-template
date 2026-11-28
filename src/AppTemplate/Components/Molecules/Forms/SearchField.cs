using System.Windows.Input;
using AppTemplate.Components.Atoms.Iconography;
using AppTemplate.Components.Atoms.Inputs;

namespace AppTemplate.Components.Molecules.Forms;

/// <summary>
/// MOLECULE - search input = AppEntry + search icon + clear button + DEBOUNCE.
/// <see cref="SearchCommand"/> runs <see cref="DebounceMilliseconds"/> after the user stops typing
/// (and immediately on Return), so the API is hit once per pause, not once per keystroke.
/// <code>&lt;ui:SearchField Text="{Binding Query}" SearchCommand="{Binding SearchCommand}" /&gt;</code>
/// </summary>
public class SearchField : ContentView
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(SearchField), string.Empty, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => ((SearchField)b)._input.Text = (string)n);

    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder), typeof(string), typeof(SearchField), "Search",
        propertyChanged: (b, _, n) => ((SearchField)b)._input.Placeholder = (string)n);

    public static readonly BindableProperty SearchCommandProperty = BindableProperty.Create(
        nameof(SearchCommand), typeof(ICommand), typeof(SearchField));

    public static readonly BindableProperty DebounceMillisecondsProperty = BindableProperty.Create(
        nameof(DebounceMilliseconds), typeof(int), typeof(SearchField), 300);

    private readonly AppEntry _input = new()
    {
        LeadingIcon = Icons.Search,
        ReturnType = ReturnType.Search,
        TrailingIconDescription = "Clear search",
        Description = "Search",
    };

    private CancellationTokenSource? _debounce;

    public SearchField()
    {
        _input.Placeholder = Placeholder;
        _input.TextChanged += OnTextChanged;
        _input.Completed += (_, _) => Run(immediately: true);
        _input.TrailingIconTapped += (_, _) => _input.Text = string.Empty;
        Content = _input;
    }

    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public string Placeholder { get => (string)GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }
    public ICommand? SearchCommand { get => (ICommand?)GetValue(SearchCommandProperty); set => SetValue(SearchCommandProperty, value); }
    public int DebounceMilliseconds { get => (int)GetValue(DebounceMillisecondsProperty); set => SetValue(DebounceMillisecondsProperty, value); }

    private void OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        Text = e.NewTextValue ?? string.Empty;
        _input.TrailingIcon = string.IsNullOrEmpty(Text) ? null : Icons.X;
        Run(immediately: false);
    }

    private async void Run(bool immediately)
    {
        _debounce?.Cancel();
        _debounce = new CancellationTokenSource();
        var token = _debounce.Token;
        try
        {
            if (!immediately) await Task.Delay(DebounceMilliseconds, token);
            if (SearchCommand?.CanExecute(Text) == true) SearchCommand.Execute(Text);
        }
        catch (TaskCanceledException)
        {
            // a newer keystroke replaced this search
        }
    }
}

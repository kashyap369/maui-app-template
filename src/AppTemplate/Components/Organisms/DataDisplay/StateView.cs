using System.Windows.Input;
using AppTemplate.Animations;
using AppTemplate.Components.Atoms.Feedback;
using AppTemplate.Components.Atoms.Iconography;
using AppTemplate.Components.Molecules.Feedback;
using AppTemplate.Core.Common;

namespace AppTemplate.Components.Organisms.DataDisplay;

/// <summary>
/// ORGANISM - renders the right thing for a <see cref="ScreenState"/>:
/// Loading -> skeletons, Content -> your content, Empty -> EmptyState, Error -> error EmptyState with Retry.
/// Every data screen gets all four states for free and they can never overlap.
/// <code>
/// &lt;ui:StateView State="{Binding Home.State}" ErrorMessage="{Binding Home.ErrorMessage}" RetryCommand="{Binding RetryCommand}"
///               EmptyTitle="No orders yet"&gt;
///     ...content shown when State == Content...
/// &lt;/ui:StateView&gt;
/// </code>
/// Empty and error views are created lazily, only the first time they are needed.
/// </summary>
[ContentProperty(nameof(Body))]
public class StateView : ContentView
{
    public static readonly BindableProperty StateProperty = BindableProperty.Create(
        nameof(State), typeof(ScreenState), typeof(StateView), ScreenState.Idle,
        propertyChanged: (b, o, n) => ((StateView)b).Show((ScreenState)o, (ScreenState)n));

    public static readonly BindableProperty BodyProperty = BindableProperty.Create(
        nameof(Body), typeof(View), typeof(StateView), null,
        propertyChanged: (b, _, n) => ((StateView)b)._contentHost.Content = (View?)n);

    /// <summary>Custom placeholder for Loading; defaults to a generic list skeleton.</summary>
    public static readonly BindableProperty LoadingViewProperty = BindableProperty.Create(
        nameof(LoadingView), typeof(View), typeof(StateView), null,
        propertyChanged: (b, _, n) => ((StateView)b)._loadingHost.Content = (View?)n ?? DefaultSkeleton());

    public static readonly BindableProperty EmptyTitleProperty = BindableProperty.Create(nameof(EmptyTitle), typeof(string), typeof(StateView), "Nothing here yet");
    public static readonly BindableProperty EmptyMessageProperty = BindableProperty.Create(nameof(EmptyMessage), typeof(string), typeof(StateView));
    public static readonly BindableProperty EmptyAnimationProperty = BindableProperty.Create(nameof(EmptyAnimation), typeof(string), typeof(StateView), "Lottie/empty.json");
    public static readonly BindableProperty EmptyActionTextProperty = BindableProperty.Create(nameof(EmptyActionText), typeof(string), typeof(StateView));
    public static readonly BindableProperty EmptyActionCommandProperty = BindableProperty.Create(nameof(EmptyActionCommand), typeof(ICommand), typeof(StateView));
    public static readonly BindableProperty ErrorTitleProperty = BindableProperty.Create(nameof(ErrorTitle), typeof(string), typeof(StateView), "Something went wrong");

    public static readonly BindableProperty ErrorMessageProperty = BindableProperty.Create(
        nameof(ErrorMessage), typeof(string), typeof(StateView), null,
        propertyChanged: (b, _, n) => { if (((StateView)b)._error is { } e) e.Message = (string?)n; });

    public static readonly BindableProperty RetryCommandProperty = BindableProperty.Create(nameof(RetryCommand), typeof(ICommand), typeof(StateView));

    private readonly ContentView _contentHost = new() { IsVisible = false };
    private readonly ContentView _loadingHost = new() { IsVisible = false };
    private readonly Grid _root = new();
    private EmptyState? _empty;
    private EmptyState? _error;

    public StateView()
    {
        _loadingHost.Content = DefaultSkeleton();
        _root.Add(_loadingHost);
        _root.Add(_contentHost);
        Content = _root;
    }

    public ScreenState State { get => (ScreenState)GetValue(StateProperty); set => SetValue(StateProperty, value); }
    public View? Body { get => (View?)GetValue(BodyProperty); set => SetValue(BodyProperty, value); }
    public View? LoadingView { get => (View?)GetValue(LoadingViewProperty); set => SetValue(LoadingViewProperty, value); }
    public string EmptyTitle { get => (string)GetValue(EmptyTitleProperty); set => SetValue(EmptyTitleProperty, value); }
    public string? EmptyMessage { get => (string?)GetValue(EmptyMessageProperty); set => SetValue(EmptyMessageProperty, value); }
    public string? EmptyAnimation { get => (string?)GetValue(EmptyAnimationProperty); set => SetValue(EmptyAnimationProperty, value); }
    public string? EmptyActionText { get => (string?)GetValue(EmptyActionTextProperty); set => SetValue(EmptyActionTextProperty, value); }
    public ICommand? EmptyActionCommand { get => (ICommand?)GetValue(EmptyActionCommandProperty); set => SetValue(EmptyActionCommandProperty, value); }
    public string ErrorTitle { get => (string)GetValue(ErrorTitleProperty); set => SetValue(ErrorTitleProperty, value); }
    public string? ErrorMessage { get => (string?)GetValue(ErrorMessageProperty); set => SetValue(ErrorMessageProperty, value); }
    public ICommand? RetryCommand { get => (ICommand?)GetValue(RetryCommandProperty); set => SetValue(RetryCommandProperty, value); }

    private void Show(ScreenState previous, ScreenState state)
    {
        _loadingHost.IsVisible = state is ScreenState.Loading or ScreenState.Idle;
        _contentHost.IsVisible = state == ScreenState.Content;

        if (state == ScreenState.Empty) EnsureEmpty();
        if (_empty is not null) _empty.IsVisible = state == ScreenState.Empty;

        if (state == ScreenState.Error) EnsureError();
        if (_error is not null) _error.IsVisible = state == ScreenState.Error;

        // Fade the newly shown state in; skeleton -> content is the most noticeable improvement.
        if (previous != state)
        {
            View? shown = state switch
            {
                ScreenState.Content => _contentHost,
                ScreenState.Empty => _empty,
                ScreenState.Error => _error,
                _ => null,
            };
            if (shown is not null) _ = shown.FadeInAsync(Motion.Normal);
        }
    }

    private void EnsureEmpty()
    {
        if (_empty is not null) return;
        _empty = new EmptyState
        {
            Title = EmptyTitle,
            Message = EmptyMessage,
            AnimationFile = EmptyAnimation,
            ActionText = EmptyActionText,
            ActionCommand = EmptyActionCommand,
        };
        _root.Add(_empty);
    }

    private void EnsureError()
    {
        if (_error is not null) return;
        _error = new EmptyState
        {
            Title = ErrorTitle,
            Message = ErrorMessage,
            Icon = Icons.CloudOff,
            ActionText = "Try again",
            ActionCommand = RetryCommand,
        };
        _root.Add(_error);
    }

    /// <summary>Three list-row skeletons: avatar circle + two text lines.</summary>
    private static View DefaultSkeleton()
    {
        var stack = new VerticalStackLayout { Spacing = 20, Padding = new Thickness(0, 8) };
        for (var i = 0; i < 3; i++)
        {
            var row = new Grid { ColumnSpacing = 12, ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Star)] };
            row.Add(new Skeleton { WidthRequest = 44, HeightRequest = 44, Radius = 22 }, 0);
            row.Add(new VerticalStackLayout
            {
                Spacing = 8,
                VerticalOptions = LayoutOptions.Center,
                Children =
                {
                    new Skeleton { HeightRequest = 14, WidthRequest = 180, HorizontalOptions = LayoutOptions.Start },
                    new Skeleton { HeightRequest = 12, WidthRequest = 120, HorizontalOptions = LayoutOptions.Start },
                },
            }, 1);
            stack.Add(row);
        }
        return stack;
    }
}

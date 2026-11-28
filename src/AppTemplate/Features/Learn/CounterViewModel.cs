using AppTemplate.Common;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppTemplate.Features.Learn;

/// <summary>
/// TUTORIAL 1 (docs/learn/tutorials/01-counter-data-flow.md): the smallest complete data flow.
/// Tap → command → property changes → PropertyChanged → binding updates the screen.
/// </summary>
public sealed partial class CounterViewModel : ViewModelBase
{
    // [ObservableProperty] generates the public Count property and raises PropertyChanged when it changes.
    // NotifyPropertyChangedFor: Summary depends on Count, so tell the UI to re-read it too.
    // NotifyCanExecuteChangedFor: the Decrement button re-checks whether it is enabled.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    [NotifyCanExecuteChangedFor(nameof(DecrementCommand))]
    public partial int Count { get; private set; }

    /// <summary>A computed (derived) value: never stored, always calculated from Count.</summary>
    public string Summary => Count switch
    {
        0 => "Tap + to start counting",
        1 => "You tapped once",
        _ => $"You tapped {Count} times",
    };

    // [RelayCommand] turns a method into an ICommand property named IncrementCommand that XAML can bind to.
    [RelayCommand]
    private void Increment() => Count++;

    [RelayCommand(CanExecute = nameof(CanDecrement))]
    private void Decrement() => Count--;

    private bool CanDecrement() => Count > 0;

    [RelayCommand]
    private void Reset() => Count = 0;
}

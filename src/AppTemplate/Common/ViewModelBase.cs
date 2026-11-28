using CommunityToolkit.Mvvm.ComponentModel;

namespace AppTemplate.Common;

/// <summary>
/// Base for every page ViewModel. A ViewModel holds PAGE state (form fields, errors, which tab is open)
/// and exposes commands. Shared/feature state lives in a Core facade; HTTP lives in a repository.
/// </summary>
public abstract partial class ViewModelBase : ObservableObject
{
    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    /// <summary>Called by <see cref="BasePage"/> every time the page appears. Load data here, not in the constructor.</summary>
    public virtual Task OnAppearingAsync() => Task.CompletedTask;

    /// <summary>Called when the page disappears. Unsubscribe from events / cancel work here.</summary>
    public virtual void OnDisappearing() { }
}

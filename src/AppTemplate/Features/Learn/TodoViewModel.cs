using System.ComponentModel;
using AppTemplate.Common;
using AppTemplate.Components.Atoms.Iconography;
using AppTemplate.Core.Features.Learn;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppTemplate.Features.Learn;

/// <summary>Display model for one row: the ViewModel turns data (TodoItem) into what the screen needs (icon, strike-through).</summary>
public sealed record TodoRow(string Id, string Title, bool IsDone)
{
    public string CheckIcon => IsDone ? Icons.CircleCheck : Icons.Circle;
    public TextDecorations Decorations => IsDone ? TextDecorations.Strikethrough : TextDecorations.None;
    public string CheckDescription => IsDone ? $"Mark {Title} as not done" : $"Mark {Title} as done";
}

/// <summary>
/// TUTORIAL 2 (docs/learn/tutorials/02-todo-state.md): page state vs feature state.
/// This ViewModel owns only what the page needs while it is open (the text being typed, the display rows).
/// The list itself lives in <see cref="TodoFacade"/> (singleton), so it survives navigation and restarts.
/// </summary>
public sealed partial class TodoViewModel(TodoFacade todos) : ViewModelBase
{
    // PAGE state: lost when the page closes — and that is fine.
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCommand))]
    public partial string NewTitle { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string? Error { get; set; }

    /// <summary>Derived from the facade's list every time it changes (see <see cref="Map"/>).</summary>
    [ObservableProperty]
    public partial IReadOnlyList<TodoRow> Rows { get; private set; } = [];

    [ObservableProperty]
    public partial string RemainingText { get; private set; } = string.Empty;

    partial void OnNewTitleChanged(string value) => Error = null;

    public override async Task OnAppearingAsync()
    {
        todos.PropertyChanged += OnTodosChanged;   // subscribe while visible…
        await todos.LoadAsync();                   // no-op after the first time
        Map();
    }

    public override void OnDisappearing() => todos.PropertyChanged -= OnTodosChanged; // …unsubscribe when hidden (no leak)

    [RelayCommand(CanExecute = nameof(CanAdd))]
    private async Task AddAsync()
    {
        if (await todos.AddAsync(NewTitle)) NewTitle = string.Empty;
        else Error = "That item is already on the list.";
    }

    private bool CanAdd() => !string.IsNullOrWhiteSpace(NewTitle);

    [RelayCommand]
    private Task ToggleAsync(TodoRow row) => todos.ToggleAsync(row.Id);

    [RelayCommand]
    private Task RemoveAsync(TodoRow row) => todos.RemoveAsync(row.Id);

    [RelayCommand]
    private Task ClearDoneAsync() => todos.ClearDoneAsync();

    private void OnTodosChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TodoFacade.Items)) Map();
    }

    // Data → display. The facade knows nothing about icons or strike-through; the page knows nothing about rules.
    private void Map()
    {
        Rows = todos.Items.Select(i => new TodoRow(i.Id, i.Title, i.IsDone)).ToList();
        RemainingText = todos.RemainingCount switch
        {
            0 when todos.Items.Count > 0 => "All done",
            0 => "Empty",
            1 => "1 item left",
            var n => $"{n} items left",
        };
    }
}

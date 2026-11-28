using AppTemplate.Core.Caching;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppTemplate.Core.Features.Learn;

// TUTORIAL 2 (docs/learn/tutorials/02-todo-state.md): where state lives.
//   page state     → TodoViewModel.NewTitle          (lost when you leave the page)
//   feature state  → TodoFacade.Items  (singleton)   (survives navigation)
//   persisted      → ICacheStore "learn.todos"       (survives an app restart; cleared on sign-out)

public sealed record TodoItem(string Id, string Title, bool IsDone);

/// <summary>Feature state for the to-do tutorial: the list, its rules, and saving it.</summary>
public sealed partial class TodoFacade(ICacheStore cache) : ObservableObject
{
    public const string CacheKey = "learn.todos";
    private bool _loaded;

    /// <summary>Immutable snapshot: every change publishes a NEW list, so bindings simply re-read it.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RemainingCount))]
    public partial IReadOnlyList<TodoItem> Items { get; private set; } = [];

    public int RemainingCount => Items.Count(i => !i.IsDone);

    /// <summary>Loads the saved list once per app run (later calls are free).</summary>
    public async Task LoadAsync()
    {
        if (_loaded) return;
        _loaded = true;
        var saved = await cache.GetAsync<List<TodoItem>>(CacheKey);
        if (saved is not null) Items = saved.Value;
    }

    /// <summary>Adds an item. Rules live here, not in the page: trimmed, not empty, no duplicates.</summary>
    /// <returns>False when the title is rejected.</returns>
    public Task<bool> AddAsync(string? title)
    {
        var clean = title?.Trim();
        if (string.IsNullOrEmpty(clean) || Items.Any(i => string.Equals(i.Title, clean, StringComparison.OrdinalIgnoreCase)))
            return Task.FromResult(false);
        return SetAsync([new TodoItem(Guid.NewGuid().ToString("N"), clean, false), .. Items], true);
    }

    public Task ToggleAsync(string id) =>
        SetAsync([.. Items.Select(i => i.Id == id ? i with { IsDone = !i.IsDone } : i)], true);

    public Task RemoveAsync(string id) => SetAsync([.. Items.Where(i => i.Id != id)], true);

    public Task ClearDoneAsync() => SetAsync([.. Items.Where(i => !i.IsDone)], true);

    /// <summary>Sign-out: forget in memory too (the disk cache is cleared by App).</summary>
    public void Reset()
    {
        Items = [];
        _loaded = false;
    }

    private async Task<bool> SetAsync(List<TodoItem> items, bool result)
    {
        Items = items;                              // 1. state changes → PropertyChanged → every bound page updates
        await cache.SetAsync(CacheKey, items);      // 2. persisted so it survives a restart
        return result;
    }
}

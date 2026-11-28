using AppTemplate.Core.Caching;
using AppTemplate.Core.Features.Learn;

namespace AppTemplate.Core.Tests;

// The tutorials' logic is tested like any feature: no device, no UI (docs/learn/tutorials).
public class TodoFacadeTests
{
    private readonly InMemoryCacheStore _cache = new();

    [Fact]
    public async Task Add_trims_and_rejects_empty_or_duplicate_titles()
    {
        var todos = new TodoFacade(_cache);

        Assert.True(await todos.AddAsync("  Buy milk "));
        Assert.False(await todos.AddAsync("   "));
        Assert.False(await todos.AddAsync("buy MILK"));

        Assert.Equal("Buy milk", Assert.Single(todos.Items).Title);
    }

    [Fact]
    public async Task Toggle_and_remove_update_the_remaining_count()
    {
        var todos = new TodoFacade(_cache);
        await todos.AddAsync("A");
        await todos.AddAsync("B");

        await todos.ToggleAsync(todos.Items[0].Id);
        Assert.Equal(1, todos.RemainingCount);

        await todos.ClearDoneAsync();
        Assert.Equal("A", Assert.Single(todos.Items).Title);
    }

    [Fact]
    public async Task The_list_survives_a_new_facade_like_an_app_restart()
    {
        await new TodoFacade(_cache).AddAsync("Persisted");

        var afterRestart = new TodoFacade(_cache);
        await afterRestart.LoadAsync();

        Assert.Equal("Persisted", Assert.Single(afterRestart.Items).Title);
    }

    [Fact]
    public async Task Every_change_raises_PropertyChanged_so_bound_pages_update()
    {
        var todos = new TodoFacade(_cache);
        var changed = new List<string?>();
        todos.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        await todos.AddAsync("A");

        Assert.Contains(nameof(TodoFacade.Items), changed);
        Assert.Contains(nameof(TodoFacade.RemainingCount), changed);
    }
}

public class NotificationCenterTests
{
    [Fact]
    public void Add_puts_newest_first_counts_unread_and_raises_Received()
    {
        var center = new NotificationCenter(TimeProvider.System);
        InboxMessage? received = null;
        center.Received += (_, m) => received = m;

        center.Add("First", "a");
        var second = center.Add("Second", "b");

        Assert.Equal("Second", center.Messages[0].Title);
        Assert.Equal(2, center.UnreadCount);
        Assert.Same(second, received);
    }

    [Fact]
    public void MarkAllRead_clears_the_badge()
    {
        var center = new NotificationCenter(TimeProvider.System);
        center.Add("Hi", "there");

        center.MarkAllRead();

        Assert.Equal(0, center.UnreadCount);
        Assert.Single(center.Messages);
    }
}

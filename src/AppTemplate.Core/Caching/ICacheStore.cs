using System.Collections.Concurrent;
using System.Text.Json;
using AppTemplate.Core.Api;

namespace AppTemplate.Core.Caching;

/// <summary>A cached value and when it was saved (so callers can decide if it is too old).</summary>
public sealed record CacheEntry<T>(T Value, DateTimeOffset SavedAt);

/// <summary>
/// Key/value store for read models that should survive an app restart (offline start, instant first paint).
/// Values are stored as JSON using <see cref="ApiClient.JsonOptions"/>, so register DTOs in <see cref="AppJsonContext"/>.
/// <para>
/// Keys are per feature, e.g. <c>"home.summary"</c>. The store holds the signed-in user's data:
/// <see cref="ClearAsync"/> runs on sign-out (App.xaml.cs) so the next user never sees it.
/// Not for secrets — tokens belong in SecureStorage.
/// </para>
/// </summary>
public interface ICacheStore
{
    Task<CacheEntry<T>?> GetAsync<T>(string key, CancellationToken ct = default);
    Task SetAsync<T>(string key, T value, CancellationToken ct = default);
    Task RemoveAsync(string key, CancellationToken ct = default);
    Task ClearAsync(CancellationToken ct = default);
}

/// <summary>In-memory <see cref="ICacheStore"/> (tests, or apps that don't need persistence). Same JSON round-trip as SQLite.</summary>
public sealed class InMemoryCacheStore(TimeProvider? clock = null) : ICacheStore
{
    private readonly ConcurrentDictionary<string, (string Json, DateTimeOffset SavedAt)> _items = new();
    private readonly TimeProvider _clock = clock ?? TimeProvider.System;

    public Task<CacheEntry<T>?> GetAsync<T>(string key, CancellationToken ct = default) =>
        Task.FromResult(_items.TryGetValue(key, out var item)
            ? new CacheEntry<T>(JsonSerializer.Deserialize(item.Json, ApiClient.TypeInfo<T>())!, item.SavedAt)
            : null);

    public Task SetAsync<T>(string key, T value, CancellationToken ct = default)
    {
        _items[key] = (JsonSerializer.Serialize(value, ApiClient.TypeInfo<T>()), _clock.GetUtcNow());
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, CancellationToken ct = default)
    {
        _items.TryRemove(key, out _);
        return Task.CompletedTask;
    }

    public Task ClearAsync(CancellationToken ct = default)
    {
        _items.Clear();
        return Task.CompletedTask;
    }
}

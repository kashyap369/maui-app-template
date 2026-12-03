using System.Text.Json;
using AppTemplate.Core.Api;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AppTemplate.Core.Caching;

/// <summary>
/// <see cref="ICacheStore"/> on SQLite (<c>Microsoft.Data.Sqlite</c>: no reflection mapping, trim/AOT-safe).
/// One table <c>cache(key, json, saved_at)</c>. The app passes a file in <c>FileSystem.AppDataDirectory</c>.
/// <para>
/// A broken cache must never break the app: read errors are logged and treated as a miss; a corrupt
/// entry is deleted. If you need relational queries (search, paging over thousands of rows), add your own
/// tables next to this one — the cache is for read models, not your domain database.
/// </para>
/// </summary>
public sealed class SqliteCacheStore : ICacheStore, IDisposable
{
    private readonly string _connectionString;
    private readonly TimeProvider _clock;
    private readonly ILogger _log;
    private readonly SemaphoreSlim _initGate = new(1, 1);
    private bool _initialized;

    public SqliteCacheStore(string databasePath, TimeProvider? clock = null, ILogger<SqliteCacheStore>? logger = null)
    {
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            DefaultTimeout = 5, // seconds to wait on a lock; a cache should give up fast, not freeze the UI
        }.ToString();
        _clock = clock ?? TimeProvider.System;
        _log = logger ?? NullLogger<SqliteCacheStore>.Instance;
    }

    public async Task<CacheEntry<T>?> GetAsync<T>(string key, CancellationToken ct = default)
    {
        try
        {
            string json;
            DateTimeOffset savedAt;
            // Close the read BEFORE any delete below: a write waiting on an open reader blocks until the busy timeout.
            await using (var db = await OpenAsync(ct).ConfigureAwait(false))
            await using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = "SELECT json, saved_at FROM cache WHERE key = $key";
                cmd.Parameters.AddWithValue("$key", key);
                await using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
                if (!await reader.ReadAsync(ct).ConfigureAwait(false)) return null;
                json = reader.GetString(0);
                savedAt = new DateTimeOffset(reader.GetInt64(1), TimeSpan.Zero);
            }

            try
            {
                return new CacheEntry<T>(JsonSerializer.Deserialize(json, ApiClient.TypeInfo<T>())!, savedAt);
            }
            catch (JsonException ex)
            {
                // The DTO changed shape since this was written (app update): drop it, refetch.
                _log.LogWarning(ex, "Dropping unreadable cache entry {Key}", key);
                await RemoveAsync(key, ct).ConfigureAwait(false);
                return null;
            }
        }
        catch (SqliteException ex)
        {
            _log.LogWarning(ex, "Cache read failed for {Key}", key);
            return null;
        }
    }

    public async Task SetAsync<T>(string key, T value, CancellationToken ct = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(value, ApiClient.TypeInfo<T>());
            await using var db = await OpenAsync(ct).ConfigureAwait(false);
            await using var cmd = db.CreateCommand();
            cmd.CommandText = "INSERT INTO cache(key, json, saved_at) VALUES($key, $json, $at) " +
                              "ON CONFLICT(key) DO UPDATE SET json = excluded.json, saved_at = excluded.saved_at";
            cmd.Parameters.AddWithValue("$key", key);
            cmd.Parameters.AddWithValue("$json", json);
            cmd.Parameters.AddWithValue("$at", _clock.GetUtcNow().UtcTicks);
            await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }
        catch (SqliteException ex)
        {
            _log.LogWarning(ex, "Cache write failed for {Key}", key); // a cache write failing is not an app error
        }
    }

    public Task RemoveAsync(string key, CancellationToken ct = default) =>
        ExecuteAsync("DELETE FROM cache WHERE key = $key", ct, ("$key", key));

    public Task ClearAsync(CancellationToken ct = default) => ExecuteAsync("DELETE FROM cache", ct);

    public void Dispose()
    {
        _initGate.Dispose();
        SqliteConnection.ClearAllPools(); // release the file (tests delete it; sign-out may too)
    }

    private async Task ExecuteAsync(string sql, CancellationToken ct, params (string Name, object Value)[] args)
    {
        try
        {
            await using var db = await OpenAsync(ct).ConfigureAwait(false);
            await using var cmd = db.CreateCommand();
            cmd.CommandText = sql;
            foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value);
            await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
        }
        catch (SqliteException ex)
        {
            _log.LogWarning(ex, "Cache command failed: {Sql}", sql);
        }
    }

    private async Task<SqliteConnection> OpenAsync(CancellationToken ct)
    {
        var db = new SqliteConnection(_connectionString);
        await db.OpenAsync(ct).ConfigureAwait(false);
        if (_initialized) return db;

        await _initGate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            if (!_initialized)
            {
                await using var cmd = db.CreateCommand();
                cmd.CommandText = "PRAGMA journal_mode = WAL; " +
                                  "CREATE TABLE IF NOT EXISTS cache (key TEXT PRIMARY KEY, json TEXT NOT NULL, saved_at INTEGER NOT NULL)";
                await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
                _initialized = true;
            }
        }
        finally
        {
            _initGate.Release();
        }
        return db;
    }
}

namespace AppTemplate.Core.Links;

// Namespace is "Links", not "Navigation": MAUI pages already have a Navigation property (memory.md G1/G2).

/// <summary>A link the app knows how to open: a Shell route plus the values captured from the URL.</summary>
/// <param name="Route">Absolute Shell route, e.g. "//main/settings" or "//main/home/order-details".</param>
/// <param name="Parameters">Captured path values and query string. UNTRUSTED input: validate before use.</param>
public sealed record DeepLink(string Route, IReadOnlyDictionary<string, string> Parameters, bool RequiresSignIn, Uri Source);

/// <summary>
/// Turns URLs into <see cref="DeepLink"/>s. Two URL shapes reach the same table:
/// <code>
/// apptemplate://orders/42                      custom scheme (always works, no server setup)
/// https://example.com/app/orders/42            App Link / Universal Link (needs the domain verified, see docs)
/// </code>
/// Patterns use literal segments and <c>{name}</c> captures, matched case-insensitively. A route builder may return
/// null to reject a value (unknown section, malformed id). Pure logic: unit-tested.
/// </summary>
public sealed class DeepLinkRouter(string scheme, Uri? webBase = null)
{
    private readonly List<(string[] Segments, Func<IReadOnlyDictionary<string, string>, string?> Route, bool RequiresSignIn)> _maps = [];

    /// <param name="pattern">e.g. "orders/{id}" (no leading slash).</param>
    /// <param name="route">Builds the Shell route from the captured values; null = not a valid link.</param>
    public DeepLinkRouter Map(string pattern, Func<IReadOnlyDictionary<string, string>, string?> route, bool requiresSignIn = true)
    {
        _maps.Add((pattern.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries), route, requiresSignIn));
        return this;
    }

    public DeepLink? Match(Uri? uri)
    {
        var segments = Segments(uri);
        if (segments is null) return null;

        foreach (var (pattern, build, requiresSignIn) in _maps)
        {
            if (pattern.Length != segments.Length) continue;
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var ok = true;
            for (var i = 0; i < pattern.Length && ok; i++)
            {
                if (pattern[i].StartsWith('{') && pattern[i].EndsWith('}'))
                    values[pattern[i][1..^1]] = segments[i];
                else
                    ok = string.Equals(pattern[i], segments[i], StringComparison.OrdinalIgnoreCase);
            }
            if (!ok) continue;

            foreach (var (key, value) in Query(uri!))
                values.TryAdd(key, value); // path captures win over query values with the same name

            var route = build(values);
            return route is null ? null : new DeepLink(route, values, requiresSignIn, uri!);
        }
        return null;
    }

    private string[]? Segments(Uri? uri)
    {
        if (uri is null || !uri.IsAbsoluteUri) return null;

        string path;
        if (string.Equals(uri.Scheme, scheme, StringComparison.OrdinalIgnoreCase))
        {
            // apptemplate://orders/42 → host "orders" + path "/42"; apptemplate:///orders/42 → empty host.
            path = $"{uri.Host}/{uri.AbsolutePath}";
        }
        else if (webBase is not null
                 && uri.Scheme == Uri.UriSchemeHttps
                 && string.Equals(uri.Host, webBase.Host, StringComparison.OrdinalIgnoreCase)
                 && uri.AbsolutePath.StartsWith(webBase.AbsolutePath, StringComparison.OrdinalIgnoreCase))
        {
            path = uri.AbsolutePath[webBase.AbsolutePath.Length..];
        }
        else
        {
            return null; // someone else's link: never open it
        }

        return path.Split('/', StringSplitOptions.RemoveEmptyEntries).Select(Uri.UnescapeDataString).ToArray();
    }

    private static IEnumerable<(string Key, string Value)> Query(Uri uri)
    {
        foreach (var pair in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var i = pair.IndexOf('=');
            var key = Uri.UnescapeDataString(i < 0 ? pair : pair[..i]);
            var value = i < 0 ? "" : Uri.UnescapeDataString(pair[(i + 1)..].Replace('+', ' '));
            if (key.Length > 0) yield return (key, value);
        }
    }
}

/// <summary>
/// Holds the latest link until the app can open it. A link can arrive before the Shell exists (cold start), or while
/// signed out: it waits, survives the login, then opens. Only the newest link is kept.
/// </summary>
public sealed class DeepLinkInbox
{
    private readonly object _gate = new();
    private DeepLink? _pending;

    public bool HasPending { get { lock (_gate) return _pending is not null; } }

    public void Put(DeepLink link)
    {
        lock (_gate) _pending = link;
    }

    /// <summary>Returns (and removes) the pending link when it can be opened now, else null and keeps it.</summary>
    public DeepLink? TakeIfOpenable(bool appReady, bool signedIn)
    {
        lock (_gate)
        {
            if (_pending is null || !appReady || (_pending.RequiresSignIn && !signedIn)) return null;
            var link = _pending;
            _pending = null;
            return link;
        }
    }

    /// <summary>Drop a waiting link (sign-out: a link meant for one user must not open for the next).</summary>
    public void Clear()
    {
        lock (_gate) _pending = null;
    }
}

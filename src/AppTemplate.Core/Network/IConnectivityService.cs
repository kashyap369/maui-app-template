namespace AppTemplate.Core.Network;

// Folder/namespace is "Network", not "Connectivity": MAUI already has a Connectivity class (memory.md G1/G2).

/// <summary>
/// Is the device online? The app implements it over MAUI <c>Connectivity</c>; tests and the Gallery use
/// <see cref="FakeConnectivityService"/>. Facades check <see cref="IsOnline"/> before calling the API and
/// keep showing cached data while offline.
/// </summary>
public interface IConnectivityService
{
    bool IsOnline { get; }

    /// <summary>Raised when <see cref="IsOnline"/> flips. The argument is the new value. Raised on the UI thread in the app.</summary>
    event EventHandler<bool>? Changed;
}

/// <summary>Settable connectivity for tests (and for simulating offline in the app).</summary>
public sealed class FakeConnectivityService(bool isOnline = true) : IConnectivityService
{
    public bool IsOnline { get; private set; } = isOnline;

    public event EventHandler<bool>? Changed;

    public void Set(bool isOnline)
    {
        if (IsOnline == isOnline) return;
        IsOnline = isOnline;
        Changed?.Invoke(this, isOnline);
    }
}

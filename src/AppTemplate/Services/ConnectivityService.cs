using AppTemplate.Core.Network;
using Microsoft.Extensions.Logging;

namespace AppTemplate.Services;

/// <summary>
/// <see cref="IConnectivityService"/> over MAUI <see cref="IConnectivity"/>. "Online" means full internet access;
/// <c>ConstrainedInternet</c> (captive portal / hotel Wi-Fi login) counts as offline because API calls would fail.
/// <para>Android needs <c>ACCESS_NETWORK_STATE</c> (already in the template's AndroidManifest).</para>
/// </summary>
public sealed class ConnectivityService : IConnectivityService
{
    private readonly IConnectivity _connectivity;
    private readonly ILogger<ConnectivityService> _log;

    public ConnectivityService(IConnectivity connectivity, ILogger<ConnectivityService> log)
    {
        _connectivity = connectivity;
        _log = log;
        IsOnline = Evaluate(connectivity.NetworkAccess);
        _connectivity.ConnectivityChanged += OnChanged;
    }

    public bool IsOnline { get; private set; }

    public event EventHandler<bool>? Changed;

    private void OnChanged(object? sender, ConnectivityChangedEventArgs e)
    {
        var online = Evaluate(e.NetworkAccess);
        if (online == IsOnline) return;
        IsOnline = online;
        _log.LogInformation("Connectivity changed: {Access} (online: {Online})", e.NetworkAccess, online);

        // Platforms raise this on a background thread; facades update bindable state, so hop to the UI thread.
        MainThread.BeginInvokeOnMainThread(() => Changed?.Invoke(this, online));
    }

    private static bool Evaluate(NetworkAccess access) => access == NetworkAccess.Internet;
}

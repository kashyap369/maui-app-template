namespace AppTemplate.Core.Push;

/// <summary>
/// A received notification. <see cref="Data"/> is the provider's custom payload; by convention a <c>"link"</c> key carries a
/// deep link (<c>apptemplate://orders/42</c>) that is opened when the user taps the notification.
/// </summary>
public sealed record PushMessage(string? Title, string? Body, IReadOnlyDictionary<string, string> Data)
{
    public Uri? Link => Data.TryGetValue("link", out var s) && Uri.TryCreate(s, UriKind.Absolute, out var uri) ? uri : null;
}

/// <summary>
/// Push notifications, provider-neutral. <b>The template ships the design, not a provider</b>: implement this per app over
/// Firebase Cloud Messaging (Android + iOS via APNs) — e.g. <c>Plugin.Firebase.CloudMessaging</c> or <c>Shiny.Push</c> —
/// and change ONE registration in <c>MauiProgram</c>. Full flow and setup checklist: docs/architecture.md §6c.
/// </summary>
public interface IPushService
{
    /// <summary>False until a provider is plugged in (or on platforms without push, e.g. unpackaged Windows).</summary>
    bool IsSupported { get; }

    /// <summary>
    /// Asks the notification permission (Android 13+, iOS) and returns the device token to send to YOUR API
    /// (<c>POST devices</c>), or null when denied/unsupported. Call after sign-in, and again on every start (tokens rotate).
    /// </summary>
    Task<string?> RegisterAsync(CancellationToken ct = default);

    /// <summary>Stop receiving for this user (call on sign-out, then <c>DELETE devices/{token}</c> on your API).</summary>
    Task UnregisterAsync(CancellationToken ct = default);

    /// <summary>A notification arrived while the app is in the foreground (OS shows nothing by default).</summary>
    event EventHandler<PushMessage>? MessageReceived;

    /// <summary>The user tapped a notification. The app forwards <see cref="PushMessage.Link"/> to the deep-link handler.</summary>
    event EventHandler<PushMessage>? MessageTapped;
}

/// <summary>Default until a provider is added: unsupported, never raises events. Also the test double.</summary>
public sealed class NoPushService : IPushService
{
    public bool IsSupported => false;
    public Task<string?> RegisterAsync(CancellationToken ct = default) => Task.FromResult<string?>(null);
    public Task UnregisterAsync(CancellationToken ct = default) => Task.CompletedTask;

    public event EventHandler<PushMessage>? MessageReceived { add { } remove { } }

    public event EventHandler<PushMessage>? MessageTapped;

    /// <summary>Test/preview hook: behave as if the user tapped <paramref name="message"/>.</summary>
    public void SimulateTap(PushMessage message) => MessageTapped?.Invoke(this, message);
}

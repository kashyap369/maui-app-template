using System.Runtime.CompilerServices;
using AppTemplate.Animations;
using AppTemplate.Core.Network;
using AppTemplate.Services;
using Microsoft.Maui;

namespace AppTemplate.Tests;

internal static class TestSetup
{
#pragma warning disable CA2255 // a module initializer is exactly right for test-assembly setup
    /// <summary>Components are created without platform handlers here, so animations can't run: turn motion off
    /// (the same switch "Reduce motion" uses). Every animated path in the kit already honors it.</summary>
    [ModuleInitializer]
    internal static void Init() => Motion.IsEnabled = false;
#pragma warning restore CA2255
}

internal static class Ui
{
    /// <summary>All descendants of type T (components are tested through their visual tree, not their privates).</summary>
    public static List<T> Find<T>(IVisualTreeElement root) => root.GetVisualTreeDescendants().OfType<T>().ToList();

    /// <summary>What a tap does: runs the element's TapGestureRecognizer command.</summary>
    public static void Tap(View view) =>
        view.GestureRecognizers.OfType<TapGestureRecognizer>().First().Command!.Execute(null);
}

internal sealed class FakeNavigation : INavigationService
{
    public List<string> Visited { get; } = [];

    public Task GoToAsync(string route, IDictionary<string, object>? parameters = null) { Visited.Add(route); return Task.CompletedTask; }

    public Task GoToRootAsync(string route) { Visited.Add("//" + route); return Task.CompletedTask; }

    public Task GoBackAsync() { Visited.Add(".."); return Task.CompletedTask; }
}

internal sealed class FakeAreas : AppTemplate.Areas.IAreaNavigator
{
    public List<string> Calls { get; } = [];

    public Task EnterAsync() { Calls.Add("enter"); return Task.CompletedTask; }

    public Task ShowPublicAsync(string route) { Calls.Add("public:" + route); return Task.CompletedTask; }

    public Task SwitchAsync(string areaKey) { Calls.Add("switch:" + areaKey); return Task.CompletedTask; }

    public Task GoHomeAsync() { Calls.Add("home"); return Task.CompletedTask; }
}

internal sealed class FakeDialogs : IDialogService
{
    public List<string> Alerts { get; } = [];
    public bool ConfirmAnswer { get; set; } = true;

    public Task AlertAsync(string title, string message, string ok = "OK") { Alerts.Add(title); return Task.CompletedTask; }

    public Task<bool> ConfirmAsync(string title, string message, string accept = "Confirm", string cancel = "Cancel", bool destructive = false) =>
        Task.FromResult(ConfirmAnswer);

    public Task<string?> ActionSheetAsync(string title, string cancel, params string[] options) => Task.FromResult<string?>(null);
}

internal sealed class FakeToasts : IToastService
{
    public List<string> Shown { get; } = [];

    public Task ShowAsync(string message, bool longDuration = false) { Shown.Add(message); return Task.CompletedTask; }

    public Task ShowAsync(string message, Components.Tone tone, string? actionText = null, Action? action = null) { Shown.Add(message); return Task.CompletedTask; }
}

internal sealed class FakeConnectivity : IConnectivityService
{
    public bool IsOnline { get; private set; } = true;

    public event EventHandler<bool>? Changed;

    public void Set(bool online)
    {
        IsOnline = online;
        Changed?.Invoke(this, online);
    }
}

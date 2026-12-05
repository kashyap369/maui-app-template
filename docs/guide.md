# Guide: building an app with this template

A step-by-step path from `git clone` to a shipped feature. Every step uses code that exists in the template, so you
(or an AI assistant) can follow it literally. Read [overview.md](overview.md) first if you haven't.

---

## Step 0 — Prerequisites

- .NET 10 SDK + MAUI workload: `dotnet workload install maui`
- Windows: Visual Studio 2026 (or VS Code + C# Dev Kit + .NET MAUI extension). Android SDK/emulator via VS installer.
- iOS/Mac: a Mac with Xcode (build directly on the Mac, or pair Visual Studio on Windows to it).
- Details per platform: [platforms.md](platforms.md).

## Step 1 — Create your app from the template

```powershell
git clone <template repo url> ShopKit
cd ShopKit
Remove-Item .git -Recurse -Force        # start a fresh history for the new app
./scripts/new-app.ps1 -Name ShopKit -AppId com.acme.shopkit -DisplayName "Shop Kit"
git init; git add .; git commit -m "Start from AppTemplate"
dotnet build src/ShopKit/ShopKit.csproj -t:Run -f net10.0-windows10.0.19041.0
```

- `-Name` becomes the namespace, project and folder names. `-AppId` is the store identity — choose it carefully, it
  cannot change after publishing.
- First run: Login accepts any email (mock mode), password `wrong` shows the error state.

**Make the docs yours** (5 minutes, saves hours later): in `docs/overview.md` and `docs/goal.md`, add a section at the
top describing *this* app (what it does, users, main features), and start `docs/memory.md` with a first entry.
AI assistants read these before every task.

## Step 2 — Rebrand

Follow [design-system.md §6](design-system.md#6-rebranding-a-new-app-10-minutes): brand scale in `Palette.xaml`,
fonts, app icon + splash, then check the **Components** tab in light and dark.

## Step 3 — Connect your API

1. **Base URL** — `src/<App>/Config/AppEnvironment.cs`. Debug: your local API (`http://localhost:5000/api/`; the
   Android emulator uses `10.0.2.2`). Release: production HTTPS URL.
2. **Turn off mocks** when the endpoint exists: `UseMockApi = false` (Debug). You can keep fakes for features whose
   endpoints aren't ready — see the "per-feature mocks" tip below.
3. **Routes** — add every endpoint to `Core/Api/ApiEndpoints.cs`.
4. **Auth contract** — make `LoginRequest`, `AuthResponse`, `UserProfile` in `Core/Features/Auth/AuthModels.cs` match
   your API exactly (property names are camelCase JSON by default). Adjust `ApiEndpoints.Auth.*`.
5. **Errors** — return RFC 7807 `ProblemDetails` / `ValidationProblemDetails` from the API (ASP.NET Core does with
   `[ApiController]` + `AddProblemDetails()`). The app maps `errors` to fields automatically (`ApiError.For("email")`).
6. **HTTPS in development** — plain HTTP to localhost is allowed in Debug (Android network security config and iOS
   `NSAllowsLocalNetworking` are preconfigured for local hosts only). The ASP.NET dev certificate is not trusted by
   emulators, so use the API's HTTP port in development.

> **Per-feature mocks:** in `MauiProgram.AddCore`, the `if (settings.UseMockApi)` block chooses fake vs real
> repositories. While migrating, register real ones for finished endpoints and fakes for the rest.

## Step 4 — Plan the feature

Before code, answer (and write it in `docs/memory.md` if it's a decision):

| Question | Example: "Orders" |
|---|---|
| Screens? | Orders list (searchable), order details |
| Endpoints? | `GET orders?search=`, `GET orders/{id}` |
| Which state is shared (facade) vs page-only (ViewModel)? | List + search = facade (survives tab switches). Details = page-only. |
| New components needed? | None — `SearchField`, `StateView`, `ListItem`, `AppBadge`, `Card` already exist |
| Navigation? | New tab "Orders"; details pushed with an `id` parameter |

## Step 5 — Build the feature end to end (Orders)

> **Shortcut:** `./scripts/new-feature.ps1 -Name Orders -Item Order` writes steps 5.1–5.5 and 5.7 for you (models,
> repository + fake, facade, tests, page, ViewModel, routes, DI, JSON metadata, strings, deep link `<scheme>://orders`)
> and the result builds and runs. Add `-WhatIf` to preview. Then read the steps below to understand and extend what it
> generated: the real DTO, filters, the details page (5.6). The script inserts at the `[scaffold]` marker comments in
> `ApiEndpoints`, `AppJsonContext`, `Routes`, `Areas/AppAreas.cs`, `MauiProgram`, `DeepLinkService`; keep those lines.

### 5.1 Core: models — `src/<App>.Core/Features/Orders/OrdersModels.cs`

```csharp
namespace ShopKit.Core.Features.Orders;

public enum OrderStatus { Pending, Paid, Shipped, Cancelled }

public sealed record OrderSummary(string Id, string Number, string Customer, decimal Total, OrderStatus Status, DateTimeOffset CreatedAt);

public sealed record OrderDetails(string Id, string Number, string Customer, string Email, decimal Total,
    OrderStatus Status, DateTimeOffset CreatedAt, IReadOnlyList<OrderLine> Lines);

public sealed record OrderLine(string Product, int Quantity, decimal Price);
```

Register them for source-generated JSON in `Core/Api/AppJsonContext.cs` (required: there is no reflection
fallback, so a missing line throws `NotSupportedException` the first time that type is sent, received or cached):

```csharp
[JsonSerializable(typeof(List<OrderSummary>))]
[JsonSerializable(typeof(OrderDetails))]
```

And the routes in `ApiEndpoints`:

```csharp
public static class Orders
{
    public const string List = "orders";
    public static string ById(string id) => $"orders/{Uri.EscapeDataString(id)}";
}
```

### 5.2 Core: repository (real + fake) — `OrdersRepository.cs`

```csharp
using ShopKit.Core.Api;

namespace ShopKit.Core.Features.Orders;

public interface IOrdersRepository
{
    Task<ApiResult<List<OrderSummary>>> SearchAsync(string? query, CancellationToken ct = default);
    Task<ApiResult<OrderDetails>> GetAsync(string id, CancellationToken ct = default);
}

public sealed class OrdersRepository(IApiClient api) : IOrdersRepository
{
    public Task<ApiResult<List<OrderSummary>>> SearchAsync(string? query, CancellationToken ct = default) =>
        api.GetAsync<List<OrderSummary>>($"{ApiEndpoints.Orders.List}?search={Uri.EscapeDataString(query ?? "")}", ct);

    public Task<ApiResult<OrderDetails>> GetAsync(string id, CancellationToken ct = default) =>
        api.GetAsync<OrderDetails>(ApiEndpoints.Orders.ById(id), ct);
}

public sealed class FakeOrdersRepository : IOrdersRepository
{
    private static readonly List<OrderSummary> Data = Enumerable.Range(1, 40).Select(i => new OrderSummary(
        $"o{i}", $"#{1000 + i}", i % 3 == 0 ? "Priya Shah" : i % 2 == 0 ? "Jamie Fox" : "Acme Inc.",
        19.99m * i, (OrderStatus)(i % 4), DateTimeOffset.Now.AddHours(-i * 5))).ToList();

    public async Task<ApiResult<List<OrderSummary>>> SearchAsync(string? query, CancellationToken ct = default)
    {
        await Task.Delay(500, ct).ConfigureAwait(false);
        var hits = string.IsNullOrWhiteSpace(query) ? Data
            : Data.Where(o => o.Number.Contains(query, StringComparison.OrdinalIgnoreCase)
                           || o.Customer.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
        return ApiResult<List<OrderSummary>>.Ok(hits);
    }

    public async Task<ApiResult<OrderDetails>> GetAsync(string id, CancellationToken ct = default)
    {
        await Task.Delay(400, ct).ConfigureAwait(false);
        var o = Data.FirstOrDefault(x => x.Id == id);
        return o is null
            ? ApiResult<OrderDetails>.Fail(ApiErrorKind.NotFound, "Order not found.")
            : ApiResult<OrderDetails>.Ok(new OrderDetails(o.Id, o.Number, o.Customer, "customer@example.com", o.Total,
                o.Status, o.CreatedAt, [new("Starter plan", 1, o.Total)]));
    }
}
```

### 5.3 Core: facade (shared feature state) — `OrdersFacade.cs`

```csharp
using ShopKit.Core.Api;
using ShopKit.Core.Common;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ShopKit.Core.Features.Orders;

public sealed partial class OrdersFacade(IOrdersRepository repository) : ObservableObject
{
    private CancellationTokenSource? _cts;

    [ObservableProperty] public partial ScreenState State { get; private set; } = ScreenState.Idle;
    [ObservableProperty] public partial IReadOnlyList<OrderSummary> Items { get; private set; } = [];
    [ObservableProperty] public partial string? ErrorMessage { get; private set; }
    public string Query { get; private set; } = string.Empty;

    public async Task SearchAsync(string? query, bool force = false)
    {
        query ??= string.Empty;
        if (!force && query == Query && State == ScreenState.Content) return;   // nothing changed
        Query = query;

        _cts?.Cancel();                                   // newest search wins
        _cts = new CancellationTokenSource();
        var ct = _cts.Token;
        if (Items.Count == 0) State = ScreenState.Loading;

        var result = await repository.SearchAsync(query, ct);
        if (ct.IsCancellationRequested) return;

        if (result.IsSuccess)
        {
            Items = result.Data!;
            State = Items.Count == 0 ? ScreenState.Empty : ScreenState.Content;
        }
        else if (result.Error!.Kind != ApiErrorKind.Cancelled)
        {
            ErrorMessage = result.Error.Message;
            State = Items.Count == 0 ? ScreenState.Error : ScreenState.Content;
        }
    }

    // Page-only data: details are returned, not stored.
    public Task<ApiResult<OrderDetails>> GetDetailsAsync(string id, CancellationToken ct = default) =>
        repository.GetAsync(id, ct);

    public void Reset() { _cts?.Cancel(); Items = []; Query = string.Empty; State = ScreenState.Idle; }
}
```

### 5.4 Core: tests — `tests/<App>.Core.Tests/OrdersFacadeTests.cs`

```csharp
public class OrdersFacadeTests
{
    [Fact]
    public async Task Search_filters_and_sets_state()
    {
        var facade = new OrdersFacade(new FakeOrdersRepository());
        await facade.SearchAsync("Priya");
        Assert.Equal(ScreenState.Content, facade.State);
        Assert.All(facade.Items, o => Assert.Equal("Priya Shah", o.Customer));
    }

    [Fact]
    public async Task No_results_is_Empty()
    {
        var facade = new OrdersFacade(new FakeOrdersRepository());
        await facade.SearchAsync("zzz");
        Assert.Equal(ScreenState.Empty, facade.State);
    }
}
```

Run `dotnet test`. Logic is now proven before any UI exists.

### 5.5 App: list page — `src/<App>/Features/Orders/OrdersViewModel.cs`

```csharp
using ShopKit.Common;
using ShopKit.Core.Features.Orders;
using ShopKit.Services;
using CommunityToolkit.Mvvm.Input;

namespace ShopKit.Features.Orders;

public sealed partial class OrdersViewModel(OrdersFacade orders, INavigationService navigation) : ViewModelBase
{
    public OrdersFacade Orders { get; } = orders;     // XAML binds Orders.State, Orders.Items

    public override Task OnAppearingAsync() => Orders.SearchAsync(Orders.Query);

    [RelayCommand]
    private Task SearchAsync(string? text) => Orders.SearchAsync(text);

    [RelayCommand]
    private Task RetryAsync() => Orders.SearchAsync(Orders.Query, force: true);

    [RelayCommand]
    private Task OpenAsync(OrderSummary order) =>
        navigation.GoToAsync(Routes.OrderDetails, new Dictionary<string, object> { ["id"] = order.Id });
}
```

`OrdersPage.xaml` — note `IsScrollable="False"`: the `CollectionView` scrolls and virtualizes itself.

```xml
<common:BasePage x:Class="ShopKit.Features.Orders.OrdersPage"
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    xmlns:common="clr-namespace:ShopKit.Common"
    xmlns:ui="http://schemas.shopkit.app/ui"
    xmlns:core="clr-namespace:ShopKit.Core.Features.Orders;assembly=ShopKit.Core"
    xmlns:vm="clr-namespace:ShopKit.Features.Orders"
    x:DataType="vm:OrdersViewModel">

    <ui:ScreenLayout Title="Orders" IsScrollable="False">
        <Grid RowDefinitions="Auto,*" RowSpacing="{StaticResource Space4}">
            <ui:SearchField Placeholder="Search orders or customers" SearchCommand="{Binding SearchCommand}" />

            <ui:StateView Grid.Row="1" State="{Binding Orders.State}" ErrorMessage="{Binding Orders.ErrorMessage}"
                          RetryCommand="{Binding RetryCommand}"
                          EmptyTitle="No orders found" EmptyMessage="Try a different search.">
                <CollectionView ItemsSource="{Binding Orders.Items}" ItemSizingStrategy="MeasureFirstItem">
                    <CollectionView.ItemTemplate>
                        <DataTemplate x:DataType="core:OrderSummary">
                            <ui:ListItem Title="{Binding Number}" Subtitle="{Binding Customer}"
                                         TrailingText="{Binding Total, StringFormat='{0:C}'}"
                                         Icon="{x:Static ui:Icons.Receipt}" ShowChevron="True"
                                         Command="{Binding OpenCommand, Source={RelativeSource AncestorType={x:Type vm:OrdersViewModel}}, x:DataType=vm:OrdersViewModel}"
                                         CommandParameter="{Binding .}" />
                        </DataTemplate>
                    </CollectionView.ItemTemplate>
                </CollectionView>
            </ui:StateView>
        </Grid>
    </ui:ScreenLayout>
</common:BasePage>
```

`OrdersPage.xaml.cs`:

```csharp
public partial class OrdersPage : BasePage
{
    public OrdersPage(OrdersViewModel viewModel) { InitializeComponent(); BindingContext = viewModel; }
}
```

### 5.6 App: details page (receives a parameter)

`OrderDetailsViewModel.cs` — implements `IQueryAttributable`; Shell calls it before the page appears.

```csharp
public sealed partial class OrderDetailsViewModel(OrdersFacade orders, IToastService toast) : ViewModelBase, IQueryAttributable
{
    private string? _id;

    [ObservableProperty] public partial ScreenState State { get; private set; } = ScreenState.Loading;
    [ObservableProperty] public partial OrderDetails? Order { get; private set; }
    [ObservableProperty] public partial string? ErrorMessage { get; private set; }

    public void ApplyQueryAttributes(IDictionary<string, object> query) => _id = query["id"] as string;

    public override async Task OnAppearingAsync()
    {
        if (_id is null || Order?.Id == _id) return;
        State = ScreenState.Loading;
        var result = await orders.GetDetailsAsync(_id);
        Order = result.Data;
        ErrorMessage = result.Error?.Message;
        State = result.IsSuccess ? ScreenState.Content : ScreenState.Error;
    }

    [RelayCommand]
    private Task RetryAsync() { Order = null; return OnAppearingAsync(); }

    [RelayCommand]
    private Task ContactAsync() => toast.ShowAsync($"Email {Order?.Email}");
}
```

`OrderDetailsPage.xaml` — back button + sticky footer action:

```xml
<ui:ScreenLayout Title="{Binding Order.Number}" ShowBack="True">
    <ui:StateView State="{Binding State}" ErrorMessage="{Binding ErrorMessage}" RetryCommand="{Binding RetryCommand}">
        <VerticalStackLayout Spacing="{StaticResource Space4}">
            <ui:Card>
                <VerticalStackLayout Spacing="{StaticResource Space2}">
                    <Label Style="{StaticResource TextCaption}" Text="Customer" />
                    <Label Style="{StaticResource TextBodyStrong}" Text="{Binding Order.Customer}" />
                    <Label Style="{StaticResource TextTitle2}" Text="{Binding Order.Total, StringFormat='{0:C}'}" />
                </VerticalStackLayout>
            </ui:Card>
        </VerticalStackLayout>
    </ui:StateView>
    <ui:ScreenLayout.Footer>
        <ui:AppButton Text="Contact customer" Icon="{x:Static ui:Icons.Mail}" Command="{Binding ContactCommand}" />
    </ui:ScreenLayout.Footer>
</ui:ScreenLayout>
```

### 5.7 Wire it up

`Routes.cs`:

```csharp
public const string Orders = "orders";
public const string OrderDetails = "order-details";
```

`Areas/AppAreas.cs` is the app's map ([roles-and-areas.md](roles-and-areas.md)). A new **tab** is a menu page of
the Member area; the details page is a **pushed** route with its access rule:

```csharp
public static AreaDefinition Member => new(MemberKey, Strings.Area_Member, Icons.House, Access.SignedIn, AreaNavigation.Tabs,
[
    new(Routes.Home, Strings.Tab_Home, Icons.House, typeof(Features.Home.HomePage)),
    new(Routes.Orders, "Orders", Icons.Receipt, typeof(Features.Orders.OrdersPage)),       // new tab
    ...
])
{
    Routes =
    [
        new(Routes.OrderDetails, typeof(Features.Orders.OrderDetailsPage), Access.SignedIn),  // pushed page
        ...
    ],
};
```

Only staff should see Orders? Put the page in a role area (e.g. `Manager`) instead, or give it a permission as the
last argument (`Permissions.OrdersView`). The menu row and the route guard then follow that rule.

`MauiProgram.cs`:

```csharp
// AddCore
services.AddSingleton<IOrdersRepository>(sp => settings.UseMockApi
    ? new FakeOrdersRepository()
    : new OrdersRepository(sp.GetRequiredService<IApiClient>()));
services.AddSingleton<OrdersFacade>();

// AddFeatures
services.AddTransient<OrdersPage>().AddTransient<OrdersViewModel>();
services.AddTransient<OrderDetailsPage>().AddTransient<OrderDetailsViewModel>();
```

`App.xaml.cs` — reset per-user data on sign-out: inject `OrdersFacade orders` and call `orders.Reset();` next to
`home.Reset();`.

### 5.8 Verify

1. `dotnet test` → green. 2. Build Windows + Android → 0 warnings. 3. Run: search, open, back, pull to refresh,
airplane mode (error state + retry), light/dark. 4. Add a `docs/memory.md` entry.

That is the whole loop: **Core (models → repository → facade → tests) → App (ViewModel → page → wiring)**.

## Step 6 — Add a new component

Example: a `PriceTag` molecule (icon + formatted amount + optional strike-through old price).

> **Shortcut:** `./scripts/new-component.ps1 -Level Molecule -Category Data -Name PriceTag [-Xaml]` creates the file(s)
> with the BindableProperty pattern and the customization contract (`Tone`, `Size`, `CornerRadius`, `AccentColor`,
> `ContentColor`), registers a new category in `XmlnsDefinitions.cs`, adds a starter Gallery section and prints the
> catalog row. It refuses names that clash with MAUI types or existing components. Then do steps 2–4 below on it.

1. Level? Composes atoms (`AppIcon` + labels) → **molecule**, category **Cards** or **Data** (new folder → add to
   `XmlnsDefinitions.cs`).
2. Create `Components/Molecules/Data/PriceTag.xaml` + `.xaml.cs` following
   [atomic-design.md §4](atomic-design.md#4-how-to-build-a-component): bindable `Amount` (decimal), `OldAmount`
   (decimal?), `Currency` (string); push into labels in `propertyChanged`; colors via tokens.
3. Give it the standard customization properties (`Size`, `AccentColor`…) and add it to `GalleryMoleculesPage.xaml`:
   plain, discounted, large amount, custom color, dark theme.
4. Use it: `<ui:PriceTag Amount="{Binding Total}" />`.

## Step 7 — Forms & validation pattern

```csharp
[ObservableProperty] public partial string Email { get; set; } = "";
[ObservableProperty] public partial string? EmailError { get; set; }
partial void OnEmailChanged(string value) => EmailError = null;   // forgive on edit

[RelayCommand]
private async Task SaveAsync()
{
    EmailError = Validate.First(Validate.Required(Email, "Email"), Validate.Email(Email));   // client rules
    if (!Validate.AllValid(EmailError)) return;

    var error = await profile.SaveAsync(Email);
    if (error is null) { await toast.ShowAsync("Saved"); return; }
    EmailError = error.For("email");                                // server rules (ProblemDetails)
    FormError = EmailError is null ? error.Message : null;          // everything else
}
```

```xml
<ui:InlineAlert Tone="Danger" Message="{Binding FormError}" />
<ui:FormField Title="Email" Text="{Binding Email}" Error="{Binding EmailError}" Keyboard="Email" />
<ui:AppButton Text="Save" Command="{Binding SaveCommand}" IsLoading="{Binding IsBusy}" />
```

Validate on submit, clear on edit. Add new rules to `Core/Validation/Validate.cs` with tests.

## Step 8 — Recipes

| Need | How |
|---|---|
| Bottom sheet (filters, actions) | Wrap the page in a `Grid`, add `<ui:BottomSheet IsOpen="{Binding IsFilterOpen}" Title="Filters">` as the last child |
| Onboarding | `AuthLayout`-free page with `<ui:OnboardingCarousel Slides="{Binding Slides}" FinishCommand="…" />` |
| Sign up | `<ui:RegisterForm …/>` inside `AuthLayout`; validate in the ViewModel like Step 7 |
| One-off brand color | `ButtonColor`, `AccentColor`, `CardColor`… on the instance; for app-wide changes edit the tokens |
| Confirm before delete | `if (await dialogs.ConfirmAsync("Delete order?", "This cannot be undone.", "Delete")) …` |
| Quick feedback | `await toast.ShowAsync("Saved");` |
| Pull to refresh | `ScreenLayout RefreshCommand="{Binding RefreshCommand}" IsRefreshing="{Binding IsRefreshing}"` — set `IsRefreshing = false` in a `finally` |
| Sticky bottom button | `<ui:ScreenLayout.Footer>` |
| Open a URL / dial / email | Inject `ILauncherService`: `await launcher.OpenUrlAsync(uri)` (in-app browser), `ComposeEmailAsync`, `DialAsync` |
| Photo from camera / library | Inject `IMediaService`: `var r = await media.PickPhotoAsync();` then `if (r.Outcome == MediaOutcome.Picked) Upload(r.Media!.FullPath)`. See `SettingsViewModel.ChangePhotoAsync` for the denied → "Open Settings" flow |
| Share | Inject `IShareService`: `await share.ShareTextAsync(text, title, link)` |
| Deep link to a page | One `.Map("orders/{id}", p => …)` line in `DeepLinkService.CreateRouter`; test with `adb shell am start -a android.intent.action.VIEW -d "<scheme>://orders/42"` (architecture.md §6d) |
| Push notifications | Implement `IPushService` over Firebase and swap the `NoPushService` registration; put a deep link in `data.link` (architecture.md §6c) |
| Offline reads for a feature | Copy `CachedHomeRepository` (new key + DTO), register it around your repository in `MauiProgram.AddCore` (state-management.md §9) |
| Remote image | `<Image Source="{Binding PhotoUrl}" Aspect="AspectFill" />` (cached by default) or `AppAvatar Source` |
| Wide screens (tablet/desktop) | `ScreenLayout` already centers at `ContentMaxWidth` (840); list + detail → `TabletSplitLayout` with `MaxContentWidth="0"`; `OnIdiom` for different column counts |
| Platform-specific value | `{OnPlatform Android=16, iOS=20, Default=18}` in XAML; `DeviceInfo.Platform` in C# |
| Platform-specific native tweak | Handler mapper (see `BorderlessHandlers.cs`) — filter on your own subclass |
| Debug-only UI | `#if DEBUG` in C#; e.g. register the Gallery tab only in Debug |
| Translated text in XAML | `xmlns:res="clr-namespace:<App>.Core.Resources;assembly=<App>.Core"` then `Text="{x:Static res:Strings.Orders_Title}"`. Add the key to `Strings.resx` **and** every `Strings.<code>.resx` (a test fails otherwise) |
| Translated text in C# | `Strings.Orders_Empty`; with values `string.Format(Strings.Orders_Count, n)`. Validation: pass the translated field name, `Validate.Required(Name, Strings.Orders_Name)` |
| Add a language | Copy `Strings.hi.resx` to `Strings.<code>.resx`, translate every value (keep `{0}` placeholders), add `new("<code>", "<native name>")` to `Languages.Supported`. It appears in Settings → Language |
| Track an event | Add a name to `AnalyticsEvents`, then `analytics.Track(AnalyticsEvents.OrderPlaced, new Dictionary<string, string> { ["items"] = "3" })`. Screens are tracked by `BasePage` |
| Status bar color | CommunityToolkit `StatusBarBehavior` on the page |
| Haptics | `HapticFeedback.Default.Perform(HapticFeedbackType.Click)` on important taps |

## Step 9 — Working with an AI assistant

The docs are written so an assistant can follow them. Effective prompts reference them:

- *"Read CLAUDE.md and docs/memory.md. Then build an Orders feature following docs/guide.md step 5: list with search
  and a details page. Endpoints: GET orders?search=, GET orders/{id}. Response shapes: …"*
- *"Create a `QuantityStepper` molecule per docs/atomic-design.md §4. Properties: Value (two-way int), Min, Max,
  Step. Add a Gallery section."*
- *"Our API returns `{ token, refreshToken, user: { id, name, email } }` from POST /auth/sign-in. Update the auth
  models, endpoints and fake repository; keep tests passing."*
- *"Review the Orders feature against docs/rules.md and docs/performance.md; list violations."*

Always end a session with: *"Add a docs/memory.md session entry."*

## Step 10 — Release checklist

- [ ] `AppEnvironment` Release URL is production HTTPS; `UseMockApi = false`.
- [ ] Gallery tab removed or Debug-only. Demo features removed.
- [ ] App icon, splash, display name, `ApplicationId`, version (`ApplicationDisplayVersion` / `ApplicationVersion`) set.
- [ ] Every page checked in light and dark, small phone and tablet/desktop width, large font size.
- [ ] Airplane-mode pass: every data screen shows the error state with Retry, nothing crashes.
- [ ] Release build on a real device per platform; startup and list scrolling feel instant.
- [ ] Crash reporting service wired (replace/extend `CrashLogger`).
- [ ] Store specifics in [platforms.md](platforms.md) (signing, permissions text, privacy manifest).

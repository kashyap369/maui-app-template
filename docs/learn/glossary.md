# Glossary

Terms used across the docs and code, in plain words. "→" points to where it is explained or used.

| Term | Meaning |
|---|---|
| **.NET MAUI** | Microsoft's framework for native apps on Android, iOS, macOS and Windows from one C# project. |
| **Target framework (TFM)** | What a build is for: `net10.0-android`, `net10.0-ios`, `net10.0-windows10.0.19041.0`… Chosen with `dotnet build -f`. → [03](03-how-the-app-runs.md) |
| **XAML** | XML that describes objects (pages, layouts, controls). Compiled to C#. → [01](01-xaml-for-web-developers.md) |
| **Code-behind** | The `.xaml.cs` partial class next to a XAML file. Here: only sets the `BindingContext`. |
| **Markup extension** | `{…}` in XAML: `{Binding}`, `{StaticResource}`, `{DynamicResource}`, `{x:Static}`. |
| **Handler** | The bridge that turns a MAUI control into the platform's native control. → [03 §4](03-how-the-app-runs.md) |
| **Layout** (MAUI) | A container that sizes and places children: `Grid`, `VerticalStackLayout`, `FlexLayout`. |
| **Layout** (template) | A screen skeleton component: `ScreenLayout`, `AuthLayout`. |
| **Shell** | MAUI's navigation container: tabs, routes, back stack. One per **area**, built by `AreaShell` |
| **Area** | One kind of user's part of the app: a master layout (sidebar or tabs) + its pages + who may enter. → `Areas/AppAreas.cs`, [roles-and-areas.md](../roles-and-areas.md) |
| **Route guard** | The check before every navigation: guests → login, wrong role → Forbidden. → `AreaShell.OnNavigating` |
| **Route** | A name for a page (`settings`, `learn-todo`); `//main/home` is absolute. → `Routes.cs` |
| **MVVM** | Model–View–ViewModel: View (XAML) binds to a ViewModel (state + commands) which uses the Model (Core). → [02](02-mvvm-and-binding.md) |
| **ViewModel** | A C# class holding one page's state and commands. Transient. |
| **BindingContext** | The object a page's bindings read from (its ViewModel). |
| **Data binding** | A live link between a control property and a ViewModel property. |
| **Compiled binding** | Binding checked at build time thanks to `x:DataType`. Faster, typo-safe. |
| **INotifyPropertyChanged** | The .NET interface that announces "property X changed"; bindings listen to it. |
| **`[ObservableProperty]` / `[RelayCommand]`** | CommunityToolkit.Mvvm source generators that write the property / command boilerplate. |
| **Command** | An `ICommand` bound to a button: runs an action, can disable itself (`CanExecute`). |
| **Facade** | A Core singleton holding a feature's shared state and orchestration (`HomeFacade`, `TodoFacade`). → [state-management.md](../state-management.md) |
| **Repository** | One method per API endpoint; real (HTTP) or fake. → [architecture.md](../architecture.md) |
| **Decorator** | A class that wraps another with the same interface to add behaviour (`CachedHomeRepository`). → [04 §3](04-principles.md) |
| **DTO** | A `record` mirroring the API's JSON (`*Models.cs`). |
| **`ApiResult<T>`** | Success-or-error result of every API call; no exceptions for HTTP failures. |
| **`ScreenState`** | Loading / Content / Empty / Error — one value per screen instead of several booleans. |
| **Dependency injection (DI)** | Classes receive what they need through their constructor; `MauiProgram.cs` registers everything. |
| **Singleton / Transient** | One instance for the app / a new instance each time. Facades are singletons; pages and ViewModels transient. |
| **Composition root** | The one place where implementations are chosen: `MauiProgram.cs`. |
| **Core** | `AppTemplate.Core`: plain .NET, no UI, shared by all platforms, unit-tested. |
| **Atomic Design** | Atoms → molecules → organisms → layouts → pages. → [atomic-design.md](../atomic-design.md) |
| **CDD** | Component-Driven Development: build and verify components first, assemble screens from them. → [04 §1](04-principles.md) |
| **Component** | A reusable UI piece with bindable properties (`AppButton`, `FormField`, `LoginForm`). |
| **`BindableProperty`** | A property a component exposes to XAML and bindings (its "props"). |
| **Customization contract** | The shared names every component uses: `Tone`, `Size`, `CornerRadius`, `…Color`. |
| **Gallery** | The in-app "Storybook": every component in every state (Components tab). |
| **Design token** | A named design value: `Primary`, `Space4`, `RadiusMd`. → [design-system.md](../design-system.md) |
| **Static / Dynamic resource** | Read once / follow changes (theme switch). Colors are dynamic, sizes static. |
| **Theme** | A set of semantic color tokens (Light, Dark) swapped at runtime by `ThemeService`. |
| **Visual state** | A style variation for a state (pressed, disabled, focused) — like CSS `:hover`. |
| **Lifecycle** | When an app/page starts, goes to background, resumes or is killed. → [03 §5](03-how-the-app-runs.md) |
| **Safe area** | Screen parts covered by notches, rounded corners, gesture bars. |
| **Preferences / SecureStorage** | Device key/value storage: plain / encrypted. |
| **Cache store** | `ICacheStore`: saved read models (SQLite) so data shows offline and after restart. |
| **Deep link** | A URL (`apptemplate://settings`) that opens a page in the app. → [architecture.md §6d](../architecture.md) |
| **Push notification** | A message sent by your backend through FCM/APNs to the device. → [architecture.md §6c](../architecture.md) |
| **FCM / APNs** | Firebase Cloud Messaging (Google) / Apple Push Notification service. |
| **RTL** | Right-to-left languages (Urdu, Arabic): the layout mirrors. |
| **Hot Reload** | Change XAML or C# while debugging and see it without restarting. |
| **Emulator / Simulator** | A virtual Android device / a virtual iPhone (Mac only). |
| **AOT / trimming** | Release optimisations that compile ahead of time and remove unused code; why the template avoids reflection. |

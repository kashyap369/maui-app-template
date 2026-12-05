# 01 — XAML for web & backend developers

If you have written HTML and CSS (even a little), you already know most of the ideas. The differences are what will
trip you up, so this chapter is about both.

## 1. The big picture: same ideas, different machine

| On the web | In this template (.NET MAUI) | Where to look |
|---|---|---|
| HTML (`.html`, Razor `.cshtml`) | **XAML** (`.xaml`) — XML that describes objects | `Features/Auth/LoginPage.xaml` |
| The browser renders HTML into a DOM | MAUI turns each XAML element into a **native control** (Android `View`, iOS `UIView`, WinUI control) | chapter 3 |
| CSS rules | **Styles** (`<Style TargetType="Label">`) in a `ResourceDictionary` | `Resources/Styles/Styles.xaml` |
| CSS custom properties (`--primary`) | **Resources / design tokens** (`{StaticResource Space4}`, `{DynamicResource Primary}`) | `Resources/Styles/Tokens/` |
| JavaScript / page script | **C#**: a ViewModel (state + commands), rarely code-behind | chapter 2 |
| React/Vue/Angular component | **Component** = a `ContentView` (or a subclass of a control) with **bindable properties** | `Components/` |
| Component props | `BindableProperty` | `Components/Molecules/Feedback/InlineAlert.cs` |
| Storybook | **Gallery** pages (Components tab in the app) | `Features/Gallery/` |
| Router (`/orders/42`) | **Shell** routes (`//main/home`, `order-details?id=42`) | `Areas/AppAreas.cs`, `Routes.cs` |
| Layout per role + `[Authorize]` | An **area** (one Shell, sidebar or tabs) + `Access` rules | [roles-and-areas.md](../roles-and-areas.md) |
| `fetch` / `HttpClient` | `IApiClient` (wraps `HttpClient`) | `AppTemplate.Core/Api/ApiClient.cs` |
| `localStorage` | `Preferences` | `Services/ThemeService.cs` |
| Secure cookie / token storage | `SecureStorage` (Keychain / Keystore / DPAPI) | `Services/SecureTokenStore.cs` |
| `div` | `ContentView`, `Border`, `Grid` | |
| `p`, `span`, `h1` | `Label` (with a text style) | |
| `img` | `Image` | |
| `input`, `textarea`, `select` | `Entry`, `Editor`, `Picker` (here: `AppEntry`, `AppTextArea`, `AppPicker`) | |
| `button` | `Button` (here: `AppButton`, `IconButton`) | |
| `ul` + `li` | `CollectionView` (virtualized) or `BindableLayout` (small lists) | `Features/Home/HomePage.xaml` |
| Flexbox (column / row) | `VerticalStackLayout` / `HorizontalStackLayout` / `FlexLayout` | |
| CSS Grid | `Grid` with `RowDefinitions` / `ColumnDefinitions` | |
| `overflow: auto` | `ScrollView` (nothing scrolls unless you add one) | `Layouts/ScreenLayout` does it for you |
| `:hover`, `:disabled` | **Visual states** in a style | `Styles.xaml` (`VisualStateManager`) |
| Media queries | `OnIdiom` / `OnPlatform` / size-changed logic | |

**The biggest difference:** there is no browser and no DOM. A XAML `Button` becomes a real `android.widget.Button`
on Android and a `UIButton` on iOS. That is why the app feels native — and why some CSS habits (cascading styles,
percent widths, everything scrolls) do not exist.

## 2. XAML is just C# object construction

This is the single most useful idea. XAML is **not** a templating language. Every element creates an object and every
attribute sets a property. These two are the same thing:

```xml
<Label Text="Welcome back" FontSize="28" HorizontalOptions="Center" />
```

```csharp
new Label { Text = "Welcome back", FontSize = 28, HorizontalOptions = LayoutOptions.Center };
```

Nesting = setting the content/children property:

```xml
<VerticalStackLayout Spacing="16">
    <Label Text="Email" />
    <Entry Placeholder="you@example.com" />
</VerticalStackLayout>
```

```csharp
new VerticalStackLayout { Spacing = 16, Children = { new Label { Text = "Email" }, new Entry { Placeholder = "you@example.com" } } };
```

At build time XAML is compiled to C# (XamlC), so a typo in an element or property name is a **build error**, not a
runtime surprise. Several components in this template are written directly in C# (e.g. `InlineAlert.cs`) — same result.

## 3. Anatomy of a page file

Here is the real login page (`Features/Auth/LoginPage.xaml`), shortened:

```xml
<common:BasePage                                                  ① the root object: this page IS a BasePage
    x:Class="AppTemplate.Features.Auth.LoginPage"                  ② links to LoginPage.xaml.cs (a partial class)
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"          ③ default namespace: Label, Grid, Button…
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"         ④ XAML language keywords (x:Class, x:Static…)
    xmlns:common="clr-namespace:AppTemplate.Common"                ⑤ like a C# `using`, with a prefix
    xmlns:res="clr-namespace:AppTemplate.Core.Resources;assembly=AppTemplate.Core"
    xmlns:ui="http://schemas.apptemplate.app/ui"                   ⑥ the whole UI kit under one prefix
    xmlns:vm="clr-namespace:AppTemplate.Features.Auth"
    x:DataType="vm:LoginViewModel">                                ⑦ compiled bindings: this page binds to LoginViewModel

    <ui:AuthLayout Title="{x:Static res:Strings.Login_Title}">     ⑧ a layout (the screen skeleton) + translated text
        <ui:LoginForm
            Email="{Binding Email}"                                ⑨ data binding to the ViewModel (chapter 2)
            SubmitCommand="{Binding LoginCommand}" />              ⑩ the button runs a command, not an event handler
    </ui:AuthLayout>
</common:BasePage>
```

- **`xmlns` lines are imports.** `ui:` points at all components through one `XmlnsDefinition` (`Components/XmlnsDefinitions.cs`),
  so a page never cares which folder a component lives in.
- **`x:Class` + `.xaml.cs`** = the "code-behind", a partial class compiled together with the XAML. In this template it
  only receives the ViewModel from dependency injection and sets `BindingContext` — nothing else:
  ```csharp
  public LoginPage(LoginViewModel viewModel) { InitializeComponent(); BindingContext = viewModel; }
  ```
- **Curly braces are markup extensions** — small instructions evaluated when the object is built:

| Extension | Meaning | Web analogy |
|---|---|---|
| `{Binding Email}` | Read (and maybe write) `Email` on the `BindingContext` | `v-model` / `[(ngModel)]` |
| `{StaticResource Space4}` | Look up a resource once | `var(--space-4)` that never changes |
| `{DynamicResource Primary}` | Look up a resource and **follow changes** (theme switch) | `var(--primary)` |
| `{x:Static ui:Icons.Bell}` | Read a C# static field/property | importing a constant |

## 4. Layout: how things get their size and position

There is no box model cascade and no percentages. Each layout measures its children and arranges them.

| Need | XAML | CSS equivalent |
|---|---|---|
| Stack top to bottom with gaps | `<VerticalStackLayout Spacing="16">` | `display:flex; flex-direction:column; gap:16px` |
| Row of items | `<HorizontalStackLayout Spacing="8">` | `flex-direction:row; gap:8px` |
| Rows/columns with fixed, auto and "the rest" | `<Grid RowDefinitions="Auto,*" ColumnDefinitions="Auto,*,Auto">` | `grid-template-rows: auto 1fr` |
| Two columns 1:2 | `ColumnDefinitions="*,2*"` | `grid-template-columns: 1fr 2fr` |
| Place a child | `<Label Grid.Row="1" Grid.Column="2" />` | `grid-row / grid-column` |
| Align inside its slot | `HorizontalOptions="Center"`, `VerticalOptions="End"`, `Fill` | `justify-self / align-self` |
| Outer / inner space | `Margin="16,8"`, `Padding="16"` (left,top,right,bottom or h,v) | `margin`, `padding` |
| Scroll | wrap in `<ScrollView>` | `overflow:auto` |
| Long list | `<CollectionView ItemsSource="{Binding Orders}">` (only visible rows exist) | virtual list |

Units are **device-independent** (1 unit ≈ 1/160 inch): 16 looks the same physical size on a cheap phone and a 4K
monitor. Use the **spacing tokens** (`Space2`, `Space4`, `Space6` …) instead of raw numbers — see chapter 4.

Rules of thumb that save hours:

- `*` (star) means "share the remaining space"; `Auto` means "as big as the content".
- A `VerticalStackLayout` gives children infinite height — a `CollectionView` inside one cannot virtualize.
  Put lists in a `Grid` row with `*`.
- Nothing scrolls by default. `ScreenLayout` (this template's page skeleton) already contains the `ScrollView`.

## 5. Styles and resources (the CSS part)

A style is a reusable bag of property values for one control type:

```xml
<!-- Resources/Styles/Styles.xaml -->
<Style x:Key="TextBodyStrong" TargetType="Label" BasedOn="{StaticResource TextBody}">
    <Setter Property="FontFamily" Value="{StaticResource FontSemibold}" />
</Style>
```

```xml
<Label Style="{StaticResource TextBodyStrong}" Text="Alex Morgan" />
```

| CSS | XAML |
|---|---|
| `.text-body-strong { … }` + `class="…"` | `<Style x:Key="TextBodyStrong">` + `Style="{StaticResource TextBodyStrong}"` |
| `label { … }` (element selector) | **implicit style**: a `Style` with `TargetType` and **no** `x:Key` — applies to every `Label` |
| Class inheritance via composition | `BasedOn="{StaticResource TextBody}"` |
| Stylesheet file | `ResourceDictionary` file (merged in `App.xaml`) |
| `:root { --primary: … }` | a resource: `<Color x:Key="Brand500">#6366F1</Color>` |

Differences that matter:

- **No cascade.** A style applies to the control it is set on (or by type), not to descendants' text. Set styles explicitly.
- **One style per element.** No `class="a b c"`. Compose with `BasedOn`.
- **Specificity is simple:** a value set directly on the element beats the style — **except** visual-state values
  (pressed/disabled), which beat local values (memory.md G11 explains the consequence for `AppButton`).
- **Static vs Dynamic:** `StaticResource` is resolved once (fast). `DynamicResource` keeps listening — used for
  **colors**, because the theme can change while the app runs. Sizes and spacing are static.

In this template **pages almost never style anything**: components already use the right styles and tokens. A page
only arranges components. That is what makes every screen consistent.

## 6. Text, translations and icons

- Visible text in pages comes from `Strings.resx` through `{x:Static res:Strings.Login_Title}` (chapter 4 and
  [architecture.md §6b](../architecture.md)). Never hard-code user-facing English in a page.
- Icons are a font (Lucide). `<ui:AppIcon Glyph="{x:Static ui:Icons.Bell}" />` draws the bell glyph; it recolors like
  text and stays sharp at any size.

## 7. Traps for web developers

| You might expect… | But in MAUI… |
|---|---|
| The page scrolls when content is long | Only inside a `ScrollView` (use `ScreenLayout`) |
| `width: 50%` | Use `Grid` columns `*,*` or `FlexLayout.Basis="50%"` |
| Styles cascade to children | They don't; set them on each element (components do it for you) |
| `div`s are free | Every element is a native object: deep nesting costs memory and layout time ([performance.md](../performance.md)) |
| The keyboard never covers inputs | On phones it does; `AuthLayout` handles it (memory.md G14) |
| One screen size | Phones have notches and gesture bars ("safe areas"), tablets and desktops are wide |
| Hover exists | Not on touch devices; design for tap, minimum 44×44 touch targets |
| `console.log` in the browser | `ILogger` → debugger output; `adb logcat` on Android ([platforms.md](../platforms.md)) |
| Instant reload | **XAML Hot Reload** and **.NET Hot Reload** work while debugging in Visual Studio / VS Code |

## 8. Try it

1. Open `Features/Settings/SettingsPage.xaml`. Identify: the layout, a `Grid` with `ColumnDefinitions`, a static
   resource, a dynamic resource, a binding, a command, and a translated string.
2. Open `Components/Molecules/Feedback/InlineAlert.cs`. It builds the same kind of tree in C#. Find where it uses
   `SetDynamicResource` — that is the C# form of `{DynamicResource}`.
3. In `HomePage.xaml`, change `Spacing="{StaticResource Space6}"` to `Space2`, run, and see the gaps shrink.

Next: [02 — MVVM and data binding](02-mvvm-and-binding.md).

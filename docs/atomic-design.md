# Atomic Design & Component-Driven Development

How to decide what a component is, how to build one, and what already exists.

## 1. The decision test

Ask top to bottom; the first "yes" wins.

| Question | Answer |
|---|---|
| Does it need a service, the API, navigation or feature data? | **Not a shared component** → it belongs in `Features/` |
| Is it one indivisible element (button, input, icon, badge, avatar, divider, surface)? | **Atom** |
| Does it combine 2–3 atoms into one small unit with one job (label+input+error)? | **Molecule** |
| Is it a self-contained section that composes molecules (form, header, list with states)? | **Organism** |
| Does it arrange regions of a whole screen (header, body, footer, scroll)? | **Layout** |
| Does it bind to a ViewModel and represent a route? | **Page** |

Tie-breakers:

- **Atoms only take primitive inputs** (text, numbers, bools, enums, glyphs, commands). A property of type `View` = not an atom.
- **When unsure between two levels, pick the smaller one.** Composing up later is cheap; splitting a giant organism is not.
- **Don't atomize up front.** Build the page; the second time you copy a piece of UI, extract it.
- **Category = purpose, level = composition depth.** `Forms` exists at molecule and organism level; that's fine.

## 2. Variants, not copies

Different *looks* of the same element are **variants (properties)**, not new components.

```xml
<!-- ✅ one atom, many variants -->
<ui:AppButton Text="Save" />
<ui:AppButton Text="Cancel" Variant="Outline" />
<ui:AppButton Text="Delete" Variant="Danger" Size="Sm" Icon="{x:Static ui:Icons.Trash2}" />

<!-- ❌ never -->
<ui:SaveButton /> <ui:CancelButton /> <ui:PrimaryLargeButton />
```

- **Look** = `Variant`. **Size** = `Size`. They are independent axes — combine freely.
- A **thin semantic wrapper** is allowed only when the same opinionated combination repeats in 3+ places
  (e.g. `GoogleSignInButton` = AppButton + Google icon + fixed text). It composes `AppButton`; it never copies its markup.
- A one-off look = set properties on the instance in the page, not a new component.

## 3. Inputs: three separate concerns

```
AppEntry        atom      the control: frame, icons, focus/invalid STATE
FormField       molecule  label + AppEntry + error/hint MESSAGE
Validate.*      Core      the RULE (returns a message or null)
```

Flow: ViewModel runs `Validate` → sets `EmailError` → `FormField.Error` shows the message and sets
`AppEntry.IsInvalid`. The atom never knows the rule; the rule never knows the UI.
`PasswordField` is its own molecule because it adds behavior (eye toggle) — `AppEntry` stays simple.

## 4. How to build a component

### Folder, namespace, file

```
Components/<Level>/<Category>/<Name>.xaml + <Name>.xaml.cs   ← has visual structure
Components/<Level>/<Category>/<Name>.cs                      ← subclasses ONE control (Border, Label, Button…)
```

Namespace = folder (`AppTemplate.Components.Molecules.Forms`). New category folder → add one line to
`Components/XmlnsDefinitions.cs` so `xmlns:ui` finds it. Class names must be unique across the whole kit.

### The BindableProperty pattern (use it for every input)

```csharp
public partial class StatCard : Card
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(StatCard), string.Empty,
        propertyChanged: (b, _, n) => ((StatCard)b).TitleLabel.Text = (string)n);   // push into the child

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
}
```

Rules:

1. **Push values into children in `propertyChanged`.** No `{Binding}` inside components and **never set
   `BindingContext` inside a component** — that would break the consumer's bindings and costs binding overhead.
2. Values the component edits (text, selection) are **two-way**: `BindingMode.TwoWay` and write back with
   `Text = e.NewTextValue`.
3. Actions go out as `ICommand` properties (+ an optional `CommandParameter`) and/or C# events.
4. Colors: `SetDynamicResource(Property, "SemanticToken")` or `{DynamicResource}` in XAML. Never hex.
5. Sizes and spacing: tokens (`{StaticResource Space4}`, `Tokens.Double("RadiusLg")`).
6. Accessibility: interactive elements ≥ 44pt; icon-only controls need a `Description`; decorative icons stay hidden
   (`AppIcon` does this by default); put a semantic description on the **native** control (see `AppEntry.Description`).
7. Animations: use `AnimationExtensions` + `Motion` tokens; stop endless animations on `Unloaded`.
8. Follow the customization contract (§5): `Tone`, `Size`, `CornerRadius`, `…Color` overrides via `SetColor`.
9. Add it to its level's **Gallery** page (`Features/Gallery/Gallery{Atoms|Molecules|Organisms}Page.xaml`) in every variant and state.

### XAML component skeleton

```xml
<ContentView x:Class="AppTemplate.Components.Molecules.Cards.PriceTag"
             xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:ui="http://schemas.apptemplate.app/ui">
    <HorizontalStackLayout Spacing="6">
        <ui:AppIcon Glyph="{x:Static ui:Icons.Tag}" IconSize="16" TextColor="{DynamicResource TextSecondary}" />
        <Label x:Name="AmountLabel" Style="{StaticResource TextBodyStrong}" />
    </HorizontalStackLayout>
</ContentView>
```

## 5. Customization contract (every component follows it)

Global look → **tokens** (`Palette.xaml`, `Themes/*.xaml`, `Tokens.xaml`, `Styles.xaml`). Change once, every screen follows.
One instance → **properties**, with the same names everywhere:

| Axis | Property | Values | Example |
|---|---|---|---|
| Semantic color | `Tone` | `Neutral` · `Primary` · `Success` · `Warning` · `Danger` · `Info` | `<ui:AppBadge Tone="Success" />` |
| Filled vs tinted | `IsSolid` | `False` (soft tint) · `True` (solid) | `<ui:IconTile IsSolid="True" />` |
| Look | `Variant` | per component (buttons: Primary · Secondary · Outline · Ghost · Danger) | `<ui:AppButton Variant="Outline" />` |
| Size | `Size` | `Sm` · `Md` · `Lg` (one shared `ControlSize` scale) | `<ui:AppAvatar Size="Lg" />` |
| Exact size | `IconSize`, `AvatarSize`, `TileSize`, `RingSize`, `BarHeight`, `StarSize`, `BoxSize`, `MinHeight` | points; `0`/default = follow `Size` | `<ui:ProgressRing RingSize="96" />` |
| Shape | `CornerRadius`, `Shape` (`Rounded` · `Circle`) | points / enum | `<ui:AppButton CornerRadius="999" />` |
| Custom colors | `AccentColor` (main/fill/active), `ContentColor` (text/icon on it), `ButtonColor`, `TextColor`, `BorderColor`, `FieldColor`, `CardColor`, `TrackColor`, `SelectedColor`, `IconColor`, `ValueColor`, `TitleColor` | any color or `{DynamicResource Token}`; unset = theme token | `<ui:AppButton ButtonColor="#F97316" />` |

Rules behind it:

- **Unset means "use the token"**, so an override never breaks dark mode for instances that don't set it.
- Set only a fill (`ButtonColor`, `AccentColor` on solid parts) and the component picks a **readable** text color
  automatically (`AppButton.ReadableOn`). Pressed/hover/disabled shades are derived from your color.
- Prefer `Tone` over raw colors (it adapts to light/dark). Use raw colors for brand moments (a promo card, a category color).
- Want a change everywhere? Don't repeat a raw color on 20 instances: change the token, or add a semantic token.
- Native properties still work: `Padding`, `Margin`, `WidthRequest`, `HorizontalOptions`, Label `TextColor`/`FontSize`…
- In C#, components apply overrides with `this.SetColor(Property, customColor, "TokenKey")` (`Components/Foundation.cs`).
  Use the same helper in every new component.

## 6. Component catalog

All components are used through `xmlns:ui="http://schemas.apptemplate.app/ui"`.
Glyphs: `{x:Static ui:Icons.<Name>}` (browse names at lucide.dev, kebab-case → PascalCase).
Every component below appears in the in-app Gallery (Components tab).

### Atoms (26)

| Component | Category | Key properties | Customization |
|---|---|---|---|
| `AppButton` | Buttons | `Text`, `Variant`, `Icon`, `IsLoading`, `Command`, `CommandParameter`, `Clicked` | `Size`, `ButtonColor`, `TextColor`, `BorderColor`, `CornerRadius` |
| `IconButton` | Buttons | `Icon`, `Variant` (Ghost·Soft·Filled·Outline), `Description` (required), `Command` | `Size`, `IconSize`, `AccentColor`, `ContentColor`, `MirrorInRtl` (directional glyphs flip in RTL automatically) |
| `AppIcon` | Iconography | `Glyph`, `IconSize` | `TextColor`, `MirrorInRtl` (null = auto: chevrons/arrows flip in RTL, see `IconMirroring`) |
| `IconTile` | Iconography | `Icon` | `Tone`, `IsSolid`, `Size`/`TileSize`, `IconSize`, `Shape`, `AccentColor`, `ContentColor` |
| `Icons` | Iconography | `Icons.House`, `Icons.Search`, … (2,300+) | generated — do not edit |
| `AppText` | Typography | `Text`, `Variant` (Display·Title1-3·Body·BodyStrong·Secondary·Label·Caption·Overline·Link·Error) | `Tone`, any Label property |
| `AppLink` | Typography | `Text`, `Command`, `CommandParameter`, `Clicked` | `IsUnderlined`, `TextColor`, `FontSize` |
| `AppEntry` | Inputs | `Text` (two-way), `Placeholder`, `LeadingIcon`, `TrailingIcon` (+Command/Tapped), `IsPassword`, `Keyboard`, `ReturnType`, `ReturnCommand`, `MaxLength`, `IsReadOnly`, `IsInvalid`, `Description` | `Size`, `CornerRadius`, `FieldColor`, `BorderColor`, `AccentColor` (focus) |
| `AppTextArea` | Inputs | `Text` (two-way), `Placeholder`, `IsInvalid`, `MaxLength`, `Description` | `MinHeight`, `CornerRadius`, `FieldColor`, `BorderColor`, `AccentColor` |
| `AppPicker` | Inputs | `ItemsSource`, `SelectedItem`/`SelectedIndex` (two-way), `Placeholder`, `ItemDisplayBinding`, `LeadingIcon`, `IsInvalid` | `Size`, `CornerRadius`, `FieldColor`, `BorderColor`, `AccentColor` |
| `AppDatePicker` | Inputs | `Date` (two-way), `MinimumDate`, `MaximumDate`, `Format` | same frame properties as AppPicker |
| `AppTimePicker` | Inputs | `Time` (two-way), `Format` | same frame properties as AppPicker |
| `AppCheckBox` | Inputs | `Text`, `IsChecked` (two-way), `Command`, `IsInvalid` | `AccentColor`, `TextColor`, `FontSize` |
| `OtpInput` | Inputs | `Code` (two-way), `Length` (6), `CompletedCommand`, `IsInvalid` (shakes), `IsPassword` | `BoxSize`, `CornerRadius`, `AccentColor` |
| `RatingStars` | Inputs | `Rating` (two-way), `MaxRating`, `IsReadOnly`, `RatingChangedCommand` | `StarSize`, `Spacing`, `AccentColor`, `EmptyColor` |
| `AppBadge` | Badges | `Text`, `Icon` | `Tone`, `IsSolid`, `Size`, `AccentColor`, `ContentColor` |
| `AppChip` | Badges | `Text`, `Icon`, `IsSelected` (two-way), `IsToggle`, `Command`, `Tapped` | `Size`, `AccentColor` |
| `CountBadge` | Badges | `Count`, `Max` (99 → "99+"), `IsDot`, `ShowZero` | `Tone`, `Size`, `AccentColor` |
| `AppAvatar` | Avatars | `Name`, `Source`, `Initials` | `Size`/`AvatarSize`, `Shape`, `AccentColor`, `ContentColor`, `ShowRing` |
| `Card` | Surfaces | content, `Command`, `CommandParameter`, `IsElevated` | `Tone` (tinted), `CardColor`, `BorderColor`, `HasBorder`, `CornerRadius`, `Padding` |
| `Skeleton` | Feedback | `WidthRequest`, `HeightRequest` | `Radius` |
| `AppDivider` | Feedback | — | `Color`, `Margin` |
| `AppSpinner` | Feedback | `IsRunning` | `Size`, `AccentColor` |
| `AppProgressBar` | Feedback | `Progress` (0..1, animated) | `Tone`, `AccentColor`, `TrackColor`, `BarHeight`, `IsAnimated` |
| `ProgressRing` | Feedback | `Progress`, `LabelText`, `ShowLabel` | `RingSize`, `Thickness`, `Tone`, `AccentColor`, `TrackColor` |
| `AppImage` | Media | `Source`, `Aspect` | `CornerRadius`, `Shape`, `PlaceholderIcon`, `PlaceholderColor`, size via Width/HeightRequest |
| `AppLottie` | Media | `File` (e.g. `Lottie/empty.json`), `RepeatCount` | size via Width/HeightRequest |

**Styled native controls (atoms as styles)** — already on-brand via implicit styles in `Styles.xaml`: `Label`,
`Button`, `Entry`, `Editor`, `SearchBar`, `Picker`, `DatePicker`, `TimePicker`, `CheckBox`, `RadioButton`, `Switch`,
`Slider`, `ProgressBar`, `ActivityIndicator`, `RefreshView`, `BoxView`.

**Text styles**: `TextDisplay`, `TextTitle1`, `TextTitle2`, `TextTitle3`, `TextBody`, `TextBodyStrong`,
`TextSecondary`, `TextLabel`, `TextCaption`, `TextOverline`, `TextLink`, `TextError` → `Style="{StaticResource TextTitle2}"` (or `AppText`).

### Molecules (30)

| Component | Category | Key properties | Customization |
|---|---|---|---|
| `FormField` | Forms | `Title`, `IsRequired`, `Text` (two-way), `Placeholder`, `LeadingIcon`, `Keyboard`, `ReturnType`, `ReturnCommand`, `MaxLength`, `Error`, `Hint`, `Completed` | `Size`, `CornerRadius`, `FieldColor`, `BorderColor`, `AccentColor` |
| `PasswordField` | Forms | `Title`, `Text` (two-way), `Placeholder`, `Error`, `Hint`, `ReturnType`, `ReturnCommand` (eye toggle built in) | same as FormField |
| `SearchField` | Forms | `Text` (two-way), `Placeholder`, `SearchCommand`, `DebounceMilliseconds` (300) | — |
| `SelectField` | Forms | `Title`, `ItemsSource`, `SelectedItem`/`SelectedIndex` (two-way), `Placeholder`, `ItemDisplayBinding`, `LeadingIcon`, `Error`, `Hint` | inner `Picker` (AppPicker) |
| `DateField` | Forms | `Title`, `Date` (two-way), `MinimumDate`, `MaximumDate`, `Format`, `Error`, `Hint` | inner `Picker` (AppDatePicker) |
| `TextAreaField` | Forms | `Title`, `Text` (two-way), `Placeholder`, `MaxLength` (shows counter), `MinHeight`, `Error`, `Hint` | inner `Area` (AppTextArea) |
| `RadioGroup` | Forms | `Title`, `ItemsSource`, `SelectedIndex` (two-way), `SelectionChangedCommand`, `Error` | `Orientation`, `AccentColor` |
| `ChipGroup` | Forms | `ItemsSource`, `SelectionMode` (None·Single·Multiple), `SelectedItem` / `SelectedItems` (two-way), `SelectionChangedCommand` | `IsScrollable` (row) vs wrap, `Size`, `AccentColor`, `Spacing` |
| `QuantityStepper` | Forms | `Value` (two-way), `Minimum`, `Maximum`, `Step`, `ValueChangedCommand` | `Size`, `AccentColor`, `ValueFormat` |
| `StatCard` | Cards | `Title`, `Value`, `Icon`, `Trend`, `TrendDirection` (Neutral·Up·Down) | `IconTone`, `IconColor`, `ValueColor` + all Card props |
| `ChartCard` | Cards | `Title`, `Subtitle`, `Value`, `Kind` (Line·Bar·Donut), `Points` (`ChartPoint(Label, Value, Color?)`), `CenterText` (donut) | `SeriesTone`, `AccentColor`, `ChartHeight`, `ShowLabels` (axis labels / donut legend), `ShowGrid`, `ValueFormat` + all Card props. Drawn with Microsoft.Maui.Graphics, redraws on theme change |
| `MediaCard` | Cards | `ImageSource`, `Title`, `Subtitle`, `Meta`, `BadgeText`, `Command`, `CommandParameter` | `Orientation`, `ImageSize`, `BadgeTone`, `MetaColor` + all Card props |
| `ActionTile` | Cards | `Icon`, `Title`, `Command` | `IconTone`, `AccentColor`, `IsSolid` + all Card props |
| `ListItem` | Lists | `Title`, `Subtitle`, `Icon`, `AvatarName`, `AvatarSource`, `TrailingText`, `ShowChevron`, `Command`, `CommandParameter` | `IconTone`, `IconColor`, `TitleColor` |
| `SwitchRow` | Lists | `Title`, `Subtitle`, `Icon`, `IsToggled` (two-way), `ToggledCommand` | `IconTone`, `IconColor`, `AccentColor` |
| `SectionHeader` | Lists | `Title`, `Subtitle`, `ActionText`, `ActionCommand` | `IsCompact`, `TitleColor`, `ActionColor` |
| `KeyValueRow` | Data | `Key`, `Value`, `Icon` | `IsEmphasized`, `ValueTone`, `ValueColor` |
| `AvatarGroup` | Data | `Names`, `MaxVisible` (+N bubble) | `Size`, `Overlap` |
| `LabeledProgress` | Data | `Title`, `Progress`, `ValueText` (default %) | `Tone`, `AccentColor`, `BarHeight` |
| `TimelineItem` | Data | `Title`, `Subtitle`, `Time`, `Icon` (bigger marker), `State` (Done·Current·Pending), `IsFirst`, `IsLast` | `Tone`, `AccentColor`, `TrackColor` |
| `Timeline` | Data | `ItemsSource` (`TimelineStep` records); trims the first/last connector | `Tone`, `AccentColor`, `TrackColor` |
| `EmptyState` | Feedback | `Title`, `Message`, `Icon`, `AnimationFile`, `ActionText`, `ActionCommand` | — |
| `InlineAlert` | Feedback | `Tone`, `Title`, `Message` (hides itself when empty), `ActionText` + `ActionCommand`, `IsDismissible`, `IsDismissed` (two-way), `DismissCommand` | `IsSolid`, `Icon`, `AccentColor`, `CornerRadius` |
| `OfflineBanner` | Feedback | `IsOffline` (shows only while true); InlineAlert preset: Warning, wifi-off, default text | all InlineAlert props |
| `Banner` | Feedback | full-width announcement; InlineAlert preset: Primary, solid, square corners, dismissible | all InlineAlert props |
| `SegmentedControl` | Navigation | `ItemsSource`, `SelectedIndex` (two-way), `SelectionChangedCommand` | `Size`, `AccentColor`, `SelectedColor`, `TrackColor` |
| `TabStrip` | Navigation | `ItemsSource`, `SelectedIndex` (two-way, animated underline), `SelectionChangedCommand` | `AccentColor`, `IndicatorHeight`, `FontSize` |
| `CalendarStrip` | Navigation | `SelectedDate` (two-way), `MarkedDates` (dots), `DayCount` (7 fills the width, more scrolls), `StartDate`, `ShowHeader` (month + prev/next), `SelectionChangedCommand`; culture-aware names | `Size`, `AccentColor` |
| `ChatBubble` | Messaging | `Text`, `Time`, `IsOutgoing`, `Status` (None·Sending·Sent·Delivered·Read), `Author` (group chats); tail corner follows the side, also in RTL | `AccentColor`, `ContentColor`, `CornerRadius`, `MaxWidthRatio` |
| `MessageComposer` | Messaging | `Text` (two-way), `Placeholder`, `SendCommand` (trimmed text; clears after), `IsSending`, `ShowAttach` + `AttachCommand`, `ClearOnSend` | `Size`, `AccentColor`, `FieldColor`, `SendIcon` |

### Organisms (14)

| Component | Category | Key properties | Notes / customization |
|---|---|---|---|
| `AppHeader` | Navigation | `Title`, `Subtitle`, `IsLargeTitle`, `ShowBack`, `BackIcon`, `BackDescription`, `BackCommand`, `TrailingIcon`, `TrailingDescription`, `TrailingCommand` | Rendered by `ScreenLayout` (menu icon on phone sidebar pages). |
| `SideNav` | Navigation | `Title`, `Subtitle`, `Items`, `FooterItems` (`SideNavItem(Key, Title, Icon)`), `SelectedKey`, `ItemCommand`, `ItemSelected` event · custom: `NavColor`, `SelectedColor`, `SelectedTextColor`, `NavWidth` | An area's sidebar; `AreaShell` gives it to `ScreenLayout.Sidebar` ([roles-and-areas.md](roles-and-areas.md)). |
| `LoginForm` | Forms | `Email`, `Password` (two-way), `EmailError`, `PasswordError`, `FormError`, `IsBusy`, `SubmitText`, `SubmitCommand`, `ForgotPasswordCommand` | Shakes on a new `FormError`. Texts for translation: `EmailLabel`, `PasswordLabel`, `ForgotPasswordText` (English defaults). |
| `RegisterForm` | Forms | `FullName`, `Email`, `Password`, `ConfirmPassword`, `AcceptTerms` (two-way) + one `…Error` each, `FormError`, `IsBusy`, `SubmitCommand`, `TermsCommand` | `SubmitText`, `TermsText`, `ShowConfirmPassword`, `ShowTerms`, `ButtonColor` |
| `StateView` | DataDisplay | `State` (`ScreenState`), content, `LoadingView`, `Empty*`, `ErrorTitle`, `ErrorMessage`, `RetryCommand` | Loading/content/empty/error, cross-faded, lazy. |
| `ListSection` | DataDisplay | `Title`, `ActionText`, `ActionCommand`, content (rows), `FooterText` | `IsCompactHeader`, `CardColor`, `CornerRadius`, `ContentPadding` |
| `FilterBar` | DataDisplay | `SearchText` (two-way), `SearchCommand`, `Filters`, `SelectedFilter` (two-way), `FilterChangedCommand` | `ShowSearch`, `Placeholder`, `AccentColor`, `ChipSize` |
| `BottomSheet` | Overlays | `IsOpen` (two-way), `Title`, content, `ClosedCommand` | `SheetColor`, `CornerRadius`, `MaxHeightRatio`, `ShowHandle`, `ShowClose`, `CloseOnScrimTap`. Place as the last child of a page-filling `Grid`. |
| `ConfirmSheet` | Overlays | `Title`, `Message`, `AcceptText`, `CancelText` (empty = alert), `IsDestructive`, `AcceptCommand`, `CancelCommand`, `ShowAsync()` → bool | `Icon`, `Tone` + BottomSheet props. `IDialogService.AlertAsync/ConfirmAsync` use it on ScreenLayout / AuthLayout pages. |
| `ActionSheet` | Overlays | `Title`, `Items` (`ActionSheetItem(Text, Icon?, IsDestructive)`), `ItemSelectedCommand` (Text), `CancelText`, `ShowAsync()` → string? | `AccentColor` + BottomSheet props. `IDialogService.ActionSheetAsync` uses it. |
| `ToastHost` | Overlays | `ShowAsync(message, tone, actionText, action, duration)` | `MaxVisible` (3). Created by ScreenLayout / AuthLayout on first use; `IToastService` shows toasts in it (same look on every platform). |
| `ProfileHeader` | Sections | `Name`, `Subtitle`, `AvatarSource`, `BadgeText`, `ActionText`, `ActionCommand`, `Stats` (`ProfileStat(Value, Label)`) | `AvatarSize`, `AvatarColor`, `BadgeTone`, `ActionVariant` |
| `ImageCarousel` | Sections | `ItemsSource` (`CarouselSlide(Image, Title?, Caption?)`, file names / URLs, or ImageSources), `Position` (two-way), `ItemTappedCommand` | `ImageHeight`, `CornerRadius`, `Aspect`, `ShowIndicators`, `IsLooping`, `AutoPlaySeconds` (paused with reduce-motion), `PeekInset`, `AccentColor` |
| `SearchResultsList` | DataDisplay | `ItemsSource`, `ItemTemplate`, `State`, `SearchText` / `SelectedFilter` (two-way), `SearchCommand`, `Filters`, `LoadMoreCommand` + `IsLoadingMore` (paging), `RetryCommand`, `Header` | `ShowSearch`, `ItemSpacing`, `RemainingItemsThreshold`, `AccentColor`, `EmptyTitle`, `EmptyMessage`, `ErrorMessage`. Scrolls itself: use `ScreenLayout IsScrollable="False"`. |
| `OnboardingCarousel` | Sections | `Slides` (`OnboardingSlide(Title, Message, Icon?, AnimationFile?, Tone)`), `FinishCommand`, `SkipCommand` | `NextText`, `FinishText`, `SkipText`, `ShowSkip`, `ButtonColor`, `IllustrationSize` |

### Layouts

| Layout | Key properties | Use for |
|---|---|---|
| `ScreenLayout` | `Title`, `Subtitle`, `ShowBack`, `TrailingIcon`, `TrailingDescription`, `TrailingCommand`, content, `Footer`, `IsScrollable`, `RefreshCommand`, `IsRefreshing` (two-way), `ContentPadding`, `MaxContentWidth` (token `ContentMaxWidth` = 840, 0 = full width) | Every normal screen. Centered at most 840 wide on desktop / tablet. `IsScrollable="False"` when the content is a `CollectionView`. `Footer` = sticky bottom action. |
| `AuthLayout` | `Title`, `Subtitle`, `LogoIcon`, content, `Footer` | Sign-in, sign-up, forgot password, onboarding steps. Centered, max 420 wide, scrolls above the keyboard. |
| `TabletSplitLayout` | `List`, `Detail`, `DetailPlaceholder`, `IsDetailOpen` (two-way), `IsSplit` (reported back), `SplitBreakpoint` (720), `ListWidth` (360), `ShowDivider`, `DividerColor` | List + detail: side by side on wide screens, one pane at a time on phones. Use inside `ScreenLayout IsScrollable="False" MaxContentWidth="0"`. |

Both `ScreenLayout` and `AuthLayout` are **overlay hosts** (`IOverlayHost`): `IToastService` and `IDialogService` show
`ToastHost` / `ConfirmSheet` / `ActionSheet` in them, so pages place nothing. Pages without one fall back to native UI.

### Motion helpers

| Helper | Use |
|---|---|
| `FadeInBehavior` (`Delay`, `Duration`, `Offset`) | Entrance animation from XAML, first appearance only. Stagger lists with `Delay`. |
| `PressFeedbackBehavior` (`Scale`) | Press-down scale for native Buttons (AppButton/IconButton include it). |
| `view.FadeInUpAsync()`, `FadeInAsync`, `FadeOutAsync`, `PopInAsync`, `ShakeAsync`, `PulseAsync`, `PressAsync`/`ReleaseAsync`, `StartBreathing`/`StopBreathing` | Code-behind or component animations. All respect `Motion.IsEnabled`. |

## 7. Which components build which screens

| Screen | Built from |
|---|---|
| Sign in / sign up / OTP verification | `AuthLayout` + `LoginForm` / `RegisterForm` / `OtpInput` |
| Onboarding | `OnboardingCarousel` |
| Dashboard | `ScreenLayout` + `StatCard` grid + `ActionTile` row + `ListSection` + `StateView` |
| List + search + filters | `ScreenLayout IsScrollable="False"` + `FilterBar` + `StateView` + `CollectionView` of `ListItem` / `MediaCard` |
| Details | `ScreenLayout ShowBack` + `AppImage` + `KeyValueRow`s + `Footer` button |
| Form / checkout | `FormField`, `SelectField`, `DateField`, `TextAreaField`, `RadioGroup`, `QuantityStepper`, `KeyValueRow` totals |
| Profile / settings | `ProfileHeader` + `ListSection` of `ListItem` / `SwitchRow` |
| Filters / pickers / confirmations | `BottomSheet` |

Phase 5 added: `Banner`, `Timeline`, `CalendarStrip`, `ChatBubble` + `MessageComposer`, `ChartCard`, `ConfirmSheet`,
`ActionSheet`, `ToastHost`, `ImageCarousel`, `SearchResultsList`, `TabletSplitLayout`.

## 8. Gallery = our Storybook

The Components tab (`Features/Gallery/`) is the visual catalog: a hub page plus one page per level
(`GalleryTokensPage`, `GalleryAtomsPage`, `GalleryMoleculesPage`, `GalleryOrganismsPage`). It shows every token,
component, variant, customization and animation, in **light and dark** (switch in Settings) on **every platform**.

- A component is not done until it appears on its level's Gallery page, including its customization options.
- Keep the Gallery tab during development. Before release, remove it (or show it only `#if DEBUG`) together with the
  four `gallery-*` routes in `Areas/AppAreas.cs` (Member area).

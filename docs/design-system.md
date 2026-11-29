# Design system

Tokens, themes, typography, icons and motion — and how to rebrand an app in minutes.

## 1. Three levels of tokens

```
Level 1  PRIMITIVES   Resources/Styles/Tokens/Palette.xaml     Brand600 = #4F46E5, Neutral900 = #0F172A …
             │ (referenced only by themes)
Level 2  SEMANTIC     Resources/Styles/Themes/LightTheme.xaml  Primary = Brand600, Surface = White …
                      Resources/Styles/Themes/DarkTheme.xaml   Primary = Brand400, Surface = Neutral900 …
             │ (referenced by everything else)
Level 3  STYLES       Resources/Styles/Styles.xaml             Button/Label/Entry styles, text roles, button variants
         COMPONENTS   Components/**                            SetDynamicResource("Surface") …
```

**Components and pages use only semantic tokens.** `Primary`, never `Brand600`, never `#4F46E5`. That single rule is
what makes dark mode and rebranding free.

Non-color tokens (spacing, radius, type scale, sizes) live in `Tokens/Tokens.xaml`. They don't change per theme.

| In XAML | Theme-dependent (colors) | Fixed (sizes, fonts, spacing) |
|---|---|---|
| Use | `{DynamicResource Primary}` | `{StaticResource Space4}` |
| In C# | `view.SetDynamicResource(Label.TextColorProperty, "Primary")` | `Tokens.Double("RadiusLg", 16)` |

> **Per-instance customization** (one button orange, one card tinted) is done with component properties —
> `Tone`, `Size`, `CornerRadius`, `…Color` — described in [atomic-design.md §5](atomic-design.md#5-customization-contract-every-component-follows-it).
> This page is about the **global** look.

## 2. Semantic color tokens

Both theme files define exactly these keys (add a key to **both** or neither):

| Group | Tokens | Use for |
|---|---|---|
| Surfaces | `Background`, `Surface`, `SurfaceMuted`, `SurfaceInverse`, `Overlay` | page, cards/inputs, subtle fills, inverted blocks, scrims |
| Borders | `Border`, `BorderStrong`, `Focus` | hairlines, input borders, focus ring |
| Text | `TextPrimary`, `TextSecondary`, `TextMuted`, `TextInverse` | body, secondary, placeholders/disabled, on dark/inverse |
| Brand | `Primary`, `PrimaryPressed`, `OnPrimary`, `PrimarySoft`, `OnPrimarySoft` | main actions, pressed, text on primary, tinted backgrounds |
| Status | `Success`/`SuccessSoft`, `Warning`/`WarningSoft`, `Danger`/`DangerPressed`/`DangerSoft`, `Info`/`InfoSoft` | strong = text/icon, Soft = tinted background |
| Misc | `Skeleton`, `ShadowColor` | loading placeholders, shadows |

Pairing rule: put `OnX` text on `X` backgrounds and strong status colors on their `Soft` backgrounds. Those pairs are
chosen to meet WCAG AA contrast in both themes. **Enforced:** `tests/AppTemplate.Tests/TokenContrastTests.cs` checks every
text/background pair the kit uses (4.5:1 text, 3:1 large text and non-text UI such as input borders) in Light and
Dark from the real token files; CI fails on a regression. New pair in a component → add it to that test.

## 3. Spacing, radius, type, sizes

| Token group | Values |
|---|---|
| Spacing (4pt grid) | `Space1` 4 · `Space2` 8 · `Space3` 12 · `Space4` 16 · `Space5` 20 · `Space6` 24 · `Space8` 32 · `Space10` 40 · `Space12` 48 |
| Paddings (Thickness) | `PagePadding` 20,16,20,24 · `CardPadding` 16 · `InsetSm` 8 · `InsetMd` 16 · `InsetLg` 24 |
| Radius | `RadiusSm` 6 · `RadiusMd` 10 · `RadiusLg` 16 · `RadiusXl` 24 · `RadiusFull` 999 |
| Type scale | `FontSizeXs` 12 · `Sm` 14 · `Md` 16 · `Lg` 18 · `Xl` 22 · `2Xl` 28 · `3Xl` 34 |
| Controls | `ControlHeightSm` 36 · `ControlHeightMd` 48 · `ControlHeightLg` 56 · `TouchTarget` 44 |
| Icons | `IconSm` 16 · `IconMd` 20 · `IconLg` 24 · `IconXl` 32 |
| Layout | `ContentMaxWidth` 840 (ScreenLayout's default max width) · `FormMaxWidth` 420 |

## 4. Typography

Fonts are registered by **alias** in `MauiProgram.cs`:

```csharp
fonts.AddFont("OpenSans-Regular.ttf", "FontRegular");
fonts.AddFont("OpenSans-Semibold.ttf", "FontSemibold");
fonts.AddFont("lucide.ttf", "Lucide");
```

Text roles (named Label styles): `TextDisplay` 34 · `TextTitle1` 28 · `TextTitle2` 22 · `TextTitle3` 18 (titles
semibold and marked as headings for screen readers) · `TextBody` 16 · `TextBodyStrong` · `TextSecondary` 14 ·
`TextLabel` 14 semibold · `TextCaption` 12 · `TextOverline` 12 caps · `TextLink` · `TextError`.
A plain `<Label>` is `TextBody`.

**Changing the font:** drop the TTF/OTF files into `Resources/Fonts/` (e.g. `Inter-Regular.ttf`,
`Inter-SemiBold.ttf`) and change only the two file names in `MauiProgram.cs`. Aliases stay the same, so nothing else
changes. Use static TTF/OTF files (one per weight), not variable fonts.

## 5. Themes

- `App.xaml` merges `Styles.xaml` plus one theme dictionary (`LightTheme` at startup).
- `ThemeService.Initialize(app)` reads the saved choice (`System` / `Light` / `Dark`) from Preferences, sets
  `Application.UserAppTheme`, and swaps in the matching dictionary. It also listens to `RequestedThemeChanged`
  so "System" follows the OS live.
- `ThemeService.SetMode(ThemeMode.Dark)` switches instantly; every `{DynamicResource}` updates.

### Adding another theme (brand variant, high contrast, seasonal)

1. Copy `Themes/DarkTheme.xaml` (+ `.xaml.cs`) to e.g. `Themes/HighContrastTheme.xaml`, rename the class.
2. Give every key a value (same keys!).
3. Extend `ThemeMode` and `ThemeService.CreateDictionary` to return it; add the option in Settings.

## 6. Rebranding a new app (10 minutes)

1. **Brand scale** — replace the 11 `Brand50 … Brand950` colors in `Palette.xaml` (generate a scale from your brand
   color with uicolors.app or the Tailwind palette). Keep the step names.
2. **Semantic mapping** — only if needed, e.g. a brand color too light for buttons: in `LightTheme.xaml` set
   `Primary` to `Brand700`.
3. **Fonts** — §4.
4. **Icon & splash** — replace `Resources/AppIcon/appicon.svg` + `appiconfg.svg` and `Resources/Splash/splash.svg`;
   set the `Color` on `MauiIcon` / `MauiSplashScreen` in the `.csproj` to your brand color; update
   `Platforms/Android/Resources/values/colors.xml`.
5. **Logo in the app** — `AuthLayout.LogoIcon` (a Lucide glyph) or replace that `Border` with an `Image`.
6. **Shape** — corner radii are in `Tokens.xaml` and the button base style (`CornerRadius`). Rounder or squarer
   brand? Change them there.
7. Open the **Gallery** in light and dark and check every section.

## 7. Icons (Lucide)

- The font `Resources/Fonts/lucide.ttf` and the class `Components/Atoms/Iconography/Icons.g.cs` come from the same
  `lucide-static` version (see [techstack.md](techstack.md)).
- Usage:
  ```xml
  <ui:AppIcon Glyph="{x:Static ui:Icons.Bell}" IconSize="24" TextColor="{DynamicResource Primary}" />
  <ui:IconButton Icon="{x:Static ui:Icons.Plus}" Description="Add item" />
  <ui:AppButton Text="Share" Icon="{x:Static ui:Icons.Share2}" />
  <FontImageSource FontFamily="Lucide" Glyph="{x:Static ui:Icons.House}" Size="22" />   <!-- tab icons -->
  ```
  In C#: `Icons.Bell`.
- Find names at **lucide.dev/icons**: `circle-check` → `Icons.CircleCheck`, `trash-2` → `Icons.Trash2`.
- Update: `./scripts/update-icons.ps1 -Version x.y.z` (downloads font + regenerates the class together).
- Need a brand logo (Google, Apple)? Lucide has none on purpose — add an SVG to `Resources/Images/` and use `Image`.

## 8. Motion

Motion tokens (`Animations/Motion.cs`): `Instant` 100 ms, `Fast` 150, `Normal` 250, `Slow` 400, `Stagger` 40;
easings `Enter` (CubicOut), `Exit` (CubicIn), `Standard`, `Spring`. `Motion.IsEnabled = false` turns off all
decorative motion (wired to the "Reduce motion" switch in Settings).

Principles:

- **Motion explains change** (where something came from, that something happened). Never decorate for its own sake.
- **Fast.** Feedback ≤ 150 ms, transitions ≤ 300 ms. Users wait for slow animations.
- **Animate transforms and opacity only** (`TranslationX/Y`, `Scale`, `Rotation`, `Opacity`) — they don't trigger
  layout. Never animate `WidthRequest`/`HeightRequest`/`Margin` in a loop.
- **Stop what you start.** Endless animations stop on `Unloaded` (see `Skeleton`).
- **Lottie** for illustrations (empty, success, onboarding), MAUI animations for UI.

## 9. Accessibility checklist (part of the design system)

- Touch targets ≥ 44×44 (`TouchTarget`); `IconButton` and `AppEntry`'s trailing icon already comply.
- Text contrast ≥ 4.5:1 — use the semantic pairs; never put `TextMuted` on important text.
- Every icon-only control has a `Description`; decorative icons are hidden (default for `AppIcon`).
- Inputs have names (`FormField.Title` → native field description).
- Errors are announced (`FormField` calls `SemanticScreenReader.Announce`).
- Titles use heading levels (built into the `TextTitle*` styles).
- Respect reduce motion (`Motion.IsEnabled`).
- Test font scaling: Labels use `FontSize` tokens and MAUI scales them with the OS setting; don't fix heights on text.

<#
.SYNOPSIS
  Scaffolds a UI-kit component that already follows the kit's rules: BindableProperties that push values in
  propertyChanged (no bindings inside), the customization contract (Tone, Size, CornerRadius, AccentColor,
  ContentColor via tokens), the xmlns registration and a Gallery section.

.DESCRIPTION
  Run from anywhere inside the repository:

      ./scripts/new-component.ps1 -Level Molecule -Category Cards -Name PriceTag
      ./scripts/new-component.ps1 -Level Organism -Category Sections -Name PromoHeader -Xaml

  - Level    : Atom | Molecule | Organism (decide with docs/atomic-design.md section 1; when unsure, the smaller one).
  - Category : PascalCase folder under Components/<Level>s (existing: Buttons, Cards, Forms, Feedback, ...).
               A new category gets its namespace added to Components/XmlnsDefinitions.cs automatically.
  - Name     : PascalCase class name, unique across the whole kit (all components share one xmlns).
  - Xaml     : Create <Name>.xaml + .xaml.cs (visual structure in XAML) instead of one <Name>.cs.
  - WhatIf   : Show what would be created and changed, write nothing.

  The generated component is a tinted surface with a text, so it builds and shows up in the Gallery right away.
  Replace its body with the real structure, keep the property pattern, then add a catalog row to
  docs/atomic-design.md section 6 (the script prints it for you).
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidateSet('Atom', 'Molecule', 'Organism')][string]$Level,
    [Parameter(Mandatory)][ValidatePattern('^[A-Z][A-Za-z0-9]*$')][string]$Category,
    [Parameter(Mandatory)][ValidatePattern('^[A-Z][A-Za-z0-9]*$')][string]$Name,
    [switch]$Xaml,
    [switch]$WhatIf
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'scaffold-common.ps1')

$ctx = Get-ScaffoldContext
$App = $ctx.App
$levels = "${Level}s"
$namespace = "$App.Components.$levels.$Category"
$componentsDir = Join-Path $ctx.AppDir 'Components'
$dir = Join-Path $componentsDir "$levels\$Category"

# Names MAUI already uses would clash (memory.md G1, G12); a folder named like a class inside it too (G2).
$reserved = 'Border', 'Frame', 'Shadow', 'Image', 'Label', 'Button', 'Entry', 'Grid', 'Layout', 'View', 'Page', 'ViewState', 'Icons', 'Tone'
if ($reserved -contains $Name) { throw "'$Name' clashes with a MAUI / kit type. Pick another name (memory.md G1)." }
if ($Name -eq $Category) { throw "-Name must differ from -Category (namespace vs class clash, memory.md G2)." }
$existing = Get-ChildItem $componentsDir -Recurse -Include *.cs | Select-String -Pattern "\b(class|record|enum)\s+$Name\b" -List
if ($existing) { throw "A type named $Name already exists: $($existing[0].Path). Class names are unique across the kit." }

$tokens = @{
    '__App__' = $App; '__Name__' = $Name; '__Namespace__' = $namespace; '__LEVEL__' = $Level.ToUpperInvariant()
}

$properties = @'
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(__Name__), null,
        propertyChanged: (b, _, _) => ((__Name__)b).Apply());

    /// <summary>Semantic color family (follows light / dark).</summary>
    public static readonly BindableProperty ToneProperty = BindableProperty.Create(
        nameof(Tone), typeof(Tone), typeof(__Name__), Components.Tone.Neutral,
        propertyChanged: (b, _, _) => ((__Name__)b).Apply());

    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(__Name__), ControlSize.Md,
        propertyChanged: (b, _, _) => ((__Name__)b).Apply());

    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(__Name__), 12d,
        propertyChanged: (b, _, _) => ((__Name__)b).Apply());

    /// <summary>Fill override. Null = the tone's token.</summary>
    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(__Name__), null,
        propertyChanged: (b, _, _) => ((__Name__)b).Apply());

    /// <summary>Text color override. Null = readable on AccentColor, or the tone's token.</summary>
    public static readonly BindableProperty ContentColorProperty = BindableProperty.Create(
        nameof(ContentColor), typeof(Color), typeof(__Name__), null,
        propertyChanged: (b, _, _) => ((__Name__)b).Apply());
'@

$accessors = @'
    public string? Text { get => (string?)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public Tone Tone { get => (Tone)GetValue(ToneProperty); set => SetValue(ToneProperty, value); }
    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public Color? ContentColor { get => (Color?)GetValue(ContentColorProperty); set => SetValue(ContentColorProperty, value); }
'@

$apply = @'
    /// <summary>Pushes every property into the child views. Colors: override or theme token (SetColor).</summary>
    private void Apply()
    {
        var keys = Tone.Keys();
        var content = ContentColor ?? (AccentColor is null ? null : AppButton.ReadableOn(AccentColor));
        __Surface__.SetColor(BackgroundColorProperty, AccentColor, keys.Soft);
        __Surface__.StrokeShape = new RoundRectangle { CornerRadius = CornerRadius };
        __Surface__.Padding = Size.Pick(new Thickness(10, 6), new Thickness(14, 10), new Thickness(18, 14));
        __TextView__.SetColor(Label.TextColorProperty, content, keys.OnSoft);
        __TextView__.FontSize = Size.Pick(12d, 14d, 16d);
        __TextView__.Text = Text;
        SemanticProperties.SetDescription(this, Text);
    }
'@

$header = @'
using __App__.Components.Atoms.Buttons;
using Microsoft.Maui.Controls.Shapes;

namespace __Namespace__;

/// <summary>
/// __LEVEL__ - describe what it is and its one job (generated by scripts/new-component.ps1).
/// <code>
/// &lt;ui:__Name__ Text="Hello" /&gt;
/// &lt;ui:__Name__ Text="Saved" Tone="Success" Size="Lg" /&gt;
/// </code>
/// Customization: Tone / Size / CornerRadius / AccentColor (fill) / ContentColor (text).
/// </summary>
'@

if ($Xaml) {
    $xamlText = @'
<?xml version="1.0" encoding="utf-8" ?>
<!--
  __LEVEL__ - describe it (generated by scripts/new-component.ps1).
  Structure only: values are pushed from the code-behind (no bindings inside components, never set BindingContext).
-->
<ContentView
    x:Class="__Namespace__.__Name__"
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml">
    <Border x:Name="Surface" StrokeThickness="0">
        <Label x:Name="TextLabel" Style="{StaticResource TextBody}" />
    </Border>
</ContentView>
'@
    $code = $header + "`npublic partial class __Name__ : ContentView`n{`n" + $properties + "`n    public __Name__()`n    {`n        InitializeComponent();`n        Apply();`n    }`n`n" +
            $accessors + "`n" + $apply.Replace('__Surface__', 'Surface').Replace('__TextView__', 'TextLabel') + "`n}`n"
    $files = @(
        @{ Path = Join-Path $dir "$Name.xaml"; Text = $xamlText },
        @{ Path = Join-Path $dir "$Name.xaml.cs"; Text = $code }
    )
}
else {
    $code = $header + "`npublic class __Name__ : Border`n{`n" + $properties +
            "`n    private readonly Label _text = new() { VerticalOptions = LayoutOptions.Center };`n`n" +
            "    public __Name__()`n    {`n        StrokeThickness = 0;`n        _text.SetDynamicResource(StyleProperty, `"TextBody`");`n        Content = _text;`n        Apply();`n    }`n`n" +
            $accessors + "`n" + $apply.Replace('__Surface__', 'this').Replace('__TextView__', '_text') + "`n}`n"
    $files = @(@{ Path = Join-Path $dir "$Name.cs"; Text = $code })
}

$gallery = @'
<ui:SectionHeader IsCompact="True" Subtitle="Generated by new-component.ps1: show every variant and state" Title="__Name__" />
<ui:__Name__ Text="Default (Neutral, Md)" />
<ui:__Name__ Size="Lg" Text="Primary, Lg" Tone="Primary" />
<ui:__Name__ Size="Sm" Text="Success, Sm" Tone="Success" />
<ui:__Name__ AccentColor="#7C3AED" CornerRadius="20" Text="AccentColor + CornerRadius" />

'@
$galleryFile = Join-Path $ctx.AppDir "Features\Gallery\Gallery${levels}Page.xaml"

Write-Host "$Level $Name  ($namespace)" -ForegroundColor Cyan
foreach ($f in $files) {
    if (Test-Path $f.Path) { throw "Already exists: $($f.Path)" }
    Write-Host "  create  $(Get-RelativePath $f.Path)"
    if (-not $WhatIf) { Write-TextFile $f.Path (Expand-Tokens $f.Text $tokens) }
}

# New category -> one XmlnsDefinition line so <ui:Name> works (CLAUDE.md component rule 4).
$xmlnsText = (Read-TextFile $ctx.XmlnsFile).Text
if (-not $xmlnsText.Contains("`"$namespace`"")) {
    Write-Host "  update  $(Get-RelativePath $ctx.XmlnsFile)  (new category $levels.$Category)"
    if (-not $WhatIf) {
        $file = Read-TextFile $ctx.XmlnsFile
        $lines = [Collections.Generic.List[string]]$file.Text.Split("`n")
        $last = -1
        for ($i = 0; $i -lt $lines.Count; $i++) { if ($lines[$i].Contains("`"$App.Components.$levels.")) { $last = $i } }
        if ($last -lt 0) { for ($i = 0; $i -lt $lines.Count; $i++) { if ($lines[$i].Contains('XmlnsDefinition(')) { $last = $i } } }
        $lines.Insert($last + 1, "[assembly: XmlnsDefinition(`"$($ctx.UiXmlns)`", `"$namespace`")]")
        Save-TextFile $ctx.XmlnsFile $file ($lines -join "`n")
    }
}

Write-Host "  update  $(Get-RelativePath $galleryFile)"
if (-not $WhatIf) { Add-AboveMarker $galleryFile 'new-component.ps1 adds Gallery sections' (Expand-Tokens $gallery $tokens) -MatchIndent }

if ($WhatIf) { Write-Host "WhatIf: nothing was written." -ForegroundColor Yellow; return }

Write-Host ""
Write-Host "Done. Next:" -ForegroundColor Green
Write-Host "  1. Replace the sample body with the real structure; keep the BindableProperty + Apply() pattern."
Write-Host "  2. Show every variant in Gallery${levels}Page.xaml (a starter section was added)."
Write-Host "  3. Add the catalog row to docs/atomic-design.md section 6 ($levels table):"
Write-Host "     | ``$Name`` | $Category | ``Text`` | ``Tone``, ``Size``, ``CornerRadius``, ``AccentColor``, ``ContentColor`` |"
Write-Host "  4. Build Windows + Android (0 warnings) and look at it in the Gallery, light and dark."

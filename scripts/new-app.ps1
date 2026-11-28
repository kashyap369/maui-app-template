<#
.SYNOPSIS
  Turns this template into a new app: renames solution, projects, namespaces, app id and display name.

.DESCRIPTION
  Run ONCE, right after cloning, from the repository root:

      ./scripts/new-app.ps1 -Name ShopKit -AppId com.acme.shopkit -DisplayName "Shop Kit"

  - Name        : PascalCase C# identifier. Replaces "AppTemplate" everywhere (namespaces, files, folders).
  - AppId       : Reverse-DNS bundle / package id. Must be unique per store listing. Cannot change after publishing.
  - DisplayName : What users see under the icon.

  Afterwards: delete the old .git folder if you want a fresh history (git init), then build.
#>
param(
    [Parameter(Mandatory)][ValidatePattern('^[A-Z][A-Za-z0-9]*$')][string]$Name,
    [Parameter(Mandatory)][ValidatePattern('^[a-z][a-z0-9_]*(\.[a-z][a-z0-9_]*)+$')][string]$AppId,
    [string]$DisplayName = $Name
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$old = 'AppTemplate'
if ($Name -eq $old) { throw "Pick a name other than $old." }

$skipDirs = '\\(bin|obj|\.git|\.vs|node_modules)(\\|$)'
$textExtensions = @('.cs', '.xaml', '.csproj', '.slnx', '.sln', '.props', '.targets', '.json', '.md', '.ps1',
                    '.xml', '.plist', '.appxmanifest', '.manifest', '.editorconfig', '.gitignore', '.txt')

Write-Host "Cleaning bin/obj ..."
Get-ChildItem $root -Recurse -Directory -Force | Where-Object { $_.Name -in 'bin', 'obj' } |
    Remove-Item -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "Rewriting file contents ..."
$files = Get-ChildItem $root -Recurse -File -Force | Where-Object {
    $_.FullName -notmatch $skipDirs -and ($textExtensions -contains $_.Extension -or $_.Name -in '.editorconfig', '.gitignore')
}
foreach ($file in $files) {
    if ($file.FullName -eq $PSCommandPath) { continue } # keep this script reusable
    $text = [System.IO.File]::ReadAllText($file.FullName)
    $new = $text.
        Replace('com.companyname.apptemplate', $AppId).
        Replace("<ApplicationTitle>$old</ApplicationTitle>", "<ApplicationTitle>$DisplayName</ApplicationTitle>").
        Replace($old, $Name).
        Replace($old.ToLowerInvariant(), $Name.ToLowerInvariant())
    if ($new -ne $text) {
        [System.IO.File]::WriteAllText($file.FullName, $new, [System.Text.UTF8Encoding]::new($false))
        Write-Host "  updated $($file.FullName.Substring($root.Length + 1))"
    }
}

Write-Host "Renaming files and folders ..."
Get-ChildItem $root -Recurse -Force | Where-Object { $_.FullName -notmatch $skipDirs -and $_.Name -like "*$old*" } |
    Sort-Object { $_.FullName.Length } -Descending |
    ForEach-Object {
        $target = $_.Name.Replace($old, $Name)
        Rename-Item -LiteralPath $_.FullName -NewName $target
        Write-Host "  renamed $($_.Name) -> $target"
    }

$templateInfo = Join-Path $root "src/$Name.Core/Config/TemplateInfo.cs"
$templateVersion = if ((Test-Path $templateInfo) -and
    ((Get-Content $templateInfo -Raw) -match 'TemplateVersion\s*=\s*"([^"]+)"')) { $Matches[1] } else { 'unknown' }

Write-Host ""
Write-Host "Started from AppTemplate v$templateVersion (TemplateInfo.TemplateVersion)." -ForegroundColor Cyan
Write-Host "  Later: diff against a newer template tag, e.g. git diff v$templateVersion v<newer> in the template repo."
Write-Host ""
Write-Host "Done. Next steps:" -ForegroundColor Green
Write-Host "  1. dotnet build src/$Name/$Name.csproj -f net10.0-windows10.0.19041.0   (or -f net10.0-android)"
Write-Host "  2. Set your brand colors in src/$Name/Resources/Styles/Tokens/Palette.xaml"
Write-Host "  3. Point src/$Name/Config/AppEnvironment.cs at your API"
Write-Host "  4. Update docs/overview.md and docs/goal.md for the new app"

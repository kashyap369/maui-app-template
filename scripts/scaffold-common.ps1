# Shared helpers for new-feature.ps1 and new-component.ps1 (dot-sourced, not run on its own).
# Keep this file ASCII: Windows PowerShell 5.1 reads BOM-less scripts as ANSI (memory.md G22).

function Get-ScaffoldContext {
    $root = Split-Path -Parent $PSScriptRoot
    $coreProject = Get-ChildItem (Join-Path $root 'src') -Directory | Where-Object { $_.Name -like '*.Core' } | Select-Object -First 1
    if (-not $coreProject) { throw "No src/<App>.Core folder found under $root." }
    $app = $coreProject.Name -replace '\.Core$', ''
    $appDir = Join-Path $root "src\$app"
    $xmlnsFile = Join-Path $appDir 'Components\XmlnsDefinitions.cs'
    $uiXmlns = ([regex]::Match((Get-Content $xmlnsFile -Raw), 'XmlnsDefinition\("([^"]+)"')).Groups[1].Value
    [pscustomobject]@{
        Root = $root
        App = $app
        AppDir = $appDir
        Core = $coreProject.FullName
        Tests = Join-Path $root "tests\$app.Core.Tests"
        XmlnsFile = $xmlnsFile
        UiXmlns = $uiXmlns
    }
}

# "OrderHistory" -> "Order history"
function ConvertTo-Words([string]$pascal) {
    $words = [regex]::Replace($pascal, '(?<=[a-z0-9])(?=[A-Z])', ' ')
    $words.Substring(0, 1) + $words.Substring(1).ToLowerInvariant()
}

# "OrderHistory" -> "order-history"
function ConvertTo-Kebab([string]$pascal) {
    ([regex]::Replace($pascal, '(?<=[a-z0-9])(?=[A-Z])', '-')).ToLowerInvariant()
}

function Expand-Tokens([string]$text, [hashtable]$tokens) {
    # Longest keys first so a token never eats part of a longer one.
    foreach ($key in ($tokens.Keys | Sort-Object Length -Descending)) { $text = $text.Replace($key, [string]$tokens[$key]) }
    $text
}

function Get-RelativePath([string]$path) {
    $root = Split-Path -Parent $PSScriptRoot
    $path.Substring($root.Length).TrimStart('\', '/')
}

# UTF-8 without BOM, CRLF (the repo's .gitattributes normalizes anyway).
function Write-TextFile([string]$path, [string]$text) {
    $dir = Split-Path -Parent $path
    if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Force $dir | Out-Null }
    $text = $text.Replace("`r`n", "`n").Replace("`n", "`r`n")
    if (-not $text.EndsWith("`r`n")) { $text += "`r`n" }
    [IO.File]::WriteAllText($path, $text, (New-Object Text.UTF8Encoding($false)))
}

function Read-TextFile([string]$path) {
    $bytes = [IO.File]::ReadAllBytes($path)
    $bom = $bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF
    $raw = [IO.File]::ReadAllText($path)   # strips the BOM; it is written back as it was
    [pscustomobject]@{ Text = $raw.Replace("`r`n", "`n"); Crlf = $raw.Contains("`r`n"); Bom = $bom }
}

function Save-TextFile([string]$path, $file, [string]$text) {
    if ($file.Crlf) { $text = $text.Replace("`n", "`r`n") }
    [IO.File]::WriteAllText($path, $text, (New-Object Text.UTF8Encoding([bool]$file.Bom)))
}

# Inserts $text (one or more lines) right above the "[scaffold] ... $marker ..." comment line.
# -MatchIndent prefixes every inserted line with the marker line's indentation (for XAML snippets).
function Add-AboveMarker([string]$path, [string]$marker, [string]$text, [switch]$MatchIndent) {
    $file = Read-TextFile $path
    $lines = $file.Text.Split("`n")
    $index = -1
    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i].Contains('[scaffold]') -and $lines[$i].Contains($marker)) { $index = $i; break }
    }
    if ($index -lt 0) { throw "Marker '[scaffold] $marker' not found in $path. Restore the comment line (see docs/guide.md)." }
    $new = $text.Replace("`r`n", "`n").TrimEnd("`n").Split("`n")
    if ($MatchIndent) {
        $indent = ([regex]::Match($lines[$index], '^\s*')).Value
        $new = $new | ForEach-Object { if ($_.Length -gt 0) { $indent + $_ } else { $_ } }
    }
    $result = @($lines[0..($index - 1)]) + $new + @($lines[$index..($lines.Count - 1)])
    Save-TextFile $path $file ($result -join "`n")
}

# Inserts $text above the first line whose trimmed content equals $line (e.g. '</root>').
function Add-BeforeLine([string]$path, [string]$line, [string]$text) {
    $file = Read-TextFile $path
    $lines = $file.Text.Split("`n")
    $index = [Array]::FindIndex($lines, [Predicate[string]] { param($l) $l.Trim() -eq $line })
    if ($index -lt 0) { throw "Line '$line' not found in $path." }
    $new = $text.Replace("`r`n", "`n").TrimEnd("`n").Split("`n")
    $result = @($lines[0..($index - 1)]) + $new + @($lines[$index..($lines.Count - 1)])
    Save-TextFile $path $file ($result -join "`n")
}

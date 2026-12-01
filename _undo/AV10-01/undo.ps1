# SLICE-AV10-01 -- puts the files back as they were before the slice. No Git involved.
#   .\_undo\AV10-01\undo.ps1 -Preview   only says what it would do
#   .\_undo\AV10-01\undo.ps1            does it
# A code file changed AFTER the slice stops everything (nothing is touched): restoring only a part would break the build.
# A help or status file changed after the slice is left alone and named. KBot.App.vbproj changed after the slice only
# loses the entry the slice added.
param([switch]$Preview)

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$before = Join-Path $PSScriptRoot 'before'
$project = 'src/KBot.App/KBot.App.vbproj'

$restore = @()
$delete = @()
$skip = @()
$blocked = @()
$trimProject = $false

foreach ($line in Get-Content -LiteralPath (Join-Path $PSScriptRoot 'manifest.txt') -Encoding utf8) {
    if (-not $line.Trim()) { continue }
    $kind, $hash, $path = $line -split "`t", 3
    $file = Join-Path $root $path
    $isCode = $path.StartsWith('src/') -and -not $path.StartsWith('src/KBot.App/HelpContent/')
    if (-not (Test-Path -LiteralPath $file)) {
        if ($kind -eq 'new') { continue }
        $blocked += "$path (lipseste)"
        continue
    }
    $now = (Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash
    if ($kind -eq 'changed') {
        $original = Join-Path $before "$path.orig"
        if ($now -eq (Get-FileHash -LiteralPath $original -Algorithm SHA256).Hash) { continue }
        if ($now -eq $hash) { $restore += $path; continue }
    }
    elseif ($now -eq $hash) { $delete += $path; continue }

    if ($path -eq $project) { $trimProject = $true }
    elseif ($isCode) { $blocked += $path }
    else { $skip += $path }
}

if ($blocked.Count -gt 0) {
    Write-Host 'Nu am schimbat nimic. Aceste fisiere de cod au fost modificate dupa AV10-01:' -ForegroundColor Yellow
    $blocked | ForEach-Object { Write-Host "  $_" }
    Write-Host 'Cere-i lui Claude sa anuleze felia de mana.'
    exit 1
}

$restore | ForEach-Object { Write-Host "pun la loc : $_" }
$delete | ForEach-Object { Write-Host "sterg      : $_" }
if ($trimProject) { Write-Host "scot doar intrarea ClasificatiiForm.Tutorial.vb din $project" }
$skip | ForEach-Object { Write-Host "las asa (modificat dupa AV10-01): $_" -ForegroundColor Yellow }

if ($Preview) { Write-Host 'Doar previzualizare: nu am schimbat nimic.'; exit 0 }

foreach ($path in $restore) {
    Copy-Item -LiteralPath (Join-Path $before "$path.orig") -Destination (Join-Path $root $path) -Force
    # The old time of the copy would make the build think nothing changed.
    (Get-Item -LiteralPath (Join-Path $root $path)).LastWriteTime = Get-Date
}
foreach ($path in $delete) { Remove-Item -LiteralPath (Join-Path $root $path) -Force }
if ($trimProject) {
    $file = Join-Path $root $project
    $text = [System.IO.File]::ReadAllText($file)
    $pattern = '[ \t]*<Compile Update="Avacont\\Nomenclatoare\\ClasificatiiForm\.Tutorial\.vb">.*?</Compile>\r?\n'
    $text = [regex]::Replace($text, $pattern, '', [System.Text.RegularExpressions.RegexOptions]::Singleline)
    [System.IO.File]::WriteAllText($file, $text, [System.Text.UTF8Encoding]::new($true))
}
Write-Host 'Gata. Recompileaza KBot.App.' -ForegroundColor Green

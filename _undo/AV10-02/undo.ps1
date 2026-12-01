# SLICE-AV10-02 -- puts the files back as they were before the slice. No Git involved.
#   .\_undo\AV10-02\undo.ps1 -Preview   only says what it would do
#   .\_undo\AV10-02\undo.ps1            does it
# A code file changed AFTER the slice stops everything (nothing is touched): restoring only a part would break the build.
# A help or status file changed after the slice is left alone and named. To undo AV10-01 too, run this one FIRST.
param([switch]$Preview)

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$before = Join-Path $PSScriptRoot 'before'

$restore = @()
$delete = @()
$skip = @()
$blocked = @()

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

    if ($isCode) { $blocked += $path }
    else { $skip += $path }
}

if ($blocked.Count -gt 0) {
    Write-Host 'Nu am schimbat nimic. Aceste fisiere de cod au fost modificate dupa AV10-02:' -ForegroundColor Yellow
    $blocked | ForEach-Object { Write-Host "  $_" }
    Write-Host 'Cere-i lui Claude sa anuleze felia de mana.'
    exit 1
}

$restore | ForEach-Object { Write-Host "pun la loc : $_" }
$delete | ForEach-Object { Write-Host "sterg      : $_" }
$skip | ForEach-Object { Write-Host "las asa (modificat dupa AV10-02): $_" -ForegroundColor Yellow }

if ($Preview) { Write-Host 'Doar previzualizare: nu am schimbat nimic.'; exit 0 }

foreach ($path in $restore) {
    Copy-Item -LiteralPath (Join-Path $before "$path.orig") -Destination (Join-Path $root $path) -Force
    # The old time of the copy would make the build think nothing changed.
    (Get-Item -LiteralPath (Join-Path $root $path)).LastWriteTime = Get-Date
}
foreach ($path in $delete) { Remove-Item -LiteralPath (Join-Path $root $path) -Force }
Write-Host 'Gata. Recompileaza KBot.App.' -ForegroundColor Green

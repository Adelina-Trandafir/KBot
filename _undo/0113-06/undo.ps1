# SLICE-0113-06 -- puts the three code files back as they were before the slice. No Git involved.
#   .\_undo\0113-06\undo.ps1 -Preview   only says what it would do
#   .\_undo\0113-06\undo.ps1            does it
# A file changed AFTER the slice stops everything (nothing is touched): restoring only one would break the build.
param([switch]$Preview)

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$after = @{
    'src/KBot.Theming/ThemeFormFit.vb' = '3F93FBD5699F24903731F722E49BF6A9DD772CDCD561B9BFA2B7515E0EB93591'
    'src/KBot.App/Avacont/AvacontMain.Maximized.vb' = '3C13F4EC53D8D19C4A5C52511FBDDF1B2EC4099BB74D874001F5F992DECEE13F'
    'src/KBot.App/Avacont/AvacontMain.Modal.vb' = 'AAC7940A9F3D65D69EB98EE8C379CAA1EAA4C8FE1FED7755E966405832D675F1'
}

$restore = @()
$blocked = @()
foreach ($path in $after.Keys) {
    $file = Join-Path $root $path
    $original = Join-Path $PSScriptRoot ('before\' + (Split-Path -Leaf $path) + '.orig')
    $now = (Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash
    if ($now -eq (Get-FileHash -LiteralPath $original -Algorithm SHA256).Hash) { continue }
    if ($now -eq $after[$path]) { $restore += $path } else { $blocked += $path }
}

if ($blocked.Count -gt 0) {
    Write-Host 'Nu am schimbat nimic. Aceste fisiere au fost modificate dupa 0113-06:' -ForegroundColor Yellow
    $blocked | ForEach-Object { Write-Host "  $_" }
    exit 1
}
if ($restore.Count -eq 0) { Write-Host 'Nimic de anulat.'; exit 0 }

$restore | ForEach-Object { Write-Host "pun la loc : $_" }
if ($Preview) { Write-Host 'Doar previzualizare: nu am schimbat nimic.'; exit 0 }

foreach ($path in $restore) {
    $file = Join-Path $root $path
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot ('before\' + (Split-Path -Leaf $path) + '.orig')) -Destination $file -Force
    # The old time of the copy would make the build think nothing changed.
    (Get-Item -LiteralPath $file).LastWriteTime = Get-Date
}
Write-Host 'Gata. Recompileaza KBot.App.' -ForegroundColor Green

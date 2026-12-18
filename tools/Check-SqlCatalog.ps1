# SLICE-ME01-64. The same test KBOTADMIN > Publicare makes (ApplicationSqlCatalogPublication.CheckBatch), run BEFORE registering.
# Lists the files of the batch whose hash differs from the one written in the SQL catalog (so the publish would stop).
# Exit code 0 = clean, 1 = something to update in the catalog (rules: docs/rules/SQL_APLICATII_CATALOG.md).
[CmdletBinding()]
param([Parameter(Mandatory = $true)][string[]]$Files)
$ErrorActionPreference = 'Stop'
$repoRoot = [IO.Path]::GetFullPath((Split-Path -Parent $PSScriptRoot))
$catalogRel = 'PYTHON/catalogs/SLICE-SQ01-02-catalog-sql-aplicatii.json'
$catalogPath = Join-Path $repoRoot $catalogRel
$catalog = [IO.File]::ReadAllText($catalogPath, [Text.UTF8Encoding]::new($false)) | ConvertFrom-Json -Depth 100
$byPath = @{}
foreach ($f in $catalog.files) { $byPath[$f.path.ToLowerInvariant()] = $f }
$entryProblems = @{}
foreach ($q in $catalog.queries) {
    $p = $q.source.path
    if ($p -and $q.source.source_sha256 -and $byPath.ContainsKey($p.ToLowerInvariant()) -and
        $q.source.source_sha256 -ne $byPath[$p.ToLowerInvariant()].sha256) { $entryProblems[$p.ToLowerInvariant()] = $true }
}
$bad = @()
$touched = $false
foreach ($item in $Files) {
    $rel = $item.Replace('\', '/')
    if ($rel -ieq $catalogRel) { $touched = $true; continue }
    $key = $rel.ToLowerInvariant()
    if (-not $byPath.ContainsKey($key)) { continue }   # not a file the catalog follows
    $touched = $true
    $full = Join-Path $repoRoot $rel
    if (-not [IO.File]::Exists($full)) { $bad += "$rel (nu exista pe disc)"; continue }
    $hash = (Get-FileHash -LiteralPath $full -Algorithm SHA256).Hash.ToLowerInvariant()
    if ($hash -ne $byPath[$key].sha256.ToLowerInvariant()) { $bad += "$rel (catalog $($byPath[$key].sha256.Substring(0,8)), disc $($hash.Substring(0,8)))" }
    elseif ($entryProblems.ContainsKey($key)) { $bad += "$rel (intrari din catalog cu amprenta sursei veche)" }
}
if ($bad.Count -gt 0) {
    Write-Output 'Fisierele urmatoare nu sunt inregistrate complet in catalogul SQL:'
    $bad | ForEach-Object { Write-Output "  $_" }
    exit 1
}
Write-Output 'Catalogul SQL este la zi pentru fisierele lotului.'
if ($touched) { Write-Output 'CATALOG IN LOT: da - adauga ''' + $catalogRel + ''' la lista de inregistrat (acelasi slice, ultimul).' } else { Write-Output 'CATALOG IN LOT: nu' }
exit 0

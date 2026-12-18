# SLICE-ME01-63. Notes which chat session touched which file, from the FIRST edit (no registration needed).
# KBOTADMIN > Publicare shows the names in the Sesiune column (a tooltip lists them all). One small file per (source path, session).
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][ValidateNotNullOrEmpty()][string]$Session,
    [Parameter(Mandatory = $true)][ValidateNotNullOrEmpty()][string[]]$Files
)
$ErrorActionPreference = 'Stop'
$repoRoot = [IO.Path]::GetFullPath((Split-Path -Parent $PSScriptRoot))
$repoPrefix = $repoRoot.TrimEnd('\', '/') + [IO.Path]::DirectorySeparatorChar
$sessionsRoot = Join-Path $repoRoot 'docs\deployment\sessions'
$sessionText = $Session.Trim()
if (-not $sessionText -or $sessionText.Contains([char]0)) { throw 'Numele sesiunii trebuie completat.' }
[IO.Directory]::CreateDirectory($sessionsRoot) | Out-Null
$count = 0
foreach ($itemPath in $Files) {
    if ([IO.Path]::IsPathRooted($itemPath)) { throw "Folositi o cale relativa la proiect: $itemPath" }
    $fullPath = [IO.Path]::GetFullPath((Join-Path $repoRoot $itemPath))
    if (-not $fullPath.StartsWith($repoPrefix, [StringComparison]::OrdinalIgnoreCase)) { throw "Fisier in afara proiectului: $itemPath" }
    $relativePath = $fullPath.Substring($repoPrefix.Length).Replace('\', '/')
    if ($relativePath.Split('/') -icontains '.git') { throw 'Nu se noteaza fisierele interne Git.' }
    if ($relativePath -match '^docs/deployment/(pending|sessions)/') { throw 'Registrul nu se noteaza pe el insusi.' }
    $key = [BitConverter]::ToString([Security.Cryptography.SHA1]::HashData([Text.Encoding]::UTF8.GetBytes($relativePath.ToLowerInvariant() + '|' + $sessionText))).Replace('-', '').ToLowerInvariant()
    $recordPath = Join-Path $sessionsRoot ($key + '.json')
    $tempPath = $recordPath + '.' + [Guid]::NewGuid().ToString('N') + '.tmp'
    $record = [ordered]@{ file = $relativePath; session = $sessionText; updated_utc = [DateTime]::UtcNow.ToString('o') }
    try {
        [IO.File]::WriteAllText($tempPath, ($record | ConvertTo-Json -Depth 3), [Text.UTF8Encoding]::new($false))
        [IO.File]::Move($tempPath, $recordPath, $true)
    } finally {
        if ([IO.File]::Exists($tempPath)) { [IO.File]::Delete($tempPath) }
    }
    $count++
}
Write-Output ("Notate {0} fisiere pentru sesiunea {1}." -f $count, $sessionText)

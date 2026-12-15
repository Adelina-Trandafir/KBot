# Publishes KBotAdmin (the owner's private administration program, slice ME01) to <repo root>\_Admin so it
# can be run on its own: _Admin\KBotAdmin.exe. The folder is git-ignored. This is NOT part of any K-BOT
# delivery (publish-release.ps1 / push-update.ps1 refuse a package that holds KBotAdmin files).
# Needs the .NET 8 Desktop Runtime on the PC that runs it.
#
# SAFE ORDER (15.12.2026, after a failed build wiped the owner's settings, backup key and logs):
#   1. publish into _Admin.new  - a failure here leaves _Admin completely untouched;
#   2. only then rename _Admin -> _Admin.old and _Admin.new -> _Admin;
#   3. copy the owner's own files from _Admin.old into the new _Admin;
#   4. delete _Admin.old ONLY when step 3 went through. If anything fails, _Admin.old stays with everything in it.
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$out = Join-Path $root '_Admin'
$stage = Join-Path $root '_Admin.new'
$old = Join-Path $root '_Admin.old'

# a leftover _Admin.old may hold the only copy of the owner's files: never overwrite or delete it by hand-less script
if (Test-Path $old) {
    throw "Exista $old (ramas de la o publicare intrerupta). Verifica ce contine (admin_settings.json, backup_key_*.dat, Logs) si sterge-l tu, apoi ruleaza din nou."
}

if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
dotnet publish (Join-Path $root 'KBotAdmin\KBotAdmin.vbproj') -c Release -o $stage --nologo
if ($LASTEXITCODE -ne 0) {
    if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
    throw "dotnet publish failed ($LASTEXITCODE). _Admin was NOT touched."
}

if (Test-Path $out) {
    # fails here (before anything is lost) when KBotAdmin is still running and holds the folder
    Rename-Item -Path $out -NewName (Split-Path $old -Leaf)
    Rename-Item -Path $stage -NewName (Split-Path $out -Leaf)

    # keep the owner's own settings (server, key path, pinned fingerprint, ticked switches) across publishes
    $keep = Join-Path $old 'admin_settings.json'
    if (Test-Path $keep) { Copy-Item $keep (Join-Path $out 'admin_settings.json') -Force }
    # ME02: the key of the local backup (protected by this Windows account) lives next to the exe; a publish must not lose it
    Get-ChildItem -Path $old -Filter 'backup_key_*.dat' -File -ErrorAction SilentlyContinue |
        ForEach-Object { Copy-Item $_.FullName (Join-Path $out $_.Name) -Force }
    # ME02-12: the logs (Logs\apeluri_server.log, backup_profile\, ...) are what the operator profiles with: a publish keeps them
    $logs = Join-Path $old 'Logs'
    if (Test-Path $logs) {
        $logsBack = Join-Path $out 'Logs'
        if (Test-Path $logsBack) { Remove-Item $logsBack -Recurse -Force }   # the publish itself never writes one
        Copy-Item $logs $logsBack -Recurse -Force
    }

    # verify the copies before the old folder goes away
    $ok = $true
    if ((Test-Path $keep) -and -not (Test-Path (Join-Path $out 'admin_settings.json'))) { $ok = $false }
    if ((Test-Path $logs) -and -not (Test-Path (Join-Path $out 'Logs'))) { $ok = $false }
    if (-not $ok) { throw "Copierea fisierelor proprii a esuat. Ele sunt in $old - NU l-am sters." }
    Remove-Item $old -Recurse -Force
}
else {
    Rename-Item -Path $stage -NewName (Split-Path $out -Leaf)
}
Write-Host "KBotAdmin published to $out"

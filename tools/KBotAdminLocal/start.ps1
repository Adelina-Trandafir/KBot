# Starts the local test copy of KBotAdmin: the SSH server in WSL (stays in this window's background), then the program.
# Run make.ps1 once before, and again after the sources change.
param([string]$Distro = 'Ubuntu-24.04')
$ErrorActionPreference = 'Stop'

$exe = Join-Path $PSScriptRoot 'run\KBotAdmin\bin\Debug\net8.0-windows\KBotAdminLocal.exe'
if (-not (Test-Path $exe)) { throw 'Rulati intai make.ps1.' }
$linux = '/mnt/' + $PSScriptRoot.Substring(0, 1).ToLower() + $PSScriptRoot.Substring(2).Replace('\', '/')

function Test-LocalSsh { try { $c = [Net.Sockets.TcpClient]::new('127.0.0.1', 22022); $c.Dispose(); $true } catch { $false } }

if (-not (Test-LocalSsh)) {
    Start-Process wsl.exe -ArgumentList '-d', $Distro, '-u', 'root', '--', 'bash', "`"$linux/wsl.sh`"", 'serve' -WindowStyle Hidden
    $deadline = (Get-Date).AddSeconds(60)
    while (-not (Test-LocalSsh)) {
        if ((Get-Date) -gt $deadline) { throw 'Serverul SSH local nu a pornit.' }
        Start-Sleep -Milliseconds 500
    }
}
Start-Process $exe
'KBotAdmin (proba locala) a pornit. In prima fereastra apasati «Conectare».'

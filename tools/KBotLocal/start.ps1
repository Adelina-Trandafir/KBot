# Starts the local test copy of K-BOT: the server in WSL (hidden, restarted so that it has the current code), then the program.
# Run make.ps1 once before, and again after the program's sources change.
param([string]$Distro = 'Ubuntu-24.04', [string]$Folder = 'run', [switch]$ServerOnly)
$ErrorActionPreference = 'Stop'

$exe = Join-Path $PSScriptRoot "$Folder\src\KBot.App\bin\Debug\net8.0-windows\KBotLocal.exe"
if (-not (Test-Path $exe)) { throw 'Rulati intai make.ps1.' }
$linux = '/mnt/' + $PSScriptRoot.Substring(0, 1).ToLower() + $PSScriptRoot.Substring(2).Replace('\', '/')

function Test-LocalServer { try { $c = [Net.Sockets.TcpClient]::new('127.0.0.1', 5443); $c.Dispose(); $true } catch { $false } }

wsl.exe -d $Distro -u root -- bash "$linux/wsl.sh" stop | Out-Null
Start-Process wsl.exe -ArgumentList '-d', $Distro, '-u', 'root', '--', 'bash', "`"$linux/wsl.sh`"", 'serve', $Folder -WindowStyle Hidden
$deadline = (Get-Date).AddSeconds(90)
while (-not (Test-LocalServer)) {
    if ((Get-Date) -gt $deadline) { throw 'Serverul local nu a pornit (jurnalul: /root/kbot/web/server.log in WSL).' }
    Start-Sleep -Milliseconds 500
}
if (-not $ServerOnly) { Start-Process $exe }
'K-BOT (proba locala) a pornit. Intrati cu contul de proba:'
Get-Content (Join-Path $PSScriptRoot "$Folder\cont.txt")

# Builds a copy of K-BOT that can only talk to the local server of this computer (WSL), and prepares that server.
# The real project is not changed: the sources are copied under .\run\ and the COPY is patched.
# -Folder: a second copy can be built next to the one that is open.
param([string]$Distro = 'Ubuntu-24.04', [string]$Folder = 'run')
$ErrorActionPreference = 'Stop'

$repo = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$run = Join-Path $PSScriptRoot $Folder
$address = 'https://127.0.0.1:5443'

if (Get-Process KBotLocal -ErrorAction SilentlyContinue | Where-Object { $_.Path -like "$run\*" }) { throw 'Inchideti intai copia de proba (KBotLocal).' }

# 1. copy the sources of the program (tracked and new files; one template is ignored by git but needed)
$old = Join-Path $run 'src'
if (Test-Path $old) {
    Get-ChildItem $old -Recurse -File -Force | Where-Object FullName -NotMatch '\\(bin|obj)\\' | Remove-Item -Force
}
$files = @(git -C $repo -c core.quotepath=off ls-files --cached --others --exclude-standard -- KBot.sln src docs/release-notes)
$files += 'src/KBot.Xfa/Templates/F1135.pdf'
foreach ($name in $files) {
    if ($name -like '*.ps1') { continue }
    $from = Join-Path $repo $name
    if (-not (Test-Path -LiteralPath $from -PathType Leaf)) { continue }
    $to = Join-Path $run $name
    [IO.Directory]::CreateDirectory((Split-Path $to)) | Out-Null
    Copy-Item -LiteralPath $from -Destination $to -Force
}

# 2. patch the copy
function Set-Patch([string]$file, [string]$find, [string]$replace) {
    $path = Join-Path $run $file
    $text = [IO.File]::ReadAllText($path)
    if (-not $text.Contains($find)) { throw "Nu am gasit in $file textul de inlocuit: $find" }
    [IO.File]::WriteAllText($path, $text.Replace($find, $replace))
}
$trust = 'New HttpClientHandler With {.ServerCertificateCustomValidationCallback = Function(k_m, k_c, k_h, k_e) k_m.RequestUri.Host = "127.0.0.1"}'

# every address of our server leads to this computer; its own certificate is accepted for 127.0.0.1 only
Set-Patch 'src/KBot.Api/ApiOptions.vb' '"https://kbot.avatarsoft.ro"' "`"$address`""
Set-Patch 'src/KBot.Api/ApiOptions.vb' '"https://cert.k-bot.ro"' "`"$address`""
Set-Patch 'src/KBot.Xfa/Config.vb' '"https://kbot.avatarsoft.ro/api/"' "`"$address/api/`""
Set-Patch 'src/KBot.Xfa/TemplateDownloader.vb' 'Using client As New HttpClient()' "Using client As New HttpClient($trust)"
Set-Patch 'src/KBot.App/Program.vb' 'New HttpClientHandler())' "$trust)"

# straight to the login window; no tray program of the real K-BOT, no update
Set-Patch 'src/KBot.App/Program.vb' 'RunLauncher(provider)' 'RunShellWithLogin(provider)'
Set-Patch 'src/KBot.App/Program.vb' 'TrayRequestHub.StartTray()' "' local copy: no tray program"
Set-Patch 'src/KBot.App/Program.vb' 'k_trayHub = New TrayRequestHub(k_main)' 'k_trayHub = Nothing'
Set-Patch 'src/KBot.App/Program.vb' 'AddHandler shell.Shown, Sub(s, e) shell.BeginInvoke(New Action(AddressOf k_trayHub.Start))' "' local copy: nothing to answer"
Set-Patch 'src/KBot.App/Update/AppUpdateService.vb' 'Public Function RunStartupCheck() As Boolean' "Public Function RunStartupCheck() As Boolean`r`n        Return False"
$updates = 'src/KBot.App/Update/AppUpdateService.vb'
$text = [IO.File]::ReadAllText((Join-Path $run $updates))
$manual = [regex]::new('(Public Async Function RunManualCheckAsync\(owner As IWin32Window\) As Task\(Of Boolean\))')
if (-not $manual.IsMatch($text)) { throw "Nu am gasit verificarea manuala a actualizarii." }
[IO.File]::WriteAllText((Join-Path $run $updates), $manual.Replace($text, "`$1`r`n        Return False", 1))

# nothing that goes straight to a public site: FOREXE, the speed test, the ANAF authorisation
$robot = 'src/KBot.Forexe/Executor/WorkflowExecutor.Browser.vb'
Set-Patch $robot 'Public Async Function LaunchAndPositionBrowserAsync() As Task' "Public Async Function LaunchAndPositionBrowserAsync() As Task`r`n        Throw New Exception(`"Copia de probă: robotul FOREXE este oprit.`")"
Set-Patch 'src/KBot.Forexe/Services/ForexeSpeedTest.vb' 'Using pw As IPlaywright = Await Playwright.CreateAsync()' "Throw New Exception(`"Copia de probă: testul de viteză este oprit.`")`r`n            Using pw As IPlaywright = Await Playwright.CreateAsync()"
Set-Patch 'src/KBot.App/EFactura/Authorization/AnafAuthorizeClient.vb' 'Using k_handler As New HttpClientHandler()' "Throw New EFacturaException(`"Copia de probă: legătura cu ANAF este oprită.`")`r`n            Using k_handler As New HttpClientHandler()"

# its own settings, folders, sign-in memory, single-instance guard, name and title: nothing shared with the real K-BOT
$appData = 'Path.Combine(AppContext.BaseDirectory, "local-appdata")'
Set-Patch 'src/KBot.Common/SetariFoldere.vb' 'Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),' "$appData,"
Set-Patch 'src/KBot.Theming/ThemeStore.vb' 'Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData))' "$appData)"
Set-Patch 'src/KBot.Common/SetariFoldere.vb' '"C:\KBOT\Temp\PDF"' "`"$run\date\PDF`""
Set-Patch 'src/KBot.Common/KBotPaths.vb' '"C:\KBOT\Temp\PDF\DDF\"' "`"$run\date\PDF\DDF\`""
Set-Patch 'src/KBot.Common/KBotPaths.vb' '"C:\KBOT\Temp\PDF\ORD\"' "`"$run\date\PDF\ORD\`""
Set-Patch 'src/KBot.Common/SessionCredentials.vb' '"Software\AVACONT\KBot\Session"' '"Software\AVACONT\KBotLocal\Session"'
Set-Patch 'src/KBot.App/Startup/SingleInstance.vb' 'KBOT_SingleInstance_9F2A6C41' 'KBOT_SingleInstance_LOCAL'
Set-Patch 'src/KBot.App/KBot.App.vbproj' '<AssemblyName>KBot.App</AssemblyName>' '<AssemblyName>KBotLocal</AssemblyName>'
Set-Patch 'src/KBot.App/Avacont/AvacontMain.vb' 'Text = "K-BOT"' 'Text = "K-BOT - PROBA LOCALA"'
Set-Patch 'src/KBot.App/Auth/LoginForm.Designer.vb' 'capBar.Text = "K-BOT"' 'capBar.Text = "K-BOT - PROBA LOCALA"'

# no real address may be left in the code of the copy (comments aside)
$left = Get-ChildItem (Join-Path $run 'src') -Recurse -Filter *.vb |
    Where-Object FullName -NotMatch '\\(bin|obj|AVC\.Migrator|KBot\.Migrator|KBot\.Tray|KBot\.Updater)\\' |
    Select-String -Pattern '89\.33\.25\.34|https://kbot\.avatarsoft|https://cert\.k-bot' |
    Where-Object { -not $_.Line.TrimStart().StartsWith("'") }
if ($left) { throw "O adresa a serverului real a ramas in copie: $($left[0].Path):$($left[0].LineNumber)" }

# 3. build
dotnet build (Join-Path $run 'src\KBot.App\KBot.App.vbproj') -v q -nologo
if ($LASTEXITCODE) { throw 'Compilarea copiei a esuat.' }

# 4. the local server: code, certificate, test account
$linux = '/mnt/' + $PSScriptRoot.Substring(0, 1).ToLower() + $PSScriptRoot.Substring(2).Replace('\', '/')
wsl.exe -d $Distro -u root -- bash "$linux/wsl.sh" setup $Folder
if ($LASTEXITCODE) { throw 'Pregatirea din WSL a esuat.' }

"Gata: $run\src\KBot.App\bin\Debug\net8.0-windows\KBotLocal.exe"

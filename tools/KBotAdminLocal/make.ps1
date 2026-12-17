# Builds a copy of KBotAdmin that can only talk to the local Linux (WSL) of this computer.
# The real project is not changed: the sources are copied under .\run\ and the COPY is patched.
# -Folder: a second copy can be built next to the one that is open (the automatic probe uses «run-probe»).
param([string]$Distro = 'Ubuntu-24.04', [string]$Folder = 'run')
$ErrorActionPreference = 'Stop'

$repo = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$run = Join-Path $PSScriptRoot $Folder

if (Get-Process KBotAdminLocal -ErrorAction SilentlyContinue | Where-Object { $_.Path -like "$run\*" }) { throw 'Inchideti intai copia de proba (KBotAdminLocal).' }

# 1. copy the sources (tracked and new files, never ignored ones, never a script that could publish)
foreach ($part in 'KBotAdmin', 'src', 'PYTHON') {
    $old = Join-Path $run $part
    if (Test-Path $old) { Get-ChildItem $old -Force | Where-Object Name -NotIn 'bin', 'obj' | Remove-Item -Recurse -Force }
}
$files = git -C $repo -c core.quotepath=off ls-files --cached --others --exclude-standard -- KBot.sln KBotAdmin src PYTHON
$files += 'PYTHON/routes/auth/auth.py'          # ignored by git, but the SQL catalog points at it
foreach ($name in $files) {
    if ($name -like '*.ps1' -or $name -eq 'PYTHON/config.py') { continue }
    $from = Join-Path $repo $name
    if (-not (Test-Path -LiteralPath $from -PathType Leaf)) { continue }
    $to = Join-Path $run $name
    [IO.Directory]::CreateDirectory((Split-Path $to)) | Out-Null
    Copy-Item -LiteralPath $from -Destination $to -Force
}

# 2. patch the copy: every way out of the program must lead to 127.0.0.1
function Set-Patch([string]$file, [string]$find, [string]$replace) {
    $path = Join-Path $run $file
    $text = [IO.File]::ReadAllText($path)
    if (-not $text.Contains($find)) { throw "Nu am gasit in $file textul de inlocuit: $find" }
    [IO.File]::WriteAllText($path, $text.Replace($find, $replace))
}

$settings = 'KBotAdmin/Core/AdminSettings.vb'
Set-Patch $settings '= "89.33.25.34"' '= "127.0.0.1"'
Set-Patch $settings 'Public Property Port As Integer = 27015' 'Public Property Port As Integer = 22022'
Set-Patch $settings '"/root/AVACONT"' '"/root/kbot/PYTHON"'
Set-Patch $settings '"/root/AVACONT/.venv/bin/python"' '"/root/kbot/venv/bin/python"'
Set-Patch $settings '"https://kbot.avatarsoft.ro"' '"https://127.0.0.1:9"'

# SSH and SFTP both log in through SshAuth.Build: refuse any other host there, and never offer the operator's own keys
$auth = 'KBotAdmin/Ssh/SshAuth.vb'
Set-Patch $auth 'Dim k_methods As New List(Of AuthenticationMethod)()' @'
If k_settings.Host <> "127.0.0.1" Then Throw New ApplicationException("Copia de proba se leaga numai de 127.0.0.1.")
        Dim k_methods As New List(Of AuthenticationMethod)()
'@
Set-Patch $auth 'Dim k_fromConfig As String = IdentityFromSshConfig(k_settings.Host)' @'
Return String.Empty
        Dim k_fromConfig As String = IdentityFromSshConfig(k_settings.Host)
'@

# the only HTTP client of the program
Set-Patch 'KBotAdmin/Server/LoginApi.vb' 'If _apiKey = String.Empty Then' @'
If Not _baseUrl.StartsWith("https://127.0.0.1", StringComparison.Ordinal) Then Throw New AdminException("Copia de proba se leaga numai de 127.0.0.1.")
        If _apiKey = String.Empty Then
'@

# separate from the real KBotAdmin: its own instance guard, its own name, a title that says what it is
$single = 'KBotAdmin/Core/SingleInstance.vb'
Set-Patch $single 'KBotAdmin_SingleInstance_5B3E7D12' 'KBotAdmin_SingleInstance_LOCAL'
Set-Patch $single 'KBotAdmin_ShowYourself_5B3E7D12' 'KBotAdmin_ShowYourself_LOCAL'
Set-Patch 'KBotAdmin/KBotAdmin.vbproj' '<AssemblyName>KBotAdmin</AssemblyName>' '<AssemblyName>KBotAdminLocal</AssemblyName>'
Set-Patch 'KBotAdmin/MainForm.Designer.vb' 'capBar.Text = "KBotAdmin"' 'capBar.Text = "KBotAdmin - PROBA LOCALA"'

$left = Get-ChildItem (Join-Path $run 'KBotAdmin') -Recurse -Filter *.vb |
    Where-Object FullName -NotMatch '\\(bin|obj)\\' | Select-String -SimpleMatch '89.33.25.34'
if ($left) { throw "Adresa serverului real a ramas in copie: $($left[0].Path)" }

# the driver of the automatic probe (KBotAdminLocal.exe --probe), only in the copy
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Probe.vb') -Destination (Join-Path $run 'KBotAdmin\Probe.vb') -Force
# the probe runs beside an open copy: it does not take the single instance guard
Set-Patch 'KBotAdmin/Program.vb' 'If Not SingleInstance.TryAcquire() Then Return' 'If Not Environment.GetCommandLineArgs().Contains("--probe") AndAlso Not SingleInstance.TryAcquire() Then Return'
Set-Patch 'KBotAdmin/Program.vb' 'KBotMessageBox.Install()' @'
KBotMessageBox.Install()
            If Environment.GetCommandLineArgs().Contains("--probe") Then
                Probe.Run()
                Return
            End If
'@

# 3. build
dotnet build (Join-Path $run 'KBotAdmin\KBotAdmin.vbproj') -v q -nologo
if ($LASTEXITCODE) { throw 'Compilarea copiei a esuat.' }
$bin = Join-Path $run 'KBotAdmin\bin\Debug\net8.0-windows'

# 4. the local SSH server and a key made only for it
$linux = '/mnt/' + $PSScriptRoot.Substring(0, 1).ToLower() + $PSScriptRoot.Substring(2).Replace('\', '/')
wsl.exe -d $Distro -u root -- bash "$linux/wsl.sh" setup
if ($LASTEXITCODE) { throw 'Pregatirea din WSL a esuat.' }

# 5. the settings of the copy (next to its exe, as the program expects them)
[ordered]@{
    Host = '127.0.0.1'; Port = 22022; User = 'root'
    PrivateKeyPath = (Join-Path $PSScriptRoot 'run\key')
    RemoteRoot = '/root/kbot/PYTHON'; RemotePython = '/root/kbot/venv/bin/python'
    ApiBaseUrl = 'https://127.0.0.1:9'
    LocalRoot = (Join-Path $run 'PYTHON')
    BackupRoot = ''
} | ConvertTo-Json | Set-Content (Join-Path $bin 'admin_settings.json') -Encoding utf8NoBOM

"Gata: $bin\KBotAdminLocal.exe"

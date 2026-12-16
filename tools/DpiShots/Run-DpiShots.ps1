<#
.SYNOPSIS
  Photographs K-BOT windows at 100 %, 125 % and 150 % without any hand work (slice 0066-04).

.DESCRIPTION
  Builds the Debug application into tools\DpiShots\out\bin (its own folder, so a running K-BOT or
  Visual Studio does not lock anything), then for each scale: sets the Windows display scale of the
  PRIMARY monitor, CHECKS that the monitor really has it, starts the application in photo mode
  (--dpi-shots), waits for it to close, and at the end puts the original scale back (also when
  something fails). A scale that does not take is reported and skipped, never photographed under a
  wrong name.

  Results: tools\DpiShots\out\run-<time>\ with <scale>pct_<window>.png, dpi_report.txt and, when a
  window could not be opened, errors.txt.

  The scale is changed with SystemParametersInfo(SPI_SETLOGICALDPIOVERRIDE). Windows does not
  document that call: the script guesses the step from what Windows answers and, when the monitor
  does not show the asked scale, tries the other steps. If the script is killed in the middle, set
  the scale back from Settings > System > Display.

.EXAMPLE
  .\tools\DpiShots\Run-DpiShots.ps1
  .\tools\DpiShots\Run-DpiShots.ps1 -Scales 125 -NoBuild
#>
[CmdletBinding()]
param(
    [int[]]$Scales = @(100, 125, 150),
    [int]$TimeoutSeconds = 180,
    [switch]$NoBuild
)

$ErrorActionPreference = 'Stop'

$repo = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$out = Join-Path $PSScriptRoot 'out'
$bin = Join-Path $out 'bin'
$exe = Join-Path $bin 'KBot.App.exe'
$run = Join-Path $out ('run-' + (Get-Date -Format 'yyyyMMdd-HHmmss'))

if (-not ('KBot.DpiScale' -as [type])) {
    Add-Type -Namespace KBot -Name DpiScale -MemberDefinition @'
[System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
public static extern bool SystemParametersInfo(uint action, int uiParam, System.IntPtr pvParam, uint winIni);

[System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true, EntryPoint = "SystemParametersInfo")]
public static extern bool SystemParametersInfoRef(uint action, int uiParam, ref int pvParam, uint winIni);
'@
}

# The scales Windows offers, in order; the override is a step count from the recommended one.
$steps = @(100, 125, 150, 175, 200, 225, 250, 300, 350, 400, 450, 500)
$SPI_GET = 0x009E
$SPI_SET = 0x009F

# The scale the PRIMARY monitor has right now. Read in a fresh process: this one may still answer
# with the value it started with.
function Get-ScreenScale {
    $answer = pwsh -NoProfile -NonInteractive -Command {
        Add-Type -Namespace KBotRead -Name M -MemberDefinition @"
[System.Runtime.InteropServices.DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(System.IntPtr c);
[System.Runtime.InteropServices.DllImport("user32.dll")] public static extern System.IntPtr MonitorFromWindow(System.IntPtr h, uint f);
[System.Runtime.InteropServices.DllImport("shcore.dll")] public static extern int GetDpiForMonitor(System.IntPtr m, int t, out uint x, out uint y);
"@
        [void][KBotRead.M]::SetProcessDpiAwarenessContext([IntPtr](-4))
        $x = 0; $y = 0
        [void][KBotRead.M]::GetDpiForMonitor([KBotRead.M]::MonitorFromWindow([IntPtr]::Zero, 1), 0, [ref]$x, [ref]$y)
        [int][Math]::Round($x * 100 / 96)
    }
    return [int]($answer | Select-Object -Last 1)
}

function Invoke-ScaleStep([int]$offset) {
    [void][KBot.DpiScale]::SystemParametersInfo($SPI_SET, $offset, [IntPtr]::Zero, 1)
    Start-Sleep -Seconds 3
}

# Sets the asked scale and proves it. First the step Windows' own answer points to (SPI_GET gives
# minus the index of the recommended scale), then every other step until the monitor shows it.
function Set-ScreenScale([int]$percent) {
    if ((Get-ScreenScale) -eq $percent) { return $true }
    $answer = 0
    [void][KBot.DpiScale]::SystemParametersInfoRef($SPI_GET, 0, [ref]$answer, 0)
    $guess = [Array]::IndexOf($steps, $percent) + $answer
    $candidates = @($guess) + @(0, -1, 1, -2, 2, -3, 3, -4, 4 | Where-Object { $_ -ne $guess })
    foreach ($offset in $candidates) {
        Invoke-ScaleStep $offset
        if ((Get-ScreenScale) -eq $percent) { return $true }
    }
    return $false
}

foreach ($s in $Scales) {
    if ([Array]::IndexOf($steps, $s) -lt 0) { throw "Scalare necunoscută: $s%." }
}
$original = Get-ScreenScale
Write-Host "Scalare acum: $original%."

if (-not $NoBuild) {
    Write-Host 'Construiesc aplicația (Debug)...'
    dotnet build (Join-Path $repo 'src\KBot.App\KBot.App.vbproj') -c Debug -o $bin --nologo -v q
    if ($LASTEXITCODE -ne 0) { throw 'Build eșuat; scalarea nu a fost schimbată.' }
}
if (-not (Test-Path $exe)) { throw "Lipsește $exe (rulează fără -NoBuild)." }

New-Item -ItemType Directory -Force $run | Out-Null
# The application appends the report next to itself; this run starts from an empty one.
$report = Join-Path $bin 'Logs\dpi_report.txt'
if (Test-Path $report) { Remove-Item -LiteralPath $report -Force }

try {
    foreach ($s in $Scales) {
        Write-Host "Scalare $s% ..."
        if (-not (Set-ScreenScale $s)) {
            Write-Warning "Windows nu a trecut ecranul la $s%. Sar peste."
            Add-Content -Path (Join-Path $run 'errors.txt') -Value "$s%: scalarea nu s-a aplicat."
            continue
        }
        $p = Start-Process -FilePath $exe -ArgumentList '--dpi-shots', "`"$run`"" -PassThru
        if (-not $p.WaitForExit($TimeoutSeconds * 1000)) {
            Stop-Process -Id $p.Id -Force
            Add-Content -Path (Join-Path $run 'errors.txt') -Value "$s%: oprit după $TimeoutSeconds s (o fereastră a rămas deschisă?)."
            Write-Warning "La $s% aplicația nu s-a închis în $TimeoutSeconds s și a fost oprită."
        }
        if (-not (Get-ChildItem -Path $run -Filter "${s}pct_*.png" -ErrorAction SilentlyContinue)) {
            Write-Warning "Nicio poză la ${s}%: aplicația a căzut."
        }
    }
}
finally {
    if (Set-ScreenScale $original) {
        Write-Host "Scalarea a fost pusă la loc: $original%."
    }
    else {
        Write-Warning "ATENȚIE: scalarea NU s-a întors la $original%. Pune-o din Setări > Sistem > Ecran."
    }
    if (Test-Path $report) { Copy-Item -LiteralPath $report -Destination (Join-Path $run 'dpi_report.txt') }
    Write-Host "Rezultate: $run"
}

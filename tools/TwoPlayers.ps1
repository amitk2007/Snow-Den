<#
Two-player test on one PC: starts two Snow-Den windows from the Windows build.
Window 1 hosts a crew on this PC, window 2 joins it. Neither window writes the save file.

Build first (Unity: File > Build Profiles > Windows, output Builds/Windows/Snow-Den.exe), then run:
    powershell -ExecutionPolicy Bypass -File tools\TwoPlayers.ps1
Options:
    (by default each window opens on its own monitor: host on monitor 1, guest on monitor 2)
    -Fullscreen      each window fullscreen on its monitor
    -Width / -Height window size when not fullscreen (default 1280 x 720)
    -Players 3 or 4  open more guest windows (default 2 players)
Keyboard and mouse go to the window that has focus: click a window to play that player.
#>
param(
    [switch]$Fullscreen,
    [int]$Width = 1280,
    [int]$Height = 720,
    [ValidateRange(2, 4)][int]$Players = 2
)

$root = Split-Path -Parent $PSScriptRoot
$exe = Join-Path $root "Builds\Windows\Snow-Den.exe"
if (-not (Test-Path $exe)) {
    Write-Host "No build found at $exe. Build the game for Windows first." -ForegroundColor Yellow
    exit 1
}
# Steam needs steam_appid.txt next to the exe when the game is not started from Steam.
$appId = Join-Path $root "steam_appid.txt"
if (Test-Path $appId) { Copy-Item $appId (Split-Path $exe) -Force }

function Start-Player([string]$name, [string[]]$roleArgs, [int]$monitor) {
    $gameArgs = @("-snowden-name", "`"$name`"", "-snowden-nosave") + $roleArgs
    if ($Fullscreen) {
        $gameArgs += @("-screen-fullscreen", "1", "-monitor", "$monitor")
    } else {
        $gameArgs += @("-screen-fullscreen", "0", "-screen-width", "$Width", "-screen-height", "$Height", "-monitor", "$monitor")
    }
    Start-Process -FilePath $exe -ArgumentList $gameArgs -WorkingDirectory (Split-Path $exe)
}

# One window per monitor while there are monitors left; the rest share the last one.
Add-Type -AssemblyName System.Windows.Forms
$monitors = [System.Windows.Forms.Screen]::AllScreens.Count

Start-Player "Player 1" @("-snowden-host") 1
Start-Sleep -Seconds 3
for ($i = 2; $i -le $Players; $i++) {
    $monitor = [Math]::Min($i, $monitors)
    Start-Player "Player $i" @("-snowden-join", "127.0.0.1") $monitor
}
Write-Host "Started $Players windows. Player 1 hosts; the others join it (they keep retrying for about a minute)."

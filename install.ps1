# Installs the ASCII screensaver from this folder for the current Windows user.
# Double-click install.cmd, or:  powershell -ExecutionPolicy Bypass -File install.ps1 [-Seconds 88] [-Uninstall]
#  - copies AsciiSaver.scr, screensaver.txt and settings.txt to %LOCALAPPDATA%\AsciiSaver
#  - selects it as the screensaver, starting after -Seconds idle (default 88 = 1 min 28 s)
#  - when run as administrator, also copies it to C:\Windows\System32 so it shows in Windows' Screen saver list
param([int]$Seconds = 88, [switch]$Uninstall)
$ErrorActionPreference = 'Stop'
$src = $PSScriptRoot
$dest = Join-Path $env:LOCALAPPDATA 'AsciiSaver'
$sys = Join-Path $env:WINDIR 'System32\AsciiSaver.scr'
$key = 'HKCU:\Control Panel\Desktop'
$admin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)

Add-Type -Namespace AsciiSaverSetup -Name Spi -MemberDefinition @'
[DllImport("user32.dll", SetLastError = true)]
public static extern bool SystemParametersInfo(uint action, uint param, System.IntPtr vparam, uint flags);
'@
$flags = 3   # save to the user profile and tell running programs

if ($Uninstall) {
    Remove-ItemProperty -Path $key -Name 'SCRNSAVE.EXE' -ErrorAction SilentlyContinue
    [AsciiSaverSetup.Spi]::SystemParametersInfo(17, 0, [IntPtr]::Zero, $flags) | Out-Null
    if (Test-Path $dest) { Remove-Item $dest -Recurse -Force }
    if ($admin -and (Test-Path $sys)) { Remove-Item $sys -Force }
    elseif (Test-Path $sys) { Write-Host "Run uninstall.cmd as administrator to also remove $sys." }
    Write-Host 'ASCII Screensaver removed.'
    return
}

New-Item -ItemType Directory -Force $dest | Out-Null
Copy-Item (Join-Path $src 'AsciiSaver.scr') $dest -Force
foreach ($f in 'screensaver.txt', 'settings.txt') {
    if (Test-Path (Join-Path $src $f)) { Copy-Item (Join-Path $src $f) (Join-Path $dest $f) -Force }
}
Set-ItemProperty -Path $key -Name 'SCRNSAVE.EXE' -Value (Join-Path $dest 'AsciiSaver.scr')
[AsciiSaverSetup.Spi]::SystemParametersInfo(15, [uint32]$Seconds, [IntPtr]::Zero, $flags) | Out-Null   # timeout
[AsciiSaverSetup.Spi]::SystemParametersInfo(17, 1, [IntPtr]::Zero, $flags) | Out-Null                  # on

if ($admin) {
    Copy-Item (Join-Path $src 'AsciiSaver.scr') $sys -Force
    Write-Host "Also added to Windows' Screen saver list ($sys)."
} else {
    Write-Host "To also show it in Windows' Screen saver list, run install.cmd again as administrator (right-click > Run as administrator)."
}
Write-Host "ASCII Screensaver installed for $env:USERNAME. It starts after $Seconds seconds idle."

# Install both screensavers for the current user. Only one can be active.
param(
    [ValidateRange(1,86400)][int]$Seconds = 88,
    [ValidateSet('Noor','AsciiSaver')][string]$Select = 'Noor',
    [switch]$Uninstall
)
$ErrorActionPreference = 'Stop'
$key = 'HKCU:\Control Panel\Desktop'
$folders = @{
    AsciiSaver = Join-Path $env:LOCALAPPDATA 'AsciiSaver'
    Noor = Join-Path $env:LOCALAPPDATA 'Al-Awrad\Noor'
}
$system = Join-Path $env:WINDIR 'System32'
$admin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not ('AwradSetup.Spi' -as [type])) {
    Add-Type -Namespace AwradSetup -Name Spi -MemberDefinition @"
[DllImport("user32.dll", SetLastError = true)]
public static extern bool SystemParametersInfo(uint action, uint param, System.IntPtr vparam, uint flags);
"@
}
function Set-SaverParameter([uint32]$Action,[uint32]$Value) {
    if (-not [AwradSetup.Spi]::SystemParametersInfo($Action,$Value,[IntPtr]::Zero,3)) {
        throw "Windows rejected screensaver setting $Action."
    }
}
$names = 'AsciiSaver','Noor'
if ($Uninstall) {
    $active = Get-ItemPropertyValue -Path $key -Name 'SCRNSAVE.EXE' -ErrorAction SilentlyContinue
    foreach ($name in $names) {
        $local = Join-Path $folders[$name] "$name.scr"
        $sys = Join-Path $system "$name.scr"
        if ($active -eq $local -or $active -eq $sys) {
            Set-SaverParameter 17 0
            Remove-ItemProperty -Path $key -Name 'SCRNSAVE.EXE'
        }
        if (Test-Path -LiteralPath $local) { Remove-Item -LiteralPath $local -Force }
        if (Test-Path -LiteralPath $sys) {
            if ($admin) { Remove-Item -LiteralPath $sys -Force }
            else { Write-Host "Run uninstall.cmd as administrator to remove $sys." }
        }
    }
    Write-Host 'Removed per-user savers. ASCII art and settings were preserved.'
    return
}
foreach ($file in 'AsciiSaver.scr','Noor.scr','screensaver.txt','settings.txt') {
    if (-not (Test-Path -LiteralPath (Join-Path $PSScriptRoot $file) -PathType Leaf)) {
        throw "Missing $file. Extract the complete download before installing."
    }
}
foreach ($name in $names) {
    $dest = $folders[$name]
    New-Item -ItemType Directory -Force -Path $dest | Out-Null
    $source = Join-Path $PSScriptRoot "$name.scr"
    Copy-Item -LiteralPath $source -Destination $dest -Force
    if ($admin) { Copy-Item -LiteralPath $source -Destination $system -Force }
}
foreach ($file in 'screensaver.txt','settings.txt') {
    $target = Join-Path $folders.AsciiSaver $file
    if (-not (Test-Path -LiteralPath $target)) {
        Copy-Item -LiteralPath (Join-Path $PSScriptRoot $file) -Destination $target
    }
}
Set-ItemProperty -Path $key -Name 'SCRNSAVE.EXE' -Value (Join-Path $folders[$Select] "$Select.scr")
Set-SaverParameter 15 $Seconds
Set-SaverParameter 17 1
Write-Host "Both screensavers installed. $Select starts after $Seconds seconds."
if (-not $admin) { Write-Host 'For both entries in the Windows list, run install.cmd as administrator.' }

<#
.SYNOPSIS
Runs the player's game in a hidden, silent BizHawk and plays a list of actions on it: load a save
state, press buttons, touch the screen, take pictures and dump the main RAM (docs/implementation/trace-kit.md).

.EXAMPLE
powershell -ExecutionPolicy Bypass -File scripts\trace\run.ps1 -Actions C:\temp\actions.txt
#>
param(
    [Parameter(Mandatory)] [string] $Actions,
    # Outside the repository and without spaces: BizHawk's command line breaks on them (ST-20).
    [string] $Work = "$env:TEMP\ap-trace",
    [string] $Rom,
    [int] $TimeoutSeconds = 240
)
$ErrorActionPreference = 'Stop'
$bizhawk = "$env:USERPROFILE\AccessiblePlatinum\BizHawk"
$exe = "$bizhawk\EmuHawk.exe"
$here = $PSScriptRoot

New-Item -ItemType Directory -Force "$Work\out", "$Work\saveram" | Out-Null
Remove-Item "$Work\out\*" -Force -ErrorAction SilentlyContinue

if (-not $Rom) { $Rom = (Get-ChildItem (Join-Path $here '..\..') -Filter *.nds | Select-Object -First 1).FullName }
if (-not $Rom) { throw 'No ROM: pass -Rom, or keep the .nds in the repository root.' }
$romCopy = "$Work\rom.nds"
if (-not (Test-Path $romCopy) -or (Get-Item $romCopy).Length -ne (Get-Item $Rom).Length) { Copy-Item $Rom $romCopy -Force }

# Copies, so a run can never touch the player's slots or saved game.
Get-ChildItem "$bizhawk\NDS\State" -Filter '*.QuickSave?.State' | ForEach-Object {
    if ($_.Name -match 'QuickSave(\d)\.State$') { Copy-Item $_.FullName "$Work\slot$($Matches[1]).State" -Force }
}
Copy-Item "$bizhawk\NDS\SaveRAM\*" "$Work\saveram" -Force -ErrorAction SilentlyContinue

# The player's own settings, but silent, as fast as it can go, never asking to update, and saving the game in $Work.
$utf8 = New-Object Text.UTF8Encoding $false
$config = [IO.File]::ReadAllText("$bizhawk\config.ini", $utf8)
$saveRam = ($Work -replace '\\', '/') + '/saveram'
$config = $config -replace '"SoundEnabled": true', '"SoundEnabled": false' `
    -replace '"Unthrottled": false', '"Unthrottled": true' `
    -replace '"ClockThrottle": true', '"ClockThrottle": false' `
    -replace '"UpdateAutoCheckEnabled": true', '"UpdateAutoCheckEnabled": false' `
    -replace '"Path": "\./SaveRAM"', ('"Path": "' + $saveRam + '"')
[IO.File]::WriteAllText("$Work\config.ini", $config, $utf8)
Copy-Item "$here\actions.lua" "$Work\actions.lua" -Force
Copy-Item $Actions "$Work\actions.txt" -Force
$env:AP_TRACE = $Work -replace '\\', '/'

Add-Type -TypeDefinition @"
using System; using System.Runtime.InteropServices;
public static class HiddenDesktop {
  [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)] public struct SI { public int cb; public string r, desk, title; public int x,y,xs,ys,xc,yc,fill,flags; public short show, cb2; public IntPtr r2, i, o, e; }
  [StructLayout(LayoutKind.Sequential)] public struct PI { public IntPtr p, t; public int pid, tid; }
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern IntPtr CreateDesktop(string n, IntPtr d, IntPtr m, int f, uint access, IntPtr sa);
  [DllImport("kernel32.dll", CharSet=CharSet.Unicode)] public static extern bool CreateProcess(string app, string cmd, IntPtr pa, IntPtr ta, bool inherit, uint flags, IntPtr env, string cwd, ref SI si, out PI pi);
  [DllImport("kernel32.dll")] public static extern uint WaitForSingleObject(IntPtr h, uint ms);
  [DllImport("kernel32.dll")] public static extern bool TerminateProcess(IntPtr h, uint code);
}
"@
# GENERIC_ALL: the desktop is only for this run; nothing the player sees is on it.
$null = [HiddenDesktop]::CreateDesktop('ap-probe', [IntPtr]::Zero, [IntPtr]::Zero, 0, 0x10000000, [IntPtr]::Zero)
$si = New-Object HiddenDesktop+SI
$si.cb = [Runtime.InteropServices.Marshal]::SizeOf($si)
$si.desk = 'ap-probe'
$pi = New-Object HiddenDesktop+PI
$cmd = "`"$exe`" --config `"$Work\config.ini`" --lua `"$Work\actions.lua`" `"$romCopy`""
if (-not [HiddenDesktop]::CreateProcess($exe, $cmd, [IntPtr]::Zero, [IntPtr]::Zero, $false, 0, [IntPtr]::Zero, $bizhawk, [ref]$si, [ref]$pi)) {
    throw 'BizHawk did not start.'
}
if ([HiddenDesktop]::WaitForSingleObject($pi.p, $TimeoutSeconds * 1000) -ne 0) {
    [void][HiddenDesktop]::TerminateProcess($pi.p, 1)
    "Timed out after $TimeoutSeconds s; BizHawk (pid $($pi.pid)) was stopped."
}
Get-Content "$Work\out\log.txt" -ErrorAction SilentlyContinue

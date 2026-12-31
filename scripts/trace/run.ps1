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
    # With the project's tool, as build-tool.ps1 left it: what it says goes into the log.
    [switch] $Tool,
    # Which build of the tool: the folder build-tool.ps1 got as -Target.
    [string] $ToolBuild = "$env:TEMP\ap-trace-tool",
    # Save states by place, for the ones the actions load.
    [string] $States = "$env:USERPROFILE\AccessiblePlatinum-states",
    [int] $TimeoutSeconds = 240
)
$ErrorActionPreference = 'Stop'
$player = "$env:USERPROFILE\AccessiblePlatinum\BizHawk"
$bizhawk = if ($Tool) { "$ToolBuild\BizHawk" } else { $player }
$dll = "$bizhawk\ExternalTools\AccessiblePlatinum.Tool.dll"
if ($Tool -and -not (Test-Path $dll)) { throw 'No tool to trace with: run build-tool.ps1 first.' }
$exe = "$bizhawk\EmuHawk.exe"
$here = $PSScriptRoot

New-Item -ItemType Directory -Force "$Work\out", "$Work\saveram" | Out-Null
Remove-Item "$Work\out\*" -Force -ErrorAction SilentlyContinue

if (-not $Rom) {
    $folders = @((Resolve-Path (Join-Path $here '..\..')).ProviderPath)
    $gitFile = Join-Path $folders[0] '.git'
    if (Test-Path $gitFile -PathType Leaf) {
        # A worktree has no ROM. Its .git is a file: "gitdir: <primary>/.git/worktrees/<name>", a WSL path.
        $primary = (Get-Content $gitFile -Raw).Trim() -replace '^gitdir: ', '' -replace '/\.git/worktrees/.*$', ''
        $folders += ($folders[0] -replace '^(\\\\[^\\]+\\[^\\]+).*$', '$1') + ($primary -replace '/', '\')
    }
    $Rom = (Get-ChildItem $folders -Filter *.nds -ErrorAction SilentlyContinue | Select-Object -First 1).FullName
}
if (-not $Rom) { throw 'No ROM: pass -Rom, or keep the .nds in the repository root.' }
$romCopy = "$Work\rom.nds"
if (-not (Test-Path $romCopy) -or (Get-Item $romCopy).Length -ne (Get-Item $Rom).Length) { Copy-Item $Rom $romCopy -Force }

# Copies, so a run can never touch the player's slots or saved game.
Get-ChildItem "$player\NDS\State" -Filter '*.QuickSave?.State' | ForEach-Object {
    if ($_.Name -match 'QuickSave(\d)\.State$') { Copy-Item $_.FullName "$Work\slot$($Matches[1]).State" -Force }
}
Copy-Item "$player\NDS\SaveRAM\*" "$Work\saveram" -Force -ErrorAction SilentlyContinue

# The player's own settings, but silent, as fast as it can go, never asking to update, and saving the game in $Work.
$utf8 = New-Object Text.UTF8Encoding $false
$config = [IO.File]::ReadAllText("$player\config.ini", $utf8)
$saveRam = ($Work -replace '\\', '/') + '/saveram'
$config = $config -replace '"SoundEnabled": true', '"SoundEnabled": false' `
    -replace '"Unthrottled": false', '"Unthrottled": true' `
    -replace '"ClockThrottle": true', '"ClockThrottle": false' `
    -replace '"UpdateAutoCheckEnabled": true', '"UpdateAutoCheckEnabled": false' `
    -replace '"Path": "\./SaveRAM"', ('"Path": "' + $saveRam + '"')
$openTool = ''
if ($Tool) {
    # BizHawk asks before it runs a tool whose hash its settings do not hold.
    $trusted = '"TrustedExtTools": { "' + $dll.Replace('\', '\\') + '": "SHA512:' + (Get-FileHash $dll -Algorithm SHA512).Hash + '" }'
    $config = [regex]::Replace($config, '(?s)"TrustedExtTools": \{.*?\}', [Text.RegularExpressions.MatchEvaluator] { $trusted })
    $openTool = '--open-ext-tool-dll AccessiblePlatinum.Tool '
}
[IO.File]::WriteAllText("$Work\config.ini", $config, $utf8)
Copy-Item "$here\actions.lua" "$Work\actions.lua" -Force
Copy-Item $Actions "$Work\actions.txt" -Force
$saved = @()
$loaded = @()
foreach ($line in Get-Content $Actions) {
    if ($line -match '^save\s+(\S+)') { $saved += $Matches[1] }
    if ($line -match '^load\s+(\S+)' -and $saved -notcontains $Matches[1]) { $loaded += $Matches[1] }
}
foreach ($name in $loaded | Select-Object -Unique) {
    if (Test-Path "$States\$name") { Copy-Item "$States\$name" $Work -Force }
}
# States saved by an earlier run and kept next to the actions: they win over the collection's.
Get-ChildItem (Split-Path (Resolve-Path $Actions).ProviderPath -Parent) -Filter *.State | Copy-Item -Destination $Work -Force
$missing = @($loaded | Where-Object { -not (Test-Path "$Work\$_") } | Select-Object -Unique)
if ($missing) { throw "No state $($missing -join ', '): not next to the actions, in $States or in $Work." }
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
# One per work folder, so several runs can go at once.
$desktop = Split-Path $Work -Leaf
# GENERIC_ALL: the desktop is only for this run; nothing the player sees is on it.
$null = [HiddenDesktop]::CreateDesktop($desktop, [IntPtr]::Zero, [IntPtr]::Zero, 0, 0x10000000, [IntPtr]::Zero)
$si = New-Object HiddenDesktop+SI
$si.cb = [Runtime.InteropServices.Marshal]::SizeOf($si)
$si.desk = $desktop
$pi = New-Object HiddenDesktop+PI
$cmd = "`"$exe`" --config `"$Work\config.ini`" $openTool--lua `"$Work\actions.lua`" `"$romCopy`""
if (-not [HiddenDesktop]::CreateProcess($exe, $cmd, [IntPtr]::Zero, [IntPtr]::Zero, $false, 0, [IntPtr]::Zero, $bizhawk, [ref]$si, [ref]$pi)) {
    throw 'BizHawk did not start.'
}
if ([HiddenDesktop]::WaitForSingleObject($pi.p, $TimeoutSeconds * 1000) -ne 0) {
    [void][HiddenDesktop]::TerminateProcess($pi.p, 1)
    "Timed out after $TimeoutSeconds s; BizHawk (pid $($pi.pid)) was stopped."
}
Get-Content "$Work\out\log.txt" -Encoding UTF8 -ErrorAction SilentlyContinue

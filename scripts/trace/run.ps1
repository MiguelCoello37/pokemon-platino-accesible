<#
.SYNOPSIS
Runs the player's game in a hidden, silent BizHawk and plays a list of actions on it: load a save
state, press buttons, touch the screen, take pictures, dump the main RAM, log fields of it in every frame and
wait for what happens (docs/implementation/trace-kit.md). Fails, saying which line, when an action can't be done.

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
    [int] $TimeoutSeconds = 240,
    # How many runs' results stay in $Work, this one's among them; a dump is 4 MiB.
    [ValidateRange(1, 1000)] [int] $Keep = 10
)
$ErrorActionPreference = 'Stop'
$player = "$env:USERPROFILE\AccessiblePlatinum\BizHawk"
$bizhawk = if ($Tool) { "$ToolBuild\BizHawk" } else { $player }
$dll = "$bizhawk\ExternalTools\AccessiblePlatinum.Tool.dll"
if ($Tool -and -not (Test-Path $dll)) { throw 'No tool to trace with: run build-tool.ps1 first.' }
$exe = "$bizhawk\EmuHawk.exe"
$here = $PSScriptRoot

# Each run's results are in a folder of their own, and "out" is a link to the last one's.
$out = "$Work\out"
$runs = "$Work\runs"
New-Item -ItemType Directory -Force $runs, "$Work\saveram" | Out-Null
if (Test-Path $out) {
    $old = Get-Item $out
    # Deletes the link alone; Remove-Item would go into the folder it leads to.
    if ($old.Attributes -band [IO.FileAttributes]::ReparsePoint) { [IO.Directory]::Delete($out) }
    else { Move-Item $out "$runs\$($old.LastWriteTime.ToString('yyyyMMdd-HHmmss-fff'))" }
}
# Runs that failed before playing anything left theirs empty.
$earlier = @(Get-ChildItem $runs -Directory | Sort-Object Name -Descending)
$empty = @($earlier | Where-Object { -not (Get-ChildItem $_.FullName -Force | Select-Object -First 1) })
@($empty) + @($earlier | Where-Object { $empty -notcontains $_ } | Select-Object -Skip ($Keep - 1)) | ForEach-Object { Remove-Item $_.FullName -Recurse -Force }
$results = "$runs\$(Get-Date -Format 'yyyyMMdd-HHmmss-fff')"
New-Item -ItemType Directory $results | Out-Null
New-Item -ItemType Junction -Path $out -Target $results | Out-Null
# One that an earlier run asked for and no tool pressed.
foreach ($request in "$Work\key.txt", "$Work\why.txt") { if (Test-Path $request) { Remove-Item $request } }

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
$env:AP_TRACE_TOOL = if ($Tool) { '1' } else { '0' }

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
$problem = $null
if ([HiddenDesktop]::WaitForSingleObject($pi.p, $TimeoutSeconds * 1000) -ne 0) {
    [void][HiddenDesktop]::TerminateProcess($pi.p, 1)
    $problem = "Timed out after $TimeoutSeconds s; BizHawk (pid $($pi.pid)) was stopped."
}
$log = @(Get-Content "$results\log.txt" -Encoding UTF8 -ErrorAction SilentlyContinue)
$log
"Results: $results"
if (-not $problem) {
    $problem = $log | Where-Object { $_ -clike 'FAILED line *' } | Select-Object -First 1
    if (-not $problem -and -not ($log -cmatch '^END @')) { $problem = 'BizHawk closed before the end of the actions.' }
}
# Not a throw, which would bury it under where in this script it happened.
if ($problem) { [Console]::Error.WriteLine($problem); exit 1 }
exit 0

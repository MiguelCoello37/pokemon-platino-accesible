<#
.SYNOPSIS
The collection of save states to trace with, named by place, in %USERPROFILE%\AccessiblePlatinum-states: lists it, or
adds one to it. A list of actions loads any of them by its name: load hearthome-gym-entrance.State.

.EXAMPLE
powershell -ExecutionPolicy Bypass -File scripts\trace\states.ps1 list gym
.EXAMPLE
powershell -ExecutionPolicy Bypass -File scripts\trace\states.ps1 add -From 3 -Name eterna-gym-entrance -About "Before the first trainer."
#>
param(
    [Parameter(Mandatory, Position = 0)] [ValidateSet('list', 'add')] [string] $Command,
    # list: only the states with this text in any column.
    [Parameter(Position = 1)] [string] $Text = '',
    # add: a .State file, or the number of one of the player's slots.
    [string] $From,
    [string] $Name,
    [string] $About = '',
    # add: where it came from, when the file's path says little.
    [string] $Origin,
    # add: plays it in this build of the tool instead of in the player's BizHawk.
    [string] $ToolBuild,
    [string] $Rom,
    # Outside the repository, which never holds the game, and outside the player's own folder.
    [string] $States = "$env:USERPROFILE\AccessiblePlatinum-states"
)
$ErrorActionPreference = 'Stop'
$table = "$States\states.tsv"
$utf8 = New-Object Text.UTF8Encoding $false

if ($Command -eq 'list') {
    if (-not (Test-Path $table)) { throw "No collection yet in $States." }
    Import-Csv $table -Delimiter "`t" -Encoding UTF8 |
        Where-Object { ($_.PSObject.Properties.Value -join ' ').IndexOf($Text, [StringComparison]::OrdinalIgnoreCase) -ge 0 } |
        ForEach-Object { "$($_.name): $(if ($_.map) { "map $($_.map), tile $($_.tile). " })$($_.about)" }
    return
}

if (-not $From -or -not $Name) { throw 'add needs -From and -Name.' }
if ($Name -cnotmatch '^[a-z0-9]+(-[a-z0-9]+)*$') { throw "Not a name: $Name. Lower-case words joined with -, the place first: eterna-gym-entrance." }
$stored = "$States\$Name.State"
if (Test-Path $stored) { throw "There is already a state named $Name; pick another name." }
$source = $From
if ($From -match '^[1-9]$') {
    $source = "slot $From"
    $From = (Get-ChildItem "$env:USERPROFILE\AccessiblePlatinum\BizHawk\NDS\State" -Filter "*.QuickSave$From.State" | Select-Object -First 1).FullName
    if (-not $From) { throw "The player's $source is empty." }
}
if (-not (Test-Path $From -PathType Leaf)) { throw "No such file: $From" }

# Played before it is stored: one that doesn't load would stop every trace that uses it.
$work = "$env:TEMP\ap-states-add"
$new = "$work-new"
if (Test-Path $new) { Remove-Item $new -Recurse -Force }
New-Item -ItemType Directory $new | Out-Null
Copy-Item $From "$new\new.State"
[IO.File]::WriteAllLines("$new\actions.txt", [string[]] ('wait 300', 'load new.State', 'wait 30', 'probe new', "shot $Name"), $utf8)
$run = @{ Actions = "$new\actions.txt"; Work = $work; TimeoutSeconds = 90 }
if ($Rom) { $run.Rom = $Rom }
if ($ToolBuild) { $run.Tool, $run.ToolBuild = $true, $ToolBuild }
if (-not $Origin) { $Origin = $source }
$place = & "$PSScriptRoot\run.ps1" @run | Where-Object { $_ -cmatch '^PROBE new (.*)$' } | ForEach-Object { $Matches[1] }
if (-not $place) { throw "BizHawk doesn't load $From; it was not added." }
$map, $tile = if ($place -match '^map (\d+) tile (\S+)$') { $Matches[1], $Matches[2] } else { '', '' }

New-Item -ItemType Directory -Force $States | Out-Null
if (-not (Test-Path $table)) { [IO.File]::WriteAllText($table, "name`tmap`ttile`tabout`torigin`tdate`r`n", $utf8) }
Copy-Item $From $stored
$row = $Name, $map, $tile, ($About -replace '\s+', ' '), $Origin, (Get-Item $From).LastWriteTime.ToString('yyyy-MM-dd')
[IO.File]::AppendAllText($table, ($row -join "`t") + "`r`n", $utf8)
"Added ${Name}: $place. Its picture: $work\out\$Name.png"

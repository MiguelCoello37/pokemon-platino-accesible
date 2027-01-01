<#
.SYNOPSIS
Plays the player's game live, hidden and silent, from separate commands: the game stands still between two of them
(docs/implementation/trace-kit.md). Each prints only what was said, what was asked for and where the game is.

.EXAMPLE
powershell -ExecutionPolicy Bypass -File scripts\trace\live.ps1 start -State hearthome-pokecenter-counter
.EXAMPLE
powershell -ExecutionPolicy Bypass -File scripts\trace\live.ps1 do "press X" "wait 30" "shot menu"
.EXAMPLE
powershell -ExecutionPolicy Bypass -File scripts\trace\live.ps1 store hearthome-start-menu "The start menu, open."
.EXAMPLE
powershell -ExecutionPolicy Bypass -File scripts\trace\live.ps1 stop
#>
param(
    # "host" is this script's own: the process that start leaves looking after BizHawk.
    [Parameter(Mandatory, Position = 0)] [ValidateSet('start', 'do', 'store', 'stop', 'host')] [string] $Command,
    # do: one action in each. store: the state's name and what it is good for.
    [Parameter(Position = 1, ValueFromRemainingArguments)] [string[]] $Lines = @(),
    # Another name is another game, at the same time.
    [ValidatePattern('^[a-z0-9-]+$')] [string] $Name = 'main',
    # start: the state to begin with; without it, the game begins at its title, with a copy of the player's saved game.
    [string] $State,
    # start: a list of actions to play first, instead of -State.
    [string] $Actions,
    [string] $Rom,
    [string] $ToolBuild = "$env:TEMP\ap-trace-tool",
    [string] $States = "$env:USERPROFILE\AccessiblePlatinum-states",
    # start: closes the game after this long with nothing asked of it.
    [ValidateRange(1, 600)] [int] $IdleMinutes = 20,
    # A command that takes longer fails, and the game waits where it was.
    [ValidateRange(1, 3600)] [int] $TimeoutSeconds = 100
)
$ErrorActionPreference = 'Stop'
$utf8 = New-Object Text.UTF8Encoding $false
# What the game says has accents.
[Console]::OutputEncoding = $utf8
$work = "$env:TEMP\ap-live-$Name"
$sessionFile = "$work\session.json"
$hostLog = "$work\host.log"
$readUpTo = "$work\read.txt"
$request = "$work\live.txt"
$MaxLines = 40

if ($Command -eq 'host') {
    $run = @{ Actions = $Actions; Work = $work; ToolBuild = $ToolBuild; States = $States; Tool = $true; Live = $true; IdleMinutes = $IdleMinutes; TimeoutSeconds = $TimeoutSeconds }
    if ($Rom) { $run.Rom = $Rom }
    try { & "$PSScriptRoot\run.ps1" @run *> $hostLog } catch { Add-Content $hostLog "$_" -Encoding Unicode }
    return
}

# Not a throw, which would bury it under where in this script it happened.
function Stop-Here([string] $Why) { [Console]::Error.WriteLine($Why); exit 1 }

function Get-Session { if (Test-Path $sessionFile) { Get-Content $sessionFile -Raw | ConvertFrom-Json } }

# Windows gives the numbers of closed processes to new ones: the time tells them apart.
function Get-Game($Session) {
    if (-not $Session) { return }
    Get-Process -Id $Session.pid -ErrorAction SilentlyContinue | Where-Object { $_.StartTime.ToFileTimeUtc() -eq $Session.started }
}

# What the log has after what an earlier command printed, in whole lines.
function Read-News($Session) {
    $log = "$($Session.results)\log.txt"
    if (-not (Test-Path $log)) { return }
    $from = if (Test-Path $readUpTo) { [long] [IO.File]::ReadAllText($readUpTo) } else { 0 }
    $stream = [IO.File]::Open($log, 'Open', 'Read', 'ReadWrite')
    try {
        $null = $stream.Seek($from, 'Begin')
        $bytes = New-Object byte[] ($stream.Length - $from)
        $length = $stream.Read($bytes, 0, $bytes.Length)
    } finally { $stream.Dispose() }
    $end = if ($length) { [Array]::LastIndexOf($bytes, [byte] 10, $length - 1) + 1 } else { 0 }
    if ($end -eq 0) { return }
    [IO.File]::WriteAllText($readUpTo, "$($from + $end)")
    $utf8.GetString($bytes, 0, $end - 1).TrimEnd("`r") -split "`r?`n"
}

# The log without what the one who asked knows already, as the actions' own lines, nor what is long in an answer to why:
# the screens that are not there and the keys that no screen takes, which its .txt has.
function Show-News([string[]] $News, [string[]] $Asked, $Session) {
    $shown = @(foreach ($line in $News) {
        $line = $line -replace '^\[\d+\] ', ''
        if ($Asked -ccontains ($line -replace ' @\d+$', '') -or $line -cmatch '^WHY (  no |done|.*: (the screens|what T says|the keys),? |  (?!RepeatPage)[\w, ]+: no screen answers)') { continue }
        $line -creplace '^DONE \S+ ', '= '
    })
    if ($shown.Count -gt $MaxLines) {
        $shown[0..($MaxLines - 11)]
        "... $($shown.Count - $MaxLines) lines more, in $($Session.results)\log.txt"
        $shown[-10..-1]
    }
    else { $shown }
    foreach ($line in $Asked) {
        if ($line -cnotmatch '^(shot|why) (\S+)$') { continue }
        $file = "$($Session.results)\$($Matches[2])$(if ($Matches[1] -ceq 'shot') { '.png' } else { '.txt' })"
        if (Test-Path $file) { $file }
    }
}

# Waits for the answer to a command; gives back whether it went well.
function Wait-Answer([string] $Id, [string[]] $Asked, $Session) {
    $news = @()
    # Past its own time the game fails the command by itself: this is for a BizHawk that no longer answers.
    $limit = (Get-Date).AddSeconds($TimeoutSeconds + 30)
    while ($true) {
        $ended = -not (Get-Game $Session)
        $news += @(Read-News $Session)
        $answered = [bool] ($news -clike "DONE $Id *")
        if ($answered -or $ended -or (Get-Date) -gt $limit) { break }
        Start-Sleep -Milliseconds 50
    }
    Show-News $news $Asked $Session | Out-Host
    if ($answered) { return -not ($news -clike 'FAILED line *') }
    if ($ended) { [Console]::Error.WriteLine('The game closed before it answered.') }
    else { [Console]::Error.WriteLine('BizHawk does not answer: stop it.') }
    return $false
}

function Send-Lines([string[]] $Asked, $Session) {
    # An earlier command whose shell was stopped may still be waiting for its turn.
    $limit = (Get-Date).AddSeconds($TimeoutSeconds)
    while ((Test-Path $request) -and (Get-Game $Session) -and (Get-Date) -lt $limit) { Start-Sleep -Milliseconds 50 }
    $id = [guid]::NewGuid().ToString('N').Substring(0, 8)
    [IO.File]::WriteAllText("$request.new", ((@("$id $TimeoutSeconds") + $Asked) -join "`n") + "`n", $utf8)
    # In one go, so that the game never reads half of it.
    Move-Item "$request.new" $request -Force
    Wait-Answer $id $Asked $Session
}

function Get-StateFile([string] $Text) { if ($Text -like '*.State') { $Text } else { "$Text.State" } }

# Puts the states the lines load where the game looks for them, and what the collection doesn't have next to the list
# of what was played, which then can be played again by itself.
function Copy-States([string[]] $Asked, $Session) {
    $saved = @()
    foreach ($line in $Asked) {
        if ($line -cnotmatch '^(save|load)\s+(\S+)$') { continue }
        $action, $file = $Matches[1], $Matches[2]
        if ($file -match '[\\/:]') { Stop-Here "A state's name, without its folder: $file" }
        $collected = Test-Path "$States\$file"
        if ($action -ceq 'save') {
            if ($collected) { Stop-Here "The collection has a $file already: save it with another name." }
            $saved += $file
        }
        elseif ($saved -contains $file) { continue }
        elseif ($collected) { Copy-Item "$States\$file" $work -Force }
        elseif (Test-Path "$work\$file") { Copy-Item "$work\$file" $Session.results -Force }
        else { Stop-Here "No state ${file}: neither in $States nor saved in $work." }
    }
}

# One command at a time for each game; the lock goes with the process that holds it.
$lock = New-Object Threading.Mutex $false, "ap-live-$Name"
try { $free = $lock.WaitOne([TimeSpan]::FromSeconds($TimeoutSeconds)) } catch [Threading.AbandonedMutexException] { $free = $true }
if (-not $free) { Stop-Here 'Another command is still running on this game.' }

$session = Get-Session
$game = Get-Game $session

if ($Command -eq 'start') {
    if ($game) { Stop-Here "A game named $Name is open since $($game.StartTime.ToString('HH:mm')). Go on with it or stop it if it is yours; if not, pass another -Name." }
    if ($State -and $Actions) { Stop-Here '-State or -Actions, not both.' }
    New-Item -ItemType Directory -Force "$work\start" | Out-Null
    foreach ($old in $sessionFile, $readUpTo, $request, $hostLog) { if (Test-Path $old) { Remove-Item $old } }
    if (-not $Actions) {
        $Actions = "$work\start\start.txt"
        # BizHawk starts the tool a second time within these frames (docs/implementation/trace-kit.md).
        $first = @('wait 600')
        if ($State) { $first += "load $(Get-StateFile $State)" }
        [IO.File]::WriteAllLines($Actions, [string[]] $first, $utf8)
    }
    $arguments = "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`" host -Name $Name -Actions `"$((Resolve-Path $Actions).ProviderPath)`" -ToolBuild `"$ToolBuild`" -States `"$States`" -IdleMinutes $IdleMinutes -TimeoutSeconds $TimeoutSeconds"
    if ($Rom) { $arguments += " -Rom `"$Rom`"" }
    # Without redirecting here: the new process would keep this one's output open, and whoever reads it would wait for ever.
    $keeper = Start-Process powershell -PassThru -WindowStyle Hidden -ArgumentList $arguments
    while (-not (Test-Path $sessionFile) -and -not $keeper.HasExited) { Start-Sleep -Milliseconds 100 }
    $session = Get-Session
    if (-not $session) { Stop-Here "BizHawk was not started. $(Get-Content $hostLog -Raw -ErrorAction SilentlyContinue)" }
    $went = Wait-Answer 'start' @(Get-Content $Actions -Encoding UTF8) $session
    if (-not $went) { exit 1 }
    exit 0
}

if (-not $game) {
    $last = if ($session) { Get-Content "$($session.results)\log.txt" -Encoding UTF8 -Tail 2 -ErrorAction SilentlyContinue }
    if ($Command -eq 'stop') { "No game named $Name is open."; exit 0 }
    Stop-Here "No game named $Name is open: start one. $(if ($last) { "The last one ended with: $($last -join ' / ')" })"
}

switch ($Command) {
    'do' {
        $asked = @($Lines | ForEach-Object { $_.Trim() } | Where-Object { $_ })
        Copy-States $asked $session
        $went = Send-Lines $asked $session
    }
    'store' {
        if ($Lines.Count -ne 2) { Stop-Here 'store needs a name and, in quotes, what the state is good for.' }
        $file = Get-StateFile $Lines[0]
        $about = $Lines[1]
        $asked = @("save $file")
        Copy-States $asked $session
        $went = Send-Lines $asked $session
        if ($went) {
            $played = @(Get-Content "$($session.results)\played.txt" -Encoding UTF8)
            # Whoever uses the state has to know that the game may not get there by itself.
            $altered = @($played | Where-Object { $_ -cmatch '^(set|put|team|repel on|calm on)\b' } | ForEach-Object { ($_ -split ' ')[0] } | Select-Object -Unique)
            if ($altered) { $about += " Altered on the way: $($altered -join ', ')." }
            & "$PSScriptRoot\states.ps1" add -From "$work\$file" -Name ($file -replace '\.State$', '') -About $about -Origin 'played live' -ToolBuild $ToolBuild -States $States
        }
    }
    'stop' {
        [IO.File]::WriteAllText("$request.new", "stop 0`n", $utf8)
        Move-Item "$request.new" $request -Force
        if (-not $game.WaitForExit(20000)) {
            # By the number and time it was started with, never by its name: another may be the player's.
            $game.Kill()
            'BizHawk did not close by itself and was stopped.'
        }
        Show-News @(Read-News $session) @() $session
        "To play it again: $($session.results)\played.txt"
        $went = $true
    }
}
if (-not $went) { exit 1 }
exit 0

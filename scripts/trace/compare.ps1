<#
.SYNOPSIS
Plays the same lists of actions with two versions of the tool, on the real game, hidden and silent, and
prints only what the player would hear differently (docs/implementation/trace-kit.md).
Exits with 0 when both say the same, 1 when they differ and 2 when they could not be compared.

.EXAMPLE
powershell -ExecutionPolicy Bypass -File scripts\trace\compare.ps1
What this checkout says, as it is now, against main.

.EXAMPLE
powershell -ExecutionPolicy Bypass -File scripts\trace\compare.ps1 -Before main~3 -After main -Lists C:\temp\st-97
#>
param(
    # A commit, a branch or a tag; or a checkout's folder.
    [string] $Before = 'main',
    [string] $After = (Split-Path (Split-Path $PSScriptRoot -Parent) -Parent),
    # A list of actions, or a folder of them.
    [string] $Lists = "$PSScriptRoot\tours",
    [string] $Rom,
    # Each is a BizHawk going as fast as it can.
    [ValidateRange(1, 8)] [int] $AtOnce = 4,
    [int] $TimeoutSeconds = 240
)
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = New-Object Text.UTF8Encoding $false
$repository = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$exported = 'src', 'third_party', 'Directory.Build.props', 'Directory.Packages.props', 'global.json', '.editorconfig'

# Windows' git refuses a checkout inside WSL ("dubious ownership"), so git runs where the checkout is.
function Invoke-Git([string[]] $Arguments) {
    if ($repository -match '^\\\\wsl(?:\.localhost|\$)\\([^\\]+)(\\.*)$') {
        $distribution = $Matches[1]
        $folder = $Matches[2] -replace '\\', '/'
        & wsl.exe -d $distribution --cd $folder -e git @Arguments
    }
    else { & git -C $repository @Arguments }
    if ($LASTEXITCODE -ne 0) { throw "git $($Arguments -join ' ') failed." }
}

function Get-GitPath([string] $Path) {
    if ($repository -notlike '\\wsl*') { return $Path }
    '/mnt/' + $Path.Substring(0, 1).ToLower() + ($Path.Substring(2) -replace '\\', '/')
}

# Starts building a version into its own folder, or nothing if that commit is already there.
function Start-Build([string] $Side, [string] $Version) {
    $target = "$env:TEMP\ap-compare-tool-$Side"
    $stamp = "$target\built.txt"
    $build = [pscustomobject]@{ Side = $Side; Version = $Version; Target = $target; Stamp = $stamp; Key = $null; Process = $null; Log = "$target.log" }
    if (Test-Path $Version -PathType Container) { $checkout = (Resolve-Path $Version).ProviderPath }
    else {
        $commit = Invoke-Git @('rev-parse', '--verify', '--quiet', "$Version^{commit}")
        $kit = (Get-FileHash "$PSScriptRoot\build-tool.ps1", "$PSScriptRoot\TraceSpeech.cs").Hash -join ' '
        $build.Key = "$commit $kit"
        $build.Version = "$Version ($($commit.Substring(0, 7)))"
        if ((Test-Path $stamp) -and (Get-Content $stamp) -eq $build.Key) { return $build }
        $checkout = "$env:TEMP\ap-compare-code-$Side"
        $tar = "$checkout.tar"
        Invoke-Git (@('archive', '--format=tar', '-o', (Get-GitPath $tar), $commit) + $exported)
        if (Test-Path $checkout) { Remove-Item $checkout -Recurse -Force }
        New-Item -ItemType Directory $checkout | Out-Null
        & "$env:SystemRoot\System32\tar.exe" -xf $tar -C $checkout
        if ($LASTEXITCODE -ne 0) { throw "Could not unpack $Version." }
        Remove-Item $tar
    }
    # Gone until the build is good, so a failed one is never taken for this commit.
    if (Test-Path $stamp) { Remove-Item $stamp }
    $arguments = "-ExecutionPolicy Bypass -File `"$PSScriptRoot\build-tool.ps1`" -Checkout `"$checkout`" -Target `"$target`" -WithoutWhy"
    $build.Process = Start-Process powershell -PassThru -WindowStyle Hidden -ArgumentList $arguments -RedirectStandardOutput $build.Log -RedirectStandardError "$($build.Log).err"
    # Without reading it now, ExitCode is empty later.
    $null = $build.Process.Handle
    $build
}

function Complete-Build($Build) {
    if (-not $Build.Process) { return }
    $Build.Process.WaitForExit()
    if ($Build.Process.ExitCode -ne 0) {
        throw "$($Build.Version) did not build:`n" + ((Get-Content $Build.Log, "$($Build.Log).err" | Select-Object -Last 15) -join "`n")
    }
    if ($Build.Key) { Set-Content $Build.Stamp $Build.Key }
}

function Start-Run($Job, [int] $Slot) {
    $work = "$env:TEMP\ap-compare-$Slot"
    # What another list left there must not pass for a state this one lacks.
    if (Test-Path $work) { Get-ChildItem $work -Filter *.State | Remove-Item -Force }
    if (Test-Path "$work\out\log.txt") { Remove-Item "$work\out\log.txt" }
    $arguments = "-ExecutionPolicy Bypass -File `"$PSScriptRoot\run.ps1`" -Tool -ToolBuild `"$($Job.Build.Target)`" -Actions `"$($Job.List.FullName)`" -Work `"$work`" -TimeoutSeconds $TimeoutSeconds"
    if ($Rom) { $arguments += " -Rom `"$Rom`"" }
    $Job.Slot = $Slot
    $Job.Process = Start-Process powershell -PassThru -WindowStyle Hidden -ArgumentList $arguments -RedirectStandardOutput "$work.log" -RedirectStandardError "$work.err"
    $null = $Job.Process.Handle
}

# What was said during each action. The frame numbers are left out: BizHawk starts the tool a second time some
# frames sooner or later in each run, and nobody hears it (seen in 10 of the 11 lists of ST-95).
function Read-Run($Job) {
    $work = "$env:TEMP\ap-compare-$($Job.Slot)"
    if ($Job.Process.ExitCode -ne 0) { $Job.Problem = ((Get-Content "$work.err" | Select-Object -First 4) -join ' ') -creplace ' (En|At) (\\\\|[A-Za-z]:).*$', ''; return }
    $timeout = Get-Content "$work.log" -Encoding UTF8 | Where-Object { $_ -like 'Timed out*' }
    if ($timeout) { $Job.Problem = "$timeout"; return }
    if (-not (Test-Path "$work\out\log.txt")) { $Job.Problem = 'BizHawk left no log.'; return }
    $actions = @(Get-Content $Job.List.FullName -Encoding UTF8 | Where-Object { $_ -match '^\S' -and $_ -notmatch '^#' })
    $spoken = 0
    $during = New-Object Collections.Generic.List[string]
    foreach ($line in Get-Content "$work\out\log.txt" -Encoding UTF8) {
        if ($line -match '^\[\d+\] (SAY[!+] .*|silence)$') { $during.Add($Matches[1]); if ($Matches[1] -ne 'silence') { $spoken++ } }
        elseif ($line -match 'unknown action|unknown key|never opened') { $Job.Problem = $line; return }
        elseif ($Job.Said.Count -lt $actions.Count -and $line.StartsWith("$($actions[$Job.Said.Count]) @")) {
            $Job.Said.Add($during.ToArray())
            $during.Clear()
        }
    }
    if ($Job.Said.Count -ne $actions.Count) { $Job.Problem = "BizHawk closed after $($Job.Said.Count) of $($actions.Count) actions." }
    elseif ($spoken -eq 0) { $Job.Problem = 'The tool said nothing at all.' }
    $Job.Actions = $actions
    $Job.Spoken = $spoken
}

$mutex = New-Object Threading.Mutex $false, 'ap-compare'
$owned = $false
$code = 0
$jobs = @()
$builds = @()
try {
    $files = @(Get-ChildItem $Lists -Filter *.txt -File | Sort-Object Name)
    if (-not $files) { throw "No list of actions (*.txt) in $Lists." }
    # The builds and the work folders are shared by every checkout of this machine.
    try { $owned = $mutex.WaitOne(0) } catch [Threading.AbandonedMutexException] { $owned = $true }
    if (-not $owned) {
        'Another comparison is running; waiting for it.'
        try { $owned = $mutex.WaitOne(600000) } catch [Threading.AbandonedMutexException] { $owned = $true }
        if (-not $owned) { throw 'The other comparison did not end in 10 minutes.' }
    }

    $builds += Start-Build 'before' $Before
    $builds += Start-Build 'after' $After
    foreach ($build in $builds) { Complete-Build $build }
    "before: $($builds[0].Version)"
    "after:  $($builds[1].Version)"

    $jobs = @(foreach ($file in $files) {
            foreach ($build in $builds) {
                [pscustomobject]@{ List = $file; Build = $build; Slot = 0; Process = $null; Read = $false; Problem = $null; Actions = @(); Spoken = 0; Said = New-Object Collections.Generic.List[object] }
            }
        })
    while ($jobs | Where-Object { -not $_.Read }) {
        foreach ($job in $jobs | Where-Object { $_.Process -and -not $_.Read -and $_.Process.HasExited }) { Read-Run $job; $job.Read = $true }
        $busy = @($jobs | Where-Object { $_.Process -and -not $_.Read } | ForEach-Object { $_.Slot })
        $free = @(1..$AtOnce | Where-Object { $busy -notcontains $_ })
        $waiting = @($jobs | Where-Object { -not $_.Process })
        for ($i = 0; $i -lt [Math]::Min($free.Count, $waiting.Count); $i++) { Start-Run $waiting[$i] $free[$i] }
        Start-Sleep -Milliseconds 200
    }

    foreach ($file in $files) {
        $old, $new = $jobs | Where-Object { $_.List.FullName -eq $file.FullName }
        $broken = @($old, $new | Where-Object { $_.Problem })
        if ($broken) {
            $code = 2
            "$($file.BaseName): COULD NOT COMPARE"
            foreach ($job in $broken) { "  $($job.Build.Side): $($job.Problem)" }
            continue
        }
        $differences = @(for ($i = 0; $i -lt $old.Actions.Count; $i++) {
                if (($old.Said[$i] -join "`n") -cne ($new.Said[$i] -join "`n")) {
                    "  action $($i + 1), $($old.Actions[$i])"
                    $old.Said[$i] | ForEach-Object { "    before: $_" }
                    $new.Said[$i] | ForEach-Object { "    after:  $_" }
                }
            })
        $count = @($differences | Where-Object { $_ -like '  action *' }).Count
        if ($count -eq 0) { "$($file.BaseName): same, $($old.Spoken) texts" }
        else {
            if ($code -eq 0) { $code = 1 }
            "$($file.BaseName): DIFFERENT in $count of $($old.Actions.Count) actions"
            $differences
        }
    }
}
catch {
    "COULD NOT COMPARE: $($_.Exception.Message)"
    $code = 2
}
finally {
    # A build still going when something else failed; the runs stop their own BizHawk.
    foreach ($process in $builds.Process | Where-Object { $_ }) { $process.WaitForExit() }
    foreach ($process in $jobs.Process | Where-Object { $_ }) { $process.WaitForExit() }
    if ($owned) { $mutex.ReleaseMutex() }
}
exit $code

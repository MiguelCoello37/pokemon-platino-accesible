<#
.SYNOPSIS
Runs every list of actions (*.txt) of a folder at once, each in its own work folder and hidden desktop,
and prints their logs without the waits (docs/implementation/trace-kit.md).

.EXAMPLE
powershell -ExecutionPolicy Bypass -File scripts\trace\run-all.ps1 -Folder C:\temp\st-90 -Tool
#>
param(
    [Parameter(Mandatory)] [string] $Folder,
    [switch] $Tool,
    [string] $Rom,
    [int] $TimeoutSeconds = 240
)
$ErrorActionPreference = 'Stop'
$runs = foreach ($list in Get-ChildItem $Folder -Filter *.txt) {
    $work = "$env:TEMP\ap-trace-$($list.BaseName)"
    $arguments = "-ExecutionPolicy Bypass -File `"$PSScriptRoot\run.ps1`" -Actions `"$($list.FullName)`" -Work `"$work`" -TimeoutSeconds $TimeoutSeconds"
    if ($Tool) { $arguments += ' -Tool' }
    if ($Rom) { $arguments += " -Rom `"$Rom`"" }
    $process = Start-Process powershell -PassThru -WindowStyle Hidden -ArgumentList $arguments -RedirectStandardOutput "$work.log" -RedirectStandardError "$work.err"
    [pscustomobject]@{ Name = $list.BaseName; Work = $work; Process = $process }
}
$runs.Process | Wait-Process
foreach ($run in $runs) {
    "##### $($run.Name)"
    Get-Content "$($run.Work).err"
    Get-Content "$($run.Work).log" | Where-Object { $_ -like 'Results: *' }
    Get-Content "$($run.Work)\out\log.txt" -Encoding UTF8 -ErrorAction SilentlyContinue | Where-Object { $_ -notmatch '^wait ' }
}

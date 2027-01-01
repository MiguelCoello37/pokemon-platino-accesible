<#
Installs the tool's two DLLs, built from a checkout, in the player's own BizHawk for a by-ear check:
builds the launcher (which builds the tool), keeps the DLLs there under a dated folder, copies the new ones and
records which checkout and commit they came from, and whether it had uncommitted changes, in installed.json next to them.

If the DLLs there are not the ones the last install recorded, another session or the launcher replaced them:
it says whose and stops, unless -Force. docs/stack/tool.md says why this matters (ST-56 and ST-68 lost a check to it).

  scripts\install-tool.ps1                       this script's checkout
  scripts\install-tool.ps1 -Checkout <folder>    another one, a story's worktree
  scripts\install-tool.ps1 -Force                replace DLLs that were not the last install's
#>
param(
    [string]$Checkout = (Split-Path $PSScriptRoot -Parent),
    [string]$Install = (Join-Path $env:USERPROFILE 'AccessiblePlatinum'),
    [switch]$Force
)

$ErrorActionPreference = 'Stop'

if (Get-Process EmuHawk -ErrorAction SilentlyContinue) { 'Close EmuHawk first: it locks the tool''s DLLs.'; exit 1 }
if (-not $env:BIZHAWK_HOME) { 'BIZHAWK_HOME is unset: docs/stack/tool.md says how to set it.'; exit 1 }

$names = 'AccessiblePlatinum.Core.dll', 'AccessiblePlatinum.Tool.dll'
$target = Join-Path $Install 'BizHawk\ExternalTools'
$record = Join-Path $target 'installed.json'

function Get-Hashes([string]$Folder) {
    $hashes = @{}
    foreach ($name in $names) {
        $file = Join-Path $Folder $name
        $hashes[$name] = if (Test-Path $file) { (Get-FileHash $file).Hash } else { '' }
    }
    $hashes
}

$last = if (Test-Path $record) { Get-Content $record -Raw | ConvertFrom-Json } else { $null }
$current = Get-Hashes $target
if ($last -and -not $Force) {
    foreach ($name in $names) {
        if ($last.hashes.$name -ne $current[$name]) {
            "The DLLs in $target are not the ones installed from $($last.checkout) at $($last.commit) on $($last.date): someone replaced them."
            'Run with -Force to replace them anyway (they are kept in the dated folder).'
            exit 1
        }
    }
}

# Windows' git refuses a checkout inside WSL ("dubious ownership"), so git runs where the checkout is.
$Checkout = (Resolve-Path $Checkout).ProviderPath.TrimEnd('\')
function Invoke-Git([string[]] $Arguments) {
    if ($Checkout -match '^\\\\wsl(?:\.localhost|\$)\\([^\\]+)(\\.*)$') {
        $distribution = $Matches[1]
        & wsl.exe -d $distribution --cd ($Matches[2] -replace '\\', '/') -e git @Arguments
    }
    else { & git -C $Checkout @Arguments }
    if ($LASTEXITCODE -ne 0) { throw "git $($Arguments -join ' ') failed in $Checkout." }
}
# Before building: a commit made meanwhile isn't what was built.
$commit = Invoke-Git @('rev-parse', '--short', 'HEAD')
$uncommitted = [bool](Invoke-Git @('status', '--porcelain'))
$version = if ($uncommitted) { "$commit, with uncommitted changes" } else { $commit }

# The launcher's project copies itself to the player's own folder unless it is told another, which has to end in a slash.
dotnet build (Join-Path $Checkout 'src\AccessiblePlatinum.Launcher') -v q -nologo "-p:LauncherDir=$($Install.TrimEnd('\'))/"
if ($LASTEXITCODE -ne 0) { 'The launcher did not build.'; exit 1 }

$built = Join-Path $Install 'Tool'
$fresh = Get-Hashes $built
$same = ($names | Where-Object { $fresh[$_] -eq $current[$_] }).Count -eq $names.Count

$stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
$kept = Join-Path $target "previous-$stamp"
if (-not $same) {
    New-Item -ItemType Directory $kept | Out-Null
    foreach ($name in $names) {
        if (Test-Path (Join-Path $target $name)) { Copy-Item (Join-Path $target $name) $kept }
        Copy-Item (Join-Path $built $name) (Join-Path $target $name) -Force
    }
}

[pscustomobject]@{
    checkout    = $Checkout
    commit      = $commit
    uncommitted = $uncommitted
    date        = (Get-Date -Format 'yyyy-MM-dd HH:mm')
    hashes      = (Get-Hashes $target)
} | ConvertTo-Json | Set-Content $record -Encoding utf8

if ($same) { "These DLLs already were this build; recorded as installed from $Checkout at $version." } else { "Installed from $Checkout at $version; the previous DLLs are in $kept." }
# Or the exit code is that of the last program it ran.
exit 0

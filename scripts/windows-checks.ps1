<#
The Windows half of a story's gates, in one short report: the launcher built
(it builds the tool and installs both), the format gate of the tool, the
launcher and the end-to-end suite, and the end-to-end suite. BizHawk opens on
screen while the suite runs, about 40 s.

A worktree is another checkout: the git-ignored e2e.local.json is copied into
it from the primary checkout when it lacks one, or every end-to-end test fails
with "the end-to-end setup is incomplete".

  scripts\windows-checks.ps1                       this script's checkout
  scripts\windows-checks.ps1 -Checkout <folder>    another one, a story's worktree
#>
param([string]$Checkout = (Split-Path $PSScriptRoot -Parent))

# dotnet writes to stderr on success too; each step is judged by its exit code.
$ErrorActionPreference = 'Continue'

if (Get-Process EmuHawk -ErrorAction SilentlyContinue) { 'Close EmuHawk first: it locks the tool''s DLLs.'; exit 1 }
if (-not $env:BIZHAWK_HOME) { 'BIZHAWK_HOME is unset: docs/stack/tool.md says how to set it.'; exit 1 }

$localSetup = Join-Path $Checkout 'e2e.local.json'
$gitFile = Join-Path $Checkout '.git'
if (-not (Test-Path $localSetup) -and (Test-Path $gitFile -PathType Leaf)) {
    # A worktree's .git is a file: "gitdir: <primary>/.git/worktrees/<name>", a WSL path.
    $gitDir = ((Get-Content $gitFile -Raw) -replace '^gitdir:\s*', '').Trim()
    $primary = '\\wsl.localhost\ubuntu' + ($gitDir -replace '/\.git/worktrees/.*$', '' -replace '/', '\')
    Copy-Item (Join-Path $primary 'e2e.local.json') $localSetup
    "copied e2e.local.json from $primary"
}

$failed = $false
function Invoke-Gate([string]$Name, [scriptblock]$Run, [string]$Show) {
    $output = & $Run 2>&1 | ForEach-Object { "$_" }
    if ($LASTEXITCODE -eq 0) {
        "${Name}: ok"
    } else {
        $script:failed = $true
        "${Name}: FAILED"
        $output | Select-String -Pattern $Show | Select-Object -First 20 | ForEach-Object { "  $($_.Line.Trim())" }
    }
}

$errors = 'error|warning'
Invoke-Gate 'launcher build' { dotnet build "$Checkout\src\AccessiblePlatinum.Launcher" -v q -nologo } $errors
foreach ($project in 'src\AccessiblePlatinum.Tool\AccessiblePlatinum.Tool.csproj',
                     'src\AccessiblePlatinum.Launcher\AccessiblePlatinum.Launcher.csproj',
                     'tests\AccessiblePlatinum.EndToEnd\AccessiblePlatinum.EndToEnd.csproj') {
    Invoke-Gate "format $(Split-Path $project -Leaf)" { dotnet format "$Checkout\$project" --verify-no-changes } $errors
}

# dotnet's own messages come in the system's language: "Failed"/"Con error", "Total:" in both.
$suite = dotnet test "$Checkout\tests\AccessiblePlatinum.EndToEnd" -nologo 2>&1 | ForEach-Object { "$_" }
$suiteFailed = $LASTEXITCODE -ne 0
"end-to-end suite: " + (($suite | Select-String 'Total:' | Select-Object -First 1).Line -replace '^\s+', '')
if ($suiteFailed) {
    $failed = $true
    $suite | Select-String -Pattern '^\s+(Failed|Con error) |Assert|Expected|Esperado|But was' | Select-Object -First 20 | ForEach-Object { "  $($_.Line.Trim())" }
}

if ($failed) { exit 1 }

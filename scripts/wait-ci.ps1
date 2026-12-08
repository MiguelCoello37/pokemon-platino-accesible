<#
Waits for GitHub's CI run of a commit and says whether it passed; gh is on
Windows only. A run can take a few seconds to appear after the push.

  scripts\wait-ci.ps1                 the commit the remote main points to
  scripts\wait-ci.ps1 -Sha <commit>
#>
param([string]$Sha)

$repository = 'MiguelCoello37/pokemon-platino-accesible'
if (-not $Sha) { $Sha = gh api "repos/$repository/commits/main" --jq .sha }

$run = $null
for ($try = 0; $try -lt 30 -and -not $run; $try++) {
    $run = gh run list --repo $repository --commit $Sha --limit 1 --json databaseId | ConvertFrom-Json
    if (-not $run) { Start-Sleep -Seconds 10 }
}
if (-not $run) { "no CI run for $Sha after 5 minutes"; exit 1 }

gh run watch $run.databaseId --repo $repository --exit-status *> $null
if ($LASTEXITCODE -eq 0) {
    "CI passed for $($Sha.Substring(0, 7))"
} else {
    "CI FAILED for $($Sha.Substring(0, 7)): gh run view $($run.databaseId) --repo $repository --log-failed"
    exit 1
}

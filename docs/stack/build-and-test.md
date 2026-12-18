# Build and test in WSL

[Docs](../index.md) · [Stack](index.md)

Needs the .NET 8 SDK (`dotnet --list-sdks` shows an `8.0.x`).

```sh
dotnet build
dotnet test                                        # the default run
ACCESSIBLE_PLATINUM_RUN_PENDING=1 dotnet test      # include @pending, to see them red
dotnet format --verify-no-changes                  # the pre-commit gate
```

The scripts that run the steps every story repeats, each printing only a
short report:

| Script | Where | What it runs |
|---|---|---|
| `scripts/check` | WSL | `dotnet test` with the `@pending` scenarios (`--no-pending`: as the pre-push gate), the format gate and `scripts/sanchin check` |
| `scripts\windows-checks.ps1 [-Checkout <worktree>]` | Windows | the launcher's build, the format gate of the tool, the launcher and the end-to-end suite, and the end-to-end suite; copies `e2e.local.json` into a worktree that lacks it |
| `scripts/merge-story` | WSL, in a story's worktree | the merge of a closed story: rebase onto the remote `main` (a conflict in `docs/stories/index.md` keeps `main`'s rows), the gates, fast-forward and push of `main`, and the worktree removed |
| `scripts\wait-ci.ps1 [-Sha <commit>]` | Windows | waits for GitHub's CI run of the remote `main`, or of that commit, and says whether it passed |
| `scripts\release.ps1 -Version <x.y.z>` | Windows | the zip players download, in `build\` ([release.md](release.md)) |

The tool, the launcher and the end-to-end suite build and run on Windows
from the same repository; the tool's and the launcher's instructions
follow, then the end-to-end suite's.

## Tags

| Tag | Meaning | Default `dotnet test` |
|---|---|---|
| `@pending` | Written ahead of its code. | skipped; runs with `ACCESSIBLE_PLATINUM_RUN_PENDING=1` |
| `@e2e` | Needs Windows, BizHawk and the player's own ROM. | not compiled into the acceptance project; the end-to-end suite runs it (its `.runsettings` sets `ACCESSIBLE_PLATINUM_E2E=1`) |

Both are skipped by one Reqnroll hook (`TagHooks`) that reports them as
ignored.

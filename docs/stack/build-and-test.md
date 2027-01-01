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
| `scripts/check` | WSL | one build, and over it, at the same time, the tests with the `@pending` scenarios (`--no-pending`: as the pre-push gate), the format gate, `scripts/sanchin check`, the dated rules, and the citations of code in the docs ([below](#citations-of-code)); it also says whether the primary checkout has uncommitted changes |
| `scripts/run-tests` | WSL, after a build | the tests alone, as `scripts/check` runs them ([below](#expected-and-new-failures)) |
| `scripts\windows-checks.ps1 [-Checkout <worktree>] [-Install]` | Windows | the launcher's build, the format gate of the tool, the launcher and the end-to-end suite, and the end-to-end suite; copies `e2e.local.json` into a worktree that lacks it. It builds into a copy of BizHawk in `%TEMP%\ap-windows-checks` and installs nothing, unless `-Install` |
| `scripts/merge-story` | WSL, in a story's worktree | the merge of a closed story: rebase onto the remote `main` (a conflict in `docs/stories/index.md` keeps `main`'s rows), the gates, fast-forward and push of `main`, and the worktree removed |
| `scripts\wait-ci.ps1 [-Sha <commit>]` | Windows | waits for GitHub's CI run of the remote `main`, or of that commit, and says whether it passed |
| `scripts\release.ps1 -Version <x.y.z>` | Windows | the zip players download, in `build\` ([release.md](release.md)) |

The tool, the launcher and the end-to-end suite build and run on Windows
from the same repository; the tool's and the launcher's instructions
follow, then the end-to-end suite's.

## Expected and new failures

`scripts/run-tests` tells the failures apart, so nobody has to compare the red
ones with those of `main`:

- **Expected:** the scenarios tagged `@pending`, written ahead of their code.
  They are counted by story and never make the check red. In a story's branch
  (`st-97-...`) its own are also named, with why each fails: they are what is
  left to build. One that is already green is counted too: its tag can come off.
- **New:** any other failure, shown as `NEW FAILURE` with its message. Only
  these make the check red, besides a run that didn't finish.

The tests run in up to six groups, each its own process, shared out by how long
each class took the last time (`~/.cache/accessible-platinum/`). The last group
takes whatever class the others don't name, so none is left out. On
2026-12-31 the tests went from 34 to 18 seconds. CI and the pre-push gate still
run plain `dotnet test`.

## Citations of code

`scripts/citations` reads every citation of a line of code in the docs, such as
`File.cs` followed by `:12`, and fails when the file or the line isn't there,
naming the document and the citation. It leaves out the plans of implemented
stories: they tell how the code was, and today's may move on
([ST-103](../stories/st-103-core-in-folders.md)). `scripts/check` runs it after
its own tests, `scripts/tests/test_citations.py`, and the pre-push hook runs it
too.

## Tags

| Tag | Meaning | Default `dotnet test` |
|---|---|---|
| `@pending` | Written ahead of its code. | skipped; runs with `ACCESSIBLE_PLATINUM_RUN_PENDING=1` |
| `@e2e` | Needs Windows, BizHawk and the player's own ROM. | not compiled into the acceptance project; the end-to-end suite runs it (its `.runsettings` sets `ACCESSIBLE_PLATINUM_E2E=1`) |

Both are skipped by one Reqnroll hook (`TagHooks`) that reports them as
ignored.

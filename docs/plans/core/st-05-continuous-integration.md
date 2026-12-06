# Plan — A GitHub Actions workflow runs the core's acceptance suite (ST-05)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-05 — Continuous integration runs the core's acceptance suite](../../stories/st-05-continuous-integration.md) · **Other plans:** none

## 1. Current state

There is no CI: the repository has no `.github/` directory, and the only
checks are local — the adapter's gates, `dotnet format
--verify-no-changes` at pre-commit and `dotnet test` at pre-push
(`.claude/sanchin.yaml`, `gates:`).

Facts the design rests on:

- The solution builds and tests from its root with `dotnet test`
  (`AccessiblePlatinum.sln`); the default run skips `@pending` and `@e2e`
  because `TagHooks.SkipByTag` ignores them unless
  `ACCESSIBLE_PLATINUM_RUN_PENDING` or `ACCESSIBLE_PLATINUM_E2E` is `1`
  (`tests/AccessiblePlatinum.Core.Acceptance/TagHooks.cs:11-17`,
  `TagPolicy.cs:17-25`). A runner that doesn't define them runs the same
  suite as WSL.
- `global.json` asks for SDK 8.0.100 with `rollForward: latestMajor`; WSL
  runs 8.0.134. The test project targets `net8.0`
  (`AccessiblePlatinum.Core.Acceptance.csproj`).
- Warnings are errors (`Directory.Build.props:6`), so a new SDK patch can
  break a build that passed before.
- The remote is `github.com/MiguelCoello37/pokemon-platino-accesible`;
  `gh` is installed on this machine but not authenticated, so a session
  can't read workflow runs until `gh auth login` is run.

## 2. Design

One file, `.github/workflows/ci.yml`:

- **Triggers:** `push` to `main` and `pull_request` (criterion 1).
- **One job, `test`, on `ubuntu-latest`** (D1): checkout, setup-dotnet
  with `dotnet-version: 8.0.x` (D2), then `dotnet test`. No `ACCESSIBLE_*`
  variable is set, so `@pending` and `@e2e` are skipped by the hook
  (criterion 2); no ROM, save state or Windows component is used
  (criterion 4).
- **Permissions:** `permissions: contents: read` at the top, and only the
  official `actions/checkout@v4` and `actions/setup-dotnet@v4` (D3).
- `dotnet test` returns non-zero on a failed scenario, which is what turns
  the job red (criterion 3); nothing else is added to the step.

`stack.md` gets a "Continuous integration" section: what the workflow runs
(the core's acceptance suite on Linux) and what it doesn't (the BizHawk
tool, the launcher, the end-to-end suite, `dotnet format`) (criterion 5).

Not in this plan: making the workflow a required check — that is a branch
protection setting on GitHub, outside the repository.

## 3. Constitution checklist

- atdd: n/a — no player-visible behaviour
- core-puro: n/a — the core is untouched
- adaptadores-finos: n/a — no adapter touched
- lenguaje-del-dominio: n/a — no scenario, step or name added
- fallos-esperados-sin-excepciones: n/a — nothing reads memory or detects a ROM
- god-module: n/a — no module created or grown
- magic-address: n/a — reads no game memory
- literal-speech-text: n/a — the project says nothing new

## 4. Risks

- **A new SDK patch breaks the build** (warnings are errors, D2 floats on
  `8.0.x`). It would show up as a red run on an unchanged `main`. The fix is
  a code or `Directory.Build.props` change, not pinning the patch.
- **A green run proves little if the hook stops skipping**: a runner that
  defined `ACCESSIBLE_PLATINUM_E2E=1` would run `@e2e` scenarios without
  BizHawk. The workflow sets no such variable; nothing else enforces that.
- **Can't read the run from a session.** `gh` isn't authenticated here.
  The working rules say to check the actual CI result after pushing; until
  `gh auth login` is run, the user reads it on the Actions tab.
- **`pull_request` from a fork** runs with a read-only token; with
  `contents: read` and no secrets that is enough.

## 5. Tests

A workflow has no scenario (criterion 3 already says so); it is checked:

- **Syntax:** `python3 -I -c 'import yaml; yaml.safe_load(open(...))'` on the
  file, and `scripts/sanchin check`. `actionlint` isn't installed.
- **Green:** the first push of the workflow to `main` runs it; it must pass
  with the 10 tests of today's suite (none skipped: no scenario carries
  `@pending` or `@e2e` since ST-01 closed).
- **Criterion 2** can't be seen in a run until a scenario carries one of
  those tags; what proves the skip is `TagPolicyTests` (ST-01, AC 4 and 5)
  plus the workflow setting neither variable. The first `@pending` scenario
  of a later story is its first live check in CI.
- **Red (criterion 3):** on a throwaway branch `ci-red-check`, make the
  smoke scenario fail on purpose (for example change
  `Then the player hears "Ready"` to `"MemoryUnreadable"`), push it, open a
  pull request or read the push run, and see it red; then delete the branch.
  Pushing a branch is outward-facing: ask first.

## 6. Steps

- [x] 1 — `.github/workflows/ci.yml` as designed; parse it with the YAML
  check above.
- [x] 2 — `stack.md`: the "Continuous integration" section; `scripts/sanchin
  check` green.
- [x] 3 — Merge the story's branch into `main` and push; the run on `main`
  is green (the user reads the Actions tab, or `gh` is authenticated).
- [x] 4 — The red check on `ci-red-check`: red, then delete the branch. The
  outcome goes in the plan's Implementation section.

## 7. Open questions

## 8. Decisions

- **D1** — The job runs on `ubuntu-latest`: the same environment as WSL,
  where the suite is known to pass, and the cheapest. The core is pure
  ([core-puro](../../architecture/standards/core-puro.md)), so nothing in it
  needs Windows. A Windows or matrix run was rejected as cost without
  coverage.
- **D2** — `dotnet-version: 8.0.x`, the latest SDK 8 patch, as developers
  run locally. Reading `global.json` was rejected because it installs the
  exact 8.0.100, which nobody uses; pinning a patch in the workflow, because
  it is one more version to bump by hand.
- **D3** — Official actions by major tag (`@v4`) and `permissions:
  contents: read`. Pinning by commit hash was rejected: two first-party
  actions don't justify the upkeep.
- **D4** — Only `dotnet test` runs in CI. `dotnet format
  --verify-no-changes` stays a local pre-commit gate: the story asks for the
  acceptance suite, and adding a check is a change to the "what" for the
  product owner if wanted.

## 9. Implementation

- **Hardening beyond the design** (review findings, judgement): the job has
  `timeout-minutes: 10` (the default is 6 hours) and checkout sets
  `persist-credentials: false`, since the job runs no git command after it.
- **A `dotnet --version` step** was added so each run records which SDK it
  used.
- **D2 didn't hold as written.** `setup-dotnet` installed SDK 8.0.428, but
  the runner also has newer SDKs preinstalled and `global.json` has
  `rollForward: latestMajor` (ST-01, D5), so the CLI picked **11.0.100**:
  CI tests with a newer SDK than WSL's 8. The run was green on it. Pinning
  CI to SDK 8 would need `rollForward` changed in `global.json`, which
  breaks Windows, where only SDK 10 is installed (ST-01, risk 1); so the
  plan keeps the workflow as is and `stack.md` says what really happens.
  Whether CI should test on SDK 8 is left to the user.
- **Order of steps 3 and 4 changed.** Both checks ran on throwaway pull
  requests before the merge, so their results are in this plan before it is
  closed: PR #1 (`st-05` → `main`) green, run 47663662232: 10 passed, none
  skipped; PR #2 (`ci-red-check`, the smoke scenario asserting
  `MemoryUnreadable` instead of `Ready`) red, run 47664557030, failing
  `TheMemoryCanBeRead` with "Expected: MemoryUnreadable, But was: Ready".
  Both were closed without merging and their remote branches deleted.
- **The red branch needed `git push --no-verify`**: the local pre-push gate
  rightly blocks a failing suite. The user pushed it; the assistant's own
  attempt was denied by the permission classifier and not retried.

## 10. Review

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| R1 | generic-standards | judgement | `ci.yml:15` | Official actions pinned by major tag, not commit hash. | Justify: D3. |
| R2 | generic-standards | judgement | `ci.yml` checkout | `persist-credentials` left at default. | Fixed. |
| R3 | generic-standards | judgement | `ci.yml` job | No `timeout-minutes` (default 6 hours). | Fixed: 10 minutes. |
| R4 | generic-standards | judgement | `ci.yml` | No `concurrency` group to cancel superseded runs. | No change: runs take under a minute. |
| R5 | generic-spec | hard | `ci.yml:16-19`, `global.json` | `rollForward: latestMajor` can make the CLI use an SDK newer than the 8 that `setup-dotnet` installs; docs said "latest .NET 8 SDK". | Confirmed by the first run (SDK 11.0.100); docs corrected, step added to print the SDK, trade-off in §9. |
| R6 | generic-spec | judgement | plan §5 | No evidence of the YAML parse check. | Done: parsed with PyYAML before each commit. |
| R7 | project | — | constitution | The eight rules are `n/a` for a workflow file; the project's review added nothing. | — |

## 11. Retro

### Planning

- Corrections: none; the user took every recommendation.
- Repeated questions: none.
- Escaped: the cross-check found that criterion 2 can't be observed in a CI
  run while no scenario is tagged (recorded in §5); `gh` not being authenticated was
  found by checking, and recorded as a risk rather than asked.
- Gates: none; no code.
- Friction: none.

### Delivery

- Corrections: none from the user.
- Repeated questions: none.
- Escaped: that CI wouldn't use SDK 8 (R5), found by a reviewer reading the
  workflow against `global.json` and confirmed by the first run; the plan
  assumed `setup-dotnet` fixes the SDK the CLI uses.
- Gates: the local pre-push gate blocks pushing the throwaway red branch, as
  it should; the push needed `--no-verify`, which the permission classifier
  denies to the assistant, so the user ran it. A plan that needs a failing
  push should say so up front.
- Friction: `gh pr close --delete-branch` couldn't delete the remote branch
  checked out in the story's worktree; it was deleted after the merge.

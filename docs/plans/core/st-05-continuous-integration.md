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

- [ ] 1 — `.github/workflows/ci.yml` as designed; parse it with the YAML
  check above.
- [ ] 2 — `stack.md`: the "Continuous integration" section; `scripts/sanchin
  check` green.
- [ ] 3 — Merge the story's branch into `main` and push; the run on `main`
  is green (the user reads the Actions tab, or `gh` is authenticated).
- [ ] 4 — The red check on `ci-red-check`: red, then delete the branch. The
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

## 10. Review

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

- Corrections:
- Repeated questions:
- Escaped:
- Gates:
- Friction:

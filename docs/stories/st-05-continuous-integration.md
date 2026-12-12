---
id: ST-05
state: implemented
date: 2026-12-06
kind: technical
plan: docs/plans/core/st-05-continuous-integration.md
---
# ST-05 — Continuous integration runs the core's acceptance suite

[Docs](../index.md) · [Stories](index.md)

Implements [decision 0001](../architecture/decisions/0001-stack.md),
point 8 and its consequence "CI can only run the core's acceptance suite".
Depends on ST-01.

**Plan:** [core](../plans/core/st-05-continuous-integration.md)

## Acceptance criteria

1. A GitHub Actions workflow runs the core's `dotnet test` on every push to
   `main` and on every pull request.
2. The workflow skips scenarios tagged `@pending` and `@e2e`, as the local
   default run does.
3. A failing scenario turns the workflow red; with every scenario passing
   or skipped, it is green. (no scenario: checked by pushing a branch with
   a deliberately failing scenario, then removing it)
4. The workflow needs no ROM, save state or Windows-only component.
5. [stack.md](../stack/index.md) says what CI runs and what it doesn't.

## Out of scope

- Building the BizHawk tool or the launcher in CI.
- The end-to-end suite (ST-04), which stays local.
- Releases or packaging.

## Retro

- Corrections: born from the refinement of ST-01; the user chose a story of
  its own over a criterion there, placed right after ST-01.
- Repeated questions: none.
- Escaped: decision 0001 assumed CI without any story creating it.
- Gates: none yet.
- Friction: none.

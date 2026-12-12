---
id: ST-01
state: implemented
date: 2026-12-06
kind: technical
plan: docs/plans/core/st-01-solution-skeleton.md
scenarios: tests/features/memory-check.feature
---
# ST-01 — Solution skeleton with the core, its acceptance suite and the pending tag

[Docs](../index.md) · [Stories](index.md)

Implements [decision 0001](../architecture/decisions/0001-stack.md), points 7, 8 and 9.

**Plan:** [core](../plans/core/st-01-solution-skeleton.md)

## Gherkin

- [tests/features/memory-check.feature](../../tests/features/memory-check.feature)

## Acceptance criteria

1. The repository holds a .NET solution with a core library targeting
   `netstandard2.0` that references neither BizHawk nor Tolk.
2. An NUnit + Reqnroll test project runs the Gherkin scenarios under
   `tests/features/` against the core, and `dotnet test` passes in WSL.
3. At least one smoke scenario, not tagged `@pending`, runs steps against
   the core and passes: given a synthetic input, the core produces a speech
   event.
4. A scenario tagged `@pending` is reported as ignored, not failed or
   passed.
5. Scenarios tagged `@e2e` are skipped by the default `dotnet test` run.
6. `.claude/sanchin.yaml` names the components, scenario globs,
   code reference globs, acceptance command and gates, and
   `scripts/sanchin check` validates the project with no errors.
7. [stack.md](../stack/index.md) lists what decision 0001 chose, and how to build
   and test in WSL.

## Out of scope

- Continuous integration (ST-05).
- The BizHawk tool, Tolk (ST-02) and the launcher (ST-06).
- Any game reading.

## Retro

- Corrections: the user moved CI out of this story into its own (ST-05)
  rather than adding it as a criterion.
- Repeated questions: none.
- Escaped: the first draft let an empty suite pass criterion 2, and left
  the end-to-end tag unnamed; both caught in refinement.
- Gates: none yet; there is no code.
- Friction: the first round asked all questions at once; the user asked for
  them one by one.

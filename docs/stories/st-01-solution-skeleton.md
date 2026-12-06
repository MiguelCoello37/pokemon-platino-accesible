---
id: ST-01
state: pending
holder: po
kind: technical
---
# ST-01 — Solution skeleton with the core, its acceptance suite and the pending tag

[Docs](../index.md) · [Stories](index.md)

Implements [decision 0001](../architecture/decisions/0001-stack.md), points 7, 8 and 9.

## Acceptance criteria

1. The repository holds a .NET solution with a core library targeting
   `netstandard2.0` that references neither BizHawk nor Tolk.
2. An NUnit + Reqnroll test project runs the Gherkin scenarios under
   `tests/features/` against the core, and passes in WSL with
   `dotnet test`.
3. A scenario tagged `@pending` is reported as ignored, not failed or
   passed.
4. Scenarios tagged for the end-to-end level are skipped by the default
   `dotnet test` run.
5. `.claude/sanchin.yaml` names the components, scenario globs,
   code reference globs, acceptance command and gates, and
   `scripts/sanchin` validates the project with no errors.
6. [stack.md](../stack.md) lists what decision 0001 chose, and how to build
   and test in WSL.

## Out of scope

- The BizHawk tool, the launcher and Tolk (ST-02).
- Any game reading.

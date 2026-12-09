---
id: ST-34
state: implemented
date: 2026-12-09
kind: technical
plan: docs/plans/core/st-34-menus-by-registering.md
---
# ST-34 — A new menu uses the suite's menu steps by being registered

[Docs](../index.md) · [Stories](index.md)

**Plan:** [core](../plans/core/st-34-menus-by-registering.md)

Implements [decision 0004](../architecture/decisions/0004-solid.md), point 3:
the open/closed principle of the
[solid](../architecture/standards/solid.md) standard, in the suite's steps.
Depends on ST-32.

## Acceptance criteria

1. Adding a menu to the acceptance suite takes only registering it: no new
   steps for appearing, moving the selection, staying put at an edge or
   closing.
2. The battle's moves menu and actions menu have no steps of their own for
   those four things: the generic menu steps serve them like any other menu.
3. Every scenario passes unchanged.

## Out of scope

- The speech steps, the tool's window and the way a scenario starts the
  game: [ST-32](st-32-one-way-to-start-a-scenario.md).
- The moves menu's step that sets the PP left and appears in one sentence:
  it stays, so two scenarios keep their text (user, 2026-12-09; plan D1).

## Retro

- Corrections: none; the user agreed to sharpen criteria 1 and 2 into
  observable outcomes.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: no scenarios, as a technical story; criterion 3 (every scenario
  passes unchanged) is what decides it.

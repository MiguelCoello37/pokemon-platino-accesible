---
id: ST-29
state: implemented
date: 2026-12-09
kind: technical
plan: docs/plans/core/st-29-shortcuts-as-intents.md
---
# ST-29 — A new shortcut is added at its key and at what it does

[Docs](../index.md) · [Stories](index.md)

**Plan:** [core](../plans/core/st-29-shortcuts-as-intents.md)

Implements [decision 0004](../architecture/decisions/0004-solid.md), point 3:
the open/closed and interface-segregation principles of the
[solid](../architecture/standards/solid.md) standard, for the shortcuts.

Today `PlaceSpeech` receives the whole `Shortcut` and switches on it, so a
value it doesn't handle (T, H…) can reach it, and each new shortcut risks an
edit in more places than its key and its composition point.

## Acceptance criteria

1. The core's speech of places and categories receives what the player
   asked for (previous, current, next), not the key's shortcut; a value it
   doesn't handle can't reach it.
2. Adding a shortcut edits its key binding and the composition point that
   joins it to what it does, and no switch elsewhere.
3. In the acceptance suite, a key a step doesn't know fails the scenario
   instead of standing for another shortcut.
4. Every shortcut's scenarios pass unchanged.

## Out of scope

- Changing any key or what any shortcut says.
- Shortcuts that take no "previous, current, next" (T, C, H, Shift+H): they
  stay as they are unless the plan finds they break criterion 2.

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

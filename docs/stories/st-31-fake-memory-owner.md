---
id: ST-31
state: implemented
date: 2026-12-09
kind: technical
plan: docs/plans/core/st-31-fake-memory-owner.md
---
# ST-31 — The acceptance suite's fake game has one owner per structure

[Docs](../index.md) · [Stories](index.md)

**Plan:** [core](../plans/core/st-31-fake-memory-owner.md)

Implements [decision 0004](../architecture/decisions/0004-solid.md), point 3:
the single-responsibility and open/closed principles of the
[solid](../architecture/standards/solid.md) standard, in the suite's fakes.

## Acceptance criteria

1. Every fake gets the memory it writes from one place, so two fakes never
   use the same address for different structures, and the screen pointer
   and the filling of memory are written once.
2. ROM text files are built by adding to what is there: a fake that
   writes its texts doesn't erase another fake's.
3. The pad's buttons are defined once, and every fake and step uses them.
4. Every scenario passes unchanged.

## Out of scope

- The battle written by one fake, and the save data apart from the places'
  fake: [ST-33](st-33-one-battle-fake.md), which gets its memory from the
  one place criterion 1 sets up.
- The steps and the way a scenario starts the game: [ST-32](st-32-one-way-to-start-a-scenario.md).

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: the story as written by the architect touched all fourteen
  fake games (about 3,700 lines) and failed **T**; split by owner, not by
  layer — the battle and the save data went to ST-33.

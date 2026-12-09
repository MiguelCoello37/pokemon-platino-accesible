---
id: ST-33
state: implemented
date: 2026-12-09
kind: technical
plan: docs/plans/core/st-33-one-battle-fake.md
---
# ST-33 — The acceptance suite's battle is written by one fake

[Docs](../index.md) · [Stories](index.md)

**Plan:** [core](../plans/core/st-33-one-battle-fake.md)

Implements [decision 0004](../architecture/decisions/0004-solid.md), point 3:
the single-responsibility principle of the
[solid](../architecture/standards/solid.md) standard, in the suite's fakes.
Split from [ST-31](st-31-fake-memory-owner.md), which comes first: this
story's fakes get their memory from the one place ST-31 sets up.

## Acceptance criteria

1. The battle is written by one fake: a scenario can set up both the
   Pokémon in battle and the battle's menus on one consistent battle.
2. A screen that needs the save data (the player's name, gender, rival)
   gets it without going through the places' fake.
3. Every scenario passes unchanged.

## Out of scope

- Memory addresses, ROM texts and the pad's buttons: [ST-31](st-31-fake-memory-owner.md).
- The steps and the way a scenario starts the game: [ST-32](st-32-one-way-to-start-a-scenario.md).

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: born from splitting ST-31, too big for two days; the four
  battle fakes (about 750 lines) are a story of their own.

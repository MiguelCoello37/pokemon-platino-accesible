---
id: ST-67
state: implemented
date: 2026-12-19
scenarios: tests/features/summary.feature
plan: docs/plans/core/st-67-summary-met.md
---
# ST-67 — Hear when and where a Pokémon was met

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear when and where a Pokémon was met and at what level, so that I remember how it joined my team.

Depends on ST-55.

**Plans:** [core](../plans/core/st-67-summary-met.md)

The trainer's notes write one sentence between the nature and the characteristic:
the day and place the Pokémon was caught and the level it had, or, if it hatched,
the day and place of the egg and of the hatching. The game writes a different
sentence for each origin: caught by the player or by another trainer, hatched,
traded, got at an event or a gift, or met in a fateful encounter. An egg's notes
are [ST-66](st-66-summary-egg.md).

## Gherkin

- [tests/features/summary.feature](../../tests/features/summary.feature)

## Acceptance criteria

1. The sentence is heard in the trainer's notes after the nature, as the game
   writes it for a Pokémon caught by the player: the date, the place and the
   level, with the month and the place named in the game's words.
2. A Pokémon that hatched is heard with the date and place of its egg and the
   date and place of its hatching.
3. A Pokémon of another trainer, one traded and one got at an event are each
   heard with their own sentence, the one the game writes for that origin.
4. J, K and L go through it as one more sentence of the notes, between the nature
   and the characteristic.
5. (no scenario: checked by ear, the game's text can't enter the repository) With the player's Spanish Platinum, the sentence of a Pokémon that was caught and one that hatched are heard; the other origins, the ones the player has.

## Scenario delta

- + tests/features/summary.feature: The sentence of when and where a Pokémon was caught is heard
- + tests/features/summary.feature: A Pokémon that hatched is heard with the day of its egg
- + tests/features/summary.feature: A Pokémon of another trainer is heard with its own sentence
- + tests/features/summary.feature: J, K and L go through the sentence of when and where

## Out of scope

- An egg's notes: [ST-66](st-66-summary-egg.md).
- The nature, the characteristic and the flavour: [ST-55](st-55-summary-memo.md).

## Retro

- Corrections: split from ST-55 (the user, 2026-12-15): the tech lead found the data of when and where it was met encrypted in the Pokémon, too big for one increment with the nature and the characteristic.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

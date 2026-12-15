---
id: ST-55
state: ready
holder: tech-lead
scenarios: tests/features/summary.feature
---
# ST-55 — Hear the trainer's notes of a Pokémon

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the trainer's notes of a Pokémon, so that I know its nature, where it comes from and how it was met.

Depends on ST-54.

The second page of the data writes, in sentences, the nature, when and where the
Pokémon was met and at what level, its characteristic and the flavour it likes.
An egg's notes are [ST-66](st-66-summary-egg.md).

## Gherkin

- [tests/features/summary.feature](../../tests/features/summary.feature)

## Acceptance criteria

1. The page is heard with its title, the data beside it and every sentence the
   game writes, in its order.
2. J, K and L go through it sentence by sentence; T says the whole page.
3. (no scenario: checked by ear, the game's text can't enter the repository) With the player's Spanish Platinum, the notes of a Pokémon that has hatched or been caught are heard.

## Scenario delta

- + tests/features/summary.feature: The trainer's notes are heard sentence by sentence
- + tests/features/summary.feature: J, K and L go through the sentences of the notes

## Out of scope

- An egg's notes: [ST-66](st-66-summary-egg.md).

## Retro

- Corrections: the story was too big for one increment; the user split it and the egg became ST-66.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

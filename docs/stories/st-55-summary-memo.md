---
id: ST-55
state: pending
holder: product-owner
scenarios: tests/features/summary.feature
---
# ST-55 — Hear the trainer's notes of a Pokémon

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the trainer's notes of a Pokémon, so that I know its nature, where it comes from and how it was met.

Depends on ST-54.

The second page of the data writes, in sentences, the nature, when and where the
Pokémon was met and at what level, its characteristic and the flavour it likes.
An egg's notes are [ST-66](st-66-summary-egg.md).

[DOUBT: probably more than one increment (tech lead, 2026-12-15). The screen keeps in memory only the nature and
the favourite flavour; where, when and at what level the Pokémon was met lives in the Pokémon's own encrypted,
shuffled structure, which nothing in the project decodes yet, and the game fills templates (dates, month and place
names) and picks among 16 sentences for a non-egg by origin (caught, traded, hatched, event, fateful encounter...),
plus a characteristic from the six IVs and the personality. Suggested split: one story for the nature, the
characteristic and the flavour; another for when and where it was met, with the decoding. Which origins must be
heard, and does the characteristic stay in this page's first story?]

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

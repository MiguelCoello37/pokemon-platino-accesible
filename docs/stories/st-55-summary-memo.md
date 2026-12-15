---
id: ST-55
state: implemented
date: 2026-12-15
scenarios: tests/features/summary.feature
plan: docs/plans/core/st-55-summary-memo.md
---
# ST-55 — Hear the nature, characteristic and favourite flavour of a Pokémon

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the nature, the characteristic and the favourite flavour of a Pokémon, so that I know how it is.

Depends on ST-54.

**Plans:** [core](../plans/core/st-55-summary-memo.md)

The second page of the data, the trainer's notes, writes in sentences the nature
of the Pokémon, its characteristic (what it is best at, for example "Le gusta
correr") and the flavour it likes. When and where it was met are
[ST-67](st-67-summary-met.md), and an egg's notes are [ST-66](st-66-summary-egg.md).

## Gherkin

- [tests/features/summary.feature](../../tests/features/summary.feature)

## Acceptance criteria

1. The page is heard with its title, the data beside it and, in the game's
   order, the sentence of the nature, the one of the characteristic and the one
   of the favourite flavour.
2. J, K and L go through it sentence by sentence; T says the whole page.
3. (no scenario: checked by ear, the game's text can't enter the repository) With the player's Spanish Platinum, the nature, the characteristic and the flavour of a Pokémon are heard.

## Scenario delta

- + tests/features/summary.feature: The trainer's notes are heard sentence by sentence
- + tests/features/summary.feature: J, K and L go through the sentences of the notes

## Out of scope

- When, where and at what level it was met: [ST-67](st-67-summary-met.md).
- An egg's notes: [ST-66](st-66-summary-egg.md).

## Retro

- Corrections: the story was too big for one increment; the user split it and the egg became ST-66, then the tech lead found the encrypted data of when and where it was met and the user split that into ST-67.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

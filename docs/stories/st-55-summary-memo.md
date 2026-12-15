---
id: ST-55
state: pending
holder: product-owner
scenarios: tests/features/summary.feature
---
# ST-55 — Hear the trainer's notes of a Pokémon

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the trainer's notes of a Pokémon and how my egg is doing, so that I know its nature, where it comes from and what an egg says.

Depends on ST-54.

The second page of the data writes, in sentences, the nature, when and where the
Pokémon was met and at what level, its characteristic and the flavour it likes.
An egg only has this page and the one that leaves: it writes when and where it
was got and how close it seems to hatching.

[DOUBT: too big for one increment (tech lead, 2026-12-15). The page isn't stored as
sentences: the game composes it when it draws, from the Pokémon's own encrypted data
(`unk_02092494.c`, about 20 variants chosen by where and how it was got) with its place
and date names. Reading it needs the Pokémon's data decrypted, a formatter for the
game's templates and the place and month names, before any sentence. The user chose
to split it: this story keeps the notes of a Pokémon that has hatched or been caught
(criteria 1, 2 and 4 without the egg); the egg (criterion 3 and its scenario) becomes
a new story that depends on it.]

## Gherkin

- [tests/features/summary.feature](../../tests/features/summary.feature)

## Acceptance criteria

1. The page is heard with its title, the data beside it and every sentence the
   game writes, in its order.
2. J, K and L go through it sentence by sentence; T says the whole page.
3. An egg is heard as "Huevo" with the sentences of the page. The data beside
   it that the screen doesn't show, such as level and gender, aren't said.
4. (no scenario: checked by ear, the game's text can't enter the repository) With the player's Spanish Platinum, the notes of a Pokémon and of an egg, if the player has one, are heard.

## Scenario delta

- + tests/features/summary.feature: The trainer's notes are heard sentence by sentence
- + tests/features/summary.feature: J, K and L go through the sentences of the notes
- + tests/features/summary.feature: An egg is heard with its notes and no level

## Out of scope

- How many steps are left to hatch: the game never shows them.

## Retro

- Corrections: none; the sentences are the game's own.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

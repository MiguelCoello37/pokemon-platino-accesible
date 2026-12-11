---
id: ST-47
state: implemented
date: 2026-12-11
scenarios: tests/features/people.feature
plan: docs/plans/core/st-47-people-of-sinnoh.md
---
# ST-47 — Hear who the people of the whole game are

[Docs](../index.md) · [Stories](index.md)

**Plan:** [core](../plans/core/st-47-people-of-sinnoh.md)

As a player, I want the people of all Sinnoh to be heard by their looks or by
their name, so that I find the one I want to talk to for the rest of the game.

Depends on ST-35.

## Gherkin

- [tests/features/people.feature](../../tests/features/people.feature)

## Acceptance criteria

1. Everywhere in the game, a person is heard by their looks, with a name the
   project reviews, as ST-35 says up to Jubilife City.
2. Everywhere in the game, a character with a name of their own is heard by it,
   also before they introduce themselves: the gym leaders, the Elite Four and
   the champion, Team Galactic's boss and commanders, Professor Oak and any
   other the game calls by name: "Roco", "Gardenia", "Cintia", "Helio",
   "Saturno" ("Roark", "Gardenia", "Cynthia", "Cyrus", "Saturn").
3. (no scenario: the looks and names are reviewed against the game's data, as
   the player can't walk all of Sinnoh before the story closes) Every person of
   the game has their reviewed name. One heard wrong later is a bug.
4. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
   the player's Spanish Platinum, in Oreburgh City, the people are heard by
   their looks, and the gym leader as "Roco".

**Supersedes:** criterion 5 of [ST-35](st-35-people.md)

**Supersedes:** criterion 6 of [ST-35](st-35-people.md), on which characters are heard by name

**Supersedes:** criterion 10 of [ST-35](st-35-people.md)

## Scenario delta

- − tests/features/people.feature: Beyond Jubilife City a person is heard as a person
- + tests/features/people.feature: A person is heard by their looks anywhere in the game
- + tests/features/people.feature: A character with a name of their own is heard by it

## Out of scope

- The places: [ST-46](st-46-places-of-sinnoh.md).
- Whether a trainer has already battled the player.

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: closing by ear is impossible for a whole-game list; the user accepts
  a review against the game's data.

---
id: ST-60
state: pending
scenarios: tests/features/contest-data.feature
---
# ST-60 — Hear the ribbons of a Pokémon

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the ribbons of a Pokémon, so that I know what it has won.

Depends on ST-54 and ST-58.

This page appears with the contest pages. It shows how many ribbons the Pokémon
has and their pictures; with A the player goes through them, and the screen
writes the selected one's name, description and number.

## Gherkin

- [tests/features/contest-data.feature](../../tests/features/contest-data.feature)

## Acceptance criteria

1. The page is heard with its title, the data beside it and the number of
   ribbons.
2. With A, the selected ribbon is heard with its name, its description and its
   position: "..., 1 de 3". Moving says the new one, T says it again, and leaving
   says the page again.
3. With no ribbons, the page says there are none and A selects nothing.
4. (no scenario: checked by ear, the game's text can't enter the repository) With the player's Spanish Platinum, the page is heard, and a ribbon if the player has one.

## Scenario delta

- + tests/features/contest-data.feature: The ribbons page is heard with how many there are
- + tests/features/contest-data.feature: A selected ribbon is heard with its description and position
- + tests/features/contest-data.feature: A Pokémon with no ribbons says there are none

## Out of scope

- How to win each ribbon, beyond what its description says.

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

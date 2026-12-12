---
id: ST-58
state: pending
scenarios: tests/features/contest-data.feature
---
# ST-58 — Hear the contest condition of a Pokémon

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the contest condition of a Pokémon, so that I know which contest suits it and how much it can still eat.

Depends on ST-54.

The game adds this page once the player has been to the contest hall. It draws
Coolness, Beauty, Cuteness, Smartness and Toughness as the corners of a graph,
with no numbers, and the sheen as sparkles.

## Gherkin

- [tests/features/contest-data.feature](../../tests/features/contest-data.feature)

## Acceptance criteria

1. The page is heard with its title, the data beside it and each of the five
   with how far the graph reaches toward its corner, rounded: "Carisma, 0 por
   ciento, Belleza, 60 por ciento, ...". As in [ST-24](st-24-opposing-pokemon.md),
   the number comes from the drawing, not from the game's hidden value.
2. The sheen is heard as the number of sparkles on screen: "Brillo: 3
   destellos".
3. J, K and L go through the six one by one; T says the whole page.
4. (no scenario: checked by ear, the game's text can't enter the repository) With the player's Spanish Platinum, the page is heard. It needs a game that has reached the contest hall.

## Scenario delta

- + tests/features/contest-data.feature: The condition is heard as how far the graph reaches and the sparkles
- + tests/features/contest-data.feature: J, K and L go through the condition one by one

## Out of scope

- Feeding a Poffin, which shows this page: a [proposal](../proposals/index.md).

## Retro

- Corrections: the user chose percentages over words for the graph.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

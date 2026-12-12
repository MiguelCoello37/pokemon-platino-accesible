---
id: ST-52
state: implemented
date: 2026-12-12
scenarios: tests/features/party.feature
plan: docs/plans/core/st-52-party-screen.md
---
# ST-52 — Hear the Pokémon of the team screen

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear each Pokémon of my team as I move through the team screen, so that I know whom I carry and how they are.

Depends on ST-17 and ST-23.

The team screen is the one the start menu's "Pokémon" opens: up to six Pokémon
and a button to leave. For each the screen shows the name, the level, the gender,
the HP in numbers, the status condition and an icon when it holds an item, not
which one (`applications/party_menu` in `pret/pokeplatinum`).

## Gherkin

- [tests/features/party.feature](../../tests/features/party.feature)

## Acceptance criteria

1. When the team screen appears, the player hears the selected Pokémon:
   "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2" ("Turtwig, level 5, male, 17 of
   23 HP, 1 of 2"). The name, the gender and the gender's symbol are said as in
   [ST-23](st-23-battle-pokemon.md). It is heard once while nothing moves.
2. A status condition and a held item are heard after the HP: "Turtwig,
   nivel 5, macho, 17 de 23 PS, envenenado, lleva objeto, 1 de 2" ("..., poisoned,
   holds an item, ..."). A fainted one is "debilitado" ("fainted").
3. An egg is heard as "Huevo" ("Egg") with its position, and nothing else.
4. When the selection moves, the player hears only the new entry,
   interrupting what was being spoken.
5. The button that leaves the screen is heard with the word it shows, with no
   position.
6. T says the selected entry again, interrupting what was being spoken.
7. When the screen closes, what is being spoken of it stops and T says nothing
   of it.
8. (no scenario: checked by ear, the game's text can't enter the repository) With the player's Spanish Platinum, the team screen is heard from one Pokémon to the button that leaves, and T.

## Scenario delta

- + tests/features/party.feature: The team screen says the selected Pokémon with its data and position
- + tests/features/party.feature: A status condition and a held item are heard after the HP
- + tests/features/party.feature: A fainted Pokémon of the team is heard as fainted
- + tests/features/party.feature: An egg of the team is heard as an egg
- + tests/features/party.feature: Moving in the team screen says only the new Pokémon
- + tests/features/party.feature: The button that leaves the team screen is heard by its word
- + tests/features/party.feature: T says the selected Pokémon of the team again
- + tests/features/party.feature: Closing the team screen stops it being spoken

## Out of scope

- The menu of a Pokémon and changing their order: [ST-53](st-53-party-pokemon-menu.md).
- The team screen in a battle, and when using or giving an item: [proposals](../proposals/index.md).
- Which item a Pokémon holds: the team screen doesn't show it.

## Retro

- Corrections: the user chose to hear everything a row shows.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

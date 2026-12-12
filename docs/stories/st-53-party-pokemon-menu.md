---
id: ST-53
state: implemented
date: 2026-12-12
scenarios: tests/features/party.feature
plan: docs/plans/core/st-53-party-pokemon-menu.md
---
# ST-53 — Hear the menu of a Pokémon of the team, and change their order

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the menu of a Pokémon of my team and where I move it, so that I open its data, handle its item and order my team.

Depends on ST-52 and ST-42.

Choosing a Pokémon opens a menu under a question of the game: its data
("Datos"), the field moves it knows, the change of order, its item and leaving.
The item has its own menu to give or take it, under another question.

Supersedes criterion 6 of [ST-52](st-52-party-screen.md) while a message is on
the team screen.

## Gherkin

- [tests/features/party.feature](../../tests/features/party.feature)

## Acceptance criteria

1. When the menu of a Pokémon appears, the player hears the game's question and
   the selected option with its position, interrupting what was being spoken.
2. When the selection moves, the player hears only the new option. The field
   moves are options like the others. T says the selected option again. When the
   player presses past an end of a menu, where the selection doesn't move, they
   hear the same option again.
3. The menu of the item is heard in the same way, with its own question.
4. When a menu or a message closes and the team screen is back, the player hears
   the selected Pokémon again.
5. When the player chooses to change the order, they hear what the game asks,
   then each Pokémon as they move, as in [ST-52](st-52-party-screen.md). After the
   exchange, the Pokémon now selected is heard with its new position.
6. What the game writes on the team screen after an action, such as having
   taken an item or a Pokémon holding none, is heard. While it is on screen, T
   says it again.
7. (no scenario: checked by ear, the game's text can't enter the repository) With the player's Spanish Platinum, the menu, the item's menu, taking an item and changing the order are heard.

## Scenario delta

- + tests/features/party.feature: The menu of a Pokémon is heard with the game's question
- + tests/features/party.feature: Moving in the menu of a Pokémon says the new option
- + tests/features/party.feature: A field move is an option of the menu of a Pokémon
- + tests/features/party.feature: The menu of the item of a Pokémon is heard with its question
- + tests/features/party.feature: Leaving the menu of a Pokémon says the Pokémon again
- + tests/features/party.feature: Changing the order says what is asked and each Pokémon
- + tests/features/party.feature: T says again what the game writes after taking an item
- + tests/features/party.feature: Pressing past the end of the menu of the item says the same option again

The last scenario and its part of criterion 2 were added during planning.

## Out of scope

- What each field move does once chosen: its own text boxes are heard as any other.
- Giving an item: "Dar" is heard as an option, but the Bag it opens and the way
  back to the team screen are a [proposal](../proposals/index.md).
- The Yes/No the screen asks when taking or reading mail: a [proposal](../proposals/index.md).

## Notes for planning

From ST-52's review: giving an item from the team screen goes through the Bag and
reopens it with another mode, so it is silent until the next key.

The draft plan's open questions are answered above: the order of the menu is the
traced one, the item's menu says its question, and T says the message.

## Retro

- Corrections: the order of the menu in the scenarios; T over a message the screen writes.
- Repeated questions: none.
- Escaped: the first refinement assumed an order of the menu the game doesn't have, and a scenario of criterion 6
  that passed before any code.
- Gates: `scripts/sanchin check`.
- Friction: none.

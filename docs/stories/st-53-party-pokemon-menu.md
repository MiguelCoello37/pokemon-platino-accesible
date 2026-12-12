---
id: ST-53
state: pending
holder: product-owner
scenarios: tests/features/party.feature
plan: docs/plans/core/st-53-party-pokemon-menu.md
---
# ST-53 — Hear the menu of a Pokémon of the team, and change their order

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the menu of a Pokémon of my team and where I move it, so that I open its data, handle its item and order my team.

Depends on ST-52 and ST-42.

Choosing a Pokémon opens a menu under a question of the game: the field moves it
knows, then the change of order, its data ("Datos"), its item and leaving. The
item has its own menu to give or take it.

## Gherkin

- [tests/features/party.feature](../../tests/features/party.feature)

## Acceptance criteria

1. When the menu of a Pokémon appears, the player hears the game's question and
   the selected option with its position, interrupting what was being spoken.
   [DOUBT: the real menu is "Datos" first, then the field moves, then the change of order, the item and leaving
   (traced 2026-12-12), not the order of the paragraph above. The positions in the scenarios are wrong: "Datos" is
   1 of 4, not 2; a lone field move is 2 of 5, not 1. The scenarios also call the change of order "Cambiar"; the
   game's word differs.]
2. When the selection moves, the player hears only the new option. The field
   moves are options like the others. T says the selected option again.
3. The menu of the item is heard in the same way.
   [DOUBT: the game shows a question over this menu too, but the scenario expects only the option and its position,
   with no question. Which is it?]
4. When a menu closes and the team screen is back, the player hears the
   selected Pokémon again.
5. When the player chooses to change the order, they hear what the game asks,
   then each Pokémon as they move, as in [ST-52](st-52-party-screen.md). After the
   exchange, the Pokémon now selected is heard with its new position.
6. What the game writes on the team screen after an action, such as having
   taken an item or a Pokémon holding none, is heard.
   [DOUBT: what T says while that message is on screen. Today it says the selected Pokémon over it.]
   [DOUBT: these messages are heard today, since the game writes them as any text box, so the scenario of taking an
   item would pass before any code. Is the criterion to be only checked, or does it ask for more, such as T?]
7. (no scenario: checked by ear, the game's text can't enter the repository) With the player's Spanish Platinum, the menu, the item's menu, taking an item and changing the order are heard.

## Scenario delta

- + tests/features/party.feature: The menu of a Pokémon is heard with the game's question
- + tests/features/party.feature: Moving in the menu of a Pokémon says the new option
- + tests/features/party.feature: A field move is an option of the menu of a Pokémon
- + tests/features/party.feature: The menu of the item of a Pokémon is heard
- + tests/features/party.feature: Leaving the menu of a Pokémon says the Pokémon again
- + tests/features/party.feature: Changing the order says what is asked and each Pokémon
- + tests/features/party.feature: What the game writes after taking an item is heard

## Out of scope

- What each field move does once chosen: its own text boxes are heard as any other.
- The Bag opened to give an item: a [proposal](../proposals/index.md).

## Notes for planning

From ST-52's review: giving an item from the team screen goes through the Bag and reopens it with another mode, so it
is silent until the next key; and T says the selected Pokémon even over a message the screen writes.

## Retro

- Corrections: messages after an action (criterion 6) are the product owner's.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

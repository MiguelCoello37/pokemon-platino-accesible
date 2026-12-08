---
id: ST-20
state: ready
holder: tech-lead-st-20
scenarios: tests/features/battle.feature
plan: docs/plans/core/st-20-battle-moves.md, docs/plans/tool/st-20-battle-moves.md
---
# ST-20 — Hear the moves in a battle

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the move selected in a battle, with its type and
its PP, so that I choose my attack knowing what it is.

Depends on ST-17.

**Plans:** [core](../plans/core/st-20-battle-moves.md), [tool](../plans/tool/st-20-battle-moves.md)

The [moves menu](../glossary/moves-menu.md) is on the touch screen: four
moves in two rows of two, and the button to go back under them. Each move
shows its name, its type and its PP, left and maximum. The selection can stop
on a slot with no move, where A does nothing. It doesn't go round. It starts on
the last move used in that battle. If the player opened the menu by touching
the screen, nothing is selected until a button is pressed
(`src/battle/battle_subscreen.c` in `pret/pokeplatinum`).

## Gherkin

- [tests/features/battle.feature](../../tests/features/battle.feature)

## Acceptance criteria

1. When the moves menu appears, the player hears the selected move only,
   interrupting what was being spoken. It is heard once while nothing moves,
   and again when the menu appears again: in the next turn, or after going
   back.
2. A move is heard with its name, its type and its PP, left and maximum:
   "Placaje, Normal, 35 de 35 PP" ("Tackle, Normal, 35 of 35 PP"). With none
   left it is "0 de 35 PP". The name and the type are the game's own words. Its
   position isn't said.
3. When the selection moves, the player hears the new option, interrupting what
   was being spoken.
4. A slot with no move is heard as "Vacío" ("Empty"), and the button to go back
   with the game's own word: "Salir".
5. A press that doesn't move the selection, at an edge of the menu, says nothing
   and doesn't interrupt what is being spoken.
6. When the player chooses a move or goes back, the option being spoken stops,
   and the project says nothing about the menu closing.
7. T never says the moves menu's option. With the menu on screen it does what it
   did before: it says the page of the text box, if there is one (ST-08).
8. While the game shows nothing selected, no move is heard; the selected one is
   heard as soon as the game shows it.
9. (no scenario: checked by ear, the game's text can't enter the repository)
   With the player's Spanish Platinum, from the save state in BizHawk's slot 5
   (the first battle, against Chimchar, with the moves menu open), Turtwig's two
   moves, the two empty slots and "Salir" are heard moving around the menu; and,
   after using a move, its PP have gone down in the next turn.

## Scenario delta

- + tests/features/battle.feature: The selected move is heard with its type and its PP
- + tests/features/battle.feature: The moves menu interrupts what is being spoken
- + tests/features/battle.feature: A move is heard once while nothing moves
- + tests/features/battle.feature: The move is heard again in the next turn, with the PP it has left
- + tests/features/battle.feature: A move with no PP left
- + tests/features/battle.feature: Moving around the moves menu says the new option at once
- + tests/features/battle.feature: A press at the edge of the moves menu says nothing
- + tests/features/battle.feature: Leaving the moves menu stops the option being spoken
- + tests/features/battle.feature: T says the text box, not the move
- + tests/features/battle.feature: A move is heard once the game shows it selected

## Out of scope

- The menu before this one: Fight, Bag, Pokémon and Run
  ([ST-21](st-21-battle-actions.md)).
- The battle's text, such as the game's explanation when a move can't be used
  ([ST-22](st-22-battle-text.md)).
- Choosing the target in a double battle.
- A move's power, accuracy and description, and whether it is effective: this
  menu doesn't show them.
- A key that says all the moves at once.

## Retro

- Corrections: the product owner recommended repeating the option at the edge, as
  in Rowan's lists; the user wants silence. The product owner recommended that T
  say the move, as in the start menu; the user wants T for the text at the bottom
  of the top screen, which tells the battle.
- Repeated questions: none.
- Escaped: criterion 8 is the product owner's, from the game's source: it only
  happens when the menu is opened by touch.
- Gates: `scripts/sanchin check`.
- Friction: none. A save state holds a picture of the game, so the screen was
  seen without opening BizHawk.

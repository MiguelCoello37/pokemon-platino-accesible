---
id: ST-62
state: implemented
date: 2026-12-13
scenarios: tests/features/forget-move.feature
plan: docs/plans/core/st-62-forget-a-move.md
---
# ST-62 — Hear the moves when a Pokémon learns a new one in a battle

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear my Pokémon's moves and the one it wants to learn, with what each does, so that I choose which one it forgets.

Depends on ST-20 and ST-22.

**Plans:** [core](../plans/core/st-62-forget-a-move.md)

In a battle, when a Pokémon that knows four moves wants to learn another and the
player accepts, the bottom of the top screen asks which move to forget and the
[touch screen](../glossary/touch-screen.md) shows the
[forget-move screen](../glossary/forget-move-screen.md): the four moves and the
new one, each with its type and PP, and the button to go back. A on a move opens
its sheet, with its class, power, accuracy and description, the button that
confirms it and the button to go back (`src/battle_sub_menus/battle_party.c` in
`pret/pokeplatinum`).

## Gherkin

- [tests/features/forget-move.feature](../../tests/features/forget-move.feature)

## Acceptance criteria

1. When the list of moves appears, the player hears the selected move after the
   question, without cutting it: "Placaje, Normal, 35 de 35 PP" ("Tackle,
   Normal, 35 of 35 PP"), as in the [moves menu](../glossary/moves-menu.md)
   (ST-20). It is heard once while nothing moves.
2. The move the Pokémon wants to learn is heard as new: "Nuevo: Mordisco,
   Siniestro, 25 de 25 PP" ("New: Bite, Dark, 25 of 25 PP").
3. When the selection moves, the player hears the new option, interrupting what
   was being spoken; the button to go back is heard with the game's word
   ("Salir"). A press that doesn't move the selection says nothing and doesn't
   interrupt.
4. When a move's sheet appears, the player hears all of it at once, interrupting
   what was being spoken: name, type, class, power, accuracy, PP and description,
   the new move's beginning with "Nuevo". A power or accuracy shown as dashes is
   "sin potencia" or "sin precisión" ("no power", "no accuracy").
5. On a sheet, moving the selection says the button reached with the game's own
   word, the one that confirms and the one to go back.
6. On a sheet, L says the next piece of data, J the one before and K the same one
   again, from the name, going round.
7. T says the question at the bottom of the top screen, on the list and on a
   sheet, and not the move.
8. When the move to forget can't be forgotten (an HM move), the player hears the
   game's warning.
9. Going back from a sheet, the player hears the move selected in the list again.
   When the screen closes, what is being spoken of it stops and J, K and L say
   nothing of it.
10. (no scenario: checked by ear, the game's text can't enter the repository)
    With the player's Spanish Platinum, from the save state in BizHawk's slot 1
    (Grotle wanting to learn Mordisco), the five moves, a sheet of one of the
    four and the new one's, J, K, L and T are heard.

## Scenario delta

- + tests/features/forget-move.feature: The selected move is heard after the question
- + tests/features/forget-move.feature: The move to learn is heard as new
- + tests/features/forget-move.feature: Moving in the list of moves to forget says the new option at once
- + tests/features/forget-move.feature: A press at the edge of the list says nothing
- + tests/features/forget-move.feature: A sheet is heard with everything the move does
- + tests/features/forget-move.feature: The sheet of the new move is heard as new
- + tests/features/forget-move.feature: A move with no power and no accuracy
- + tests/features/forget-move.feature: Moving on a sheet says the button reached
- + tests/features/forget-move.feature: J, K and L go through the sheet data by data
- + tests/features/forget-move.feature: T says the question, not the move
- + tests/features/forget-move.feature: An HM move says it can't be forgotten
- + tests/features/forget-move.feature: Going back from a sheet says the move again
- + tests/features/forget-move.feature: Closing the screen stops it being spoken

## Out of scope

- The contest data the screen can show instead, once the player has visited a
  contest hall.
- Forgetting a move outside a battle (a TM, a Rare Candy, an evolution), which
  uses the [Pokémon data](../glossary/pokemon-data.md) screen: a
  [proposal](../proposals/index.md).
- The Yes/No questions before and after this screen, and the battle's messages
  ([ST-22](st-22-battle-text.md)).

## Retro

- Corrections: the product owner recommended T to say the five moves; the user
  wants it to say the question, and the data of a move to be heard on entering it.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none. The save state's picture showed the screen without opening
  BizHawk.

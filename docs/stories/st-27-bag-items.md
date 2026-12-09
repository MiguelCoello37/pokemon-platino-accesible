---
id: ST-27
state: implemented
date: 2026-12-09
scenarios: tests/features/bag.feature
plan: docs/plans/core/st-27-bag-items.md
---
# ST-27 — Hear the items of the Bag

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the pockets and the items of the Bag that I open
from the start menu, so that I know what I carry and how many of each.

Depends on ST-09 and ST-17.

Left and right change the [pocket](../glossary/pocket.md) and go round; up and
down move through its items and don't. The last entry of every pocket closes
the Bag. The game opens the Bag on the last pocket and entry used. The list
shows no quantity for key items and HMs, and marks the key item assigned to
the Y button (`applications/bag/` in `pret/pokeplatinum`).

**Plans:** [core](../plans/core/st-27-bag-items.md)

## Gherkin

- [tests/features/bag.feature](../../tests/features/bag.feature)

## Acceptance criteria

1. When the Bag appears from the start menu, or comes back from another screen
   it opened, the player hears the pocket, how many different items it has and
   the selected entry: "Botiquín, 8 objetos. Poción, 3 unidades, 1 de 9"
   ("Medicine, 8 items. Potion, 3 units, 1 of 9"). One is said in singular: "1
   objeto", "1 unidad". It is heard once while nothing moves.
2. The entry that closes the Bag counts in the position but not in the number
   of items: it is heard as "Cerrar bolsa, 9 de 9". An empty pocket is heard as
   "Botiquín, 0 objetos. Cerrar bolsa, 1 de 1".
3. When the player changes pocket, what is being spoken stops at once. When the
   game shows the new one's list, about half a second later, the player hears the
   same as in criterion 1 for it; also when it goes round. Passing several pockets
   quickly, only the last one is heard.
4. When the selection moves, the player hears only the new entry, "Poción, 3
   unidades, 1 de 9", without the pocket or the description, interrupting what
   was being spoken.
5. When the player presses up on the first entry or down on the last, where the
   game doesn't move, they hear the same entry again, interrupting what was
   being spoken.
6. A TM is heard with its number and its move: "MT26 Terremoto, 1 unidad, 4 de
   13", with the game's zero below ten, "MT01"; an HM the same, without zero or
   quantity: "MO1 Corte, 5 de 13". A berry is heard
   with its number and a full stop, so that the number doesn't sound like a
   quantity: "1. Baya Zreza, 3 unidades, 1 de 7".
7. A key item is heard without quantity: "Bici, 2 de 7". The one assigned to the
   Y button is heard as "Bici, asignado, 2 de 7" ("Bicycle, registered, 2 of
   7"), with the word the game uses.
8. The pockets are heard as "Objetos", "Botiquín", "Poké Balls", "MT y MO",
   "Bayas", "Cartas", "Objetos de batalla" and "Objetos clave": the game's names,
   with its abbreviations said whole.
9. With the Bag's list on screen, T says only the description the game shows of
   the selected entry, interrupting what was being spoken.
10. When the player presses A on an item, what is being spoken stops. While the
    item's menu is open, T says nothing. Back in the list, the player hears the
    selected entry, with the quantity left, without the pocket. The same after
   moving an item with Select, or cancelling it.
11. When the Bag closes, what is being spoken of it stops, and T no longer says
    a description.
12. (no scenario: checked by ear, the game's text can't enter the repository)
    With the player's Spanish Platinum, from a save state or saved game with
    items in several pockets, this is heard opening the Bag, going round the
    pockets, reaching both ends of a list, pressing T and closing it.

## Scenario delta

- + tests/features/bag.feature: Opening the Bag says the pocket, its items and the selected entry
- + tests/features/bag.feature: The Bag is heard once while nothing moves
- + tests/features/bag.feature: The Bag is heard again on the way back from another screen
- + tests/features/bag.feature: One item and one unit are said in singular
- + tests/features/bag.feature: An empty pocket says it has no items
- + tests/features/bag.feature: Changing pocket stops what is being spoken and says the new one
- + tests/features/bag.feature: Passing several pockets quickly says only the last one
- + tests/features/bag.feature: Moving through a pocket says only the new entry
- + tests/features/bag.feature: Pressing past the end of a pocket says the same entry again
- + tests/features/bag.feature: TMs, HMs and berries are heard with their number
- + tests/features/bag.feature: A TM below ten is heard with the game's zero
- + tests/features/bag.feature: Key items are heard without quantity
- + tests/features/bag.feature: Each pocket is heard by its whole name
- + tests/features/bag.feature: T says only the description of the selected entry
- + tests/features/bag.feature: Choosing an item stops the entry being spoken, and T says nothing in its menu
- + tests/features/bag.feature: Back from an item's menu the selected entry is heard
- + tests/features/bag.feature: After moving an item with Select the selected entry is heard
- + tests/features/bag.feature: Closing the Bag stops the entry being spoken
- + tests/features/bag.feature: T doesn't say a description once the Bag has closed

## Out of scope

- The menu of an item (use, give, trash, assign) and what the game says and
  asks after it: the story after this one, in the [proposals](../proposals/index.md).
- Moving an item to another position with Select: a
  [proposal](../proposals/index.md). Until then nothing is heard while moving
  it, and B cancels; what is heard after it is criterion 10's.
- The Bag in a battle, and the Bag opened from elsewhere: to sell, to plant a
  berry, to give an item from the party, to cook Poffins.
- T when the game's memory can't be read:
  [ISSUE-02](../issues/issue-02-lists-unreadable-memory.md).

## Retro

- Corrections: the product owner recommended no position, no total, and closing
  the Bag not counting as an entry; the user wants the position and the total,
  and "x of 9" with 8 items, so that the player knows there is one entry more.
  The user first chose the description after each name, and then only with T.
  The user added a full stop after a berry's number, so that it doesn't sound
  like one berry.
- Repeated questions: T was asked twice, because the description moved to it.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: the word for the item on Y was looked up in the player's ROM.

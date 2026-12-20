---
id: ST-72
state: ready
holder: tech-lead
scenarios: tests/features/battle-bag.feature
---
# ST-72 — Hear the Bag in a battle and choose an item

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the pockets, the items and the sheet of an item in the
Bag I open in a battle, so that I choose what to use knowing what I carry and what
it does.

Depends on ST-21, ST-27 and ST-69.

The Bag option of the [actions menu](../glossary/actions-menu.md) opens the
[battle Bag](../glossary/battle-bag.md) on the
[touch screen](../glossary/touch-screen.md), with no question. Its first screen has
four big buttons, one per battle pocket ("Restaurar PS/PP", "Poké Balls",
"Curación estados", "Obj. combate"), a wide button with the item used last, which
opens that item's sheet and is empty and does nothing until an item has been used,
and the arrow to go back. A pocket shows its items six by six, with the name and the
quantity of each, the page it is on and how many it has, a button for the page before,
one for the page after, which go round, and the arrow to go back; with one page those
two buttons do nothing, and the places of the last page with no item stay empty. An
item's sheet shows its name, its quantity, its description, a wide button "Usar" and
the arrow to go back. When the item can't be used the game writes why on the sheet
and leaves it open (`src/battle_sub_menus/battle_bag*.c` in `pret/pokeplatinum`).

## Gherkin

- [tests/features/battle-bag.feature](../../tests/features/battle-bag.feature)

## Acceptance criteria

1. When the battle Bag appears, the player hears its selected button, with no
   position: "Restaurar PS y PP". It is heard once while nothing moves.
2. The pockets are heard as "Restaurar PS y PP", "Poké Balls", "Curación estados" and
   "Objetos de combate": the game's names, with its abbreviations said whole. The
   button of the item used last is heard as "Último objeto usado, Poción"; while it
   is empty, as "Último objeto usado, ninguno". The arrow is heard as "Volver".
3. When the selection moves in the battle Bag, the player hears only the new button,
   interrupting what was being spoken. A press that doesn't move the selection says
   nothing and doesn't interrupt. T says the selected button again, interrupting
   what was being spoken.
4. When the player chooses a pocket, the player hears, interrupting what was being
   spoken, the pocket, how many different items it has and the selected entry, with
   its quantity and its position in the whole pocket: "Restaurar PS y PP, 14 objetos.
   Poción, 3 unidades, 8 de 14". One is said in singular: "1 objeto", "1 unidad". It
   is heard once while nothing moves.
5. An empty pocket is heard as "Poké Balls, 0 objetos. Vacío"; a place with no item
   is heard as "Vacío", with no position.
6. When the selection moves in a pocket, the player hears only the new entry,
   interrupting what was being spoken. The page buttons are heard as "Página
   anterior" and "Página siguiente", and with one page as "Página anterior, no
   disponible" and "Página siguiente, no disponible"; the arrow as "Volver". A press
   that doesn't move the selection says nothing and doesn't interrupt. T says the
   selected entry again, interrupting what was being spoken.
7. When the page changes, the player hears the new page and how many there are,
   "Página 2 de 3", interrupting what was being spoken, and after it, when the
   selection is on an item, that entry: "Poción, 3 unidades, 8 de 14". Also when it
   goes round. Choosing a page button that does nothing says nothing.
8. When the player chooses an item, or the button of the item used last, the player
   hears, interrupting what was being spoken, the item, its quantity, its description
   and the selected button: "Poción, 3 unidades. Restaura 20 PS de un Pokémon. Usar".
9. When the selection moves on the sheet, the player hears only the new button,
   "Volver" or "Usar", interrupting what was being spoken. A press that doesn't move
   the selection says nothing and doesn't interrupt. T says the selected button
   again, not the description.
10. When the item can't be used, the player hears what the game writes. When the
    sheet is back, the player hears its selected button again.
11. When the player goes back from a sheet opened from a pocket, the player hears the
    selected entry of the pocket, without the pocket's name; when the player goes
    back from a pocket, or from a sheet opened with the item used last, the selected
    button of the battle Bag.
    [DOUBT: the game doesn't go back to the first screen from the sheet of the item
    used last: the sheet's arrow always goes to the pocket, here the item's pocket on
    its page, with the item selected (`BattleBagTask_UseItemScreen`). What does the
    player hear then? The tech-lead recommends the pocket, its items and the selected
    entry, as when a pocket is chosen, since the player hasn't heard that pocket. The
    scenario "Going back from the sheet of the item used last says its button" asserts
    the first screen.]
12. When the item is used, or the player goes back to the actions menu, what is
    being spoken of the battle Bag stops, and T says nothing of it.
13. (no scenario: checked by ear, the game's text can't enter the repository)
    With the player's Spanish Platinum, from the save state in BizHawk's slot 3
    (Grotle against a wild Bibarel, with the battle Bag open), the four pockets, the
    empty button of the item used last and the arrow are heard; then a pocket with
    more than one page and its pages, an empty pocket, an item's sheet with its
    description, an item that can't be used and the way back, with T on each screen;
    and, after using an item in a later turn, the button of the item used last with
    its name.
    [DOUBT: slot 3 can't give this check. Its pockets hold 2, 6, 5 and 4 items: none
    has a second page and none is empty. Only a battle item or a Poké Ball gives the
    message of an item that can't be used (the others go on to the team screen), and
    none it carries can give it there (a battle item already in effect, a second
    one of it, would). Which save, or what to get first?]
    [DOUBT: with the keys, a page change always leaves the selection on the page
    button (the game doesn't move it), so the entry after the page (criterion 7, and
    the scenario "Changing page says the page and the selected entry") is only heard
    after touching the screen, which is out of scope. Keep it, or drop it?]

## Scenario delta

- + tests/features/battle-bag.feature: The battle Bag says its selected button
- + tests/features/battle-bag.feature: The buttons of the battle Bag are heard by their whole names
- + tests/features/battle-bag.feature: The button of the item used last says which item it is
- + tests/features/battle-bag.feature: Moving in the battle Bag says only the new button
- + tests/features/battle-bag.feature: A press at the edge of the battle Bag says nothing
- + tests/features/battle-bag.feature: T says the selected button of the battle Bag again
- + tests/features/battle-bag.feature: Choosing a pocket says the pocket, its items and the selected entry
- + tests/features/battle-bag.feature: One item and one unit are said in singular in a battle pocket
- + tests/features/battle-bag.feature: An empty battle pocket says it has no items
- + tests/features/battle-bag.feature: Moving in a battle pocket says only the new entry
- + tests/features/battle-bag.feature: The page buttons say when they do nothing
- + tests/features/battle-bag.feature: A press at the edge of a battle pocket says nothing
- + tests/features/battle-bag.feature: T says the selected entry of a battle pocket again
- + tests/features/battle-bag.feature: Changing page says the page and the selected entry
- + tests/features/battle-bag.feature: Changing page on a button says only the page
- + tests/features/battle-bag.feature: A page button that does nothing says nothing
- + tests/features/battle-bag.feature: Choosing an item says its sheet
- + tests/features/battle-bag.feature: The button of the item used last opens its sheet
- + tests/features/battle-bag.feature: Moving on an item's sheet says only the new button
- + tests/features/battle-bag.feature: T says the selected button of an item's sheet, not its description
- + tests/features/battle-bag.feature: An item that can't be used says why
- + tests/features/battle-bag.feature: Going back from an item's sheet says the entry of the pocket
- + tests/features/battle-bag.feature: Going back from a pocket says the button of the battle Bag
- + tests/features/battle-bag.feature: Going back from the sheet of the item used last says its button
- + tests/features/battle-bag.feature: Using an item stops the battle Bag being spoken
- + tests/features/battle-bag.feature: Going back to the actions menu stops the battle Bag being spoken

## Out of scope

- The team screen that opens when the item is used on a Pokémon (a Potion, a status
  healer): a [proposal](../proposals/index.md). What the battle says after an item is
  used, or a Poké Ball is thrown, is the battle's text ([ST-22](st-22-battle-text.md)).
- The catching tutorial, where the game uses the battle Bag by itself.
- Touching the battle Bag's buttons with the stylus: what is heard is the same as
  with the keys, but only the keys are checked.
- T when the game's memory can't be read:
  [ISSUE-02](../issues/issue-02-lists-unreadable-memory.md).

## Retro

- Corrections: none; the user took every recommendation: the three screens in one
  story, the position in the whole pocket with the page said when it changes, the
  name of the item used last, the description when the sheet opens, "Vacío" and
  "no disponible" for what does nothing, and the reason then the button when an item
  can't be used.
- Repeated questions: none.
- Escaped: none yet.
- Gates: `scripts/sanchin check`.
- Friction: the save state's picture showed the screen without opening BizHawk, and
  the decompilation answered how the pages, the empty places and the item used last
  behave before asking.

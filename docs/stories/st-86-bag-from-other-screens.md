---
id: ST-86
state: ready
holder: tech-lead-st-86
scenarios: tests/features/bag.feature, tests/features/party.feature
plan: docs/plans/core/st-86-bag-from-other-screens.md
---
# ST-86 — Hear the Bag wherever it opens to choose an item

[Docs](../index.md) · [Stories](index.md)

**Plans:** [core](../plans/core/st-86-bag-from-other-screens.md)

As a player, I want to hear the Bag when it opens to give an item, plant a berry
or cook Poffins, and what the game answers when I give an item to a Pokémon of my
team, so that I choose the right item and know what my Pokémon ended up holding.

Depends on ST-27 and ST-53.

The game opens the same Bag from other screens to choose one item: from the
item's menu of a Pokémon of the team, "Dar" ("Give"); from the PC, to give an
item to a Pokémon of a box; from soft soil, to plant a berry; and to cook
Poffins. The PC's has every [pocket](../glossary/pocket.md) but the mail's; the
last two have only the berries'. The one to cook Poffins shows, in the place of
the pocket's name, how many Poffins the player has out of 100. Giving to a
Pokémon of the team goes back to the team screen, which writes what happened, or
asks whether to swap the item when the Pokémon already holds one.

Supersedes criterion 1 of [ST-52](st-52-party-screen.md) when the team screen
appears after choosing an item to give: what the game writes comes first.

## Gherkin

- [tests/features/bag.feature](../../tests/features/bag.feature)
- [tests/features/party.feature](../../tests/features/party.feature)

## Acceptance criteria

1. When the Bag opens to give an item to a Pokémon of the team, to give one to a
   Pokémon of the PC, to plant a berry or to cook Poffins, the player hears the
   same as from the start menu: "Botiquín, 8 objetos. Poción, 3 unidades, 1 de
   9". Moving through the entries, pressing past an end, changing pocket and
   closing the Bag are heard as in [ST-27](st-27-bag-items.md).
2. Where the Bag has only the berries, left and right say nothing, as the pocket
   doesn't change.
3. With the list on screen, T says the description of the selected entry, as in
   ST-27.
4. In the Bag opened to cook Poffins, N says how many Poffins the player has:
   "Tienes 12 pokochos de 100" ("You have 12 Poffins of 100"), interrupting what
   was being spoken. They aren't said when the Bag opens. In the other Bags of
   criterion 1 N says nothing, as the screen shows neither Poffins nor money.
5. When the player chooses an item that can't be held, such as a key item, what
   the game answers is heard whole and T repeats it. Back in the list, the player
   hears the selected entry, without the pocket.
6. When the player chooses an item for a Pokémon of the team that holds none, the
   entry being spoken stops and the player hears what the game writes on the team
   screen, without the Pokémon before it. T repeats it. When the message closes,
   they hear the selected Pokémon, as after taking an item in
   [ST-53](st-53-party-pokemon-menu.md).
7. When the Pokémon already holds an item, the player hears what the game says and
   its question, and then the selected answer with its position, "Sí, 1 de 2",
   without cutting the question. Moving says the new answer, interrupting. T
   repeats the question and then the answer.
8. Answering stops the answer being spoken. After yes, what the game writes is
   heard as in criterion 6; after no, the player hears the selected Pokémon.
9. (no scenario: checked by ear, the game's text can't enter the repository)
   With the player's Spanish Platinum, from the save states of 2026-12-27 in
   BizHawk's slots 2 (giving to Luxray), 3 (the PC), 4 (Poffins) and 5
   (planting), this is heard: going through each list and its pockets, T, N in
   slot 4, a key item refused, giving an item to Luxray, and giving it another,
   once answering No and once Yes.

## Scenario delta

- + tests/features/bag.feature: The Bag opened from another screen says the pocket, its items and the selected entry
- + tests/features/bag.feature: Moving in the Bag opened to give an item is heard as from the start menu
- + tests/features/bag.feature: Changing pocket in the Bag opened to give an item says the new one
- + tests/features/bag.feature: Left and right say nothing in a Bag with only the berries
- + tests/features/bag.feature: T says the description in the Bag opened from another screen
- + tests/features/bag.feature: N says the Poffins in the Bag opened to cook them
- + tests/features/bag.feature: N says nothing in a Bag that shows no Poffins
- + tests/features/bag.feature: An item that can't be held says the game's answer and then the entry again
- + tests/features/bag.feature: Closing the Bag opened from another screen stops the entry being spoken
- + tests/features/party.feature: Giving an item says what the game writes and then the Pokémon
- + tests/features/party.feature: Giving an item to a Pokémon that holds one asks whether to swap it
- + tests/features/party.feature: T repeats the question of swapping the item and then the answer
- + tests/features/party.feature: Swapping the item says what the game writes and then the Pokémon
- + tests/features/party.feature: Not swapping the item says the Pokémon again

## Out of scope

- The Bag opened to sell, which says the money first: [ST-50](st-50-shop-sell.md).
- The menu of a chosen berry in the Bag opened to cook Poffins ("Vale", "Ver
  ficha", "Salir"), the sheet of the berry, and the cooking: the menu goes with
  that of the Bag's items, [ST-88](st-88-bag-item-menu.md).
- Cooking Poffins with other players, which needs their consoles.
- The PC's boxes, and what they write after giving an item: a
  [proposal](../proposals/index.md).
- Writing a mail given to a Pokémon: a [proposal](../proposals/index.md).
- Giving an item from the Bag's own menu, which opens the team screen to choose
  the Pokémon: [ST-87](st-87-choose-a-pokemon.md).

## Notes for planning

Traced on 2026-12-27 with the kit in the player's Spanish Platinum, from the four
save states of criterion 9. The Bag's code reads only the one of the start menu
(mode 0), so every other one is silent.

| Bag | Mode (`BagContext` + 0x65) | State with its list | Where its `ApplicationManager` is |
|---|---|---|---|
| Team, give | 1 | 14 | The overworld's child, as the start menu's. |
| PC, give | 1 | 14 | A pointer at + 0x210 of the data of the PC's application, which is the overworld's child. |
| Cook Poffins | 4 | 1 | A pointer at + 0x1C of the data of the Poffin application, which is the overworld's child. |
| Plant | 3 | 23 | The overworld's child. |

- In the four, the running screen's data is the `BagController`, whose + 0xC4 is
  the `BagContext`, the arguments of its manager.
- The refusal of an item that can't be held is state 15.
- Back from giving, the team screen (`PartyMenu` mode) has mode 10 and its state
  is 0 fading in, 9 with "ya lleva" and the question, 10 with the Yes/No, and 11
  with the last message. Closing it, or answering No, sets mode 0 and state 1.
  Closing the Bag with nothing chosen opens the team screen in mode 0.
- What the team screen writes, and the Pokémon after it, may already be heard
  today; the scenarios of the team screen start in the Bag, which isn't.

## Retro

- Corrections: the product owner recommended only giving from the team, with the
  other places in another story; the user wanted all of them, and left a save
  state in each. The count of Poffins was recommended on opening; the user wants
  it only with N, as the money.
- Repeated questions: none.
- Escaped: none known. Every state the criteria name was seen with the trace kit
  before writing them.
- Gates: `scripts/sanchin check`.
- Friction: none.

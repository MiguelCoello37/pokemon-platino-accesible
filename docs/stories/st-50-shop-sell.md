---
id: ST-50
state: ready
holder: product-owner
scenarios: tests/features/shop.feature
---
# ST-50 — Sell to a shop from the Bag

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the Bag when I sell and what each sale pays, so that
I can get money without giving away something I want to keep.

Depends on ST-48 and ST-49.

Choosing to sell opens the Bag, which also shows the money. Choosing an item
with several units, the game asks how many and shows the quantity and what it
pays; with one unit it goes straight to the confirmation. Some items can't be
sold (`applications/bag/` in `pret/pokeplatinum`).

## Gherkin

- [tests/features/shop.feature](../../tests/features/shop.feature)

## Acceptance criteria

1. When the Bag opens to sell, the player hears their money and then what the
   Bag says from the start menu: "Tienes 3000 pokédólares. Botiquín, 2 objetos.
   Tila, 3 unidades, 1 de 3". Moving through entries and pockets is heard as
   from the start menu.
2. With the Bag open to sell, T says the description of the selected entry and N
   says the money.
3. When the game asks how many, the player hears the question and then the
   quantity and what it pays, "1, 100 pokédólares". Each change says only both,
   "3, 300 pokédólares", interrupting what was being spoken.
4. When the game asks to confirm, with one unit or after the quantity, the
   player hears the question and then the selected answer, "Sí, 1 de 2".
5. What the game says after a sale, and for an item that can't be sold, is
   heard whole.
6. Back in the Bag after selling, refusing or cancelling, the player hears the
   selected entry with the quantity left, without the pocket or the money.
7. While choosing the quantity or confirming, T repeats the question and then
   the quantity with what it pays, or the selected answer. While the game says
   how the sale ended, or that it won't buy the item, it repeats that.
8. When the Bag closes, the player hears the clerk and the clerk's menu again,
   as in ST-48.
9. (no scenario: checked by ear, the game's text can't enter the repository)
    With the player's Spanish Platinum, in a Poké Mart, this is heard: selling
    one unit and several, refusing, an item that can't be sold, and leaving.

## Scenario delta

- + tests/features/shop.feature: The Bag opened to sell says the money before the pocket
- + tests/features/shop.feature: T and N in the Bag opened to sell say the description and the money
- + tests/features/shop.feature: Choosing how many to sell says the quantity and what it pays
- + tests/features/shop.feature: Confirming a sale says the question and the answer
- + tests/features/shop.feature: What the game says after trying to sell is heard whole
- + tests/features/shop.feature: Back in the Bag after selling the entry is heard with what is left
- + tests/features/shop.feature: T repeats the selling question and then the quantity
- + tests/features/shop.feature: Closing the Bag opened to sell returns to the clerk's menu
- + tests/features/shop.feature: T repeats what the game answered to a sale

## Out of scope

- The menu of an item in the Bag opened from the start menu: a
  [proposal](../proposals/index.md).

## Retro

- Corrections: none. Refined again on 2026-12-12, with ST-49: T repeats what the
  game answered.
- Repeated questions: none.
- Escaped: the first refinement left T unsaid while the game answers.
- Gates: `scripts/sanchin check`.
- Friction: none.

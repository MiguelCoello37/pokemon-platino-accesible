---
id: ST-49
state: ready
holder: product-owner
scenarios: tests/features/shop.feature
---
# ST-49 — Buy in a shop, hearing how many and for how much

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear how many I am buying, what they cost and what the
clerk answers, so that I can buy on my own without spending by mistake.

Depends on ST-48.

Choosing an item on sale, the clerk asks how many. The screen shows how many of
it are in the Bag, the quantity and the total price. Up and down change the
quantity by one and left and right by ten, within what the money allows. Then
the clerk asks to confirm with Yes or No (`overlay007/shop_menu.c` in
`pret/pokeplatinum`).

## Gherkin

- [tests/features/shop.feature](../../tests/features/shop.feature)

## Acceptance criteria

1. When the clerk asks how many, the player hears the question and then, without
   interrupting it, how many are in the Bag, the quantity and the total: "En la
   mochila: 5. 1, 200 pokédólares" ("In Bag: 5. 1, 200 Pokédollars").
2. When the quantity changes, the player hears only the quantity and the total,
   "3, 600 pokédólares", interrupting what was being spoken. When they press and
   the game leaves it as it was, they hear it again.
3. When the clerk asks to confirm, the player hears the question and then the
   selected answer, "Sí, 1 de 2" ("Yes, 1 of 2"). Moving between answers says
   the new one at once.
4. What the clerk says on each ending is heard whole: the thanks, the free
   Premier Ball, not enough money, and no room in the Bag.
5. Back in the list, after buying, refusing or cancelling the quantity, the
   player hears the selected entry, without the money.
6. N says the money the player has while choosing the quantity and confirming,
   and after buying it says what is left.
7. While choosing the quantity or confirming, T repeats the clerk's question and
   then the quantity with its total, or the selected answer.
8. (no scenario: checked by ear, the game's text can't enter the repository)
    With the player's Spanish Platinum, in a Poké Mart, this is heard: buying
    one item and several, refusing, cancelling, and an item they can't pay for.

## Scenario delta

- + tests/features/shop.feature: Being asked how many says what is in the Bag, the quantity and the total
- + tests/features/shop.feature: Changing the quantity says only the quantity and the total
- + tests/features/shop.feature: A quantity that cannot change is said again
- + tests/features/shop.feature: Confirming a purchase says the question and the answer
- + tests/features/shop.feature: What the clerk says on each ending of a purchase is heard whole
- + tests/features/shop.feature: Back in the list after the quantity the entry is heard without the money
- + tests/features/shop.feature: N says the money left after buying
- + tests/features/shop.feature: T repeats the clerk's question and then the quantity

## Out of scope

- Selling: [ST-50](st-50-shop-sell.md).

## Retro

- Corrections: none; the user chose the short form of the quantity.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

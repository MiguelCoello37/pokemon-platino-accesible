---
id: ST-48
state: implemented
date: 2026-12-12
scenarios: tests/features/shop.feature
plan: docs/plans/core/st-48-shop-items.md, docs/plans/tool/st-48-shop-items.md
---
# ST-48 — Hear a shop's menu and the items on sale

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the clerk's menu and the items on sale with their
prices, so that I know what a shop sells and whether I can pay for it.

Depends on ST-18, ST-27 and ST-42.

The shops of this story are the ones that sell items for the Bag for money: the
Poké Marts, the counters of the Veilstone Department Store that sell items, and
the herb shop. The clerk greets and offers to buy, to sell or to leave. The
list of items on sale shows each name and price, the money the player has, the
description of the selected item, and ends with an entry that leaves it
(`overlay007/shop_menu.c` in `pret/pokeplatinum`).

**Plans:** [core](../plans/core/st-48-shop-items.md), [tool](../plans/tool/st-48-shop-items.md)

## Gherkin

- [tests/features/shop.feature](../../tests/features/shop.feature)

## Acceptance criteria

1. When the clerk's menu appears, the player hears the selected option with its
   position, "Comprar, 1 de 3" ("Buy, 1 of 3"), after what the clerk says, which
   it doesn't interrupt. It is heard once while nothing moves.
2. When the selection moves in the clerk's menu, the player hears the new
   option, interrupting what was being spoken. Choosing or closing the menu
   stops what is being spoken of it.
3. When the list of items on sale appears, the player hears their money and the
   selected entry with its price and position: "Tienes 3000 pokédólares. Tila,
   200 pokédólares, 1 de 3". It is heard once while nothing moves.
4. When the selection moves, the player hears only the new entry, interrupting
   what was being spoken. When they press past an end of the list, where the
   game doesn't move, they hear the same entry again.
5. A TM is heard with its number and its move, as in the Bag: "MT38 Llamarada,
   5500 pokédólares, 1 de 2".
6. The entry that leaves the list counts in the position and is heard with the
   word the game shows and without price: "Salir, 3 de 3".
7. With the list on screen, T says only the description the game shows of the
   selected item, interrupting what was being spoken; on the entry that leaves,
   it says nothing.
8. With the list on screen, N says the money the player has, "Tienes 3000
   pokédólares" ("You have 3000 Pokédollars"), interrupting what was being
   spoken.
9. N says nothing where the screen shows no money: walking, and in the clerk's
   menu.
10. When the list closes, what is being spoken of it stops, and T and N say
    nothing of it.
11. (no scenario: checked by ear, the game's text can't enter the repository)
    With the player's Spanish Platinum, in a Poké Mart, this is heard: the
    greeting, the clerk's menu, the list from one end to the other, T, N and
    leaving.

## Scenario delta

- + tests/features/shop.feature: The clerk's menu is heard after the greeting with its position
- + tests/features/shop.feature: Moving in the clerk's menu says the new option at once
- + tests/features/shop.feature: Choosing in the clerk's menu stops the option being spoken
- + tests/features/shop.feature: The list of items on sale says the money and the selected entry
- + tests/features/shop.feature: Moving through the items on sale says only the new entry
- + tests/features/shop.feature: Pressing past the end of the items on sale says the same entry again
- + tests/features/shop.feature: A TM on sale is heard with its number and its move
- + tests/features/shop.feature: The entry that leaves the list has a position and no price
- + tests/features/shop.feature: T says only the description of the item on sale
- + tests/features/shop.feature: N says the money with the items on sale on screen
- + tests/features/shop.feature: N says nothing where no money is on screen
- + tests/features/shop.feature: Closing the list of items on sale stops it being spoken

## Out of scope

- Choosing how many and paying: [ST-49](st-49-shop-buy.md).
- Selling: [ST-50](st-50-shop-sell.md).
- The shops of seals, of Underground goods, of accessories and the exchange of
  Battle Points: a [proposal](../proposals/index.md).

## Retro

- Corrections: the product owner recommended the money on opening the list only;
  the user added a key to ask for it. N says it only where the screen shows
  it.
- Corrections at planning: the key was M; the user changed it to N, as M is the DS microphone in BizHawk.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

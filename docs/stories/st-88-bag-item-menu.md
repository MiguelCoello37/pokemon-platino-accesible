---
id: ST-88
state: pending
---
# ST-88 — Hear the menu of an item in the Bag

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the menu that A opens on an item of the Bag, so that
I use, give and trash items knowing what I choose.

Depends on ST-27 and ST-53.

The options change with the item: "Usar", "Dar", "Tirar" and "Salir" for a
medicine; "Usar", "Dar" and "Salir" for a TM. The team screen that follows is
[ST-87](st-87-choose-a-pokemon.md).

## Acceptance criteria

1. When the menu of an item appears, the player hears what the Bag says over it
   and the selected option with its position.
2. When the selection moves, the player hears only the new option, interrupting
   what was being spoken. T says it again.
3. When the menu closes and the list is back, the player hears the selected entry,
   as in [ST-27](st-27-bag-items.md).

[DOUBT: how trashing is heard: how many, and its Yes/No.]

[DOUBT: whether assigning a key item to the Y button and the details of a berry
enter here.]

## Out of scope

- Moving an item to another position with Select: a [proposal](../proposals/index.md).
- The Bag opened from other screens: [ST-86](st-86-bag-from-other-screens.md).
- The Bag in a battle ([ST-72](st-72-battle-bag.md)) and to sell
  ([ST-50](st-50-shop-sell.md)).

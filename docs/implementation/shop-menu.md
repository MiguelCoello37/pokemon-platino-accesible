# The shop in memory and in the ROM

[Docs](../index.md) · [Implementation notes](index.md)

How the Spanish Platinum keeps a shop that sells items for money, traced on
2026-12-11 for ST-48 on a hidden BizHawk, from a copy of the user's save
state in slot 1 (a Poké Mart, in front of the clerk), dumping Main RAM at
each step. The layout is the decompilation's (`include/overlay007/shop_menu.h`,
`src/overlay007/shop_menu.c`, commit `79f40c4`).

## The chain

`gSystem` + 0x04 (the FieldSystem) → `+0x10` the running task → `+0x0C` the
task's data, the shop's `ShopMenu`. It has no magic number.

| `ShopMenu` field | Offset | Found |
|---|---|---|
| `bgConfig` | `0x000` | the overworld's |
| `windows[0]`, 0x10 bytes, its first field the BgConfig | `0x008` | the clerk's menu is drawn in it, and later the list of items on sale |
| `listMenu`, a `ListMenu *` | `0x078` | stale after the list closes |
| `choiceMenu`, a `Menu *`: the clerk's menu, later the Yes/No | `0x080` | stale after it closes |
| `trainerInfo`; its money, 4 bytes, at `+0x14` | `0x20C` | 10120, as on screen |
| `itemsPtr`; `itemsCount`, 1 byte | `0x22C`; `0x230` | 10 items |
| `state`, 1 byte | `0x233` | see below |
| `martType`, 1 byte: 0 money and items, 1 decorations, 2 seals, 3 Battle Points | `0x245` | 0 |
| `itemId`, `itemAmount`, `itemAmountMax` (2 bytes each), `itemPrice` (4) | `0x246` | from the decompilation, not traced (ST-49) |

## States

| State | What is on screen | Seen |
|---|---|---|
| 1 | the clerk's menu, taking input | yes: `cursorPos` 0 → 1 with Down |
| 3 | the camera moving to the list; the menu is gone | yes |
| 4 | the list of items on sale, taking input | yes |
| 5 to 11 | buying: quantity, Yes or No, the clerk's answer | from the decompilation (ST-49) |
| 12 | the camera moving back; the list is gone | yes |
| 14 to 18 | the fade to the Bag and back, to sell | from the decompilation (ST-50) |
| 19, 20 | the clerk's goodbye | 20 seen |

Back from the list, the clerk says another message with the text printer, and
the menu comes back (state 1) when it ends.

## The list of items on sale

A `ListMenu` as the others (`ListMenus`): the items plus the entry that leaves
(11 for 10 items), 7 shown, no page turning. Each option's value is its item
number, and that of the entry that leaves is `0xFFFFFFFE`. The text is the
item's name, a TM's move, or the game's word to leave. The prices, the money
and the description are drawn without a text printer slot: the text boxes
don't say them.

## Prices in the ROM

`itemtool/itemdata/pl_item_data.narc` is file 377. It has 446 members of 34
bytes, each starting with the price (2 bytes). Only items with data have a
member (`tools/dataproc/src/itemproc.c`), and items 113 to 134 have none: item
`n` is member `n` up to 112, and member `n - 22` from 135. Checked against the
screen: Poké Ball (4) 200, Potion (17) 300, Super Potion (26) 700, Repel (79)
350; and TM01 (328, member 306) 3000.

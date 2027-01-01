# The battle's Bag in memory

[Docs](../index.md) · [Implementation notes](index.md)

The Bag opened from a battle's actions menu, on the touch screen
(`src/battle_sub_menus/battle_bag*.c` in pret/pokeplatinum, commit 79f40c4). Traced
in the Spanish Platinum on 2026-12-20, on a hidden BizHawk 2.11.1, from a copy of
the user's slot 3 (Grotle against a wild Bibarel, the Bag open on its first screen).

## Finding it

The `BattleBag` is the argument of a task of the main task manager. Two things tell it from the other tasks:

- `BattleBag` +0x00 points to the `BattleBagContext`, whose +0x00 points back to the battle.
- `BattleBag` +0x04 is the battle's background settings (`BgConfig`), the same pointer as `BattleSystem` +0x04.

The first alone isn't enough. As the actions menu appears, another task lives for ten frames whose argument starts with the
battle's `BattleSubscreen`, which points back to the battle too; its +0x04 is another of the battle's pointers (+0x24).
Traced against a wild Onix; no other task passed the first check in the traces of 2027-01-01, with a turn, a ball thrown
and healers used.

**The battle's subscreen pointer, `BattleSystem` +0x19C, doesn't lead to the Bag.** The game frees the `BattleSubscreen`
when the Bag opens and leaves the pointer as it was. Reading it seems to work because the heap often gives the Bag the same place:
always from the second opening on in the traces, and from the first in some battles. In the battle of
[ISSUE-11](../issues/issue-11-battle-bag-silent-when-first-opened.md) the first Bag was at `0x022D3B28` and the pointer
still at `0x022D40D8`.

In the first trace the `BattleBag` was at `0x022D3A50` and the context at `0x022CE84C`.

## What the trace showed

| `BattleBag` | Values |
|---|---|
| +0x34 cursor (a pointer) | +0x08 whether it shows (1), +0x09 its position, +0x0A the one before (255 none) |
| +0x3C items | 5 battle pockets × 36 `BagItem`s of 4 bytes: item number (u16), quantity (u16); 0 is no item |
| +0x114A state | 1 first screen, 2 a pocket, 3 an item's sheet, 4 to 7 setting a screen up or changing page, 11 a button being pressed (the screen before still shown) |
| +0x114B | the state it goes to after a press (stale between presses) |
| +0x114C screen | 0 first screen, 1 a pocket, 2 an item's sheet |
| +0x114D pocket | the pocket shown: 0 "Restaurar PS/PP", 1 "Curación estados", 2 "Poké Balls", 3 "Obj. combate" |
| +0x114F | how many items each pocket holds, one byte each (traced: 2, 6, 5, 4, 0) |
| +0x1154 | each pocket's last page, from 0 (one page is 0) |

| `BattleBagContext` | Values |
|---|---|
| +0x00 | the battle (a pointer) |
| +0x1F, +0x20 | the pocket of the item used last, and its number (u16; 0 none) |
| +0x25 | whether the cursor shows when the Bag opens |
| +0x26 | set when the Bag has finished |
| +0x27 | each pocket's selected place on its page, 0 to 5, one byte each (written on choosing an item, not on moving) |
| +0x2C | each pocket's page, from 0, one byte each |

- **The cursor is the selection.** Its position is the button: on the first screen
  0 to 3 the pockets as numbered above (0 top left, 2 top right, 1 and 3 under
  them), 4 the item used last, 5 the arrow; in a pocket 0 to 5 the places, two by
  two from the top left, 6 the page before, 7 the page after, 8 the arrow; on a
  sheet 0 "Usar", 1 the arrow. Traced: right from 0 went to 2, down from 2 to 3;
  in a pocket of six, down twice from 1 went to 5 and down again to 8; A on 8 went
  back to the first screen with the cursor on that pocket. Every place can be
  selected, empty or not (no position is disabled).
- **An item's sheet** opened from place 1 of the first pocket: the context's
  place became 1, the cursor 0 ("Usar"). B went back to the pocket with the cursor
  on 1. The sheet shows the name, "x1", the description and "USAR".

Traced again on 2026-12-20 from the user's new slot 3 (a double battle against
trainers, Staravia and Luxio against Buneary and Buizel; pockets of 0, 7, 5 and 4
items, so "Curación estados" has a last page of 1):

- **An empty pocket** opens with the cursor on place 0.
- **Changing page:** A on the page after (cursor 7) gave state 11 for two frames,
  state 7 for five (the page written in the third of them), then state 2 with the
  page 1 and the cursor still on 7. A again went round to page 0, the cursor on 7.
- **Closing:** B on the first screen gave state 14 two frames later; eight frames
  later the task was gone and the battle's subscreen pointer (+0x19C) led to a
  `BattleSubscreen` again, allocated **at the same address** the `BattleBag` had. The
  subscreen's +0x00 is the battle; the Bag's +0x00 is its context.

Traced a third time on 2026-12-20, one dump per frame, from the same slot 3 (pockets
of 0, 7, 5 and 4 items; the battle items are four, each ×1; the Poké Balls hold
Poké Ball ×2 and four more):

- **Closing by using an item** (a Poké Ball thrown from its sheet with "Usar"): the
  state went to 14 within the three frames the press takes, stayed there thirteen
  frames and then the task was gone, the subscreen pointer holding a
  `BattleSubscreen` at the Bag's address again. The battle went on to Luxio's actions
  menu. No message came, in a trainer battle too (the ball was thrown).
- **The item used last** stayed 0 after that: a ball thrown at a trainer's Pokémon
  doesn't set it, and Luxio's Bag showed its button empty. An item that is used
  and was the last one of its kind leaves nothing to show: the task clears it when
  the Bag opens (`BattleBag_CanUseLastUsedItem`). So hearing it with a name takes a
  battle item or healer the player holds at least twice.
- **The message of an item that can't be used** was not reached: slot 3 holds no
  Poké Doll, Fluffy Tail or battle item that can be refused.

## Taken from the decompilation, untraced

- **Closing by using an item** ends in states 13 and 14 too, then the task is freed
  (the trace above went straight to 14).
- **State 0** sets the Bag up; the cursor pointer is not set until it ends, and
  state 12 is the catching tutorial.
- **Pages.** A page button does nothing when the pocket's last page is 0. Changing
  page sets the pocket's place to 0 (`BattleBagTask_ChangePocketPage`). Only the
  page buttons change page: no key does.
- **The item used last.** Its button does nothing while the context's item is 0.
  The task clears it when it opens if the item is no longer in the Bag. Choosing it
  sets the pocket, page and place of that item and opens its sheet; going back from
  that sheet goes to **the pocket**, not the first screen: the sheet's arrow always
  goes to the pocket (`BattleBagTask_UseItemScreen`).
- **An item that can't be used** prints into the Bag's own box on the touch screen
  through a text printer at the battle's speed (`BattleBagText_PrintToMessageBox`):
  state 9 while it prints, 10 waiting for A, B or a touch, 8 clearing, then 3 again.
  Of the pockets, only the battle items and the Poké Balls can give it; the others
  go on to the team screen.
- **Texts**, bank 2 (`battle_bag`): entry 8 "Item used last", 31 "USE", 34 "It
  won't do any good to use that!".

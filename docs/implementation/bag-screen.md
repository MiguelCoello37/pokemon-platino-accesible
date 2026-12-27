# The Bag in memory

[Docs](../index.md) · [Implementation notes](index.md)

`applications/bag` in pret/pokeplatinum, commit 79f40c4. The start menu's was traced on 2026-12-08 (plan
core/st-27); the ones that open it to choose an item on 2026-12-27, in the player's Spanish Platinum (plan
core/st-86).

## Finding it

The running screen's data is the `BagController`; its + 0xC4 is the `BagContext`, the arguments of the Bag's
`ApplicationManager`. Where that manager is depends on who opened the Bag:

| Bag | Mode (`BagContext` + 0x65) | State with its list | Where its `ApplicationManager` is |
|---|---|---|---|
| Start menu | 0 | 1 | The overworld's child. |
| Team, give | 1 | 14 | The overworld's child. |
| PC, give | 1 | 14 | A pointer at + 0x210 of the data of the PC's application, the overworld's child. |
| Plant | 3 | 23 | The overworld's child. |
| Cook Poffins | 4 | 1 | A pointer at + 0x1C of the data of the Poffin application, the overworld's child. |

Selling is mode 2 and cooking with others mode 5: neither is read.

## Data and states

- The pocket's entries count the entry that closes the Bag, and the mode, pocket, list and item are in the same
  places in every mode. The berries' pocket is the first of the context's when planting and cooking, and the other
  seven slots are 0; the PC's Bag has seven pockets, with the key items' in the seventh.
- Changing pocket frees the list one frame before the state becomes 2. With only the berries, left and right change
  neither the state nor the list.
- State 15 is the refusal of an item that can't be held: the list's pointer stays, a text printer writes the message
  from that same frame, and A or B goes back to 14.
- Choosing or closing sets state 24 on the frame after the press; 14 frames later the manager stops running.
- Select does nothing when planting or cooking. A when cooking opens the berry's menu (state 4), with the count of
  Poffins still on screen.

## The Poffins

Page 16 of the saved game, which the `BagContext` points to at + 0x00: 100 slots of 8 bytes, whose first byte is the
kind, **30 for an empty slot** (not 0). Only a count of 0 was seen on screen.

# The battle's switch screen in memory

[Docs](../index.md) · [Implementation notes](index.md)

The screen where the player chooses whom to send out
(`src/battle_sub_menus/battle_party.c` in pret/pokeplatinum, commit 79f40c4).
Traced in the Spanish Platinum on 2026-12-19, on a hidden BizHawk 2.11.1, from a
copy of the save state in slot 3 (Staravia fighting, Shinx fainted, four more).

## Finding it

The same task as [the forget-move screen](forget-move-screen.md): found through
the main task manager, by the `BattleParty` whose context is the battle's. Here
the context's mode (+0x35) is 0 (choosing, with a button to go back); 1 is the
same without it, 2 using an item, 3 learning a move. In the trace the
`BattleParty` was at `0x022D40D8` and the context at `0x022CE924`.

## What the trace showed

| `BattleParty` | Values |
|---|---|
| +0x2078 state | 1 the list of Pokémon, 2 the chosen Pokémon's screen, 17 a message printing, 18 a message done and waiting for A or B |
| +0x2079 | the state it is changing to (stale between changes) |
| +0x207A screen | 0 the list, 1 the chosen Pokémon's screen |
| +0x2088 cursor (a pointer) | +0x08 whether it shows (1), +0x09 its position |

- **The list:** the cursor's position is 0 to 5 for the Pokémon, two by two (top
  left, top right, and so on), and the one on the button to go back after them.
  The context's selected index (+0x11) does **not** follow the cursor on the
  list: it stays at 0 until A, then holds the chosen Pokémon.
- **The chosen Pokémon's screen** has no question. It shows the Pokémon's name
  and gender, its picture, a big button (`CAMBIAR`), two small ones (`DATOS`,
  `MOVIMIENTOS`) and the arrow. The cursor starts on position 0 (the big
  button); Down went to 1 (`DATOS`); Right and Left on the big button didn't
  move it. B goes back to the list with the cursor on that Pokémon.
- **"Elige un Pokémon."** is the box at the bottom of the touch screen, only on
  the list; the top screen's box stays empty. It is printed at once, so no text
  printer holds it.
- **A switch that can't be made** ("¡A SHINX no le quedan fuerzas para luchar!"
  for the fainted one): state 17, then 18 when the text is done, in the touch
  screen's own box. A or B goes back to state 2, with the cursor still on 0.
- The screen's task was gone once the battle went on: no match in the frames
  after closing.

## What the tool reads, and where it comes from

What the Spanish trace did not show is taken from the decompilation (`battle_party.c`,
`battle_party_text.c`) and marked here as untraced; the by-ear check of ST-69 is its guard.

| Read | Where | Source |
|---|---|---|
| Texts, bank 3 (`TEXT_BANK_BATTLE_PARTY`) | entry 6 the question, 15 `CAMBIAR`, 18 `DATOS`, 19 `MOVIMIENTOS`; the arrow is the moves' screens' | decompilation, untraced |
| The party's Pokémon | `BattleParty` +0x04, 0x50 bytes each: Pokémon pointer +0x00, species +0x04 (0 is none), HP +0x10, maximum +0x12, level +0x16 (bits 0 to 6; bit 7 hides the gender), +0x17: gender bits 0 to 2, status icon bits 3 to 6 (numbers of `TeamCondition`), egg bit 7 | the gender and status bits agree with the three traced values; the egg bit is untraced |
| The nickname | block C +0x00 of the Pokémon at that pointer, 11 characters | decompilation (block C), untraced here |
| Who fights | context +0x14 the player's party slot, +0x15 the partner's (both 3 in the trace: Staravia) | +0x14 traced; a partner untraced |
| The order of the list | the party's own order: place *n* is `BattleParty`'s Pokémon *n*, up to the first with species 0 | traced 2026-12-19 on the user's slot 3, with a fainted Buizel first and Staravia, who fights, fourth |
| Not the order | context +0x2C, six bytes, holds `3 1 2 0 4 5` there: where each battler stands, not the list's order | traced; it misled the first version |
| States | 1 list, 2 menu, 15 a message of the menu (untraced), 16 the message clearing (untraced), 17 and 18 messages, 22 changing, 25 and 26 closing | 1, 2, 17 and 18 traced |

Another screen opened over the menu (the Pokémon's data or moves) leaves the state out of this table; the tool says the
menu's button again when the state comes back.

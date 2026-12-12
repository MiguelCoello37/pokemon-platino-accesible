# The forget-move screen in memory

[Docs](../index.md) · [Implementation notes](index.md)

The battle screen where a Pokémon forgets a move to learn another
(`src/battle_sub_menus/battle_party.c` in pret/pokeplatinum, commit 79f40c4).
Offsets traced in the Spanish Platinum on 2026-12-13, on a hidden BizHawk
2.11.1, from a copy of the save state in slot 1.

## Finding it

It is not a screen of its own to the game: the battle stays the running screen's
data (`0x021BF880`), and a task draws it. While it is open the `BattleSubscreen`
is freed, so nothing that reads the battle's menus sees one.

- `gSystem` is at `0x021BF87C`; its main task manager (+0x18, so `0x021BF894`)
  holds the list of tasks. A battle had 36 of a maximum of 160.
- `SysTaskManager`: the list's sentinel task at +0x04.
- `SysTask`: the next task +0x08, its argument +0x10. The list ends back at the
  sentinel.
- The screen's task is the one whose argument (`BattleParty`) points at +0x00 to
  a `BattlePartyContext` whose `battleSys` (+0x08) is the running screen's data
  and whose mode (+0x35) is 3, learning a move. Only one task matched in every
  frame traced, and none once the screen closed.

## `BattlePartyContext`

| Offset | What |
|---|---|
| 0x08 | The `BattleSystem`. |
| 0x11 | The party slot of the Pokémon learning. |
| 0x24 | The move to learn (2 bytes). |
| 0x34 | The chosen move's slot, 0 to 3, or 4 for the new one; meaningless until A on the list. |
| 0x35 | Mode: 3 is learning a move. |

## `BattleParty`

| Offset | What |
|---|---|
| 0x0004 | Six Pokémon of 0x50 bytes, by party slot; each with four moves at +0x30, 8 bytes each: move (2), PP, maximum PP, type, class, accuracy, power. |
| 0x2078 | State. 19 the list, 20 a sheet, 22 changing, 11 and 12 setting up the list and the sheet, 25 and 26 closing. |
| 0x2079 | The state it is changing to. |
| 0x207A | Screen: 6 the list, 7 a sheet; 8 and 9 the same with contest data. |
| 0x2088 | The cursor (a pointer): +0x08 whether it shows, +0x09 its position. |

The cursor's position:

| Screen | Positions |
|---|---|
| List | 0 to 3 the moves (top left, top right, bottom left, bottom right), 4 the new one, 5 the contest button, 6 go back. |
| Sheet | 0 confirm, 1 the contest button, 2 go back. |

## What the trace showed

- The screen opens with the cursor **hidden**, also when opened with the
  buttons. The first key or A only shows it, at position 0. It then stays
  shown on the sheets and back on the list.
- A on a move: state 22 (changing to 12), then 12, then 20 with screen 7, about
  twenty frames after the press. Back: 22 (to 11), 11, then 19 with screen 6.
- Confirming an HM move: 22 changing to 20, then 20 again. The state it is
  changing to stays 20 until the next change; nothing else sets it on a sheet.
  The warning replaces the description, and the class, power and accuracy go
  blank.
- Leaving: 22 (to 25), 25, 26; the task is gone about ten frames later, and
  for a few frames before that its memory holds other values.

## Its words and the move's data in the ROM

- Message bank 3 (`TEXT_BANK_BATTLE_PARTY`): entry 54 physical, 55 status, 56
  special; 58 the button that forgets; 59 the one of the new move; 60 the HM
  warning. The button to go back is an arrow with no word.
- Move descriptions: bank 646, by move number.
- A move's data (16 bytes, [the moves' data file](../plans/core/st-20-battle-moves.md)):
  class at byte 2 (0 physical, 1 special, 2 status), power at 3, type at 4,
  accuracy at 5, PP at 6.
- The screen shows dashes for a power of 0 or 1 and for an accuracy of 0
  (`battle_party_text.c`).

# Plan — The core says the selected option of the moves menu (ST-20)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-20 — Hear the moves in a battle](../../stories/st-20-battle-moves.md) · **Other plans:** the tool's, to write once Q1 is closed

**Stopped on 2026-12-08, waiting for the architect (Q1).** What is below is what that decision doesn't change.

## 1. Current state

- `GameSpeech.AfterFrame` says the start menu, the text boxes, Rowan's lists and the prompt
  (`src/AccessiblePlatinum.Core/GameSpeech.cs:32`). Nothing reads a battle.
- `ISpeech.Silence()` exists since ST-17.
- The core reads only the ARM9 bus, through `IMemory`.

### How the game keeps the moves menu

Read in `pret/pokeplatinum` (commit `79f40c4`: `include/battle/battle_subscreen.h`,
`include/struct_defs/battle_system.h`, `src/battle/battle_subscreen.c`, `src/battle/battle_main.c`). In a battle
the data of the VBlank callback is the `BattleSystem`, so `AddressTable.ScreenData` leads to it: **no new
address in memory is needed**. The offsets are the ones found in the user's ROM:

| Structure | Field | Offset |
|---|---|---|
| `BattleSystem` | `btlSubscreen` (pointer) | `0x19C` |
| `BattleSubscreen` | `battleSys` (pointer): back to the `BattleSystem` | `0x00` |
| | `activeMenuData.moveData`: 4 move numbers (2 bytes each; 0 is an empty slot) | `0x1C` |
| | PP left, then PP maximum (4 of 1 byte each) | `0x24`, `0x28` |
| | `activeMenuConfigIndex` (1 byte): 11 is the moves menu | `0x68B` |
| | `cursor`: `isActive`, `y`, `x` (1 byte each); row 2 is the button to go back, in either column | `0x6DC` |

The last two are `0x20` further than the names of the decompilation's unused fields suggest (`unused_6A0`).

### In the user's ROM

Traced on 2026-12-08, frame by frame, on a hidden BizHawk 2.11.1, from a copy of the save state in slot 5, to
the end of the battle:

- A press and the move it causes are seen in the same frame. At an edge, and with A on an empty slot, nothing
  changes. Held down for 60 frames, it moved once.
- Choosing a move or going back clears `cursor` in the frame of the press. The menu's number stays 11 through the
  whole turn, until the first menu returns.
- Opened with A: the number is 11 two frames before `isActive` is 1. Opened by touch: `isActive` stays 0 until
  a button is pressed, which selects without moving (criterion 8).
- The next turn showed 34 PP left of 35.
- Of all the structures the `BattleSystem` points to, only the `BattleSubscreen` points back to it.

### The words aren't in memory

- The game reads a move's name from the cartridge, draws it and frees it. The button's text, the same. The type
  is a picture. Both battle message loaders load on demand (`src/battle/battle_main.c:599`).
- BizHawk 2.11.1 gives the cartridge in the memory domain `ROM`
  ([bizhawk-memory.md](../../implementation/bizhawk-memory.md)).
- In the user's ROM, found with a script:

| What | Where |
|---|---|
| The texts, `msgdata/pl_msg.narc` | file 379 of the ROM, at `0x1614600` |
| Moves' names, by move number | bank 647, 468 entries |
| Types' names, by type | bank 624, 18 entries |
| The button to go back (`BattleStrings_Text_Cancel2`) | bank 368, entry 929 |
| The moves' data, `poketool/waza/pl_waza_tbl.narc` | file 420, at `0x38D7400`; 16 bytes per move, the type in byte 4 |

- A bank's entries are encrypted as `src/message.c` says; decoded so, they read right.
- The types are in capitals and two are abbreviated. The user wants them as the game writes them (D1).

## 2. Design

- `MovesMenu` (new, static) — the layout of §1. `Find(IMemory, AddressTable)` gives a view only if the subscreen
  points back to the `BattleSystem`, the menu's number is 11, `isActive` is 1, and the row and column are in
  range. Null otherwise: closed, or nothing selected.
- `MovesMenuView` (new) — the selected row and column, the move's number and its PP, or that it is an empty slot or the button.
- `MovesMenuSpeech` (new) — a view and none in the frame before, or another row or column: say it, interrupting.
  None, and one before: `Silence()`. Row 2 is one option, whatever its column.
- `GameSpeech.AfterFrame` runs it beside the start menu, before the text boxes, so stopping an option never cuts
  the page that follows. `Repeat()` doesn't change (criterion 7).
- `MessageId`: the move with its type and PP, and the empty slot.
- Where the words come from: Q1.

## 3. Constitution checklist

- atdd: ok — the story's ten scenarios
- core-puro: ok — whatever Q1 decides comes in through an interface
- adaptadores-finos: n/a — in the tool's plan
- lenguaje-del-dominio: ok — "moves menu" is in the glossary; the layout modules keep the game's names
- fallos-esperados-sin-excepciones: ok — words that can't be read are said as `MemoryUnreadable`, once per selection; memory that can't be read is no menu, as in ISSUE-02
- god-module: ok — where the menu is, the words and what is said are separate modules
- magic-address: ok — offsets named and cited; file, bank and entry numbers go in the version's table
- literal-speech-text: ok — message ids; names, types and the button are the game's text

## 4. Risks

- **Only a single battle was traced.** In a double battle the same fields hold the Pokémon choosing.
- **Only the Spanish Platinum was traced.**

## 5. Tests

`tests/features/battle.feature`. The fakes hold the `BattleSystem` and, depending on Q1, the words. The
fake's turn keeps the menu's number at 11 with the cursor cleared, as the game does. By ear: criterion 9.

## 6. Steps

To close with Q1. Expected: the steps and fakes, red; the menu in memory; the words; the speech; the tool; the
checks by ear. They fit the 2 days.

## 7. Open questions

- **Q1** — For the architect: may the project read the game's texts from the ROM the player loaded?
  [Decision 0001](../../architecture/decisions/0001-stack.md), point 2, says the only source is the
  game's RAM. Options: A (recommended) — yes, read only, through an interface of the core that the tool fills from BizHawk's
  `ROM` domain, with the file and bank numbers in each version's table; it also serves ST-21's menu and
  the names of items and Pokémon. B — a table of names in the repository: it puts the game's text there, which
  the project doesn't allow. C — look for the freed text in memory: it may already be overwritten, and the type is never there.

## 8. Decisions

- **D1** — The types are said as the game writes them, the two abbreviated ones too (the user, 2026-12-08).

## 9. Implementation

## 10. Review

## 11. Retro

### Planning

- Corrections: the tech lead recommended whole words for the abbreviated types; the user wants the game's.
- Repeated questions: none.
- Escaped: the story was set ready without checking that the words it asks for are in memory.
- Gates: `scripts/sanchin check`.
- Friction: none.

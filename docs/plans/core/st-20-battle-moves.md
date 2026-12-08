# Plan — The core says the selected option of the moves menu (ST-20)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-20 — Hear the moves in a battle](../../stories/st-20-battle-moves.md) · **Other plans:** [tool](../tool/st-20-battle-moves.md)

## 1. Current state

- `GameSpeech.AfterFrame` says the start menu, the text boxes, Rowan's lists and the prompt
  (`src/AccessiblePlatinum.Core/GameSpeech.cs:32`). Nothing reads a battle.
- `ISpeech.Silence()` exists since ST-17.
- The core reads only the ARM9 bus, through `IMemory`. `GameSession.Start` receives it
  (`src/AccessiblePlatinum.Core/GameSession.cs:29`), and only the tool and one acceptance step call it
  (`tests/AccessiblePlatinum.Core.Acceptance/AnnouncementSteps.cs:38`).
- `GameText.Speech` already turns the game's characters into text; the ROM's are the same ones.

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

### The contract with the tool

```csharp
/// The cartridge the player loaded, read only, from its first byte.
public interface IRom
{
    /// False when any of it can't be read, which is an expected outcome, not an error.
    bool TryReadBytes(uint offset, byte[] bytes);
}
```

`GameSession.Start(IMemory memory, IRom rom, ISpeech speech, …)`: the new argument goes second. Nothing is read
from the ROM at the start, only when there is something to say.

### The menu

- `MovesMenu` (new, static) — the layout of §1. `Find(IMemory, AddressTable)` gives a view only if the subscreen
  points back to the `BattleSystem`, the menu's number is 11, `isActive` is 1, and the row (0 to 2) and column
  (0 or 1) are in range. Null otherwise: closed, or nothing selected.
- `MovesMenuView` (new) — which option is selected, from 0 to 4: the slot (row × 2 + column), or 4 for the button,
  whatever its column; and the slot's move number (0 is empty), PP left and maximum.

### The words

- `RomTable` (new) — a ROM version's numbers in its cartridge, beside its `AddressTable` in `RomVersion`:
  `TextsFile` 379, `MoveDataFile` 420, `MoveNamesBank` 647, `TypeNamesBank` 624, `BattleTextsBank` 368 and
  `GoBackText` 929. `RomVersions` fills it and cites §1.
- `RomArchive` (new, static) — finds a member of a NARC: the file table's address is at `0x48` of the ROM's header
  (GBATEK), 8 bytes per file, start and end; inside the file, the NARC's three blocks, each found with the size of
  the one before. Gives the member's offset and length; false when the number is out of range, a block's mark is wrong, or
  anything can't be read.
- `RomText` (new, static) — one entry of a text bank, as `src/message.c` decrypts it: the number of entries and the
  seed (2 bytes each), then 8 bytes per entry, offset and length, then the characters, up to `0xFFFF`. Null when the
  entry isn't there, is longer than `GameString.MaxCharacters`, or can't be read.
- `MoveWords` (new) — over the three above: a move's name, its type's name (byte 4 of its data gives the type) and
  the button's text, through `GameText.Speech`. Null when it can't be read or decodes to nothing.
- Nothing is kept between readings (D3).

### What is said

- `MovesMenuSpeech` (new) — a view and none in the frame before, or another option: say it, interrupting. None,
  and one before: `Silence()` (D4). Null words: `MemoryUnreadable`, in their place, once per selection.
- `GameSpeech.AfterFrame` runs it beside the start menu, before the text boxes, so stopping an option never cuts
  the page that follows. `Repeat()` doesn't change (criterion 7).
- `MessageId.Move`: "{0}, {1}, {2} de {3} PP" ("{0}, {1}, {2} of {3} PP"). `MessageId.EmptyMoveSlot`: "Vacío"
  ("Empty").

## 3. Constitution checklist

- atdd: ok — the story's ten scenarios
- core-puro: ok — the ROM's bytes come in through an interface (D2)
- adaptadores-finos: n/a — in the tool's plan
- lenguaje-del-dominio: ok — "moves menu" is in the glossary; the layout modules keep the game's names
- fallos-esperados-sin-excepciones: ok — words that can't be read are said as `MemoryUnreadable`, once per selection; memory that can't be read is no menu, as in ISSUE-02
- god-module: ok — where the menu is, the words and what is said are separate modules
- magic-address: ok — offsets named and cited; file, bank and entry numbers go in the version's table
- literal-speech-text: ok — message ids; names, types and the button are the game's text

## 4. Risks

- **Only a single battle was traced.** In a double battle the same fields hold the Pokémon choosing.
- **Only the Spanish Platinum was traced.**
- **The synthetic ROM is written by whoever writes the decoder**, so both can share a mistake. §1's script decoded
  the user's ROM, and criterion 9 checks it by ear.

## 5. Tests

`tests/features/battle.feature`, ST-20's ten scenarios, with three new files. Numbers are plain in the fakes, as in
the others:

- `FakeRom : IRom` — the file table, the two NARCs and the encrypted banks, with the scenario's words. The tool
  starts before the scenario gives them, so it is written later.
- `MovesMenuGame` — the `BattleSystem` and its subscreen. Opening: the number 11 for two frames, then `isActive`.
  Closing: the cursor cleared in the frame of the press, the number still 11. The rest isn't zero.
- `MovesMenuSteps` — also "the player hasn't heard {string}", which no step has yet.

NUnit:

- `RomTextTests`: a text with accents; an entry, a bank and a file out of range; a ROM cut short; each is null, with
  no exception.
- `MovesMenuTests`: no view when the subscreen doesn't point back, with another menu's number, or with a row or column out of range.
  Moving between the button's two columns says nothing. With the ROM unreadable, `MemoryUnreadable` once.
- `MessagesTests`: the two messages in English.

By ear: criterion 9, in the [tool's plan](../tool/st-20-battle-moves.md#5-tests).

## 6. Steps

- [x] 1 — `IRom`, `GameSession.Start` with it, and the [tool's](../tool/st-20-battle-moves.md#6-steps) steps 1 and
  2: BizHawk's `ROM` domain answers from the tool. If it doesn't, stop: decision 0003 gets a revision.
- [x] 2 — The fakes and the steps; `@pending` off ST-20's scenarios; red because no move is heard.
- [x] 3 — `RomTable`, `RomArchive`, `RomText` and `MoveWords`, with `RomTextTests`.
- [x] 4 — `MovesMenu`, `MovesMenuView`, the two messages and `MovesMenuSpeech` in `GameSpeech`: the ten scenarios
  green, and the NUnit tests.
- [x] 5 — The rest of the tool's steps.

They fit the 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — The types are said as the game writes them, the two abbreviated ones too (the user, 2026-12-08).
- **D2** — The words are read from the ROM the player loaded, read only, through an interface of the core that the
  tool fills from BizHawk's `ROM` domain ([decision 0003](../../architecture/decisions/0003-read-the-rom.md); Q1).
- **D3** — Nothing read from the ROM is kept: it is read once per selection, a few dozen bytes each time, and a
  cache would have to be emptied with each game.
- **D4** — Leaving the menu stops whatever is being spoken, also a page the player asked for with T. `ISpeech`
  doesn't know what is being spoken, the start menu does the same (ST-17), and the press moves the game on anyway.

## 9. Implementation

- **Red.** The modules were written with the fakes; red was shown by running the seventeen scenarios with the moves
  menu's line taken out of `GameSpeech`: all failed on what was heard, none on a missing step. The `@pending` tag
  stays until the close commit, as delivery asks, not off in step 2.
- **`RomText.Read`** takes the texts file's and the bank's numbers and finds the bank through `RomArchive` itself,
  and is public like `GamePage`, so `RomTextTests` reach a file and a bank out of range. `MoveWords` reads through it.
- **`GameSpeech`** receives the `RomVersion`, for its address table and its ROM table, instead of the address table.
- **`MovesMenu.Find`** reads the menu's number first, then the cursor, then the subscreen's first bytes: outside a
  battle it reads one byte more than the pointers each frame.
- **`MovesMenuTests`** go through the session with the fake battle, so `MovesMenu` stays internal; one more test shows
  the cursor alone is enough to hear the move, so the tests where nothing is heard can't pass empty.
- **`MessagesTests`** pass four arguments to every message, the most `Move` takes.
- **The moves' data** is one member per move, its type in byte 4: the tool's check (tool plan, step 2) heard the
  first battle's move with its type.

## 10. Review

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| R1 | generic-standards | judgement | `RomArchive.cs:79`, `RomText.cs:27,50` | Offsets read from the cartridge aren't checked against the member, the bank or GMIF, and the sums can wrap: a wrong number decodes another text instead of `MemoryUnreadable`. | Fixed: a member must lie inside GMIF, an entry and its characters inside the bank, and the sums are checked; `AnEntryThatGoesPastItsBankIsNull`, red without the check. |
| R2 | generic-standards | judgement | `RomTextTests.cs:51`, `MovesMenuTests.cs` | Most failure paths have no test: a cut only at the file table, no oversize length, no type that fails alone. | Justified: the user chose not to add them; R1 has its own test. |
| R3 | standards-core | judgement | `BattleSubscreen.cs:21-22` | The menu's number and the cursor are `0x20` from the decompilation and only traced in one version, with nothing telling a new version to check them. | Fixed: the summary says a new version checks them first. |
| R4 | standards-core | judgement | `RomArchive.cs:42,49,74`, `RomText.cs:32`, `BattleSubscreen.cs:57` | Loose layout numbers beside named ones. | Fixed: named. |
| R5 | standards-core | judgement | `MovesMenuGame.cs:29-37,184-217` | The fake battle also builds the cartridge's words: two layers. | Fixed: `FakeMoveWords` writes them; the battle only passes its moves. |
| R6 | standards-core | judgement | `FakeRom.cs:71`, `MovesMenuGame.cs:29,37` | Comments that say what, not why. | Fixed: two removed with the split, the move numbers' says why they don't start at 0. |
| R7 | standards-core | judgement | `ListSteps.cs:108-109` | Left and right come from the moves menu's fake; the pad belongs to no menu. | Fixed: in `ListGame`. |
| R8 | spec | judgement | `battle.feature:40` | Criterion 1, the menu heard again after going back, has no scenario. | Justified: the user chose not to; going back takes the same path as choosing, the cursor cleared. |
| R9 | spec | judgement | `MovesMenuSpeech.cs:42-47` | Words that decode to nothing are said as "the memory can't be read". | Justified: the user keeps one message for every word that can't be said. |

## 11. Retro

### Planning

- Corrections: the tech lead recommended whole words for the abbreviated types; the user wants the game's.
- Repeated questions: none.
- Escaped: the story was set ready without checking that the words it asks for are in memory.
- Gates: `scripts/sanchin check`.
- Friction: planning took two sessions, with the architect's between them.

### Delivery

- Corrections: the user kept "No puedo leer la memoria del juego" for words that decode to nothing (R9), and chose
  not to add the extra failure tests (R2) nor the example of going back with B (R8). The internal findings were
  asked one by one, as the user prefers.
- Repeated questions: the hidden BizHawk run was first asked as silent; the tool speaks through NVDA, so it was asked
  again.
- Escaped: the generic review found that offsets read from the cartridge weren't bounded (R1), so a wrong number
  would have been spoken as another text; fixed with a test that is red without the check. `check` caught two
  citations of a frozen plan broken by moving code.
- Gates: `dotnet format --verify-no-changes` and `dotnet test` in WSL (17 ST-20 scenarios, 493 tests), the tool and
  the launcher built and formatted on Windows, `scripts/sanchin check` and the pre-push hook; the end-to-end suite
  19 of 21, its two focus tests failing on `main` too (tool plan §9); the user checked by ear.
- Friction: the save state's path with spaces silently broke the hidden run's command line, which cost one run.
  Recording the tool's speech replaced the plan's temporary line and checked more.

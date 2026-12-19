# Plan — the PC's team window says the selected Pokémon (ST-68)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-68 — Hear the team in the PC](../../stories/st-68-pc-party.md)

## 1. Current state

- The PC's box screen is silent: no module finds it. It is an application like the Bag and the team screen
  (`applications/pc_boxes`, `BoxApplicationManager` in `pret/pokeplatinum`), and no note of
  [implementation](../../implementation/index.md) says where its data is in memory.
- `OverworldApplication.Find` (`src/AccessiblePlatinum.Core/OverworldApplication.cs`) already follows the `FieldSystem` to
  an application run over the overworld and gives its state, arguments and data; `BagScreen.Find` and `TeamScreen.Find`
  (`src/AccessiblePlatinum.Core/TeamScreen.cs:56`) use it, and the team screen is known by structures that point to each
  other (plan [st-52](st-52-party-screen.md), D1).
- `TeamSpeech` (`src/AccessiblePlatinum.Core/TeamSpeech.cs:36`) says the entry when the screen appears and when the cursor
  moves, silences when it goes, and `Repeat` answers T; `GameSpeech` runs each speech in order and asks them for T.
- `TeamSentence.Entry` (`src/AccessiblePlatinum.Core/TeamSentence.cs:22`) joins `PokemonHeading` (name, level, gender), the
  position (`ListOption`) and, for an egg, `Egg`; its `HoldsItem` says only "lleva objeto", never which: the team screen
  doesn't show it. The PC's window shows it, and the player's own item words are read by `ItemWords`
  (`src/AccessiblePlatinum.Core/ItemWords.cs`).
- The window is the PC's `BoxPartyGraphics` (`party_graphics.c`): six icons at fixed places, two columns, and a slide in and
  out (`BoxPartyGraphics_Open`, `_Close`, `hiddenRows`). The cursor is the PC's `BoxCursor`
  (`cursorLocation`, `posInParty`; `include/applications/pc_boxes/defs.h`), and `posInParty` equal to six is the button
  (`BoxApp_GetCursorPartyPosition(...) == MAX_PARTY_SIZE`, `application_manager.c:484`).
- The button is a picture of the panel (`BoxPartyGraphics_DrawPanel`), not a message of the ROM: no bank holds its word.
- `tests/features/pc-party.feature` exists, tagged `@pending`, with the seven scenarios; its steps ("the PC's team window
  appears with the first Pokémon selected", "the first Pokémon holds the item …") have no definition yet.

The gap: nothing finds the PC, knows its team window is open, nor reads its cursor and the selected Pokémon.

## 2. Design

No change to the contract with the tool: the screen is found each frame and T is already `Shortcut.RepeatPage`.

### Reading

- `PcScreen.Find(IMemory, AddressTable)` (new) returns a `PcTeamWindowView`, or null. It is the PC's team window when the
  overworld's child application is the PC (its structures point to each other, as in ST-52 D1), the window is open and
  has settled (not sliding), and the cursor is on a Pokémon of the team or on the button. Null in any other mode of the
  PC, and in any frame the data can't be read.
- `PcTeamWindowView`: the cursor (a place of the window, or the button), the number of Pokémon in the team and the
  selected Pokémon: name characters (null when the `String` can't be read), level, `PokemonGender`, the held item's
  number (0 for none) and whether it is an egg. Empty places are never a cursor: the game doesn't select them, and the
  reader refuses a cursor past the team.
- What each field is, and where, is found by a hidden trace of the real game before any code (step 1) and written in
  `docs/implementation/pc-boxes.md`, as the team screen's note was. The selected Pokémon is read from what the PC itself
  shows beside the window (D1).

### What is said

- `PcTeamSentence`: for a Pokémon, `PokemonHeading`, then its item and its position (`ListOption`), as the story's
  sentences say; for an egg, `Egg` and the position; for the button, the word `PcTeamBack` with no position (D2). The item
  is `NoItem` when it holds none and `HoldsItemNamed` with the item's name from `ItemWords` when it does; an unreadable
  name or item is `MemoryUnreadable`.
- `PcTeamSpeech`: says the entry, interrupting, when the window appears and when the cursor moves; silences when it goes;
  `Repeat()` says it again, interrupting; `OnScreen`. It is `TeamSpeech`'s shape without the menus, and it is a module
  of its own because the team screen's states (menus, moving) are another thing (D3).
- `GameSpeech`: `PcTeamSpeech.AfterFrame` runs with the other screens' speech, and `Repeat` answers with it first.

| New `MessageId` | es | en |
|---|---|---|
| `NoItem` | sin objeto | no item |
| `HoldsItemNamed` | lleva {0} | holds {0} |
| `PcTeamBack` | Volver | Back |

## 3. Constitution checklist

- atdd: ok — the story's seven scenarios, red first
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "team window" as the story and the scenarios say; the reading module keeps the game's `Box`
- fallos-esperados-sin-excepciones: ok — a window that can't be read is no window; a name or item that can't is `MemoryUnreadable`
- solid: ok — new modules; `GameSpeech`, the composition point, and `Messages` are edited
- god-module: ok — where the window is, what is said and when it speaks are separate
- magic-address: ok — offsets, states and codes named and cited from the trace's note
- literal-speech-text: ok — message ids; the Pokémon's name and the item's name are the game's, the button's word is ours (D2)

## 4. Risks

- **Nothing is known of the PC in memory.** The trace may show that the selected Pokémon isn't kept apart for the window
  (the preview only exists for the Pokémon under the cursor of the boxes). Then the Pokémon is read from the team's
  `Party` with `PartyPokemonBlocks`, which has no nickname or item yet; if that grows the steps past the 2 days, the
  developer returns the story with the question rather than stretching it.
- **The slide.** The window opens and closes by sliding; speaking at the first frame it is open, with the cursor
  already on a Pokémon, is right, and the window going away silences at once.
- **Other modes** of the PC (withdraw, moving items) show the same window: the story's scope is the box screen of the
  deposit mode; the others stay silent until [proposals](../../proposals/index.md) pick them up.
- **The button's word** is invented by us, "Volver" (the user's choice): checked by ear with the Spanish ROM against the
  picture the player's screen shows.
- **A Pokémon picked up** (the menu of a Pokémon, moving it) is out of scope; the cursor holding one may say its place:
  nothing is promised there.

## 5. Tests

The seven scenarios of `tests/features/pc-party.feature`, `@pending` off at the end, with two new files:

- `PcGame` — the `FieldSystem`, its child, the PC's structures, the window and its cursor, a team of the Background's two
  Pokémon with their item and egg, and the names; plain numbers, as in the others.
- `PcTeamSteps` — reusing the steps of speech, time and keys; they define the feature's own steps.

NUnit, `PcTeamTests`: no window in another mode of the PC, while sliding, or with a cursor past the team; the item's
number to its name; `MemoryUnreadable` for a name and for an item; a gender hidden; T interrupts (criterion 6); the new
messages in English.

By ear, criterion 8, from the launcher with NVDA, from a save with the PC open: each Pokémon, one with an item, an egg,
the button, T, and leaving the window.

## 6. Steps

- [x] 1 — Hidden trace of the real PC's box screen and its team window; write `docs/implementation/pc-boxes.md` (where,
  states, cursor, the selected Pokémon).
- [x] 2 — `PcGame` and `PcTeamSteps`; the seven scenarios run and are red because nothing of the window is heard.
- [x] 3 — `PcScreen`, its views, the messages, `PcTeamSentence`, `PcTeamSpeech` and `GameSpeech`: every scenario green,
  without `@pending`.
- [x] 4 — `PcTeamTests`, the check of §5 in `stack.md`, and the check by ear with the user.

They fit the 2 days if step 1's trace finds the data apart; if it doesn't, see the first risk.

## 7. Open questions

None.

## 8. Decisions

- **D1** — The Pokémon is read from what the PC shows for the cursor, not from the team's `Party`: the story says the
  screen shows the name, level, gender and item, and the party's blocks have no item or nickname read yet. Without that
  data apart, the first risk applies.
- **D2** — The button's word is `PcTeamBack`, "Volver" (user, 2026-12-19): it is a picture, so no ROM message can say it.
- **D3** — The window has its own speech rather than a mode of `TeamSpeech`: they are different applications with
  different states, and the team screen's speech is already about menus and moving.

## 9. Implementation

What changed against this plan while implementing, and why.

- **The window is read in every mode of the PC** (user, 2026-12-19). The trace showed that in deposit mode (the save's)
  the window is open from the start and B, or A on the button, asks "¿Continuar operaciones?" without closing it; only
  the other modes slide it out and return the cursor to the box. Reading needs only the cursor in the window, so the
  risk "Other modes … stay silent" does not hold: `PcScreen` ignores the mode. Closing (criterion 7) is the PC ending
  or the cursor going back to the box.
- **The PC is not the running screen's data** (`gSystem + 0x04` reads 0 while it runs): `OverworldApplication.FindChild`
  (new) gives the running child without that check, and `Find` keeps it. `PcScreen` tells the PC by its structures
  (D1 of ST-52): the manager's session equals the arguments, and its boxes and party equal the application's own.
- **The window's state isn't read** (the plan's "settled, not sliding"): the cursor in the window is enough, as the Risks
  say speaking at the first open frame is right. The Party's count (`Party` +0x04) tells how many Pokémon the team has.
- The Pokémon is read from the preview as D1 planned (the trace found it apart): `docs/implementation/pc-boxes.md`.
- **An entry is said when its sentence repeats in two frames** (found by ear, 2026-12-19): the preview lags the cursor by a
  frame and holds a mix of two Pokémon in between ([pc-boxes.md](../../implementation/pc-boxes.md)). Saying at the first
  frame gave the previous name with the new Pokémon's item. This replaces review finding 5's "check by ear"; `PcGame` has
  `PreviewLag` and `PcTeamTests` a case for it.
- The button's word on the player's screen is "SALIR"; ours is "Volver" (D2, the user's choice). To compare by ear.

## 10. Review

Findings with source, kind, `file:line`, and what was done with each.

| # | Source | Kind | Where | Finding | Proposed action | Outcome |
|---|---|---|---|---|---|---|
| 1 | spec | hard | story, Out of scope; AC 7 | The story says the window closes with the button or B and leaves the other modes out; the code reads every mode and deposit mode asks "¿Continuar operaciones?". | Edit the story's text to match | fixed: the story's text, scope, AC 5 and AC 7 rewritten (user, 2026-12-19) |
| 2 | spec | judgement | story AC 5 | "Heard with the word it shows": the screen says "SALIR", the tool says "Volver" (D2). | Reword AC 5 | fixed with 1 |
| 3 | standards-core | hard | docs/glossary | "PC's team window" is a new term with no glossary entry. | Add the entry and its index row | fixed: glossary entry pc-team-window.md |
| 4 | standards-core | hard | PcScreen.cs, PcTeamWindowView.cs, PcGame.cs | "place" and "location" are reserved or avoided by the glossary. | Rename to position | fixed: place → position, location → section |
| 5 | generic-standards, spec | judgement | PcTeamSpeech.cs:42 | If the preview fills a frame after the cursor, the old Pokémon is said with the new position; the egg byte was never traced. | Check by ear (AC 8) | fixed after the first by-ear check: said when the sentence repeats in two frames; the egg is still by ear |
| 6 | generic-standards | judgement | PcTeamSpeech.cs:42 | The same position with another Pokémon or item is not said again. | Compare the sentence too | justified: the user chose to say it only when the cursor moves (2026-12-19); T repeats it |
| 7 | generic-standards, standards-core | judgement | PcTeamSpeech.cs:29-37 | One frame that can't be read silences and re-announces; a read failure is silent, not `MemoryUnreadable`. | Decide explicitly | justified: as TeamSpeech and the other screens do; a frame that can't be read is no window, and only a name or item reaches MemoryUnreadable |
| 8 | generic-standards | judgement | PcTeamSpeech.cs:42, PcTeamSentence.cs:32 | `MemoryUnreadable` counts as said and isn't retried. | Retry next frame | justified: as TeamSpeech; the sentence is the same on the next frame and T repeats it |
| 9 | generic-standards | minor | PcTeamWindowView.cs:18, OverworldApplication.cs | `OnButton` unused; `FindChild` public; `Place` on the button is the team's size. | Tidy | fixed: OnButton used by the sentence; Position says it is the team's size on the button; FindChild keeps its remark |
| 10 | standards-core | judgement | PcScreen.cs:12-38 | Offsets cite a struct, not each field; they are not in the address table. | Cite fields | fixed: the struct and files are cited; the offsets stay with the class as in OverworldApplication |
| 11 | generic-spec | minor | GameSpeech.cs:138 | T during "¿Continuar operaciones?" repeats the entry. | Check by ear | by ear (AC 8) |
| 12 | standards-core | judgement | PcTeamSteps.cs, PcTeamTests.cs:23, GameSpeech.cs | Unused `word` parameter; `Mode = 2` unnamed; `GameSpeech` keeps growing. | Name the mode; flag `GameSpeech` to the architect | fixed: mode named; the unused word is explained; GameSpeech's growth goes to the architect |

## 11. Retro

### Planning

- Corrections: the user chose the button's word, "Volver".
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: no trace of the PC existed; the plan's first step makes it.

### Delivery

- Corrections: the user chose to read the window in every mode, to say an entry only when the cursor moves, and to rewrite the story; by ear, they found the mixed Pokémon (name of one, item of another).
- Repeated questions: none.
- Escaped: the lagging preview, found by ear after a generic-review finding that was left for the ear instead of being traced (finding 5).
- Reviews: three, in parallel (generic, standards-core, spec): twelve findings, two hard on the glossary and two on the story's text, all fixed.
- Gates: `scripts/sanchin check`, `scripts/check --no-pending`, `scripts\windows-checks.ps1` (21 end-to-end tests, before the last change).
- Friction: no trace of the PC existed and the plan's mode assumption was wrong; the trace and a hidden run of BizHawk answered both. `GameSpeech` keeps growing one story at a time: for the architect.

# Plan — The core says the pockets and the items of the Bag (ST-27)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-27 — Hear the items of the Bag](../../stories/st-27-bag-items.md) · **Other plans:** none; the tool already
passes T, and gives the memory and the ROM

## 1. Current state

- `GameSpeech.AfterFrame` (`src/AccessiblePlatinum.Core/GameSpeech.cs:44`) reads nothing of the Bag: opening it is silent.
  The messages the game writes after using or trashing an item are already heard, as any text box.
- `GameSpeech.Repeat` (`src/AccessiblePlatinum.Core/GameSpeech.cs:71`) says the start menu's option or the page on screen.
- `ListMenus.Read` (`src/AccessiblePlatinum.Core/ListMenus.cs:24`) reads a `ListMenu`, with the offsets found in the
  user's ROM. The Bag's list is one.
- `RomWords.Text` (`src/AccessiblePlatinum.Core/RomWords.cs:16`) gives any text of the cartridge.

### How the game keeps the Bag

Read in `pret/pokeplatinum` (commit `79f40c4`: `include/applications/bag/defs.h`, `include/bag_context.h`,
`include/bag.h`, `include/overlay_manager.h`, `include/field/field_system.h`, `src/field_system.c`,
`src/applications/bag/main.c`). While the Bag is open, `AddressTable.ScreenData` leads to its `BagController`. The state
of the Bag isn't there but in its `ApplicationManager`, which only the `FieldSystem` leads to: **one new address**,
`sFieldSystem`, at `0x021C09DC`.

| Structure | Field | Offset |
|---|---|---|
| `FieldSystem` | `processManager` (pointer) | `0x00` |
| `FieldProcessManager` | `child` (pointer): the `ApplicationManager` of the screen over the overworld | `0x04` |
| `ApplicationManager` | `execState` (4 bytes): 2 while its main function runs | `0x10` |
| | `procState` (4 bytes): the Bag's state | `0x14` |
| | `args`, `data` (pointers): the `BagContext` and the `BagController` | `0x18`, `0x1C` |
| `BagController` | `windows[0]`: the list's window, inside it | `0x04` |
| | `bagCtx`, `bag` (pointers) | `0xC4`, `0xC8` |
| | `itemList`, `itemListEntries` (pointers) | `0x15C`, `0x160` |
| `BagContext` | 8 pockets, 12 bytes each: the items (a pointer), …, the pocket's number (1 byte, at 8), its list's entries, items plus 3 (1 byte, at 9) | `0x04` |
| | the current pocket's index, the mode (1 byte each; mode 0 is the Bag of the start menu) | `0x64`, `0x65` |
| `BagItem` | the item, the quantity (2 bytes each) | `0x00`, `0x02` |
| `Bag` | `registeredItem` (4 bytes): the key item on Y | `0x770` |

- The list has three entries more than the pocket has items: an empty one first, the one that closes the Bag, and
  another empty one. Entry 1 is the first item; the game never selects the empty ones.
- Its text is the item's name, and in "MT y MO" the move's. That of the entry that closes is "CERRAR BOLSA", but
  empty in "MT y MO" and "Bayas", where the game draws it apart.
- Items are numbered the same in every version: the TMs from 328, the HMs from 420, the berries from 149.

### In the user's ROM

Traced on 2026-12-08, frame by frame, on a hidden BizHawk 2.11.1, from a copy of the save state in slot 6, with
items written to every pocket of the copy:

| State | What is on screen |
|---|---|
| 0 | the list, while the picture fades in (31 frames) |
| 1 | the list; with no list, for a frame, a pocket change that starts |
| 2 | changing pocket |
| 3 | moving an item with Select (from the decompilation, not traced) |
| 4 | the item's menu |
| 7 to 13 | trashing or using an item, with its messages |
| 24 | closing |

- `execState` is 2 from the second frame. Closing goes to 3, with `procState` back to 0 and the list still there.
- The pockets are indexed as the game numbers them, and as criterion 8 says.
- A press and the move it causes are seen in the same frame. At either end only the press is seen.
- Changing pocket frees the list in the frame of the press, and the new one appears 26 to 31 frames later, in state 1.
  Pressing again before that goes on to the next pocket, with no list between them. Left held, it goes on by itself.
- Using the last unit rebuilds the list during state 10; while it does, the list's options don't match the controller's.
- Neither the list, the description nor "es el objeto elegido" use a text printer: the text boxes don't say them. The
  messages of states 8 to 13 do.
- In the ROM: the items' descriptions are bank 391, by item; what is shown for the entry that closes is bank 7, entry 94.
  None of the descriptions splits a word between lines.

## 2. Design

### The Bag

- `AddressTable.FieldSystem` (new) — `sFieldSystem`, `0x021C09DC`, cited in `RomVersions`.
- `BagScreen` (new, static) — the layout of §1. `Find(IMemory, AddressTable)` gives a `BagView` only if the child's data
  is the running screen's, its arguments are the `BagContext` that screen points to, `execState` is 2, the mode is 0 and
  the state isn't 24. Null otherwise: no Bag, the Bag closing, or opened from elsewhere.
- `BagView` (new) — `List`, a `BagList` or null; and `ChangingPocket`: state 2, or state 1 with no list. `List` is there
  only in states 0 and 1, when the list's window and options are the controller's and its entries are the pocket's.
- `BagList` (new) — the pocket (`Pocket`, an enum in the game's order), how many items, the selected entry from 0, and
  for an item its number, its quantity, whether it is the one on Y and its name in the game's characters, from the list
  itself. The entry after the last item is the one that closes the Bag.

### The words

- `BagSentence` (new) — the pocket with its items, and the entry, from the messages:

| Message | Spanish | English |
|---|---|---|
| `PocketItems`, `PocketOneItem` | "{0}, {1} objetos", "{0}, 1 objeto" | "{0}, {1} items", "{0}, 1 item" |
| `Units`, `OneUnit` | "{0} unidades", "1 unidad" | "{0} units", "1 unit" |
| `CloseBag` | "Cerrar bolsa" | "Close Bag" |
| `Tm`, `Hm` | "MT{0:00} {1}", "MO{0} {1}" | "TM{0:00} {1}", "HM{0} {1}" |
| `Registered` | "asignado" | "registered" |
| eight pockets | those of criterion 8 | "Items", "Medicine", "Poké Balls", "TMs and HMs", "Berries", "Mail", "Battle items", "Key items" |

  The existing `Joined`, `ListOption` (the position) and `Sentences` (the pocket and the entry; a berry's number and its
  name) do the rest.
- `ItemTexts` (new, in `RomTable`) — the descriptions' bank, 391; the Bag's, 7; and its entry 94. `ItemWords` (new) reads
  the description of a `BagList`'s selected entry with `RomWords`.

### What is said

- `BagSpeech` (new) — keeps the view of the last frame, and whether the pocket has to be said: it does after a frame with
  no Bag or with `ChangingPocket`.
  - A list, and the pocket to be said: the pocket and the entry.
  - A list, and none in the frame before: the entry. That is the way back from the item's menu, from a message or from
    moving an item (D3).
  - Another entry selected, or up on the first or down on the last, as `ListSpeech` does: the entry.
  - No list, and one in the frame before: `Silence()`. Changing pocket, choosing, moving an item and closing all stop (D1).
  - Everything said interrupts.
- `GameSpeech.AfterFrame` runs it beside the start menu, before the text boxes, so stopping an entry never cuts the
  message that follows.
- `GameSpeech.Repeat`: with a list, only the description, interrupting, or `MemoryUnreadable` when it can't be read.
  Otherwise as today: in the item's menu there is no page, so nothing is heard, and the messages after it are still
  repeated (D4). `GameSession.Press`'s summary says it.

## 3. Constitution checklist

- atdd: ok — the story's scenarios, with the four this plan adds or changes (D1, D2, D3)
- core-puro: ok — only `IMemory` and `IRom`
- adaptadores-finos: n/a — no adapter changes
- lenguaje-del-dominio: ok — "pocket" is in the glossary; the layout module keeps the game's names
- fallos-esperados-sin-excepciones: ok — a description that can't be read is said as `MemoryUnreadable`; a Bag that can't be read is no Bag, as in ISSUE-02
- god-module: ok — where the Bag is, its sentence, its descriptions and when it speaks are separate modules
- solid: ok — new modules and table entries; only `GameSpeech`, the composition point, is edited (decision 0004)
- magic-address: ok — offsets, states and item numbers named and cited; the address and the banks go in the version's tables
- literal-speech-text: ok — message ids; names and descriptions are the game's text

## 4. Risks

- **Half a second of silence at each pocket change.** The game has no list until then. The user chose it over saying the
  pocket in advance (D1).
- **The states' numbers** were traced only in the Spanish Platinum; another version checks them first. State 3 wasn't
  traced: the steps check it by ear.
- **ST-22 is being planned at the same time** and may touch `GameSpeech` and `RomVersions` too: rebase before starting.

## 5. Tests

`tests/features/bag.feature`, with two new files. Numbers are plain in the fakes, as in the others:

- `BagGame` — the `FieldSystem`, its process manager and child, the controller, the context, the pockets and the list,
  with the states of §1: opening through 0, the list gone in the frame of the press when changing pocket, closing
  through 24 and then `execState` 3 with `procState` 0. The list's empty entries are there, and the entry that closes is
  empty in "MT y MO" and "Bayas". The descriptions go in `FakeRom`.
- `BagSteps` — reusing the steps of `TextBoxSteps` for what is heard.

NUnit, `BagTests`:

- No Bag with another mode, with the child's data or arguments pointing elsewhere, or with the pocket's number out of
  range. No list while its options aren't the controller's.
- A page on screen under state 8 is repeated with T.
- With the ROM unreadable, T says `MemoryUnreadable`.
- `MessagesTests`: the new messages in English.

By ear, criterion 12, from the launcher with NVDA. BizHawk's default keys for the game: the arrows, X for A, Z for B, S
for X; Select is in its controller settings. From a saved game with items in several pockets:

1. Open the Bag: the pocket, its items and the entry, once. Close it with Z: it stops.
2. Right, eight times, waiting each time: every pocket. Then several quickly: only the last one.
3. Down to the end and once more, up to the top and once more: the same entry again.
4. T on an item and on the entry that closes the Bag: only the description.
5. X on an item, T: silence. Z: the entry.
6. Use a Potion on a Pokémon and come back: the pocket and the entry, with the quantity left.
7. Select on an item, down, Z: silence, and then the entry.

## 6. Steps

- [x] 1 — `BagGame` and `BagSteps`; ST-27's scenarios run and are red because nothing of the Bag is heard.
- [x] 2 — `AddressTable.FieldSystem`, `BagScreen`, `BagView`, `BagList` and `Pocket`, with their tests.
- [x] 3 — The messages, `BagSentence`, and `BagSpeech` in `GameSpeech.AfterFrame`: green but T's scenarios.
- [x] 4 — `ItemTexts`, `ItemWords` and T: every scenario green.
- [x] 5 — `stack.md`: the checks of §5. On Windows: the tool and the launcher built, the end-to-end suite green, and the
  checks with the user.

They fit the 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — Changing pocket stops what is being spoken at the press, and the new pocket is said when its list appears.
  Passing several quickly, only the last is heard (the user, 2026-12-08). Saying it at the press would need the names and
  each TM's move from the ROM, and would go ahead of the screen.
- **D2** — A TM's number keeps the game's zero, "MT01"; an HM's and a berry's have none, as criterion 6 says (the user,
  2026-12-08).
- **D3** — After moving an item with Select, or cancelling it, the selected entry is heard, as on the way back from an
  item's menu (the user, 2026-12-08).
- **D4** — T has no rule of its own for the item's menu: the game erases each message when it ends, and the page on
  screen is forgotten with it.
- **D5** — The entry that closes the Bag is a message of the project, not the game's text: the game writes it in
  capitals, and leaves it empty in two pockets' lists.

## 9. Implementation

- Steps 1 to 4 done on 2026-12-09: every scenario of `tests/features/bag.feature` runs green (the `@pending` tags are gone) and
  `dotnet format` is clean. New in the core: `AddressTable.FieldSystem`, `ItemTexts` (in `RomTable`), `Pocket`, `BagScreen`,
  `BagView`, `BagList`, `BagSentence`, `ItemWords`, `BagSpeech`; `GameSpeech` runs `BagSpeech` beside the actions menu and
  T says only the description with the Bag's list on screen. New in the tests: `BagGame` (an `IMenuGame`, so the steps that
  move a selection act on it), `BagSteps`, `BagTests` and the English messages in `MessagesTests`.
- The pocket's byte at 9 is how many entries its list has, the three extra ones included, not how many items: the tool
  heard nothing in the player's game until a trace on 2026-12-09 found 3 in an empty pocket and 4 with one item.
- Step 5 done on 2026-12-09: the launcher built, the end-to-end suite green (its two tests that failed once did so for a sound device that BizHawk could not open) and criterion 12 checked by ear by the user, after the fix above.

## 10. Review

## 11. Retro

### Planning

- Corrections: the user wants the game's zero in a TM's number, against the recommendation.
- Repeated questions: none.
- Escaped: the story didn't count on the half second the game takes to change pocket, nor say what is heard after Select
  or how a TM below ten sounds. The user decided the three here, and the tech lead wrote them in criteria 3, 6 and 10
  with their scenarios, without sending the story back.
- Gates: `scripts/sanchin check`.
- Friction: none; writing items into a copy of the game's memory showed every pocket from an early save.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: the first build said nothing in the real game: the byte at 9 of a pocket counts the list's entries, not the items, and the fake had the same wrong reading. Found by a hidden trace, fixed the same day.
- Gates: `scripts/sanchin check`, `dotnet format`, `dotnet test`, `scripts\windows-checks.ps1`.
- Friction: the end-to-end suite failed once for the sound device.

# Plan — The core says the moves page of a Pokémon's data (ST-57)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-57 — Hear the moves of a Pokémon in its data](../../stories/st-57-summary-moves.md)

## 1. Current state

- The moves page is a page with no data: `PokemonDataSentence.Page` gives its title alone
  (`src/AccessiblePlatinum.Core/PokemonDataSentence.cs:36`) and `Data` an empty list (`:49`), so J, K and L say nothing
  (`src/AccessiblePlatinum.Core/PokemonDataSpeech.cs:73`).
- `PokemonDataScreen.Find` already reads 0x54 bytes of the screen from 0x250 (`PokemonDataScreen.cs:35`). Inside that
  window are the four moves (0x284), their PP (0x28C) and maximum PP (0x290) (`implementation/pokemon-data-screen.md`):
  nothing reads them.
- The screen's step is already read, as `screen.State` (`PokemonDataScreen.cs:91`, used only for closing). In the
  decompilation the moves page has two steps beyond "choosing" (2): **7** with a move selected and **8** with a move
  marked to change its place (`SUMMARY_STATE_MOVE_DETAILS`, `SUMMARY_STATE_MOVE_SWAP`,
  `ref/pokeplatinum/src/applications/pokemon_summary_screen/main.c:64-83`). While the selection is being set up or put
  away they are 3 and 4.
- The selection is `PokemonSummaryScreen.cursor` and `cursorTmp`, two nibbles of the byte after the page (0x6A5; the page
  is the `s8` at 0x6A4, already read: `PokemonDataScreen.cs:36`). `cursor` 0 to 3 is a move, 4 the "Cancelar" entry;
  `cursorTmp` is the move marked (`main.h:437-440`). Up and down skip an empty place and go round through the entry
  4 (`TryChangeSelectedMove`, `main.c:1714`). With A on a move: step 8; with A on the entry 4: back to 2; with B:
  back to 2 (`HandleInput_MoveDetails`, `main.c:684`). In step 8, A on another move swaps them in the game's data and
  goes back to 7; A on the same one, or B, goes back to 7 with no change (`HandleInput_MoveSwap`, `main.c:736`).
- Everything the story says of a move already exists for ST-62's screen: `MoveWords` (name, type, class, power,
  accuracy, PP, description; `MoveWords.cs:11`), `ForgetMoveSentence.Option` and `SheetData` (the list's option and the
  sheet's seven data in the story's order and words; `ForgetMoveSentence.cs:28`, `:38`), `ForgetMoveWords.ClassName`
  (`ForgetMoveWords.cs:15`), `DataCursor` (J, K and L over a list: `DataCursor.cs`) and the messages `Move`, `MovePp`,
  `MovePower`, `MoveAccuracy`, `NoPower`, `NoAccuracy`. The data screen can't use `ForgetMoveSentence` as it is: it takes a
  `ForgetMove` and says "Nuevo:" for a new move.
- The speech says a page when two frames in a row read the same (`PokemonDataSpeech.cs:56`, D1 of the ST-54 plan) and
  its subject is the page and the Pokémon (`PokemonDataView.cs:33`): a change of selection says nothing today.
- **ST-56 is being built at the same time** (its own worktree) and adds the stats page to the same files. See D6.

Facts of the game: [data screen](../../implementation/pokemon-data-screen.md); step 1 adds the ones traced here.

## 2. Design

### What the screen shows

`PokemonDataFields` gets the four moves (`Moves`: number, PP and maximum PP, empty places left out, each with its place
0 to 3), read from the bytes `PokemonDataScreen` already has. `PokemonDataView` gets `Selection`, read only on the moves
page (null on every other page and on the contest page, which ST-59 will own):

- `MoveSelection` (new): `Mode` (`Selected` when the step is 7, `Marking` when 8; the rest of the steps are the list),
  the place of the `cursor` (0 to 4) and, when marking, `cursorTmp`. `Find` reads the byte at 0x6A5 only on that page.
- `SameSubject` includes the selection and `SameReading` includes it and the moves: a press on the page changes what is
  said, and the two-equal-frames rule keeps working (D1 of ST-54).

### What is said (the story's criteria)

`MovesPageSentence` (new, apart from `PokemonDataSentence`, which only asks it, D6) holds what the moves page says. It
uses `MoveSentence` (new, extracted from `ForgetMoveSentence`: `Option(number, left, maximum)` and
`SheetData(number, left, maximum)`; `ForgetMoveSentence` calls it and keeps its own "Nuevo:"). Class names move from
`ForgetMoveWords` to `MoveWords` (they are a move's words), reading the same entries (D7).

| The view | The whole (page, and T) | The data (J, K and L) |
|---|---|---|
| No selection | title, beside, the moves' options joined with `Sentences` (full stop between them) | beside, then each move's option |
| Selected on a move | that move's sheet joined | the sheet's seven data |
| Selected on the entry 4 | the screen's word "Cancelar" | that word |
| Marking, cursor on the marked move | `MessageId.MovingMove`: "Moviendo {name}" (new) | that sentence |
| Marking, cursor on another | that move's option | the option |

- Said **interrupting** when the selection changes: entering with A (the selected move's sheet), moving (the new
  entry, as the table), marking ("Moviendo Placaje"), leaving 8 for 7 whether by exchange or not (the sheet of the
  move at the cursor, which after an exchange is the moved one in its new place: criterion 5; no need to tell the exchange
  from a refusal, D4), and leaving the selection, with A on "Cancelar" or B: the **whole page again**, from the data
  now in memory, so the new order is heard.
- The first frames after A (step 3) are still the list: nothing is said until step 7.
- `PokemonDataSpeech`: `_said` keeps the view said; `AfterFrame` already speaks when the subject changes and reads
  `_sentence.Page(view)`; `Repeat` and `Press` ask the sentence for the whole and the data of what was said. So
  **`PokemonDataSpeech` changes only in what it stops to compare**: the selection is part of the subject.
  `DataCursor.Reset` already runs each time something is said.
- Words that can't be read (a move's, the entry 4's): `MemoryUnreadable`, as the other pages.

### The words

`PokemonDataTexts` gets `MoveCancelEntry` (the screen's own "CANCEL" label, `PokemonSummary_Text_MoveCancel`;
its place in bank 455 isn't the JSON's order, so step 1 finds it in the ROM beside the "SWITCH" label) and
`PokemonDataWords.MoveCancel()`. `MessageId.MovingMove`: "Moviendo {0}", "Moving {0}".

Contract with the tool and the launcher: none. Everything passes through `IMemory` and the ROM.

## 3. Constitution checklist

- atdd: ok — the story's five scenarios (the four of the story and the marking one), red before the code
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "moves", "selected", "marked", "exchange" are the story's words; check the glossary in step 6
- fallos-esperados-sin-excepciones: ok — a read that fails is null and ends in `MemoryUnreadable`
- solid: ok — one new sentence class for the page; the speech gains no page-specific code
- god-module: ok — `PokemonDataSentence` keeps one branch per page and asks `MovesPageSentence`
- magic-address: ok — 0x6A5 and the steps 7 and 8 are named and cited from the note
- literal-speech-text: ok — "Moviendo {0}" is a message id; names, types, classes, descriptions and "Cancelar" are the game's

## 4. Risks

- **The cursor's byte** comes from the structure's layout (two nibbles after the page), not from a trace. Step 1
  traces it in the user's slot 2 before anything is built on it; if the nibbles are the other way round, only the
  two named constants change.
- **Marking and selecting are told apart by the step (7 or 8) only.** If a trace shows another step in between (an
  animation after A), the page waits until the step is one of those two: "nothing said while it isn't".
- **Two stories on the data screen** (ST-56 now): the shared files are few and small, D6.
- **The contest page uses the same steps 7 and 8** with its own cursor; it is out of this story, so `Selection` is
  read only when the page is the battle moves and the contest page stays as ST-54 left it.
- A Pokémon with one move only: up and down find no other place and the cursor goes round through "Cancelar"; nothing
  to special-case.

## 5. Tests

`tests/features/summary.feature`, the story's five ST-57 scenarios (four plus the marking one), with:

- `PokemonDataGame` gets the moves of a team Pokémon (the first has "Placaje" and "Refugio" with their type, class, power,
  accuracy, PP and description in the fake ROM), the cursor byte and the steps 7 and 8.
- New steps: "the player presses right until the data show the moves", "the data show the moves of the first Pokémon", "the
  player presses A and the data select the move …", "the data show the move … selected", "the player marks it and changes its
  place with …", "the player leaves the selection".

NUnit (through what the player hears, as ST-55's):

- A move of 0 power says "sin potencia"; the accuracy 0, "sin precisión" (the same cases as ST-62's).
- The entry "Cancelar": reaching it by going up from the first move says its word, and A on it says the whole page.
- With one move, up and down go round through the entry.
- Marking and then B: the sheet of the move at the cursor, no change of order.
- The contest page, with the same steps, says its title alone as before.

## 6. Steps

- [x] 1 — Trace in the user's slot 2 (hidden BizHawk, check first what the slot holds): the byte at 0x6A5, the steps 7 and
  8, the moves and PP at 0x284, 0x28C and 0x290 and the "Cancelar" entry of bank 455; write them in
  `docs/implementation/pokemon-data-screen.md`.
- [x] 2 — Extract `MoveSentence` from `ForgetMoveSentence`, and `ClassName` to `MoveWords`; ST-62's scenarios stay green.
- [x] 3 — The fake game, the steps and the scenarios, red.
- [x] 4 — The screen: moves and `MoveSelection` in the fields and the view; `SameSubject` and `SameReading`.
- [x] 5 — The words (`MoveCancelEntry`, `MovingMove`), `MovesPageSentence`, the branches of `PokemonDataSentence`; scenarios
  green and the NUnit cases of §5.
- [x] 6 — The player's guide in both languages (the moves page, selecting, marking), the stack docs' checks and the glossary if
  "marked" is new; on Windows build the launcher and run the end-to-end suite, copy the new files to the user's install, and
  check by ear (criterion 6).

They fit the 2 days: the words and the sentences exist from ST-62; the one unknown is the cursor's byte, and step 1 closes it.

## 7. Open questions

## 8. Decisions

- **D1** — Marking a move says "Moviendo Placaje" (asked of the user, 2026-12-19; criterion 5 of the story changed).
- **D2** — The entry that leaves is heard with the screen's own word, "Cancelar", not the battle menu's (asked of the
  user, 2026-12-19: "the game's word"; the screen's label is its own).
- **D3** — While a move is marked, each move passed over is heard as its list option (name, type, PP), not its whole
  sheet: the player already knows what they chose to move. The sheet comes back when the selection returns to 7.
- **D4** — Returning from step 8 to 7 says the sheet of the move at the cursor, whether the moves changed places or not.
  *Why:* it is what the player must hear in both cases (criterion 5) and the code doesn't tell them apart.
- **D5** — The selection is read from the step and the two cursor nibbles, only on the battle moves page.
- **D6** — With ST-56 under way, the stats page's code goes in its own sentence class and this one's in `MovesPageSentence`;
  the shared files change in one place each: `PokemonDataView` (the new field), `PokemonDataSentence` (one branch in `Page`
  and in `Data`) and `PokemonDataScreen.ReadPokemon` (the moves). Whoever merges second rebases those lines.
- **D7** — The class names are a move's words, so they move from `ForgetMoveWords` to `MoveWords`; the forget-move screen asks
  them there.

## 9. Implementation

- **Step 1, traced on 2026-12-19** from slot 2 (the moves page, four moves): the cursor byte is 0x6A5 as planned, the
  low nibble the cursor and the high one `cursorTmp`; the steps are 7 and 8 as planned. Two facts the plan didn't have:
  in steps 2, 3 and 4 the byte keeps a stale cursor (so it is read only in 7 and 8, D5), and the game swaps the two moves
  while the step is still 8, two frames before it is 7 (no spurious sentence: the selection hasn't changed, so the
  speech stays silent). The entry's label is entry **146** of bank 455 and the order of the bank is the JSON's, not
  different from it as the plan said; in the Spanish ROM it reads "SALIR", so the player hears "Salir", not "Cancelar"
  (D2: the screen's own word; "Cancelar" in the story and the fakes is only the fake's).
- **The option and the type** say "tipo normal" on this page and plain "normal" on ST-62's, so `MoveSentence` gives the
  parts (`OptionParts`, `SheetData`) and `MovesPageSentence` words them with `MessageId.MoveType`; `MoveSentence.Option`
  is still ST-62's. The class names moved to `MoveWords` reading the same entries (D7).
- **`MoveSelection`** and **`KnownMove`** are in their own file, and `PokemonDataView.SameSubject` includes the selection.
- **Beside the page**: `PokemonDataSentence` passes `MovesPageSentence` the way to read what every page shows beside
  its own, which it asks only without a selection; `ReadSelection` reads nothing when the cursor is past the entry
  that leaves. The sheet said whole puts the description after a full stop (the scenario's words); `MoveSentence`
  keeps `Name` and `Data` for the moves page and ST-62. The reading of the moves and the selection is
  `MovesPageReader`, out of `PokemonDataScreen`, and `MoveSelection` knows marking by its marked place, none while it
  isn't.
- **Tests**: `APageWithoutDataHasNothingToGoThrough` now uses the contest page, since the moves page has data now; the
  power and accuracy dashes of §5 are the scenarios' own (power 0 and accuracy 0 of "Refugio") and ST-62's, through the
  shared `MoveSentence`. The new steps and fake are in their own files (`PokemonDataMovesSteps.cs`,
  `PokemonDataMovesGame.cs`, a partial of `PokemonDataGame`) to keep ST-56's merge small.

## 10. Review

- generic-standards, judgement: `TypeIndex`/`DescriptionIndex` hard-code the order of `SheetData` (renamed, kept: the order is the story's). Fixed: `Marked` is optional, `KnownMove` has its own file. Kept: the same move reads "tipo X" here and bare in ST-62's option (the scenarios say so); `Say` and `Join` repeated in two sentences (two lines each).
- standards-core, hard (god-module): `PokemonDataScreen` and `PokemonDataSentence` grew with the moves page. Fixed: the reading went to `MovesPageReader` and the beside rule to `MovesPageSentence`'s call.
- standards-core, judgement (magic-address): `CursorOffset` and the steps now cite the implementation note beside them in `MovesPageReader`.
- spec, hard: no test pressed T, J or K on the moves page, and none checked empty places. Fixed in `PokemonDataMovesTests`.
- spec, hard (docs): the story's criterion 4 said "Cancelar"; the ROM reads "Salir". Fixed in the story.
- spec, judgement: the full stop before the description and the beside helper weren't in the plan's Implementation. Fixed.

## 11. Retro

### Planning

- Corrections: two player-facing questions of the product owner's to the user (what marking says, the word of the entry that leaves); both answered, the story's criteria 4 and 5 and a scenario added.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: another session works on ST-56 on the same screen; the plan keeps the shared edits to three places.

### Delivery

- Corrections: none from the user. The plan said the entry's place in bank 455 differed from the JSON's order; it is the
  same (146) and the Spanish word is "Salir". The option says "tipo X" here and not in ST-62's, which the plan didn't see.
- Repeated questions: none.
- Escaped: none; the reviews found test gaps (T, J, K, empty places) and a god-module growth, fixed before the close.
- Gates: `dotnet test`, `dotnet format`, `scripts/sanchin check`, `scripts/windows-checks.ps1` (21/21), by ear (user,
  2026-12-19).
- Friction: ST-56 built at the same time on the same screen; the new steps and fake went in their own files.

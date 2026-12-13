# Plan — The core says the forget-move screen (ST-62)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-62 — Hear the moves when a Pokémon learns a new one in a battle](../../stories/st-62-forget-a-move.md)

## 1. Current state

- Nothing reads the forget-move screen. While it is open the battle's `BattleSubscreen` is gone, so
  `BattleSubscreen.Find` (`src/AccessiblePlatinum.Core/BattleSubscreen.cs:57`) is null and no battle menu speaks.
- The question above it is a text box page: it is already said, and T already repeats it
  (`src/AccessiblePlatinum.Core/GameSpeech.cs:106`).
- J, K and L select places of the map (`src/AccessiblePlatinum.Core/GameSpeech.cs:143`); in a battle they say it
  isn't the moment.
- `MoveWords` reads a move's name, its type's name and the moves menu's button to go back from the ROM
  (`src/AccessiblePlatinum.Core/MoveWords.cs:24`), not its class, power, accuracy, PP or description.

Where the screen is in memory and what a trace of the user's game showed:
[forget-move screen](../../implementation/forget-move-screen.md). The tool already passes the memory, the ROM and
J, K and L, so **the tool doesn't change**.

## 2. Design

### Finding the screen

- `MainTasks` (new, static) — the arguments of the main task manager's tasks, stopping at the sentinel, at a
  pointer outside main RAM or after the manager's maximum. `AddressTable` gets `MainTaskManager` (`0x021BF894`).
- `ForgetMoveScreen` (new, static) — `Find(IMemory, AddressTable)`: the task that matches the note's rule, read
  into a `ForgetMoveView`: what is shown (list, sheet, or neither: changing, contest data), whether the screen is
  closing (state 25 or 26, or changing to 25), the option the cursor shows (null while hidden), the sheet's slot
  (0 to 4), the move number and PP of the five moves, and whether the game is refusing an HM move (changing to 20
  on a sheet). Null when there is no such task or anything can't be read. The list is walked in every frame (D1).

### The words

- `ForgetMoveTexts` (new, in `RomTable`) — bank 3 and its entries for the three classes, the two confirm buttons
  and the warning; `RomTable` also gets the descriptions' bank, 646.
- `MoveWords` gets `Description(move)` and `Data(move)`: class, power, accuracy and PP from the move's data, beside
  the type it already reads. Everything about a move comes from the ROM, by its number, except a known move's PP,
  from memory (D2).
- `ForgetMoveWords` (new) — the screen's own words: a class's name, the confirm button of a known or the new move,
  and the warning.

### What is said

- `ForgetMoveSentence` (new) — an option of the list ("{name}, {type}, {pp}"), with `MessageId.NewMove`
  ("Nuevo: {0}", "New: {0}") for the fifth; and a sheet's **data**, in order: name, type, class, power, accuracy,
  PP, description. The whole sheet is the data joined, "Nuevo: " before it for the new move.
- `DataCursor` (new) — a list of data and Previous, Current, Next over it, going round: before any press K or L says
  the first, J the last, as ST-54's criterion 4 (D3). ST-54 to ST-59 can use it.
- `ForgetMoveSpeech` (new) — keeps what it last saw shown; `GameSpeech.AfterFrame` runs it beside the moves menu,
  before the text boxes.
  - The list appears with the screen: the option the cursor shows, **without interrupting**; with the cursor hidden,
    nothing (D4).
  - The list appears again, from a sheet: the option, interrupting.
  - The option changes, or the cursor appears: the option or the sheet's button, interrupting. Go back is the moves
    menu's word (`BattleTexts.MovesGoBack`). The contest button says nothing.
  - A sheet appears: the whole sheet, interrupting; its button isn't said.
  - The game starts refusing an HM move: the warning, interrupting; again on each confirm.
  - Changing or contest data: nothing changes. Closing, or the screen gone: `Silence()`, and nothing is kept.
  - Words that can't be read: `MemoryUnreadable` in their place, once per selection.
- `GameSpeech.Place(direction)` gives J, K and L to `ForgetMoveSpeech` while a sheet is shown, and to the places
  otherwise. `Repeat()` doesn't change (criterion 7).

`MessageId`, new: `NewMove`; `MoveSheet` (the seven data, comma separated); `MovePp` ("{0} de {1} PP", "{0} of {1}
PP"); `MovePower` ("potencia {0}", "power {0}"); `MoveAccuracy` ("precisión {0}", "accuracy {0}"); `NoPower` ("sin
potencia", "no power"); `NoAccuracy` ("sin precisión", "no accuracy"). The list's option is `MessageId.Move`, which
exists.

## 3. Constitution checklist

- atdd: ok — the story's scenarios
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "forget-move screen" and "sheet" are in the glossary
- fallos-esperados-sin-excepciones: ok — no screen is null; words that can't be read end in a message
- solid: ok — the new screen is new modules; `GameSpeech` only composes and routes J, K and L
- god-module: ok — the task list, the screen's layout, its words, its sentences, the data cursor and what is said
  are apart
- magic-address: ok — the manager's address in the address table, offsets named and cited, banks and entries in the
  ROM table
- literal-speech-text: ok — message ids; names, types, classes, buttons, description and warning are the game's text

## 4. Risks

- **Traced in one battle, single, without contest data.** In a double battle the same task holds the Pokémon
  learning. With a contest hall visited the screen has one more button, which says nothing (out of scope).
- **The HM warning was traced by writing an HM move over a known one** in the hidden run; the save state has none.
  It isn't checked by ear.
- **Closing memory holds other values** for a few frames: `Find` checks the context, the state and every index
  before reading.

## 5. Tests

`tests/features/forget-move.feature`, the thirteen scenarios, with:

- `ForgetMoveGame` — the task list, the context, the `BattleParty` and its cursor, the battle's subscreen gone, and
  a sheet reached through the changing states. Plain numbers, as in every fake; the other bytes aren't zero.
- `FakeMoveWords` also writes class, power, accuracy, PP and description of a move, and the screen's bank.
- "what was being spoken has stopped": a silence came after the last thing said about the screen.

NUnit, `ForgetMoveTests`:

- A hidden cursor says nothing; the key that shows it says the first move, without interrupting.
- After the screen closes, J, K and L say nothing of the sheet (the scenario's "Viento" alone wouldn't catch a
  "Soplido" still being said).
- J before any other press says the description.
- Power 1 is "sin potencia".
- No view with another mode, another battle, or a task list that doesn't end; an unreadable ROM says
  `MemoryUnreadable` once.
- `MessagesTests`: the new messages in English.

By ear, criterion 10: the save state in slot 1. Its cursor is already shown; going back with B and answering the two
questions opens the screen afresh, to hear the silence until the first key.

## 6. Steps

- [x] 1 — `ForgetMoveGame`, the fake words and the steps; `@pending` off; red because nothing is said.
- [x] 2 — `MainTasks`, `ForgetMoveScreen` and the view, with the address.
- [x] 3 — `ForgetMoveTexts`, `MoveWords`' description and data, `ForgetMoveWords`.
- [x] 4 — The messages, `ForgetMoveSentence` and `ForgetMoveSpeech`: the list, the sheet, the buttons, the warning
  and closing.
- [x] 5 — `DataCursor` and J, K and L in `GameSpeech`; the NUnit tests.
- [x] 6 — A "Forget a move" section of checks in the stack docs; on Windows, build the launcher and the end-to-end
  suite, copy the new files to the user's install, and check by ear.

They fit the 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — The screen is found by walking the game's task list in every frame, telling its task by what it points to,
  not by the address of its code: that needs no address per ROM version beyond the task manager's, and a battle
  holds few tasks.
- **D2** — Type, class, power, accuracy and description are read from the ROM by the move's number, for the known
  moves too, though memory holds a copy: one path for the five moves. PP are memory's for the known ones.
- **D3** — On a sheet, the first L or K says the name (the user, 2026-12-13), as in ST-54. The name datum of the new
  move is the name alone: "Nuevo" begins the whole sheet (criterion 4).
- **D4** — While the cursor selects nothing, nothing is said; the key that shows it says the first move (the user,
  2026-12-13: "Si el cursor no selecciona nada, no dice nada"). Criterion 1 reads as the selected move when there is
  one. A screen touched with the stylus leaves it hidden, as in the moves menu (ST-20).
- **D5** — On the new move's sheet the button that confirms and the one to go back are heard with the same word, the
  game's (the user, 2026-12-13): giving up the move by mistake is undone by the question that follows.
- **D6** — After the HM warning, J, K and L still say the sheet's data, though the screen has blanked some.

## 9. Implementation

Followed the design. Differences:

- The first option said of the screen never interrupts, also when the key that shows a hidden cursor brings it
  (section 2 says a cursor that appears interrupts; section 5 and D4 say this one doesn't).
- What a move's data holds is a `MoveData` value with its `MoveClass`, beside `MoveWords`.
- `Forget` silences only when something of the screen was said, so closing it never cuts the question alone.
- The step "the button to go back says" is the moves menu's, now writing to both fakes.

## 10. Review

| Source | Finding | Outcome |
|---|---|---|
| generic-standards | No test held the HM refusal for several frames or confirmed twice | Fixed: the fake holds it; a unit test |
| generic-standards | No test opened a second sheet after moving through the first | Fixed: a unit test |
| generic-standards, project-standards | `GameSession.Press`'s doc and the glossary's shortcut entry said J, K and L are only for the map | Fixed |
| project-standards | `ForgetMoveSentence` took the whole view to read one move | Fixed: it takes a `ForgetMove`, which says whether it is the new one |
| generic-spec | J, K or L in the change from a sheet to the list still say the sheet's datum, cut at once by the list's option | Kept (the user, 2026-12-13): the alternative is hearing "Ahora no" there |
| generic-spec | Criterion 1 doesn't say the list opens with nothing selected | Story left as it is (the user, 2026-12-13); D4 records it |
| generic-spec, project-spec | The scenarios still carry `@pending` | Not a defect: the tag comes off in the close commit (delivery.md §3.5); they were run with the pending ones included |

## 11. Retro

### Planning

- Corrections: the tech lead recommended saying the first move again on the key that shows the cursor; the user wants
  nothing said while nothing is selected, and the move when a key selects it.
- Repeated questions: none.
- Escaped: the story doesn't say that the screen opens with nothing selected, nor that the new move's two buttons are
  heard alike; both are in the game, not in the save state's picture.
- Gates: `scripts/sanchin check`.
- Friction: the first hidden run's memory write was ignored by a command pattern without digits, and cost a run.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: none; checked by ear on 2026-12-13 (criterion 10), with no change asked.
- Gates: the local gates, `scripts/windows-checks.ps1` (end-to-end 21 of 21) and both reviews.
- Friction: plan step 1 said "`@pending` off" while the process takes the tag off at the close; the reviews read the
  tags left on as a defect. `ACCESSIBLE_PLATINUM_RUN_PENDING=1` over the whole suite also runs other stories' pending
  scenarios, so it takes a filter.

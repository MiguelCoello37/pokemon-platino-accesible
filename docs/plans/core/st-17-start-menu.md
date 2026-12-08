# Plan — The core says the selected option of the start menu (ST-17)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-17 — Hear the start menu](../../stories/st-17-start-menu.md) · **Other plans:** [tool](../tool/st-17-start-menu.md)

## 1. Current state

- `GameSpeech` says the text boxes, Rowan's lists and the Poké Ball's prompt
  (`src/AccessiblePlatinum.Core/GameSpeech.cs:27`). Nothing reads the overworld's
  menus.
- `ISpeech` can speak and interrupt, but not stop
  (`src/AccessiblePlatinum.Core/ISpeech.cs:10`): criterion 6 needs it.
- The layout of a `StringList` is private to `ListMenus`
  (`src/AccessiblePlatinum.Core/ListMenus.cs:21`). The start menu uses the same one.

### How the game shows the start menu

Read in `pret/pokeplatinum` (commit `79f40c4`: `src/start_menu.c`, `src/menu.c`,
`src/field_task.c`, `src/overlay005/fieldmap.c` and their headers):

- It isn't a `ListMenu`: it is a `Menu`, held by a `StartMenu`, which is the data of
  the overworld's running task.
- The overworld gives its `FieldSystem` to the system as the data of its VBlank
  callback. So `AddressTable.ScreenData`, which ST-09 added, leads to it: **no new
  address is needed**.
- It moves only when up or down goes down. Held, it doesn't go on moving.
- `state` is 1 while the player can choose. Back from another screen it is 14 while
  the picture fades in, with the menu already drawn, and then 1.
- Choosing, or closing, changes `state` in the same frame; the menu's structures
  stay in memory for some frames more.

| Structure | Field | Offset |
|---|---|---|
| `FieldSystem` | `task` (pointer) | `0x10` |
| `FieldTask` | `env` (pointer): here, the `StartMenu` | `0x0C` |
| | `fieldSys` (pointer): back to the `FieldSystem` | `0x18` |
| `StartMenu` | `primaryWindow`: its window, first in the structure | `0x00` |
| | `menu` (pointer) | `0x20` |
| | `menuOptions` (pointer): a `StringList` | `0x24` |
| | `cursorPos` (2 bytes): the selected option, from 0 | `0x28` |
| | `state` (2 bytes) | `0x2A` |
| | `options` (7 bytes): which option each one is; 3 is the trainer card | `0x30` |
| `Menu` | `choices` (pointer): the same `StringList` | `0x00` |
| | `window` (pointer) | `0x04` |
| | `ySize` (1 byte): how many options | `0x0A` |

### In the user's ROM

Traced on 2026-12-07, frame by frame, on a hidden BizHawk 2.11.1, from a copy of the
save state in slot 3, reading §2's check:

- Every offset and both states are as in the decompilation. The menu had BOLSA, the
  player's name (AA), GUARDAR, OPCIONES and SALIR: the game writes them in capitals.
- A press and the move it causes are seen in the same frame, also going round. With
  down held for 80 frames it moved once.
- X opened it in 4 frames. X, B and SALIR: `state` was 13 in the frame of the press,
  and 2 frames later the overworld had no task.
- The trainer card and the options: `state` was 2 in the frame of the press, with the
  menu's structures whole for 14 frames. Then `ScreenData` was 0, or another
  screen's. On the way back, `state` was 12 with the menu whole for one frame, 14 for
  12 frames, then 1.
- Saving: `state` was 4 in the frame of the press, the question's page started 11 frames
  later, and another task ran meanwhile. Answering No opened the menu again, by way
  of 0.
- No text printer was seen while the menu was drawn: its options aren't heard as pages.
- The check found nothing else: walking, in the other screens, nor after a soft reset
  with the menu open, through the title and into a new game (3,200 frames).

## 2. Design

### The contract with the tool

`ISpeech` gets `void Silence()`: stops what is being said, at once; with nothing being
said, does nothing. `GameSession`'s signatures don't change.

### Modules

- `StringLists` (new, static) — the layout of a `StringList`, out of `ListMenus`:
  `static ushort[]? ReadOption(IMemory, uint options, int index)`. `ListMenus` uses it.
- `StartMenu` (new, static) — where the overworld keeps its start menu.
  `static StartMenuView? Find(IMemory, AddressTable)` follows `ScreenData` with §1's
  offsets. It accepts the menu only if the task points back to the running screen,
  `state` is 1 or 14, the `Menu`'s window is the `StartMenu`'s own, both hold the same
  options, and the selected one is below `ySize`, itself 7 or less. Null otherwise, or
  when anything can't be read.
- `StartMenuView` (new) — the selected option, whether it is the trainer card, and
  its characters.
- `StartMenuSpeech` (new) — what is said of it and when, with the last frame's menu.
- `MessageId.TrainerCardOption`, with the name: "{0}, ficha de entrenador", "{0}, trainer
  card". Every other option is the game's own text, said alone.

### What is said, after each frame

1. **A menu, and none in the frame before:** say the option, interrupting.
2. **The selected option isn't the one of the frame before:** say it, interrupting.
3. **No menu, and one in the frame before:** `Silence()`.
4. Otherwise, nothing.

`GameSpeech.AfterFrame()` runs it before the text boxes, so stopping an option never
cuts the page that follows it. `GameSpeech.Repeat()`: with a start menu on screen, says
its option, interrupting, and nothing else (D3); otherwise, as today.

## 3. Constitution checklist

- atdd: ok — the story's ten scenarios and the one of D3
- core-puro: ok — stopping the speech leaves through `ISpeech`
- adaptadores-finos: n/a — in the tool's plan
- lenguaje-del-dominio: ok — "start menu" is in the glossary; the layout modules keep the game's names, as "list" allows
- fallos-esperados-sin-excepciones: ok — a menu that can't be read is no menu, as for lists; T with unreadable memory is ISSUE-02, for everything T says; speech that fails shows `SpeechUnavailable`
- god-module: ok — where the menu is and what is said of it are two modules; `GameSpeech` only orders
- magic-address: ok — no new address; offsets, states and the trainer card's number are named in `StartMenu`, citing the decompilation and the trace
- literal-speech-text: ok — the trainer card is a message id; the rest is the game's text

## 4. Risks

- **The options are in capitals.** A voice could spell one. Checked by ear; if one is
  spelled, it goes back to the product owner.
- **A name with symbols speech can't say** loses them (ST-07's rule).
- **NVDA cuts its speech while a key is held**, as in ST-07 and ST-09. T says it again.
- **A save state loaded with the menu open over another with the same option
  selected** says nothing. T says it.
- **Only the Spanish Platinum was traced**: another version checks the two states.
- **ST-16, in progress, also edits `stack.md`**: whichever lands second rebases.

## 5. Tests

`tests/features/menus.feature`: the story's scenarios, and "T says only the start menu's
option" (D3), already in the story's delta. `MessagesTests` covers the new message.

### The steps

- `StartMenuGame` (new, beside `ListGame`) writes the five structures and the texts, with
  plain numbers and the other fields not zero. Until it appears, nothing changes for
  the other scenarios.
- "The start menu appears" closes the text box, if there is one, and goes through
  `state` 0 with the menu whole, then 1. In D3's scenario the page stays on screen
  instead (`KeepPageOnScreenUnderAMenu`).
- Closing: the button goes down with `state` 13 and the menu whole, in one frame; then
  no task.
- "The player chooses X and the game goes to another screen": `state` 2 with the menu
  whole, for several frames; `ScreenData` 0; then another screen's structure, whose
  would-be task leads to the old menu with `state` 1 but doesn't point back to it.
- The way back: `state` 12 with the menu whole, 14 for several frames, then 1. Heard
  exactly once more.
- The trainer card's step: the game's name and option 3, among others.
- "The player presses … and … is selected" and "time passes and the player presses
  nothing" exist for lists (`ListSteps`). They act on the start menu when it is the
  one on screen.
- `FakeSpeech` records each `Silence()` and after which text it came. "X stops being
  spoken": X is the last thing said, and a silence came after it.

### Two existing steps get stricter

In `tests/AccessiblePlatinum.Core.Acceptance/TextBoxSteps.cs:34` ("the player is still
hearing X") and `tests/AccessiblePlatinum.Core.Acceptance/TextBoxSteps.cs:147` ("nothing
interrupted X"): also no silence since X. Otherwise a core that silenced in every frame
would pass.

By ear (criterion 7): in the [tool's plan](../tool/st-17-start-menu.md).

## 6. Steps

- [x] 1 — `ISpeech.Silence()`, in `FakeSpeech` and in the tool (its plan, step 1); the
  steps and `StartMenuGame`. With `ACCESSIBLE_PLATINUM_RUN_PENDING=1`, ST-17's scenarios are
  red because no option is heard; the rest is green.
- [x] 2 — `StringLists`, with no change in what is said.
- [x] 3 — `StartMenu`, `StartMenuView`, `TrainerCardOption`, and `StartMenuSpeech` with rules 1
  and 2.
- [x] 4 — Rule 3 and `Repeat()`: all green. `dotnet test` and
  `dotnet format --verify-no-changes` clean.
- [x] 5 — The tool's plan, from its step 2.

## 7. Open questions

## 8. Decisions

The tech lead's, on 2026-12-07. The trace left no choice that changes what the story
says the player hears.

- **D1** — The menu is told by its structures pointing to each other, not by the address
  of its code, as in ST-09's D2.
- **D2** — On the way back from a screen the option is said as the picture fades in
  (`state` 14), 12 frames before the menu takes keys: the menu is already there.
- **D3** — With the start menu on screen T says only its option, even if a text box was
  left on screen: the game can also open the menu from a script
  (`StartMenu_OpenFromScript`), and criterion 5 asks for the option, interrupting.
- **D4** — `StartMenuSpeech` apart from `ListSpeech`: no position, no question before it, no
  press past the end, and silence on closing. They share only the options' layout.
- **D5** — `Silence()` returns nothing: if the speech doesn't work, saying the option
  already showed it.

## 9. Implementation

- `FakeSpeech` records each `Silence()` as how many texts had been said by then; `SilencedAfter(index)` tells
  whether one came after a text. The step "X stops being spoken" lives in `TextBoxSteps`, beside the other
  steps about what is heard, and both stricter steps use `SilencedAfter`.
- `StartMenuSteps` holds the start menu's own steps. The press step of `ListSteps` acts on the start menu when
  `StartMenuGame.IsOnScreen`; "time passes" needed no change, as it only lets frames pass.
- In `StartMenuGame` the scenarios' options are numbered as the Pokédex, the Bag, the options and the exit (0, 2,
  5, 6): none is the trainer card, so a wrong offset for the options' numbers can't find it by chance.
- `StartMenuSpeech` tells a move by the selected option's index, as `ListSpeech` does. It handles no press past
  either end, as the menu goes round.
- `GameSession.Press`'s summary says what T says with the start menu on screen.
- No deviation from §2.

## 10. Review

Generic review (`mattpocock-skills:code-review`), then the project review (`sanchin:reviewer`), over
`8a60feb...6ac0358`. The user decided findings 1, 2 and 3 and left the rest to the developer, on 2026-12-07. The tool's own finding is in the [tool plan](../tool/st-17-start-menu.md#10-review).

| # | Source | Kind | Where | Finding | Action and outcome |
|---|---|---|---|---|---|
| 1 | generic-spec | judgement | `StartMenu.cs:54`, `StartMenuGame.cs` | No scenario depends on the state check (1 or 14): without it, closing and choosing still silence, frames later, once the task or `ScreenData` goes; and a core that waits for state 1 on the way back (against D2) also passes. | justify: the cut is at once today, and a later one would be heard (the user's choice) — done |
| 2 | spec | judgement | `menus.feature` | Criterion 1, "opened with X": no scenario closes the menu and opens it again with the same option selected. | justify: a reopening is a first opening for the core, which forgets the menu once it closes (the user's choice) — done |
| 3 | generic-standards | judgement | `StartMenu.cs:51`, `StartMenuSpeech.cs:31` | Memory that can't be read reads as no menu: silent, as for the lists. | issue: the start menu added to [ISSUE-02](../../issues/issue-02-lists-unreadable-memory.md) (the user's choice) — done |
| 4 | generic-spec | judgement | `StartMenu.cs:70` | The options pointer isn't checked to be in main RAM before reading, unlike `ListMenus`. | fix: `Find` checks the options pointer is in main RAM — done |
| 5 | generic-spec | judgement | `StartMenuGame.cs` | No negative case for the window, the options or `ySize` checks; only the task pointing back is exercised. | justify: D1's cross-checks guard against other structures, as in ST-09; one is exercised — done |
| 6 | standards-core | judgement | `StartMenu.cs:40` | The states 1 and 14 are constants in the module, not in the address table, as `PokeBallWaitState` is. | justify: the plan's magic-address line names them in `StartMenu`, citing the trace; they match the decompilation, unlike Rowan's wait — done |
| 7 | standards-core | judgement | `StartMenu.cs:18` | `TaskScreenOffset` renames the game's `fieldSys`; the memory modules keep the game's field names. | fix: `TaskFieldSysOffset` — done |
| 8 | standards-core | judgement | `StartMenu.cs` | Which states count as open (D2) is a decision about when to speak, in the layout reader. | justify: it is when the menu is drawn and whole, a fact of the layout — done |
| 9 | standards-core | judgement | `StartMenu.cs:13-30` | The layout comments say what each field is. | justify: they are the source citation magic-address asks for, as in `ListMenus` — done |
| 10 | generic-standards | judgement | glossary | "trainer card" has no entry of its own. | fix: [trainer card](../../glossary/trainer-card.md) in the glossary — done |
| 11 | standards-core | judgement | `StartMenuGame.cs:44` | A comment says "the user's game"; the glossary avoids "user". | fix: "the player's game" — done |
| 12 | generic-standards | judgement | `StartMenuGame.cs`, `ListGame.cs` | `WriteOptions` and the String constants are duplicated in the two fakes. | fix: `FakeOptions` writes the options for both fakes — done |
| 13 | generic-standards | judgement | `StartMenuSteps.cs:54`, `ListSteps.cs` | Two maps from a key's name to its button. | fix: `ListSteps.Button` is the one map, with X — done |
| 14 | generic-standards | judgement | `ListSteps.cs:45` | The press step branches on which menu is on screen. | justify: core plan §5, two menus — done |
| 15 | generic-standards | judgement | `StartMenuSpeech.cs:16` | Memory, addresses, speech and language travel together again. | justify: the existing pattern of every reader; a story of its own if it grows — done |
| 16 | generic-standards | judgement | `StartMenuGame.cs:119,205` | The task's offset is written twice in the fake. | fix: `WriteScreen` takes the task, and closing writes none — done |
| 17 | spec | judgement | `menus.feature:139` | The way back counts the option but doesn't check it interrupts. | justify: the same path as opening, which a scenario checks — done |
| 18 | spec | judgement | both plans, §6 | Core step 5 and tool step 3 are unticked though done. | fix: ticked in the close commit — done |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: `scripts/sanchin claim` needs `--as` from the main checkout. The decompilation
  matched the Spanish game in everything this time; the trace's gain was that
  `ScreenData` already leads to the overworld.

### Delivery

- Corrections: none to the code. Of the review, the user kept as they were the two gaps in the scenarios
  (findings 1 and 2) that the developer proposed to close: what the player hears was already right, and
  checked by ear.
- Repeated questions: none.
- Escaped: none so far; the checks by ear (criterion 7) all passed at the first try.
- Gates: `dotnet format --verify-no-changes`, `dotnet test` with and without `@pending`, `scripts/sanchin check`
  and `git-hook pre-push` in WSL; on Windows, the tool's, the launcher's and the end-to-end suite's format and
  build, and the end-to-end suite (20 passed).
- Friction: the generic review and the project review ran five agents whose findings overlapped (the state
  check, the unreadable memory, `Tolk_Silence`'s result); the stories' index still read "ready" for a story
  in progress, as nothing regenerates its state column.

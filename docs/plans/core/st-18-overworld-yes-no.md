# Plan — The core says the selected answer of the overworld's Yes/No (ST-18)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-18 — Hear the Yes/No of saving and of conversations](../../stories/st-18-overworld-yes-no.md) · **Other plans:** none: the tool gets no new key, and `ISpeech` already speaks and stops

## 1. Current state

- `ListSpeech` already follows criteria 1 to 5 for Rowan's lists, but finds only his
  (`src/AccessiblePlatinum.Core/ListSpeech.cs:33`), and doesn't stop the option when the list closes.
- `GameSpeech` runs the lists after the text boxes (`src/AccessiblePlatinum.Core/GameSpeech.cs:51`). Criterion 6
  needs the silence before them, or it would cut the page that follows.
- `StartMenu` holds the way to the overworld's running task and the layout of a `Menu`
  (`src/AccessiblePlatinum.Core/StartMenu.cs:14`). The Yes/No needs both.

### How the game shows the Yes/No

Read in `pret/pokeplatinum` (commit `79f40c4`: `src/scrcmd.c`, `src/menu.c`, `src/bg_window.c`,
`src/script_manager.c` and their headers):

- Scripts run as the overworld's task, whose data is a `ScriptManager`. Its `ctrlUI` is the Yes/No's `Menu`.
  Only `ShowYesNoMenu` writes it. The nurse and saving both use that command.
- Answering frees the `Menu` and leaves `ctrlUI` pointing at it. It also empties its window: `bgConfig` goes to 0.
  **So the window tells open from closed, not `ctrlUI`.**
- No new address is needed: `AddressTable.ScreenData` leads to the `FieldSystem`, as in ST-17.

| Structure | Field | Offset |
|---|---|---|
| `FieldSystem` | `bgConfig` (pointer) | `0x08` |
| | `task` (pointer); its `env` at `0x0C` and `fieldSys` at `0x18`, as in ST-17 | `0x10` |
| `ScriptManager` | `magic` (4 bytes): `0x3643F` | `0x00` |
| | `ctrlUI` (pointer): a `Menu`, 0 until the script's first Yes/No | `0x24` |
| `Menu` | `choices` (pointer): a `StringList` | `0x00` |
| | `window` (pointer) | `0x04` |
| | `ySize` (1 byte): how many options, here 2 | `0x0A` |
| | `cursorPos` (1 byte): the selected option, from 0 | `0x15` |
| `Window` | `bgConfig` (pointer): the `FieldSystem`'s while open, 0 once closed | `0x00` |

### In the user's ROM

Traced on 2026-12-08, frame by frame, on a hidden BizHawk 2.11.1 with its own save folder, from a copy of the save
state in slot 3. Every offset is as in the decompilation.

- The question's text printer went, and 4 frames later the Yes/No was there, with "SÍ" selected. The question's text
  box stayed on screen throughout, by `TextBoxPlace`'s own check: T will find its page.
- A press and its move are seen in the same frame. Up on Yes, down on No and left moved nothing. Down held for 80
  frames moved once.
- A and B: the window was empty in the frame of the press.
- Answering No opened the start menu again: it can be chosen from 8 frames after the press.
- Answering Yes: the next page started 2 frames after the press.
- Saving over a saved game: the second Yes/No came 59 frames after the first answer, **at the same addresses**. It
  was seen closed in every frame between.
- Once closed, the freed `Menu` is reused while saving: its pointers become numbers outside main RAM.
- The nurse wasn't traced: no save state is beside one, and her script uses the same command.

## 2. Design

### Modules

- `OverworldTask` (new, static) — out of `StartMenu`: the `FieldSystem` and its running task's data, when the task
  points back to it. `StartMenu` uses it.
- `Menus` (new, static) — out of `StartMenu`: the layout of a `Menu`, beside `ListMenus`: options, window, how many,
  and the selected one. `StartMenu` uses the first three, and keeps its own `cursorPos`.
- `OverworldYesNo` (new, static) — `static ListView? Find(IMemory, AddressTable)`. It accepts the `Menu` only if the
  task's data starts with `magic`, its window's `bgConfig` is the `FieldSystem`'s, it has 2 options and the selected
  one is one of them. Null otherwise, or when anything can't be read.
- `ListSpeech` — takes where its list is, a `Func<ListView?>`, in place of the memory and the addresses. What it says
  after each frame and with T doesn't change. New: `void StopIfClosed()`, which calls `Silence()` when the last frame
  had a list and now there is none.

### The order

`GameSpeech` has two `ListSpeech`: Rowan's lists and the overworld's Yes/No.

1. `AfterFrame()`: the Yes/No's `StopIfClosed()` goes with the menus, before the text boxes; its `AfterFrame(pressed)`
   goes after them, beside Rowan's.
2. `Repeat()`: the page, Rowan's list, the Yes/No, the prompt. At most one of the two lists is ever on screen.

Rowan's lists never call `StopIfClosed()`: ST-09 says the next page interrupts them, and this story doesn't change it
(D2).

## 3. Constitution checklist

- atdd: ok — the story's nine scenarios; no unit test
- core-puro: ok — only `IMemory` and `ISpeech`
- adaptadores-finos: n/a — no adapter changes
- lenguaje-del-dominio: ok — it is a "list", whose glossary entry names the overworld's Yes/No too; the layout modules keep the game's names
- fallos-esperados-sin-excepciones: ok — a Yes/No that can't be read is none, as for lists and the start menu; what T says then is ISSUE-02, which gets a line about it; speech that fails shows `SpeechUnavailable`
- god-module: ok — where the Yes/No is and what is said of it are two modules; the task and the `Menu` leave `StartMenu`
- magic-address: ok — no new address; the offsets and `magic` are named in their modules, citing the decompilation and the trace
- literal-speech-text: ok — the answers are the game's text, in the existing `ListOption`

## 4. Risks

- **The answers are in capitals** ("SÍ", "NO"). A voice could spell one. Checked by ear; if one is spelled, it goes
  back to the product owner.
- **Other scripts use the same Yes/No** (day care, link rooms…): they are heard too, as conversations.
  Shops and the PC aren't: they run their own screens, not a script's `ShowYesNoMenu` (review, finding 14). A shop
  question that went through a conversation would be heard; checked by ear if one turns up.
- **A save state loaded with the Yes/No open over another with the same answer selected** says nothing. T says it.
- **ST-21, in progress, also edits `GameSpeech`, `FakeSpeech` and `TextBoxSteps`**: whichever lands second rebases.

## 5. Tests

`tests/features/menus.feature`: the story's nine scenarios. None passes today: each needs an answer to be heard.

### The steps

- `OverworldYesNoGame` (new, beside `StartMenuGame`) writes §1's structures, with the other fields not zero. The page
  before it stays on screen (`KeepPageOnScreenUnderAMenu`).
- Closing: the button goes down and the window's `bgConfig` is 0 in the same frame, with `ctrlUI` and the `Menu`
  whole. With no more text, the task goes 2 frames later. With a page, the page starts 2 frames later and the task
  stays.
- The second Yes/No is written at the same addresses as the first.
- "The player presses … and … is selected" and "… and the selection doesn't move" (`ListSteps`) act on whichever menu
  is on screen. With three of them, the fakes share an interface instead of one more branch.
- "X stops being spoken before Y" (new, beside "X stops being spoken"): a silence came after X and before Y, and Y is
  the next thing said. The existing step asks for X to be the last thing said, so it could never pass in "The page
  after an answer is heard whole", which now uses the new one.

### By ear (criterion 7)

From the launcher, with NVDA. First copy `NDS/SaveRAM` from the launcher's BizHawk folder, and put it back with
BizHawk closed at the end. The save state in slot 3 is now in Pueblo Hojaverde, outdoors, and holds no saved game:
its first save asks once, so the two questions need a second save.

1. Slot 3, X, GUARDAR: the question whole, then "SÍ, 1 de 2". Up: again. Down: "NO, 2 de 2". T: question and answer.
2. A on NO: the answer stops, and the start menu's GUARDAR is heard.
3. GUARDAR and A on SÍ: the pages after it are heard whole, to the end.
4. GUARDAR again: "SÍ, 1 de 2" after each of the two questions.
5. A question, and B with the answer being spoken: it stops.
6. The nurse of a Pokémon Center, Yes and No. No save state is beside one: slots 4 and 6 are on a route, so walk from
   there or ask the player for one.

## 6. Steps

- [x] 1 — The steps and `OverworldYesNoGame`. With `ACCESSIBLE_PLATINUM_RUN_PENDING=1`, ST-18's scenarios are red
  because no answer is heard; the rest is green.
- [x] 2 — `OverworldTask` and `Menus` out of `StartMenu`, and `ListSpeech` with its `Func<ListView?>`: no change in
  what is said.
- [x] 3 — `OverworldYesNo` and its `ListSpeech` in `GameSpeech`, after each frame and in `Repeat()`: criteria 1 to 5
  green.
- [x] 4 — `StopIfClosed()`: all green. `dotnet test` and `dotnet format --verify-no-changes` clean.
- [x] 5 — The glossary's "list", a line in ISSUE-02, and a section in `stack.md` with the checks by ear.
- [x] 6 — On Windows: the launcher built, the end-to-end suite green, and the checks by ear with the user.

## 7. Open questions

## 8. Decisions

The tech lead's, on 2026-12-08. The trace left no choice that changes what the story says the player hears.

- **D1** — The Yes/No is told by its structures (the script's `magic`, the window's `bgConfig`), not by the address of
  the code that waits for it, as in ST-09's D2 and ST-17's D1.
- **D2** — Only the overworld's Yes/No stops its answer when it closes. Rowan's lists stay as ST-09 says.
- **D3** — One `ListSpeech` class for both lists, unlike ST-17's D4: here what is said, and when, is the same.
- **D4** — `StopIfClosed()` looks for the list once more in the frame, instead of splitting `AfterFrame` in two: a few
  small reads, and Rowan's path stays as it is.

## 9. Implementation

- **The fakes share `IMenuGame`** (start menu, Rowan's lists, the Yes/No): `ListSteps` acts on the first on screen,
  and falls back to Rowan's list as before. `ListGame` gained `IsOnScreen` and `IndexOf`, which left the steps.
- **`StartMenuGame` writes the whole `Menu`** (0x18 bytes, it wrote 0x0C): `Menus` reads up to `cursorPos`, at
  0x15, for both menus. The real `Menu` is that long, so nothing in the core changed for it.
- **`MenuView`** holds what `Menus.Read` returns, in a file of its own, as `ListView`; the plan named no type.
- **The steps escape the slash** of "Yes/No" (`Yes\/No`): in a Cucumber expression `/` is an alternative.
- **`OverworldTask.TryReadBgConfig`** reads the `FieldSystem`'s `bgConfig` for the window check, beside the task; and
  `OverworldYesNo.Find` also checks that the `Menu`'s options and window are in main RAM, for the freed `Menu` that
  saving reuses (section 1).
- **ST-17 is legacy** in the adapter, and its plan cites `StartMenu.cs:54` for the state check that was at line 79:
  this story moved the task and the `Menu` out of `StartMenu` (the user's choice, as ST-21 did for ST-20 and ST-24).
- **The fake shows the reused `Menu`** for a frame before the second question, with pointers outside main RAM, as the
  trace saw; not right after the answer, where the whole `Menu` with an empty window guards D1.
- **Step 6:** the launcher built and formatted on Windows. The end-to-end suite passed 19 of 21: the two focus
  scenarios (ISSUE-01's) failed, and failed the same from `main`, so not by this change: Windows doesn't let BizHawk
  take the focus while the run is driven from another program in front. The user checked steps 1 to 6 by ear, all as
  written; the saved game was copied first and put back after.

## 10. Review

Over `9e5c75b...4ce1b7a`, by the generic review and the reviewer, on 2026-12-08. The user decided
finding 14 and left the rest to the developer.

| # | Source | Kind | Where | Finding | Action and outcome |
|---|---|---|---|---|---|
| 1 | generic-standards | judgement | `OverworldYesNoGame.cs`, `ListGame.cs`, `StartMenuGame.cs` | `IndexOf`, `Fill` and the `FieldSystem` and task writers repeat across the fakes. | justify: each fake keeps its own plain numbers on purpose, so a wrong one doesn't hide behind a shared one — done |
| 2 | generic-standards | judgement | `OverworldTask.cs:26` | `TryFind` gives two bare `uint`s, unlike `Menus.Read`. | justify: the `TryX` shape of `RowanScreen.TryRead`; `StartMenu` needs only one of them — done |
| 3 | generic-standards | judgement | `MenuFields.cs` | The name says nothing beyond "fields". | fix: `MenuView`, as `ListView` and `StartMenuView` — done |
| 4 | generic-standards | judgement | `GameSpeech.cs:56` | Only the Yes/No calls `StopIfClosed()`, with no why. | fix: a comment citing D2 — done |
| 5 | generic-standards | judgement | `ListSpeech.cs` | The Yes/No is looked for twice a frame. | justify: D4 — done |
| 6 | generic-standards | judgement | `ListSteps.cs:24` | `MenuOnScreen` falls back to Rowan's list. | justify: his steps after a list has gone acted on it before — done |
| 7 | generic-standards | judgement | `ListSteps.cs:50` | The step for a press past the end acts on any menu on screen. | justify: section 5 asks for it — done |
| 8 | generic-spec | judgement | `.claude/sanchin.yaml`, ST-17's plan | ST-17 made legacy and its citation moved, not in section 9. | fix: recorded in section 9 — done |
| 9 | generic-spec | judgement | `GameSpeech.cs` | No scenario holds `StopIfClosed()` before the text boxes: the page starts 2 frames after the answer. | justify: the trace's 2 frames, which a faithful fake keeps; the order is D4's, and its comment says so — done |
| 10 | generic-spec | judgement | `OverworldYesNoGame.Answer` | With no more text, no scenario holds the cut in the press frame. | justify: 2 frames later can't be heard, as ST-17's finding 1; T after the answer guards the window check — done |
| 11 | generic-spec | judgement | `OverworldYesNoGame.cs` | Between two questions the fake keeps the `Menu` whole; the trace saw it reused. | fix: a frame with the reused `Menu` before the second question — done |
| 12 | generic-standards | judgement | `OverworldYesNo.cs` | No scenario for what `Find` rejects. | justify: told by its structures as ST-17's D1, checked by ear — done |
| 13 | spec | judgement | `OverworldTask.cs:44`, `OverworldYesNo.cs` | `TryReadBgConfig` and the main-RAM checks aren't in section 9. | fix: recorded in section 9 — done |
| 14 | spec | judgement | `OverworldYesNo.cs:31` | A shop's or the PC's Yes/No could be heard, against the story's scope. | justify: they run their own screens; a line in section 4 (the user's choice) — done |
| 15 | standards-core | hard | `menus.feature` | The story's scenarios still carry `@pending`. | contest: delivery §3.2 drops the tag in the close commit — done |
| 16 | standards-core | judgement | `docs/glossary/list.md` | "Yes/No" and "answer" have no entry. | fix: the list's entry says a Yes/No's two options are its answers — done |
| 17 | standards-core | judgement | `OverworldYesNo.cs:18` | The `Window` offset doesn't cite its layout. | fix: cites `include/bg_window.h` — done |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the cross-check found that "The page after an answer is heard whole" used a step that could never pass
  there; its wording changed, not its meaning.
- Gates: `scripts/sanchin check`.
- Friction: the story calls slot 3 the player's house; the player has saved over it since. `scripts/sanchin claim`
  still needs `--as` from the main checkout (as in ST-17).

### Delivery

- Corrections: none of the plan's design. The user asked, by ear, about the shop's Yes/No: out of scope, as the story
  says.
- Repeated questions: the by-ear check was asked twice: the first question showed no steps, only the chat did.
- Escaped: the review found the fake kept the freed `Menu` whole between questions, unlike the trace (finding 11).
- Gates: `dotnet test` with and without `ACCESSIBLE_PLATINUM_RUN_PENDING`, `dotnet format`, `scripts/sanchin check`,
  the pre-push hook; on Windows the launcher's build and format and the end-to-end suite.
- Friction: "Yes/No" in a step is a Cucumber alternative, and its unbound steps showed as skipped, not failed. An
  implemented plan's stale citation needs its story in `legacy` before it can be edited. The end-to-end focus
  scenarios fail when the run isn't in front.

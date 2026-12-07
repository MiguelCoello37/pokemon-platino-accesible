# Plan — The core knows when the game waits for the Poké Ball, says the key and asks for the touch (ST-10)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-10 — Open Rowan's Poké Ball with a key](../../stories/st-10-touch-key.md) · **Other plans:** [tool](../tool/st-10-touch-key.md)

Build it once ST-09 is merged: it uses `GameSpeech`, `ScreenData`, `LittleEndian`,
`MainRam.TryReadPointer` and `ListGame`, which ST-09 adds.

## 1. Current state

- The tool asks the core for one thing, `RepeatPage`
  (`src/AccessiblePlatinum.Core/GameSession.cs:37`). Nothing reads where Rowan's screen
  is, and nothing can touch the screen.
- A page interrupts only after a new press of A or B with nothing being written
  (`src/AccessiblePlatinum.Core/TextBoxSpeech.cs:44`). Here that isn't enough: the game
  asks again after **any** button, and after a touch there is no button at all.

### How the game waits

Read in `pret/pokeplatinum` (commit `79f40c4`:
`src/applications/rowan_intro/rowan_intro_app.c`, `include/system.h`, `include/constants/heap.h`):

- `RowanIntro.state` is `RI_STATE_PKBL_WAIT_INPUT` while it waits. A new touch at 16
  pixels or less from (128, 100) opens the ball; otherwise, any pressed button
  shows the page that asks for the touch, and then it waits again.
- The wait begins once the page's text printer has ended, with no press of A. The
  text box stays on screen until the touch, which clears it.

| `RowanIntro` | Offset | Value |
|---|---|---|
| `heapID` (4 bytes) | `0x00` | 82 (`HEAP_ID_ROWAN_INTRO`) |
| `state` (4 bytes) | `0x0C` | **48** while it waits, in the Spanish Platinum |

In the decompilation that state is number 47. The Spanish game has one more state
before it, so the number belongs to the ROM version.

### In the user's ROM

Traced on 2026-12-07, frame by frame, on a hidden BizHawk 2.11.1, from the boot until
the player's character is in the bedroom (25,000 frames), reading §2's check in every
frame:

- The check was true in the seven waits and nowhere else. No other screen had 82
  or 48 in those places.
- Up, Start, X, L, Select and A each made the game ask again. The wait ended in the
  same frame the button was seen, and the page started 3 frames later. It lasted
  about 200 frames and the next wait began with no press.
- The text box's cells were on screen (27 of 27) during every wait, and gone in the
  frame that took the touch.
- The game looks at its input every 2 frames.

## 2. Design

### The contract with the tool

- `Shortcut` (new, public enum): `RepeatPage`, `TouchScreen`.
- `GameSession.Press(Shortcut shortcut, bool held)` replaces `RepeatPage()`. `held` is
  true when the key was already down: then nothing happens, for either shortcut.
  It can be called at any moment between two frames, also with the game paused.
- `ITouchScreen` (new, public): `void Touch(byte x, byte y)` touches that point of the
  bottom screen once, as soon as the game runs. `GameSession.Start` gets one, after
  the speech.

### Modules

- `AddressTable` gets `PokeBallWait`: the number of the state in which Rowan's screen
  waits for the touch; 48 in the Spanish Platinum, citing §1.
- `RowanBall` (new, static) — where Rowan's screen says it waits, and where the ball is.
  `IsWaiting(IMemory, AddressTable)` follows `ScreenData` and is true when `heapID` is 82
  and `state` is `PokeBallWait`; memory that can't be read is "not waiting".
  `X` and `Y` are 128 and 100.
- `TouchSpeech` (new) — the prompt and the key, with whether the last frame waited:
  - `AfterFrame(bool waiting)`: says the prompt, without interrupting, when the wait
    begins.
  - `Repeat()`: the prompt, without interrupting, if the game waits now.
  - `Touch()`: if the game waits now, one touch on the ball, and nothing is said. If
    not, says `NothingToTouch`, interrupting.
- `TextBoxSpeech.GoOn()` (new): the next page interrupts. It sets what a press of A
  with nothing being written already sets.
- `GameSpeech.AfterFrame()`: first reads `RowanBall.IsWaiting`; if a wait has just ended,
  calls `GoOn()`. Then the text boxes, the list and the prompt. `Repeat()`: the page,
  the option, the prompt. `Touch()` passes to `TouchSpeech`.
- `GameSession.Press` returns at once when `held` or when the version isn't supported.
- `MessageId.PromptTouchBall`: "Pulsa {0} para tocar la Poké Ball", "Press {0} to touch
  the Poké Ball". `MessageId.NothingToTouch`: "Nada que tocar", "Nothing to touch". The
  letter is a constant beside `Shortcut`, which the tool also uses to bind the key.

As in ST-09, speech that fails changes `WindowText` to `SpeechUnavailable`.

## 3. Constitution checklist

- atdd: ok — the story's scenarios, plus one written first (§5)
- core-puro: ok — the touch leaves through `ITouchScreen`
- adaptadores-finos: ok — when to touch, where, and what a held key does are here
- lenguaje-del-dominio: ok — "prompt" and "message" as in the glossary; "touch screen", "shortcut" and "touch" added to it (review 1)
- fallos-esperados-sin-excepciones: ok — memory that can't be read makes C say so (review 2)
- god-module: ok — where Rowan waits, and what is said and touched, are two modules
- magic-address: ok — the state's number is in the address table; offsets, heap and point are named and cited
- literal-speech-text: ok — a message id and a prompt id

## 4. Risks

- **The state's number differs between ROM versions** (47 and 48): another version
  must trace its own.
- **NVDA cuts its speech at every key**, so the touch key also cuts the page or the
  prompt. Harmless: the game goes on.
- **A save state loaded from one wait into another** doesn't say the prompt again. T
  says it.

## 5. Tests

`tests/features/touch-screen.feature`: the story's eleven scenarios. One more, written
in step 1 and added to the story's delta, because A alone would pass with ST-07's rule:

```gherkin
  # ST-10: AC 3
  # Core plan section 1: the game asks again after any button.
  @pending
  Scenario: A button that isn't A or B also makes the game ask again
    Given the game waits for a touch on the Poké Ball after the page "Abre la bola"
    When the player presses up and the game starts the page "Toca la bola"
    Then "Toca la bola" interrupts "Pulsa C para tocar la Poké Ball"
```

- `TouchGame` (new, beside `ListGame`) writes Rowan's structure with 82 and 48 as plain
  numbers and the rest not zero. Outside the wait the state is 47, 49 or 50, as in the
  game.
- "The game starts waiting" ends the text printer, leaves the page on screen
  (`KeepPageOnScreenUnderAMenu`), with no press of A, and then changes the state.
- A button, or the touch, ends the wait one frame before the page starts.
- `FakeTouchScreen` (new) records the touches. "The Poké Ball has been touched" checks
  the point too: 16 pixels or less from (128, 100).
- Holding: one `Press` with `held` false, then one with `held` true in each frame, also
  after the wait has ended.
- The T step calls `Press(Shortcut.RepeatPage, held: false)`; ST-08's scenarios don't
  change.

By ear: in the [tool's plan](../tool/st-10-touch-key.md).

## 6. Steps

- [x] 1 — The scenario of §5 and its line in the story's delta; the steps, `TouchGame`
  and `FakeTouchScreen`; `Shortcut`, `ITouchScreen` and `Press`, with `TouchScreen` doing
  nothing yet. The touch scenarios are red because the prompt, the message or the
  touch is missing; the rest is green.
- [x] 2 — `PokeBallWait`, `RowanBall`, and the prompt: when the wait begins, and with T.
- [x] 3 — `GoOn()` when the wait ends.
- [x] 4 — `Touch()` and "Nada que tocar": all green. `dotnet test` and
  `dotnet format --verify-no-changes` clean.
- [x] 5 — The tool's plan.

## 7. Open questions

## 8. Decisions

The key, C, is the user's (tool plan, D1). These are the tech lead's, on 2026-12-07.

- **D1** — Rowan's screen is told by its heap and its state together, not by the
  address of its code: one address less per ROM version, as in ST-09's D2. Without
  a list there are no pointers to check against each other.
- **D2** — The end of the wait is what makes the next page interrupt, not the button:
  it covers any button, the key and the mouse.
- **D3** — T and the touch key look at the game when pressed, not at the last frame.
  Until the game takes the touch it is still waiting, so with the game paused T still
  says the prompt after the key.
- **D4** — A held key is the core's rule now, for both shortcuts. In ST-08 it was the
  tool's, checked only by ear.

## 9. Implementation

- `GameSession.Press` replaces `Repeat()`, the method's real name; §1 called it `RepeatPage`.
- An unknown `Shortcut` throws `ArgumentOutOfRangeException`: a programmer's error, not an expected failure.
- §2's `TouchSpeech` is `PokeBallWait` (review 8). `GameSpeech` asks it first whether the wait has just
  ended (`Ended()`, review 7), calls `GoOn()`, and lets it say the prompt last, as §2 orders.
- Contract (review 13, the user's choice): the tool chooses the keys, and `GameSession.Start(memory, speech,
  touchScreen, touchKey, displayLanguage)` gets the touch key's name, which the prompt says. The core keeps no
  letters.
- Memory that can't be read (review 2): `RowanBall.Read` tells waiting, not waiting and unknown. C says
  `MemoryUnreadable` when unknown; after a frame, unknown counts as no wait. One more scenario, "C says the
  memory can't be read", and its line in the story's delta. The lists: ISSUE-02.
- `RowanScreen` (review 6) reads the running screen's structure with `RowanIntro`'s layout for `RowanLists` and
  `RowanBall`; `MainRam.PointerSize` is shared for it. The heap is `AddressTable.RowanHeap` (review 5), and §2's
  `PokeBallWait` entry is `PokeBallWaitState`.
- The prompt is a `PromptId` in `Prompts` (review 11), not a `MessageId`; `Translations` holds the lookup both
  tables share, and `PromptsTests` checks every prompt as `MessagesTests` checks every message.
- Tests: `GameFrames` (review 14) holds the buttons and the frames, and raises `ButtonGoesDown` in the frame a
  button goes down. `TouchGame` listens to it and ends the wait in that frame, as the trace showed, so the
  existing step "the player presses A and the game starts the page" ends the wait too. `GameFrames` leaves the
  running screen's data at 0 until a fake's screen runs, so it reads as "no screen", as in the game.

## 10. Review

Generic review (`mattpocock-skills:code-review`), then the project review (`sanchin:reviewer`), over `5e0e53e...b79dbc3`. The user decided each finding on 2026-12-07.

| # | Source | Kind | Where | Finding | Action and outcome |
|---|---|---|---|---|---|
| 1 | generic-standards, standards-core, standards-tool | hard | `ITouchScreen.cs`, `Shortcut.cs`, `TouchSteps.cs`, `touch-screen.feature` | "Screen" means what the game runs (`screen.md`, "not the DS's two displays"), but it names the DS's bottom display here; "shortcut" and "touch" are new terms with no glossary entry. | fix: glossary entries *touch screen*, *shortcut* and *touch*; `screen.md` points to *touch screen*; the step says "the touch screen hasn't been touched" — done |
| 2 | standards-core | hard | `RowanBall.cs`, `PokeBallWait.cs` | Memory that can't be read made C say "Nada que tocar", not "No puedo leer la memoria del juego" (fallos-esperados-sin-excepciones). `RowanLists.cs` reads the same way. | fix: `RowanBall.Read` tells waiting, not waiting and unknown; C says the memory message; scenario "C says the memory can't be read", red then green; [ISSUE-02](../../issues/issue-02-lists-unreadable-memory.md) for the lists — done |
| 3 | spec | judgement | `PokeBallWait.cs` | While the game asks again (state 49, about 200 frames), C says "Nada que tocar" over the page that asks for the touch; nothing covered it. | justify: criterion 5, the user's choice; a check by ear in `stack.md`, check 3 — done |
| 4 | spec | judgement | `GameSession.cs`, `stack.md` | D4 makes a held T the core's rule, but no scenario holds T, and the ST-10 checks by ear don't repeat "T held down". | justify: the user doesn't want a scenario or a check for it — done |
| 5 | generic-standards | judgement | `RowanBall.cs` | Heap 82 was outside the address table; another ROM version may number it otherwise. | fix: `AddressTable.RowanHeap` — done |
| 6 | generic-standards | judgement | `RowanBall.cs`, `RowanLists.cs` | Both read the running screen's structure through `ScreenData` and split `RowanIntro`'s layout between them. | fix: `RowanScreen` reads the structure and holds its layout; both use it — done |
| 7 | generic-standards | judgement | `GameSpeech.cs` | `GameSpeech` asked the touch module for `Waited` and `IsWaiting` to decide when the wait ended. | fix: `PokeBallWait.Ended()` says it — done |
| 8 | generic-standards | judgement | `PokeBallWait.cs` | A class named "speech" also touched the screen. | fix: `TouchSpeech` is `PokeBallWait` now — done |
| 9 | generic-standards, generic-spec | judgement | `MessageId.cs` | `NothingToTouch` has no doc comment. | justify: comments say why, not what; the name is enough (the user) — done |
| 10 | generic-standards, generic-spec | judgement | `GameSpeech.cs` | `GoOn()` stays set if no page follows the wait's end (a save state loaded). | justify: D2, as a press of A already does — done |
| 11 | standards-core | judgement | `MessageId.cs` | A prompt was kept among the messages, whose glossary entry says to avoid "message". | fix: `PromptId` and `Prompts`, with `Translations` shared by both tables and `PromptsTests`; noted in `prompt.md` — done |
| 12 | standards-core | judgement | `AddressTable.cs` | The wait's state is a number, not a place; the glossary's address table is "where things live". | fix: the glossary entry and the table's summary cover a version's numbers too — done |
| 13 | standards-core | judgement | `Shortcut.cs` | The letters were chosen for BizHawk's sake, an adapter's matter, in the core. | fix: the tool chooses the keys and gives the touch key's name to `GameSession.Start` — done |
| 14 | standards-core | judgement | `TextBoxGame.cs` | The text boxes' fake was also the buttons' and frames' driver for the lists and the touch. | fix: `GameFrames` holds the buttons and the frames; the three fakes write their memory in it — done |
| 15 | spec | judgement | `TouchGame.cs` | Said it makes no frames of its own, but `StartWaiting` runs one. | fix: the sentence is gone — done |
| 16 | spec | judgement | `PokeBallWait.cs`, `GameSpeech.cs` | Speech failing for the prompt or "Nada que tocar" changes the window's text, with no scenario. | justify: the path the pages' scenarios cover, as in ST-09 — done |
| 17 | generic-standards | judgement | `Shortcut.cs`, `ShortcutKeys.cs`, `GameSession.cs` | A new shortcut touches several places; `held` is a bare flag. | justify: two shortcuts; configurable keys are a story the user asked for — done |
| 18 | generic-spec | judgement | `.claude/sanchin.yaml` | ST-08 is legacy, and its criteria still in force have no new story yet. | the product owner writes it (the user's request) — open |
| 19 | gate (sanchin check) | hard | `docs/plans/core/st-09-list-options.md` | Joining the readers (review 6) left ST-09's frozen plan citing a line of `RowanLists.cs` that no longer exists. | the user listed ST-09 as legacy, as ST-08, with a new story for its criteria still in force — the product owner writes it; open |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the story's key was first P, already BizHawk's "Quick Load"; nobody had checked
  it while refining; ST-08 had checked T. The story's scenario for another button
  used only A, which ST-07's rule already covered.
- Gates: `scripts/sanchin check`.
- Friction: the decompilation's state number was off by one for the Spanish game; the
  trace showed it. The key was checked last, after the traces, and it was the one
  finding that sent the story back.

### Delivery

- Corrections: in the review the user chose another option than the recommended one in seven
  findings: joining Rowan's readers (6), the heap in the address table (5), renaming
  `TouchSpeech` (8), prompts apart from messages (11), the tool choosing the keys (13), the
  tests' buttons and frames apart (14), and no scenario or check for a held T (4). On 9 the user
  said comments say why, not what. On ST-08's legacy listing the user also asked for a new story
  with its criteria still in force.
- Repeated questions: a frozen plan citing a line this story changed came up twice: ST-08's
  (`RepeatKey.cs`, deleted) and ST-09's (`RowanLists.cs`, reshaped by review 6). Both answered
  the same way: legacy, and a new story for the product owner.
- Escaped: the plan deleted `RepeatKey.cs` without seeing that ST-08's frozen plan cites it by line.
  Its checklist took memory that can't be read for "nothing to touch" (review 2), and it added no
  glossary entry for touch screen, shortcut or touch (review 1).
- Gates: `dotnet format` on Windows (the order of a `using` alias); `scripts/sanchin check` twice
  (the frozen plans); the pre-push gates; the end-to-end suite, 12 of 12; the checks by ear, 8 of 8.
- Friction: Windows' git doesn't see the WSL worktree, so every git command went through a script.
  The first legacy listing was blocked until the user chose it. `System.Windows.Forms.Shortcut`
  clashed with the core's `Shortcut`.

# Plan — The core says the page on screen again (ST-08)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-08 — Repeat what was just said with one key](../../stories/st-08-repeat-speech.md) · **Other plans:** [tool](../tool/st-08-repeat-speech.md)

## 1. Current state

- `TextBoxSpeech.SayIfNewPage` decodes a page, says it and forgets its text
  (`src/AccessiblePlatinum.Core/TextBoxSpeech.cs:72`).
- A slot with no text printer is only forgotten
  (`src/AccessiblePlatinum.Core/TextBoxSpeech.cs:53`): the core can't tell a text
  box that closed from one that stays on screen.
- `GameSession` has one entry per frame and none for a request of the player
  (`src/AccessiblePlatinum.Core/GameSession.cs:34`).

### The page outlives its text printer

Read in `pret/pokeplatinum` (commit `79f40c4`: `src/render_text.c`, `src/text.c`,
`src/bg_window.c`, `src/render_window.c`, `include/bg_window.h`,
`include/render_text.h`, `src/applications/rowan_intro/rowan_intro_app.c`):

- Nearly every message of Rowan's speech ends in a "wait, clear". When the player
  presses A there, the game clears its copy of the text but never sends it to the
  screen, and the printer ends in the next step. **The last page stays on screen**,
  under a list of options too, with no text printer left.
- In the overworld many messages end with no stop: same result.
- The printer points to its *window*: where the text box is. Rowan's speech wipes
  that window when the printer ends, so it has to be read before.
- The cells of the text box are in the *tilemap* of its background layer: each
  cell holds the tile number, in sequence from the window's first tile, plus the
  palette. Closing a text box fills them with 0 (`Window_EraseMessageBox`,
  `Bg_ClearTilemap`); leaving for another screen frees the tilemap and sets its
  pointer to 0 (`Bg_FreeTilemapBuffer`).

| Structure | Field | Offset |
|---|---|---|
| `TextPrinter` | window (pointer) | `0x04` |
| `Window` | `bgConfig` (pointer) | `0x00` |
| | `bgLayer`, 0 to 7 (1 byte) | `0x04` |
| | `tilemapLeft`, `tilemapTop`, `width`, `height`, `palette` (1 byte each) | `0x05` to `0x09` |
| | `baseTile` (2 bytes, the low 15 bits) | `0x0A` |
| `BgConfig` | the 8 layers, `0x2C` bytes each | `0x08` |
| layer | tilemap (pointer; 0 when freed) | `0x00` |
| | type (1 byte; 0 is a plain layer) | `0x14` |
| tilemap | a cell: 2 bytes, `tile + (palette << 12)`, at `2 * (32 * top + left)` | — |

### In the user's ROM

Traced on 2026-12-07 frame by frame, with a Lua script on BizHawk 2.11.1 and the
Spanish Platinum, from the boot to Rowan's Poké Ball, with screenshots. The check
was "the first row's cells hold the expected tiles":

- It held in every frame with a text printer, from the first one.
- After the last page before the list, it held with no printer, and the screenshot
  shows the text still there.
- It failed, with no cell matching, 3 frames after the first message ended (the
  text box closes and Rowan fades) and when the first option of the list was chosen.
- Rowan's text box: layer 0, left 2, top 19, 27 by 4, palette 6, first tile `0x36D`.

Not traced: the keyboard for the name, because the script couldn't touch the
screen. The code frees the tilemap there; the check by ear covers it.

## 2. Design

### The contract with the tool

```csharp
public sealed class GameSession
{
    /// Says the page on screen again, interrupting. With none, says nothing.
    public void RepeatPage();   // new
}
```

It can be called at any moment between two `AfterFrame` calls, also with the game
paused. With an unsupported version it does nothing. If the page can't be spoken,
`WindowText` changes to `SpeechUnavailable`, as in `AfterFrame`.

### Modules

- `TextPrinterView` gets `WindowAddress`, read by `TextPrinters` at `0x04`.
- `TextBoxPlace` (new) — the game's layout of a text box on its layer: offsets
  named and citing the decompilation.
  - `static TextBoxPlace? Read(IMemory, uint windowAddress)` keeps the layer's
    address, the first cell's offset, the first tile with its palette and the
    width. Null when a pointer is outside main RAM, the layer is over 7, or the
    row doesn't fit in the 32 by 32 cells.
  - `bool IsOnScreen(IMemory)` reads the layer's tilemap pointer and type, then
    the first row in one block. True only for a plain layer whose row holds the
    expected cells. Memory that can't be read is "not on screen".
- `PageOnScreen` (new) — the page T would repeat: its text, slot and place.
  - `Started(slot, text, place)` replaces the page before.
  - `PrinterGone(slot, memory)`, called in each frame in which that slot is free,
    forgets the page unless its place is still on screen. Once forgotten it
    doesn't come back.
  - `Text`, null when there is none.
- `TextBoxSpeech` calls both, and gets `RepeatPage()`: with a text, it returns
  `Speak(text, interrupt: true)`. It doesn't touch `_wentOn`, so going on
  interrupts the repetition as it does the page.

### Which page is on screen

In `SayIfNewPage`, for a new page:

1. A page that starts at the text's end isn't a page: it is what follows the last
   stop. The page before stays as the one on screen.
2. Any other page replaces it. One with nothing to say (only a symbol) leaves
   nothing to repeat: the player heard nothing the first time either.

While its slot has a text printer, the page is on screen without checking the
place. `Started` gets the text that was said, so T repeats the same words,
without a kept line.

## 3. Constitution checklist

- atdd: ok — the story's nine scenarios, plus four for D1 to D4 written first (§5)
- core-puro: ok — a key is a call to `RepeatPage`; the core knows no keyboard
- adaptadores-finos: n/a — in the tool's plan
- lenguaje-del-dominio: ok — "page" and "text box" are in the glossary; "window" and "tilemap" stay inside `TextBoxPlace`
- fallos-esperados-sin-excepciones: ok — an unreadable place means no text box; speech that fails shows `SpeechUnavailable`
- god-module: ok — the layout is in `TextBoxPlace`, what is on screen in `PageOnScreen`; `TextBoxSpeech` still decides only what is said and when
- magic-address: ok — no new address: everything hangs from the text printer; offsets named, with their source
- literal-speech-text: ok — only the game's text and an existing message

## 4. Risks

- **A box drawn again in the same place with text written at once** (no printer),
  without closing first: T would repeat the page before. Not seen in the trace;
  battles may do it, and they are out of scope.
- **The screen fading to black** with the text box still drawn: T still repeats
  for those few frames. Accepted.
- **A text box erased a few frames after its printer ends**: the trace saw the
  cells for up to 3 frames after the first message ended. T pressed in those
  20 ms repeats the page that just closed. Accepted (review, finding 8).
- **A new screen drawing a box in the same place between two frames**: if the
  tilemap is freed and the box drawn again before the tool looks, the old page
  comes back. Never in one frame in the trace; accepted (review, finding 7).
- **A save state loaded while the game waits for A**: no page starts, so T repeats
  the page heard before loading, or nothing. A text box already on screen when
  the tool starts is out of ST-07's scope too.
- **Cost:** with no printer and a page on screen, three small reads more per frame.

## 5. Tests

- `tests/features/text-boxes.feature`: the story's nine scenarios.
- New in the same file, `@pending`, written in step 1 and added to the story's
  scenario delta:

```gherkin
  # ST-08: core plan D1
  Scenario: T repeats a question while its options are on screen
    Given the game waits for A after the page "Hoy hace sol"
    And the player presses A and the page stays on screen with a list of options
    When the player presses T
    Then the player has heard "Hoy hace sol" 2 times

  # ST-08: core plan D2
  Scenario: T says nothing once the game has gone to another screen
    Given the game waits for A after the page "Hoy hace sol"
    And the player presses A and the page stays on screen with a list of options
    And the player presses T
    And the player has heard "Hoy hace sol" 2 times
    When the game goes to another screen
    And the player presses T
    Then the player has heard "Hoy hace sol" 2 times

  # ST-08: core plan D3
  Scenario: T says nothing on a page with only a symbol
    Given the game waits for A after the page "Hoy hace sol"
    And the player presses T
    And the player has heard "Hoy hace sol" 2 times
    When the game starts a page with only a symbol that speech can't say
    And the player presses T
    Then the player has heard "Hoy hace sol" 2 times

  # ST-08: core plan D4
  Scenario: T doesn't bring back a page when an empty text box opens
    Given the game waits for A after the page "Hoy hace sol"
    And the player presses T
    And the player has heard "Hoy hace sol" 2 times
    When the player presses A and the text box closes
    And an empty text box opens
    And the player presses T
    Then the player has heard "Hoy hace sol" 2 times
```

- `TextBoxGame` writes the window, the layer and the tilemap too, with plain
  numbers as for the rest:
  - `CloseTextBox` ends the printer and fills the cells with 0.
  - Staying on screen with options: one frame with the pointer at the text's end
    and the state writing, then the slot is free, the window is wiped and the
    cells stay.
  - Going to another screen sets the tilemap pointer to 0 and leaves the old
    cells where they were, as freed memory does.
  - An empty text box writes the cells and no printer.
- Steps used both as `Given` and `When` get both attributes. Pressing T calls
  `RepeatPage` with no frame in between. "The repetition of X interrupts what was
  being spoken" looks at the last thing said: its text is X and it interrupted.
- No unit tests: the scenarios reach every rule.

## 6. Steps

- [x] 1 — The four scenarios of §5 and their lines in the story's delta; the steps,
  `TextBoxGame`'s new parts, and an empty `RepeatPage`. With
  `ACCESSIBLE_PLATINUM_RUN_PENDING=1` the thirteen are red because the repetition
  isn't heard.
- [x] 2 — `PageOnScreen` and `RepeatPage`, forgetting the page whenever its slot is
  free: all green but D1 and D2.
- [x] 3 — `WindowAddress` and `TextBoxPlace`, and the page kept while its place is
  on screen: all green. `dotnet test` and `dotnet format --verify-no-changes` clean.
- [x] 4 — The tool's plan.

## 7. Open questions

## 8. Decisions

The user was told D1 and D2 in plain words on 2026-12-07, raised no objection and
asked for the trace. The rest is the tech lead's.

- **D1** — The page is on screen while its text box is, not while its text printer
  is. Criterion 1 asks for "a text box on screen", and the game leaves the
  question there under its options. Using the printer alone would silence T
  exactly when the player chooses.
- **D2** — A text box is on screen when the first row of its cells is in the
  tilemap. It covers both ways of closing, erasing it and leaving the screen,
  and needs no new address.
- **D3** — A page with only a symbol leaves nothing to repeat: "the same words the
  player heard the first time" were none.
- **D4** — It is checked in every frame and not only when T is pressed, so a later
  text box in the same place doesn't bring an old page back.

## 9. Implementation

Done as designed, on 2026-12-07. Deviations, none of them changing the design:

- **Trace comments:** the validator accepts only `# ST-08: AC n`, so the four
  scenarios of §5 trace the criterion they serve (D1 and D3 → AC 1, D2 and
  D4 → AC 2) and carry `# Core plan Dn.` on the next line.
- **`MainRam`** (new): main RAM's bounds, taken out of `TextPrinters` so that
  `TextBoxPlace` checks its pointers against the same ones.
- **`TextBoxPlace.Read`** also returns null for a width of 0: a row with no cells
  can't be told on screen.
- **A window that can't be read** leaves the page with no place: it is still said,
  and forgotten in the first frame without its printer.
- **The fake's text box** is on layer 3, not Rowan's 0, and the layer's other bytes
  aren't zero (review, finding 2).
- **Two scenarios more** after the review, both `@pending` and in the delta:
  T between going on and the next page (finding 3), and a repetition that can't
  be spoken (finding 1). Each was checked red against a mutation: the repetition
  clearing going on, and the failure ignored; a wrong layer size and a wrong type
  offset turn D1 and D2 red.
- The step "with a list of options" says "under a menu", the glossary's term
  (finding 4).

## 10. Review

Generic review (standards and spec), then the project's (core, tool, spec), on
2026-12-07. Findings on the tool's code are in the
[tool plan](../tool/st-08-repeat-speech.md#10-review).

| # | Source | Kind | Where | Finding | Action and outcome |
|---|---|---|---|---|---|
| 1 | standards-core | hard | `GameSession.cs:37` | A repetition that can't be spoken shows `SpeechUnavailable`, with no scenario (atdd). | fix: a scenario — done |
| 2 | generic-spec | judgement | `TextBoxGame.cs` | The fake uses layer 0 and an all-zero layer: a wrong layer size or type offset passes every scenario. | fix: another layer, non-zero bytes beside the type — done |
| 3 | spec | judgement | `text-boxes.feature:167` | "Going on interrupts the repetition" can't catch a `RepeatPage` that clears `_wentOn`: A comes after T. | fix: a scenario with T between A and the next page — done |
| 4 | standards-core | judgement | `text-boxes.feature:188`, `TextBoxSteps.cs` | "a list of options" where the glossary says "menu". | fix: the step says menu — done |
| 5 | generic-standards | judgement | `TextBoxSpeech.cs:95` | `text.Length == 0` tested twice in a row. | fix — done |
| 6 | spec | judgement | `MainRam.cs`, `TextBoxPlace.cs`, `TextPrinters.cs:74` | Deviations not recorded: `MainRam`; a width of 0 is no place; an unreadable window still says the page, with no place. | recorded in §9 |
| 7 | generic-spec | judgement | §4 | A tilemap freed and a box drawn in the same place between two frames brings the old page back. | justified in §4 |
| 8 | spec | judgement | §4, §1 | The trace saw the cells for up to 3 frames after the first text box closed: T could repeat it then. | justified in §4 |
| 9 | standards-core | judgement | `TextBoxSpeech.cs` | God module: it says pages, repeats them, and knows the buttons' layout. | justify: the layouts are read in `TextPrinters` and `TextBoxPlace`; the buttons predate ST-08 |
| 10 | generic-standards | judgement | `TextBoxPlace.cs` | Its little-endian reads duplicate `TextPrinters`'. | justify: two one-line helpers; shared when a third reader comes |
| 11 | generic-standards | judgement | `TextPrinters.cs:80` | `waiting` and `window` travel together; `WindowAddress` 0 means unreadable. | justify: `TextBoxPlace.Read` refuses 0 as outside main RAM |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none. The user asked for story 78, which doesn't exist; it
  was ST-08.
- Escaped: the story's scenarios only close the text box right after A; none had
  the page on screen with no text printer, the usual case before a list.
- Gates: `scripts/sanchin check`.
- Friction: the trace script took three runs on the user's desktop, about ten
  minutes instead of a few: a wrong path opened BizHawk without a game until its
  time limit, and another cut the second run short. It couldn't touch the screen.

### Delivery

- Corrections: none recorded.
- Repeated questions: none recorded.
- Escaped: the review found two scenarios that couldn't fail for a wrong
  implementation — "Going on interrupts the repetition" (A came after T) and a
  fake whose all-zero layer 0 hid a wrong layer size or type offset — and a
  repetition that can't be spoken had no scenario (review, findings 1 to 3).
- Gates: `scripts/sanchin check`, `dotnet format --verify-no-changes` and
  `dotnet test`; the end-to-end suite and the checks by ear on Windows.
- Friction: the validator accepts only `# ST-08: AC n` as a trace, so the plan's
  D1 to D4 scenarios needed a second comment line. The end-to-end suite failed
  twice on "The game has the focus once it is ready" while the user worked in
  other windows: it needs the computer to itself. The close was done in a second
  session, after a rebase onto ST-09's planning commits.

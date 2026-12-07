# Plan — The tool gives the core every frame (ST-07)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-07 — Hear Professor Rowan's speech as it appears](../../stories/st-07-rowan-speech.md) · **Other plans:** [core](../core/st-07-rowan-speech.md), which holds the contract

## 1. Current state

- The tool calls the core only in `Restart()`
  (`src/AccessiblePlatinum.Tool/AccessiblePlatinumTool.cs:48`) and shows the text
  it returns.
- `BizHawkMemory.TryReadByte` looks for the bus in the domain list on every
  byte (`src/AccessiblePlatinum.Tool/BizHawkMemory.cs:22`).
- BizHawk 2.11.1 calls a tool's `UpdateAfter()` after each frame, after a rewind
  and after loading a state, and `FastUpdateAfter()` instead while it runs in
  turbo (`MainForm.cs`, `ToolFormBase.cs`).
- `IMemoryApi.ReadByteRange` reads a block in one call; past the domain's end it
  returns zeros and logs a warning (`MemoryApi.cs`).

## 2. Design

- `BizHawkMemory.TryReadBytes` — the same domain check and the same `catch` as
  `TryReadByte`, once per block, and `ReadByteRange` on the ARM9 bus.
- `AccessiblePlatinumTool.Restart()` creates the session with `GameSession.Start`
  and shows its `WindowText`.
- `UpdateAfter()` and `FastUpdateAfter()` both call the session's `AfterFrame()`,
  then copy `WindowText` to the text box only if it changed, so the screen reader
  has nothing new to read.

## 3. Constitution checklist

- atdd: ok — the behaviour's scenarios are on the core; here it is checked by ear (criterion 7)
- core-puro: n/a — in the core's plan
- adaptadores-finos: ok — it passes frames and blocks of memory, and decides nothing
- lenguaje-del-dominio: ok — no new names besides the contract's
- fallos-esperados-sin-excepciones: ok — a block that can't be read is `false`, as a byte is
- god-module: ok — the window still only wires
- magic-address: n/a — no address here
- literal-speech-text: n/a — says nothing of its own

## 4. Risks

- **[ISSUE-01](../../issues/issue-01-game-keyboard-focus.md)** (resolved) touched
  `AccessiblePlatinumTool` too: start from its result.
- **An exception in `AfterFrame`** would come back 60 times a second as a BizHawk
  window. The core validates every pointer before following it, and the by-ear
  check starts from the boot, when the memory isn't ready.
- **Turbo** speaks pages faster than they can be heard. Accepted.

## 5. Tests

By ear, with the user, from the launcher (criterion 7):

1. NVDA: a new game, from Rowan's first page to the first list of options, going
   on with A when each page has been heard. Every page is heard, once.
2. Going on with A while a page is being spoken: the next one interrupts it.
3. Hurrying with the X key: NVDA cuts the page (core plan, D1). With a gamepad, or
   with NVDA closed (SAPI), it isn't cut.
4. The game runs as smoothly as before.

The end-to-end suite gets no scenario: it can't press buttons, and the game's
text can't be in the repository. Its "ready" scenario still has to pass. If a
page is missing by ear, start BizHawk with `ACCESSIBLE_PLATINUM_SPEECH_FILE` set
to see what was said.

## 6. Steps

- [x] 1 — `TryReadBytes`, the session and the two frame callbacks. Build the tool,
  and run `dotnet format` on Windows.
- [x] 2 — The end-to-end suite green; build the launcher.
- [x] 3 — The checks of §5 with the user.
- [x] 4 — `stack.md`: what is heard in a new game and how to check it by ear, and
  that with NVDA the X key cuts the page being spoken.

## 7. Open questions

## 8. Decisions

- **D1** — Pages are said in turbo too: leaving `FastUpdateAfter` out would lose
  pages and presses.

## 9. Implementation

As planned, with these deviations:

- `UpdateAfter` and `FastUpdateAfter` are `protected override` in BizHawk
  2.11.1's `ToolFormBase`, not public: the first build failed on it.
- `TryReadBytes` shares the domain check with `TryReadByte` in a private
  `HasArm9Bus`, instead of repeating it.
- Step 3, by ear with the user, from the launcher and NVDA: it worked, as the user
  put it, perfectly. The end-to-end suite passed (12 scenarios) before the review's
  small fixes in the core.

## 10. Review

Over `c91b5db...HEAD`; the review is in the [core plan](../core/st-07-rowan-speech.md#10-review).
For the tool: nothing found beyond the notes of §9. Checked: the thin adapter
(`adaptadores-finos`: it passes frames and blocks and only compares the window's
text), that a failed block read is `false` and not an exception, and that the
window text is set only when it changes.

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: none; see the core's plan for criterion 2.
- Gates: `scripts/sanchin check`.
- Friction: none.

### Delivery

See the [core plan](../core/st-07-rowan-speech.md#delivery).

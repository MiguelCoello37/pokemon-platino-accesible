# Plan — The core says each page of a text box as it starts (ST-07)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-07 — Hear Professor Rowan's speech as it appears](../../stories/st-07-rowan-speech.md) · **Other plans:** [tool](../tool/st-07-rowan-speech.md)

## 1. Current state

- The core speaks once, at the start: `Startup.Run`
  (`src/AccessiblePlatinum.Core/Startup.cs:14`) finds the ROM version, says it
  and returns the window's text. The version it found is lost, and nothing runs
  per frame.
- `AddressTable` is empty (`src/AccessiblePlatinum.Core/AddressTable.cs:7`), and
  the Spanish Platinum's is created in
  `src/AccessiblePlatinum.Core/RomVersions.cs:11`.
- `IMemory` reads one byte (`src/AccessiblePlatinum.Core/IMemory.cs:13`). ST-03
  left reading several at once to this story.
- `ISpeech.Speak` already takes `interrupt`
  (`src/AccessiblePlatinum.Core/ISpeech.cs:10`), and Tolk queues without it.

### How the game writes a text box

Read in `pret/pokeplatinum` (`src/text.c`, `src/render_text.c`,
`include/render_text.h`, `include/string_gf.h`, `include/sys_task_manager.h`,
`include/system.h`, `src/charcode.c`):

- A text written letter by letter has a *text printer*, held by one of 8 slots
  (`sTextPrinterTasks`, pointers to a `SysTask`; 0 when free). Text drawn at
  once, such as the control information or a list's options, never has a slot.
- The whole text, with names already filled in, is in memory from the start,
  in a `String`. The printer holds a pointer to the next character to write.
- The game stops at the codes `0x25BC` (wait, clear) and `0x25BD` (wait,
  scroll one line), or at the same two as a format code (`0xFFFE`, type
  `0xFE06`, parameter `0xFE01` or `0xFE00`). While it waits, the pointer is
  **already at the next page's first character**.
- A line kept by a scroll isn't written again, so it isn't in the next page's
  characters: criterion 3 needs nothing special.

| Structure | Field | Offset |
|---|---|---|
| `SysTask` | `param`: the printer | `0x10` |
| `TextPrinter` | next character (pointer) | `0x00` |
| | `state`: 0 writing; 1, 2, 3 waiting; 4 scrolling; 6 pause | `0x28` |
| | `id`: its slot | `0x2C` |
| `String` | length, in characters (2 bytes) | `0x02` |
| | integrity value `0xB6F8D2EC` | `0x04` |
| | the characters, 2 bytes each, ended by `0xFFFF` | `0x08` |
| `System` (`gSystem`) | `pressedKeys`: A is bit 0, B is bit 1 | `0x48` |

### In the user's ROM

Found on 2026-12-06 in memory dumps of the Spanish Platinum (`CPUS`, revision 0),
on BizHawk 2.11.1, from the boot to the control information:

| Entry | Address | How it was found |
|---|---|---|
| text printer slots | `0x021C06E0` | The only static pointer to the `SysTask` whose printer points into a live `String`; that printer's `id` is 0, so it is the first slot. |
| pressed buttons | `0x021BF8C4` | `gSystem` is at `0x021BF87C`: its `printTaskMgr` (offset `0x24`) is the static pointer to that task's manager. |

Then the design of §2 was traced frame by frame with a Lua script, pressing A
every 47 frames, and it found every page of the speech up to the list. What it
showed:

- A printer is first seen with one character written, at most a few. Between two
  messages the slot is empty for 41 frames or more.
- **A press is usually seen for two frames**, because the game runs at 30 steps
  a second there. The frame that shows A can already show the printer writing
  the next page.
- The last page of a message ends in `0x25BC` too, so an empty page follows it.
  One message, after the list, is only a screen icon.
- A misaligned 32-bit read on the ARM9 bus is aligned down by BizHawk: read
  bytes and join them.
- Nothing else used a slot, and a 32-byte read takes about 12 µs.

## 2. Design

### The contract with the tool

```csharp
public interface IMemory
{
    bool TryReadByte(uint address, out byte value);
    /// Fills `bytes` from `address` on. False when any of it can't be read.
    bool TryReadBytes(uint address, byte[] bytes);          // new
}

/// The tool's run over one loaded game: what is said at the start, and after each frame.
public sealed class GameSession
{
    public static GameSession Start(IMemory memory, ISpeech speech, string displayLanguage);
    public string WindowText { get; }   // what the tool's window shows
    public void AfterFrame();           // once per emulated frame
}
```

`Start` does what `Startup.Run` does today, messages included. With a supported
version it also creates a `TextBoxSpeech`; with any other, `AfterFrame` does
nothing. `WindowText` is the start's text; it only changes to
`SpeechUnavailable` if a page can't be spoken. Pages aren't shown (D6).

### Modules

- `Startup.Run` returns `StartupOutcome` (window text, `RomVersion?`, message
  language) instead of a string. `GameSession` is its only caller.
- `AddressTable` gets two entries, passed to its constructor:
  `TextPrinterSlots` and `PressedButtons`. The Spanish ones go in `RomVersions`,
  with §1's origin beside them.
- `TextPrinters` (new) — the game's layout: offsets, the integrity value and the
  stop codes, named and citing the decompilation. Same for every version, like
  `RomHeader`'s. It returns, for each slot in use, a `TextPrinterView`: the
  text's address, its characters, the next character's index, and whether it
  is waiting. To find the text's start it reads one block back from the pointer
  (1,024 characters, the size the game allocates, clamped to the start of main
  RAM) and takes the nearest integrity value. A pointer outside main RAM
  (`0x02000000`–`0x023FFFFF`), an `id` that isn't the slot's, no integrity value,
  a length over 1,024 or a next character past the length means there is no text
  box there: the memory isn't ready, as at boot.
- `GamePage` (new, pure) — given the characters and an index, the start and end
  of the page that holds it. It steps over format codes whole (`0xFFFE`, type,
  count, parameters). A timed pause isn't a stop (D4).
- `GameText` (new, pure) — characters to speech text. A table of what can be
  said: digits, letters, accented letters, `ª º ¡ ¿ ! ? , . … · / ‘ ’ “ ” „ ( )
  ♂ ♀ + - * # = & ~ : ; @ % °`, and `PK` and `MN` as letters. The codes are in the
  decompilation's `tools/msgenc/charmap.txt`, `0x0121` to `0x01E8`. A line break and
  every width of space is a space; runs of spaces become one, and the ends are
  trimmed. Any other character, and every format code, is left out.
- `TextBoxSpeech` (new) — what is said and when, with the state between frames.

### What is said, after each frame

1. **Going on.** A or B pressed now and not in the previous frame is a new press.
   If in the **previous** frame no slot was writing (all empty or waiting), the
   player went on: remember it. If one was writing, the press hurried it: ignore
   it. The rest of a press, seen in a second frame, isn't a new press.
2. **A new page.** For each slot in use and not waiting, find the page that holds
   the next character. It is new if the slot was empty in the previous frame, or
   if, since the last frame in which that slot was **writing**, the text's address
   or the page's start changed or the pointer moved back. A waiting frame updates
   none of the three: its pointer is already at the next page, which would then
   never look new.
3. **Saying it.** Decode it whole. With nothing to say, say nothing and keep what
   step 1 remembered. Otherwise `Speak(text, interrupt: wentOn)`, and forget it.

So the first page after "Listo" interrupts only if the player pressed A, and an
option chosen in a list with A counts as going on.

## 3. Constitution checklist

- atdd: ok — the story's scenarios, plus five for D2 to D5 written first (§5); unit tests only for `GamePage` and `GameText`
- core-puro: ok — memory and speech through interfaces; frames arrive as calls, with no clock
- adaptadores-finos: n/a — in the tool's plan
- lenguaje-del-dominio: ok — "text box" and "page" are in the glossary; "text printer" enters it in step 1, as the game's side of a text box
- fallos-esperados-sin-excepciones: ok — an unreadable or unready memory is a result, and means no text box; the player hears about it from `Start`, which BizHawk triggers whenever a ROM is loaded or closed. Speech that fails shows `SpeechUnavailable` in the window
- god-module: ok — memory layout, page limits, character table and speech rule are four modules; `GameSession` only joins start and frames
- magic-address: ok — two entries in the address table, with their origin; offsets and codes named in `TextPrinters`, `GamePage` and `GameText`, citing the decompilation
- literal-speech-text: ok — only the game's text and an existing message

## 4. Risks

- **[ISSUE-01](../../issues/issue-01-game-keyboard-focus.md) is resolved**: the
  tool hands the focus to the game, so the player can press A without switching
  windows.
- **NVDA cuts the speech at every key press**, before the tool knows of it
  (`keyboardHandler.py`, `_get_speechEffectWhenExecuted`), and BizHawk's A is the
  X key. So hurrying with the keyboard cuts the page, whatever the core does. The
  user chose to leave NVDA as it is (D1). NVDA's sleep mode isn't a way out: it
  refuses the tool's speech too.
- **A save state or a rewind** moves the pointers; rule 2 says the page on screen
  again.
- **Other text boxes** (overworld, battle) use the same printers and will
  probably be heard. Out of scope; a later story checks them.
- **The touch screen** can also go on in some places; those pages would queue
  instead of interrupting. ST-10 decides.

## 5. Tests

- `tests/features/text-boxes.feature`, nine scenarios: criteria 1 to 6.
- New in the same file, `@pending`, written in step 1:
  - `# ST-07: core plan D2` — a press that hurries the last letters and is still
    down when the page is complete isn't going on: if the text then goes on by
    itself, the next page doesn't interrupt.
  - `# ST-07: core plan D2` — after a message's last page, the player presses A and
    the next message starts later, in a new text box: it interrupts.
  - `# ST-07: core plan D3` — a page with only a symbol says nothing.
  - `# ST-07: core plan D4` — a page with a timed pause in the middle is heard
    whole when it starts, and once.
  - `# ST-07: core plan D5` — going on with B interrupts the page being spoken.
- `FakeMemory` gets `TryReadBytes` and a text box writer: the slots, task,
  printer, `String` and buttons, with zeros in the block before the text. Offsets
  and addresses are plain numbers there on purpose, as for the header. The steps
  change that memory and call `AfterFrame` once per change.
- Unit tests: `GamePage` (each stop code, both format stops, a pause, an empty
  last page) and `GameText` (each range's first and last character, spaces, a
  format code whose parameters look like letters or like `0xFFFF`).
- By ear: criterion 7, in the tool's plan.

## 6. Steps

- [x] 1 — The five scenarios of §5, the steps, the `FakeMemory` writer and the
  "text printer" term; `GameSession` over today's `Startup`, with an empty
  `AfterFrame`. With `ACCESSIBLE_PLATINUM_RUN_PENDING=1` each scenario that expects
  a page is red because it isn't heard.
- [x] 2 — `GameText` and `GamePage`, with their unit tests.
- [x] 3 — `AddressTable`'s entries, `TryReadBytes` and `TextPrinters`.
- [x] 4 — `TextBoxSpeech`, and `GameSession` calling it: all green. `dotnet test`
  and `dotnet format --verify-no-changes` clean.
- [x] 5 — The tool's plan.

## 7. Open questions

## 8. Decisions

The user decided D1 and approved D4, D5, D6 and the left-out symbols of D3 on
2026-12-06. The rest is the tech lead's.

- **D1** — NVDA's settings are left as they are (the user's choice, over turning
  off its interruption for typed characters in a profile for BizHawk). The tool
  never cuts a hurried page; NVDA does, with the keyboard. Criterion 2 promised
  more than that; the product owner reworded it on 2026-12-06 to what the tool
  does, and the design didn't change.
- **D2** — Going on is read from the game's own pressed buttons, as new presses,
  and judged by the previous frame. The trace showed that judging by the same
  frame misses the presses that go on, and that a press lasts two frames.
- **D3** — What can be said is a list, and the rest is left out, so an unknown
  code is never spoken as noise. A page with nothing to say is silent.
- **D4** — A timed pause inside a page isn't a stop: the page is heard whole
  (criterion 1), with what comes after the pause too.
- **D5** — B goes on like A, because the game takes both.
- **D6** — The tool's window keeps showing the start's message, not the pages.
- **D7** — The page is read from the text in memory, not letter by letter as it is
  drawn: it is the only way to say it whole when it starts.

## 9. Implementation

As planned, with these deviations:

- The text box writer of §5 is its own test class, `TextBoxGame`, not part of
  `FakeMemory`; a `ToolSession` shares the session between steps. `FakeMemory`
  only gained `TryReadBytes`.
- The D3 scenario was strengthened in step 1: a page with only a symbol passed
  red (nothing was said either way), so it now starts a second page and counts
  the pages heard ("the player has heard 1 page").
- `PK` and `MN` as letters (§2, `GameText`) aren't there: the decompilation's
  charmap has no code for them in `0x0121`–`0x01E8`, so they are left out like
  any other symbol.
- `Startup.Run` returns `StartupOutcome` with the message language too, which
  `GameSession` needs to say "speech unavailable" in the right one.
- The sizes of the printer's `state` and `id` (1 byte each) and of `pressedKeys`
  (2 bytes) aren't in the decompilation excerpts of §1; they were assumed, and
  the check by ear (tool plan) confirmed them with the real game.
- Steps 1 to 4 went in four commits; the tool's wiring (its plan, step 1) went
  with step 4, because `IMemory` and `Startup.Run` changed and the tool had to
  compile.

## 10. Review

Over `c91b5db...HEAD`. Sources: `generic-standards` and `generic-spec` (a
separate pass by the reviewer, no sub-agents), `standards-core` and `spec` (the
project's review). The tool's findings are in its plan.

| # | Source | Kind | Where | Finding | Proposed action | Outcome |
|---|---|---|---|---|---|---|
| R1 | generic-standards | judgement | `TextPrinters.cs` | `ReadByte` only delegated to `TryReadByte`. | Call it directly. | Fixed. |
| R2 | generic-standards | judgement | `TextPrinters.cs` | `LittleEndian` returns a `uint` for 2 and 4 bytes. | Clearer name. | Fixed: `ReadLittleEndian`. |
| R3 | generic-standards | judgement | `GameText.cs` | `Speech` takes a range only `TextBoxSpeech` uses. | Justify. | Justified: pure and unit tested; the range is the page's. |
| R4 | generic-standards | judgement | `TextBoxSteps.cs` | The "keeps the line" step ignores the kept line. | Justify. | Justified: a kept line isn't written again (plan §1), there is nothing to simulate. |
| R5 | generic-spec | judgement | `GameSession.cs` | `SpeechUnavailable` after a page that can't be spoken has no scenario. | Justify. | Justified: it is plan §2's rule on the window, not a criterion; a later story that touches the window can add it. |
| R6 | spec | judgement | plan §9 | Deviations not recorded. | Write them. | Fixed: §9 above. |
| R7 | standards-core | judgement | `TextBoxSpeech.cs` | `ButtonA` and `ButtonB` had no source. | Cite the decompilation. | Fixed. |
| R8 | standards-core | judgement | `GameText.cs` | The symbols' codes are loose numbers in `BuildTable`. | Justify. | Justified: a table of charmap codes, cited at its head, in order of the charmap. |
| R9 | spec | judgement | `TextBoxSpeech.cs` | Rule 2's "pointer moved back" (save state, rewind) has no scenario. | Justify. | Justified: the trace of the plan found no case in the speech of the story; a later story with save states can test it. |

Generic review: nothing besides R1 to R5. Checked: the page rule over a waiting
frame, the going-on rule with a press seen in two frames, a text box that closes
between two messages, and a slot whose pointers aren't ready (as at boot).

## 11. Retro

### Planning

- Corrections: the recommendation was to change one NVDA setting; the user
  prefers to leave it.
- Repeated questions: none.
- Escaped: criterion 2 was closed without knowing that NVDA cuts speech at every
  key; found by reading NVDA's source and the user's settings.
- Gates: `scripts/sanchin check`. The pre-push one blocked the move to planned: the
  story's `plan:` field was missing, and nothing asks for it before that state.
- Friction: none of note. Tracing the design on the real game before writing it
  changed the "going on" rule, which would have passed the scenarios and failed
  by ear. The cross-check, done when the story came back, found D4 and D5 with no
  scenario and the "new page" rule open to a reading that loses pages.

### Delivery

- Corrections: none on direction; the user approved the claim and the commits.
- Repeated questions: none.
- Escaped: to the review, 5 judgement findings, no bug. To the plan: `PK` and
  `MN` have no code in the charmap range it gave, and the plan didn't give the
  sizes of `state`, `id` and `pressedKeys`; the by-ear check showed them right.
  The D3 scenario passed red until it was strengthened.
- Gates: `dotnet test` and `dotnet format` green on every commit; the end-to-end
  suite (12 scenarios) green with the tool; the tool's format gate on Windows
  clean.
- Friction: git and `dotnet test` don't run from the Windows view of the
  repository, so they went through scripts run in WSL; the tool, the launcher and
  the end-to-end suite went through PowerShell. Fetching the charmap from the
  decompilation was needed in step 1 for the test codes: the plan could have
  copied the code table.

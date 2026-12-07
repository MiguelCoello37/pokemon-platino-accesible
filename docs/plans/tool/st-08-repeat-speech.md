# Plan — The T key asks the core to repeat the page (ST-08)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-08 — Repeat what was just said with one key](../../stories/st-08-repeat-speech.md) · **Other plans:** [core](../core/st-08-repeat-speech.md), which holds the contract

## 1. Current state

- The tool reads no keys. It only passes frames to the core
  (`src/AccessiblePlatinum.Tool/AccessiblePlatinumTool.cs:64`) and then copies
  `WindowText` if it changed.
- `FocusHandOver` finds BizHawk's main window by its type's name
  (`src/AccessiblePlatinum.Tool/FocusHandOver.cs:70`).

Read in BizHawk 2.11.1's source and in NVDA's:

- T alone is bound to nothing on the DS (`Assets/defctrl.json`) nor as a hotkey;
  Shift+T opens the tool box (`Binding.cs`).
- BizHawk's loop handles Windows' messages with `Application.DoEvents()` after each
  step, also while paused (`MainForm.CheckMessages`). WinForms gives each message
  to the registered `IMessageFilter`s before turning a key into a character.
- `FormBase.MenuIsOpen` is public, and true while the window's menu is in use.
- NVDA stops its speech when a key goes down and queues that before the program
  gets the key; what the tool says goes in the same queue, after it
  (`inputCore.py`, `NVDAHelper/__init__.py`).
- NVDA's echo of typed characters and words comes from the character message
  (`nvdaHelper/remote/typedCharacter.cpp`): with no such message, there is no echo.
- A key NVDA takes for itself, such as NVDA+T, isn't passed on as a key message.

## 2. Design

- `GameWindow` (new, static) — BizHawk's main window, moved out of `FocusHandOver`:
  `Find()`, and `TakesKeys`, true when it is the active window (`Form.ActiveForm`)
  and its menu isn't open.
- `RepeatKey` (new, `IMessageFilter` and `IDisposable`) — built with the action to
  run. It registers itself with `Application.AddMessageFilter` and unregisters in
  `Dispose`. For a `WM_KEYDOWN` of `Keys.T` with `Control.ModifierKeys` empty and
  `GameWindow.TakesKeys`, it returns `true`, so the key goes no further. It runs the
  action only if the key wasn't already down (bit 30 of `LParam`). Any other
  message passes untouched. Alt+T arrives as another message (`WM_SYSKEYDOWN`),
  and Windows keeps Win+T.
- `AccessiblePlatinumTool` creates it with an action that calls
  `_session?.RepeatPage()` and then shows `WindowText` if it changed, with the code
  `AfterFrame` already has, extracted. It disposes it before the speech.

Why not BizHawk's own input API: it reads the keyboard under NVDA, so NVDA+T could
count as T, and the character message would still reach NVDA's echo.

## 3. Constitution checklist

- atdd: ok — what T says is in the core's scenarios; the key itself is checked by ear (criterion 5)
- core-puro: n/a — in the core's plan
- adaptadores-finos: ok — it turns a key into a call; whether there is something to repeat is the core's
- lenguaje-del-dominio: ok — "page"; `GameWindow` is the story's "the game's window"
- fallos-esperados-sin-excepciones: ok — no main window found means no key is taken
- god-module: ok — the key is in `RepeatKey`, the main window in `GameWindow`; the tool's window still only wires
- magic-address: n/a — no address here
- literal-speech-text: n/a — says nothing of its own

## 4. Risks

- **[ISSUE-01](../../issues/issue-01-game-keyboard-focus.md)** (resolved): moving the
  search for the main window must not change the focus hand-over. The end-to-end
  suite checks it.
- **A player who binds T to a DS button:** BizHawk reads the keyboard another way,
  so the game would react too. Not by default.
- **BizHawk's context menu** (the Applications key) doesn't set `MenuIsOpen`: T
  would repeat there instead of choosing an item. Accepted.
- **JAWS** isn't checked: the user has NVDA.

## 5. Tests

By ear, with the user, from the launcher (criterion 5 and the core's untraced case):

1. NVDA, a new game: T on a page repeats it whole, with no "t" before or after, and
   the game doesn't react. T while the repetition is spoken starts it over.
2. T held down: one repetition.
3. At the first list of options, T repeats the question.
4. On a page: Shift+T (it opens BizHawk's tool box; close it), Ctrl+T, Alt+T, NVDA+T,
   and T in another program repeat nothing.
5. With BizHawk's menu open, T moves in the menu.
6. With the game paused (BizHawk's Pause key), T repeats the page.
7. NVDA closed (SAPI): T repeats the page.
8. On the keyboard for the name, T says nothing. Getting there needs a touch on the
   Poké Ball (the mouse, on the bottom screen); if it can't be done by ear, the
   developer clicks it for the user.

The end-to-end suite gets no scenario: it presses no keys. Its scenarios still pass.

## 6. Steps

- [x] 1 — `GameWindow`, used by `FocusHandOver`; the end-to-end suite green.
- [x] 2 — `RepeatKey` and its wiring. Build the tool, and run `dotnet format` on
  Windows.
- [x] 3 — The end-to-end suite green; build the launcher.
- [x] 4 — The checks of §5 with the user.
- [x] 5 — `stack.md`: T in "Hear a new game", and how to check it. Decision 0001,
  point 10: the dated note of criterion 6.

## 7. Open questions

## 8. Decisions

The user was told D1 to D3 in plain words on 2026-12-07 and raised no objection.

- **D1** — The tool takes the T and passes it to nobody, so NVDA neither says "t"
  nor adds it to a typed word (the user's NVDA says typed words).
- **D2** — T held down repeats once: Windows' key repeat would restart the page
  many times a second.
- **D3** — With BizHawk's menu open, T is the menu's. With the game paused, T works.

## 9. Implementation

Done as designed, on 2026-12-07, with no deviation. "The game's window" got its
glossary entry (review, finding 1).

Checks of §5, by the user on 2026-12-07, with the launcher built from `95b8e4a`: all
as expected, the keyboard for the name included (the agent touched the Poké Ball).

The end-to-end suite, after them: 12 of 12. In two earlier runs "The game has the
focus once it is ready" failed because the user was working in other windows and
BizHawk never came to the front (seen in a log of the focused window): run it with
nobody using the computer.

## 10. Review

On 2026-12-07; the rest are in the [core plan](../core/st-08-repeat-speech.md#10-review).

| # | Source | Kind | Where | Finding | Action and outcome |
|---|---|---|---|---|---|
| 1 | generic-standards | judgement | `GameWindow.cs`, `stack.md` | "The game's window" isn't in the glossary. | fix: a glossary entry — done |
| 2 | standards-tool | judgement | `AccessiblePlatinumTool.cs:91` | The comment calls the tool's window "the text box", a term the glossary keeps for the game's. | fix: the comment — done |
| 3 | standards-tool | judgement | `RepeatKey.cs` | Two reasons, borderline: Windows' key messages and which key repeats. | justify: one shortcut; the binding leaves when a second comes (decision 0001, point 10, note) |
| 4 | standards-tool | judgement | `RepeatKey.cs` (deleted in ST-10) | Held down repeats once: a timing rule only checked by ear. | justify: translation of a key, tool plan D2; check 2 of §5 |

## 11. Retro

### Planning

See the [core plan](../core/st-08-repeat-speech.md#planning).

### Delivery

See the core plan.

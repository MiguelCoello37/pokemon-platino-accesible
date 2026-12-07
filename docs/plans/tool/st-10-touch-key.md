# Plan — The tool passes the touch key to the core and touches the screen (ST-10)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-10 — Open Rowan's Poké Ball with a key](../../stories/st-10-touch-key.md) · **Other plans:** [core](../core/st-10-touch-key.md), which holds the contract

## 1. Current state

- `RepeatKey` handles one key, T, and drops Windows' key repeats itself
  (`src/AccessiblePlatinum.Tool/RepeatKey.cs`, deleted by this story).
- The tool acts after each frame, never before one
  (`src/AccessiblePlatinum.Tool/AccessiblePlatinumTool.cs:61`).

Read in BizHawk 2.11.1's source:

- **P is BizHawk's "Quick Load"** (`Binding.cs`): it loads the save state of the
  selected slot, if there is one, and the player loses what they had played since.
  BizHawk reads the keyboard outside Windows' messages, so taking the key message
  doesn't stop it.
- **C alone is bound to nothing**, neither on the DS (`Assets/defctrl.json`) nor as a
  hotkey. Ctrl+C and Ctrl+Shift+C are.
- The overrides of the game's input (`InputManager.ButtonOverrideAdapter`) are cleared
  just before `UpdateBefore` (`MainForm.StepRunLoop_Core`). What is set there reaches that
  frame, and the next one too, because BizHawk applies it once more before clearing it.
- In turbo, BizHawk calls `FastUpdateBefore` instead.
- `IJoypadApi.SetAnalog` doesn't move the touch (ST-09's plan), and
  `SetFromMnemonicStr` would also release every button.

Tried on 2026-12-07 with a throwaway tool on a hidden BizHawk, from a save state at the
wait: setting the touch at (128, 100) in `UpdateBefore` for 1, 2, 3, 4 and 8 frames opened
the ball each time, and the game saw one new touch, at exactly (128, 100).

## 2. Design

- `ShortcutKeys` replaces `RepeatKey`, with the same rules for the window, the menu and the
  modifiers. It gets the keys (T for `RepeatPage`, C for `TouchScreen`) and an action with
  the `Shortcut` and whether the key was already down (bit 30 of `LParam`). It takes the
  message always and passes the repeats on: the core ignores them.
- `BizHawkTouchScreen` (new, `ITouchScreen`) — `Touch(x, y)` keeps the point and 4 frames
  left. `BeforeFrame(InputManager)`, while there are frames left, sets `Touch X`, `Touch Y`
  and `Touch` in `ButtonOverrideAdapter`, applies them with `ActiveController.Overrides`, and
  counts one down. No other button changes.
- `AccessiblePlatinumTool` passes both to the core: `_session?.Press(shortcut, held)` and
  then `ShowWindowText`; `UpdateBefore` and `FastUpdateBefore` call `BeforeFrame`. `Restart`
  makes a new `BizHawkTouchScreen`, so a touch left over from another game is lost.

## 3. Constitution checklist

- atdd: ok — what the key does is in the core's scenarios; the key and the touch are checked by ear (criterion 7)
- core-puro: n/a — in the core's plan
- adaptadores-finos: ok — a key becomes a call and a point becomes BizHawk's input; the 4 frames are how a touch is made in BizHawk
- lenguaje-del-dominio: ok — "shortcut" is decision 0001's word
- fallos-esperados-sin-excepciones: ok — a touch the game misses leaves it waiting, and the key works again
- god-module: ok — the keys and the touch are two modules. The tool's window has two reasons from before, wiring BizHawk to the core and showing the last message; this story adds only wiring (review T3)
- magic-address: n/a — no address here
- literal-speech-text: n/a — says nothing of its own

## 4. Risks

- **T's checks by ear** (ST-08) cover code this plan replaces: they are repeated, in short.
- **A player who binds C** to a DS button or a BizHawk hotkey gets both. Not by default.
- **The key with the game paused, then a save state loaded elsewhere:** the touch
  lands there when the game runs. Accepted.
- **Two frames may be enough**, but the game looks at its input every 2 and 4 give it
  two chances.

## 5. Tests

By ear, with the user, from the launcher, a new game and NVDA:

1. Before the ball: C on a page says "Nada que tocar", with no "c" heard; T repeats
   the page.
2. At the ball: the page, then "Pulsa C para tocar la Poké Ball", once. T: the page
   and the prompt.
3. An arrow: the game asks again, interrupting, and the prompt is heard after it.
4. Shift+C, Ctrl+C, Alt+C, and C in another program: nothing is said or touched.
5. C, held down: the ball opens, no "Nada que tocar", and the next page is heard.
6. C on that page: "Nada que tocar".
7. Once with the game paused at the ball: C, then resume: it opens.
8. Once with NVDA closed (SAPI): steps 2 and 5.

The end-to-end suite gets no scenario: it presses no keys. It must stay green.

## 6. Steps

- [x] 1 — `ShortcutKeys` with T only, through `Press`; `RepeatKey` goes. The tool builds.
- [x] 2 — `BizHawkTouchScreen`, the C key and their wiring. Build, and `dotnet format` on
  Windows.
- [x] 3 — `stack.md`: the key in "Hear a new game", with the checks of §5. Decision 0001,
  point 10: the dated note of criterion 8.
- [x] 4 — The end-to-end suite green, the launcher built, and the checks with the user.

## 7. Open questions

## 8. Decisions

- **D1** — C instead of P, the user's choice on 2026-12-07. The alternative was for the
  launcher to take "Quick Load" away from P in BizHawk's settings: more work, and P
  could still load a save state when BizHawk is opened without the launcher. C is
  next to X, the game's A.
- **D2** — The touch lasts 4 frames and goes through BizHawk's own input, not through
  the game's memory: the tool still writes nothing to the game.

## 9. Implementation

- `System.Windows.Forms` has a `Shortcut` of its own: the tool aliases the core's (`using Shortcut = …`).
- `ShortcutKeys` holds the keys (T, and C as `TouchScreenKey`), and the tool gives C's name to
  `GameSession.Start` for the prompt (core plan, review 13).
- A held T is the core's rule now (core plan, D4), not ST-08's tool plan D2 (review T4).
- BizHawk's touch input is "Touch X", "Touch Y" (axes) and "Touch" (the pen down), set on
  `ToolFormBase.InputManager`'s `ButtonOverrideAdapter`, as §2 says.
- `RepeatKey.cs` goes, and ST-08's plan cited it with a line: the user chose to list ST-08 in
  `stories.legacy`, as ST-02 was for `MemoryCheck.cs`, and to move ST-08's criteria still in force to a
  new story (2026-12-07). ST-08's plan cites the file as deleted in ST-10.

## 10. Review

Same reviews as the [core plan](../core/st-10-touch-key.md#10-review), which holds the findings shared by both.

| # | Source | Kind | Where | Finding | Proposed action and outcome |
|---|---|---|---|---|---|
| T1 | generic-standards | judgement | `BizHawkTouchScreen.cs:19` | The 4 frames of a touch are a rule about how long the game needs it, and only the end-to-end run can prove it. | justify: D2 and §3 — how a touch is made in BizHawk, tried in §1 (the user) — done |
| T2 | standards-tool | judgement | `ShortcutKeys.cs:27` | Decision 0001's note (ST-08) leaves configuring shortcuts "once there are several"; there are two now. | the user asked for the story of configurable keys: the product owner writes it; noted in decision 0001 — open |
| T3 | standards-tool | judgement | `AccessiblePlatinumTool.cs:17` | Two reasons, as before ST-10: wiring BizHawk to the core and the tool's window; §3 says "only wires". | justify: §3 names both; this story adds only wiring — done |
| T4 | spec | judgement | `docs/plans/tool/st-08-repeat-speech.md:134` | Justifies a held T by tool plan D2 of ST-08, which core D4 replaces. | justify: said here; ST-08 is legacy — done |

## 11. Retro

### Planning

See the [core plan](../core/st-10-touch-key.md#planning).

### Delivery

See the core plan.

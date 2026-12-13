# Plan — Shift+G and the D-pad the walk holds (ST-63)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-63 — Walk to what J and L have selected with Shift+G](../../stories/st-63-walk-to-selected.md) · **Other plans:** [core](../core/st-63-walk-to-selected.md), which holds the contract (`IPad`, `Shortcut.Walk`)

## 1. Current state

- The keys are one table (`src/AccessiblePlatinum.Tool/ShortcutKeys.cs:33`). Shift+G is bound to nothing in the
  user's BizHawk, as a hotkey or as a button of the DS (its `config.ini`, 2026-12-13).
- The tool's only input is the touch: set in `ButtonOverrideAdapter` before a frame and applied with
  `ActiveController.Overrides` (`src/AccessiblePlatinum.Tool/BizHawkTouchScreen.cs:38`), called from
  `UpdateBefore` and `FastUpdateBefore` (`src/AccessiblePlatinum.Tool/AccessiblePlatinumTool.cs:75`).

Read in BizHawk 2.11.1's source (`InputManager.RunControllerChain`, `MainForm.StepRunLoop_Core`):

- Each loop `ActiveController` takes the player's input afresh, and at the end of the chain the overrides still
  in `ButtonOverrideAdapter` are laid on top. The adapter is cleared just before `UpdateBefore`.
- So in `UpdateBefore` `ActiveController` holds the last frame's overrides unless they were taken out after that
  frame.

## 2. Design

- `ShortcutKeys`: `[Keys.Shift | Keys.G] = Shortcut.Walk`, and Shift+G in the class's summary.
- **`BizHawkPad`** (new, `IPad`):
  - `Hold` and `Release` keep what is wanted; nothing is touched until the next frame.
  - `BeforeFrame(InputManager)`: first notes whether `ActiveController` has Up, Down, Left or Right pressed —
    the player's own — and then, while holding, overrides the four directions (only the wanted one true) and B,
    and applies them.
  - `AfterFrame(InputManager)`: takes its own five overrides out (`UnSet`), so the next loop's
    `ActiveController` is the player's alone. The touch's overrides are left as they are.
- `AccessiblePlatinumTool`: makes the pad with the session in `Restart`, calls `BeforeFrame` next to the touch's,
  and `AfterFrame` in `UpdateAfter` and `FastUpdateAfter` before the session looks at the game.

## 3. Constitution checklist

- atdd: ok
- core-puro: n/a
- adaptadores-finos: ok
- lenguaje-del-dominio: ok
- fallos-esperados-sin-excepciones: ok
- solid: ok
- god-module: ok
- magic-address: n/a
- literal-speech-text: n/a

## 4. Risks

- Telling the player's D-pad from the walk's rests on BizHawk's order of the frame, read in its source and not
  run: the first step checks it in BizHawk.
- A walk under way when the ROM is closed or changed: `Restart` makes a new pad that holds nothing.

## 5. Tests

The behaviour is the core's, in `tests/features/walk.feature`. The adapter is checked by the end-to-end suite
and by ear (criterion 11).

## 6. Steps

- [x] `BizHawkPad`, wired. In BizHawk, a direction pressed while it holds: checked by ear with criterion 11
  (section 9).
- [x] Bind Shift+G.
- [x] End-to-end suite green on Windows.
- [x] Criterion 11 by ear, by the user, with the new DLLs copied into their install: also a direction and
  Shift+G stopping the walk.

## 7. Open questions

## 8. Decisions

- **D1** — The tool's overrides are taken out after each frame instead of reading the keyboard or the host's
  bindings: the player's directions are BizHawk's own, gamepad or keys, whatever they are bound to.

## 9. Implementation

- The hidden runs of the core plan's section 9 walked through `BizHawkPad`: what it holds moves and runs the
  character. The player's own key couldn't be tried there (only a hand or the host's input gives one), so it
  is part of the check by ear.
- End-to-end suite on Windows, 2026-12-13, rebased on ST-54: 21 of 21.
- By ear (criterion 11): heard by the user on 2026-12-14, all well.

## 10. Review

No findings on the tool beyond a name (`_overridden`), listed in the core plan's review.

## 11. Retro

### Planning

- Corrections: see the core plan.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

### Delivery

See the core plan.

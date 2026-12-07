---
id: ISSUE-03
state: resolved
date: 2026-12-07
---
# ISSUE-03 — The tool's window covers the game's picture

[Docs](../index.md) · [Issues](index.md)

## Symptom

Observed by the user on 2026-12-07, with a screenshot: the tool's window, a
large, almost empty box showing "Listo. Platino, español", sits over the
game's picture and hides part of it.

To reproduce: start the game with the launcher and wait for "Listo".

## Root cause

BizHawk makes its main window the owner of an external tool's
(`ToolManager.LoadExternalToolForm` sets `form.Owner`, read in the 2.11.1
source), and Windows always draws an owned window above its owner, even when
the owner has the focus. So the hand-over of
[ISSUE-01](issue-01-game-keyboard-focus.md) gives the game the focus but can't
bring it in front.

BizHawk's own tools have no owner by default (`ToolDialogSettings.FloatingWindow`
is true), but that setting reaches only forms that implement
`IToolFormAutoConfig`, and `AccessiblePlatinumTool` doesn't.

The size and the position aren't the cause: the user plays with BizHawk
maximized (`MainWindowMaximized` in their `config.ini`), which leaves no free
place on the screen for the tool's window.

## Workaround

Move the tool's window off the game's picture with the mouse. Not checked.

## Goal

Once the game is ready, the tool's window covers no part of the game's picture,
neither the top screen nor the touch screen, without the player moving
anything: the project is for blind players, but whoever looks at the screen
must see the game well (the user, 2026-12-07).

What already works stays: a screen reader still finds the tool's window and its
last message, which is the only output when speech fails, "Listo" is heard
whole, and the game ends up with the focus
([ISSUE-01](issue-01-game-keyboard-focus.md)).

## Resolution

The tool drops its owner when it loads (`AccessiblePlatinumTool.OnLoad`), as
BizHawk's own tools do by default. When ISSUE-01's hand-over gives the game the
focus, the game's window now comes in front, and the tool's stays open behind it,
reachable with Alt+Tab. For about 1.5 s at the start, until the hand-over, the
tool's window is still in front.

Two consequences: a message shown only there, because speech fails, is behind
the game too, and minimizing BizHawk no longer minimizes the tool's window.

Regression scenario: "The tool's window doesn't cover the game once it is ready"
(`tests/features/end-to-end/ready.feature`), red before the fix, green after, with
ISSUE-01's still green. Also seen on 2026-12-07 in a screenshot with BizHawk
maximized; closing the game's window still closes BizHawk. Tried by the user from the
launcher on 2026-12-08: it works well.

## Review

Both reviews were done as passes in the session, without sub-agents.

| # | Source | Kind | Where | Finding | Action |
|---|---|---|---|---|---|
| 1 | standards-tool | judgement | `tests/AccessiblePlatinum.EndToEnd/BizHawkRun.cs` | `god-module`: it starts BizHawk, reads the speech and now also looks at its windows in two ways. | Justified: the window checks need the run's process and are few; extract them if a third comes. |
| 2 | spec | judgement | `docs/stack.md`, the launcher's step 4 | It didn't say where the tool's window ends up. | Fixed. |

## Retro

- Corrections: none.
- Escaped: ST-02 chose the tool's window for the screen reader, and no criterion
  or check since then looked at the screen. ISSUE-01's scenario checked which
  window had the focus, not which was in front.

---
id: ISSUE-01
state: resolved
date: 2026-12-06
---
# ISSUE-01 — The game ignores the keyboard while the tool's window has the focus

[Docs](../index.md) · [Issues](index.md)

## Symptom

Start the game with the launcher and wait for "Listo": the focus is in the
tool's window, and the game's keys (X, Enter) do nothing. Observed by the user
on 2026-12-06, in ST-06's delivery (launcher plan, check 4), with BizHawk
2.11.1 and its default controls.

## Root cause

BizHawk gives the game no input while the active window is a tool:
`FormBase.BlocksInputWhenFocused` is true by default, and
`AccessiblePlatinumTool` inherits it. Read in the 2.11.1 source (`MainForm`'s
constructor, `FormBase.cs`); a fix wasn't tried.

On our side, `AccessiblePlatinumTool.OnShown` puts the focus in its text box so
the screen reader finds the window, and nothing gives it back. Reproduced on
2026-12-06 with the end-to-end suite: after "Listo", the window with the focus
stays the tool's (it passes through the game's for a moment and returns).

## Workaround

Switch to BizHawk's main window (the one named after the ROM) with Alt+Tab.
Not checked by ear.

## Goal

After "Listo", the game's keys work without switching windows: when the game
starts, the focus goes to the game's window by itself (the user's choice,
2026-12-06, over letting the keys through from the tool's window, where the
screen reader could speak at every arrow key). "Listo. Platino, español" is
still heard whole, although the screen reader may say the window's title.

It goes before [ST-07](../stories/st-07-rowan-speech.md).

## Resolution

The first time the tool is activated after it said its message, it hands the
focus to BizHawk's main window 1.5 s later (`AccessiblePlatinumTool.OnActivated`),
once the screen reader has found the window. The focus move makes the screen
reader say the game's window and cut "Listo", so the tool says the message
again whole a second later; Windows may refuse the move, so it retries up to
three times. If BizHawk never has the focus at start, nothing moves until the
player enters the tool's window. The tool saying a message again is a
workaround for how Windows and the screen reader order their speech: it
reads no game state and decides no text, so it stays in the adapter
(`FocusHandOver`), proven by the end-to-end scenario and by ear. Regression scenario: "The game has the
focus once it is ready" (`tests/features/end-to-end/ready.feature`), red before the
fix, green after. Checked by ear (2026-12-06): "Listo" is heard whole and the
game's keys work without switching windows.

## Retro

- Corrections: the hand-over first ran on a fixed timer from the window's
  opening, which fired while another application had the focus (found with a
  focus log); it now starts at the tool's activation. The first version of the
  scenario passed without the fix (`Process.MainWindowHandle` can be the tool's
  window, and the focus passes through the game's for a moment); it now waits
  3 s and compares the focused window's title.
- Escaped: ST-06's plan named it as a risk; no criterion asks for the keyboard.

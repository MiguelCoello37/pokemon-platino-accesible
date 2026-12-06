---
id: ISSUE-01
state: in progress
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

## Retro

- Corrections:
- Escaped: ST-06's plan named it as a risk; no criterion asks for the keyboard.

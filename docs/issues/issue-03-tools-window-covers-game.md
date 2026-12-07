---
id: ISSUE-03
state: in progress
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

Not diagnosed. What the code shows: `AccessiblePlatinumTool`'s constructor
(`src/AccessiblePlatinum.Tool/AccessiblePlatinumTool.cs`) gives the window a
client area of 400 × 120 for one line of text, and nothing in the class sets its
position. To check: whether BizHawk keeps its tools' windows above the game's
window even when the game has the focus.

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

## Retro

- Corrections:
- Escaped:

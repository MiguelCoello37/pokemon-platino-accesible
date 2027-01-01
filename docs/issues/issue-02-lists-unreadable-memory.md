---
id: ISSUE-02
state: open
date: 2026-12-07
---
# ISSUE-02 — T says nothing of a list or the start menu when the game's memory can't be read

[Docs](../index.md) · [Issues](index.md)

## Symptom

Found by ST-10's review (core plan, finding 2), not observed by ear. When the
game's memory can't be read, Rowan's lists take it for "no list": T repeats
the page and says no option, and nothing tells the player why. Since ST-10, C
in the same case says "No puedo leer la memoria del juego".

Since ST-17 the start menu does the same (its review, finding 3, by the user's
choice): with the memory unreadable it counts as closed, so its option stops,
and T says nothing of it.

Since ST-18 the overworld's Yes/No does the same: with the memory unreadable
it counts as closed, so its answer stops, and T says nothing of it.

Since ST-85 the evolution's Yes/No does the same (`EvolutionYesNo.Find`), and
since ST-86 the team screen's (`TeamYesNo.Find`).

## Root cause

`RowanLists.Find` returns no list both when the running screen has none and
when `RowanScreen.TryRead` can't read the memory
(`src/AccessiblePlatinum.Core/GameStart/RowanLists.cs`). `StartMenu.Find` returns no
menu in both cases too (`src/AccessiblePlatinum.Core/Menus/StartMenu.cs`), and
`OverworldYesNo.Find` no Yes/No (`src/AccessiblePlatinum.Core/Menus/OverworldYesNo.cs`).

## Workaround

None needed: a memory that can't be read leaves nothing else working either.

## Goal

T, with the memory unreadable, says "No puedo leer la memoria del juego" once,
as C does (decided for C by the user on 2026-12-07); after each frame nothing
more is said.

## Retro

- Corrections:
- Escaped:

---
id: ISSUE-09
state: in progress
date: 2026-12-28
---
# ISSUE-09 — With a companion following the player, G says there is no way

[Docs](../index.md) · [Issues](index.md)

## Symptom

Observed by the user on 2026-12-28 with their Spanish Platinum, from the save state in slot 1: in Iron Island's cave
(map 293, B2F left room), with Riley following, G says "No hay camino" to everything on the map. Down the stairs on the
left, it says the ways again.

## Root cause

The way takes everyone standing on the map as solid (`WayOfMap`, `Standing`). A companion isn't: the game's collision
between map objects skips those with bit 18 of their status set (pret/pokeplatinum, commit `79f40c4`,
`src/map_object_move.c`, `sub_02063F00`; the bit is set by `sub_02062D80`, `src/map_object.c`), and the player walks
through them.

Reproduced with the core on the memory of a copy of the save in slot 1. The player is at (39, 27), in a corridor one tile
wide, and Riley at (39, 28), the only way out. Riley's record (local id 4, movement type 48,
`MOVEMENT_TYPE_FOLLOW_PLAYER`) has status `0x0004C001`: in use, bit 18 set. With Riley's tile moved away in the dump, the
same core finds the ways, the first steps going through where Riley stood.

## Workaround

Walk one step through the companion, who is then behind, and press G again.

## Goal

Who the game lets the player walk through doesn't shut a way ([ST-43](../stories/st-43-way-to-selected.md), criteria 1
and 6). Everyone else still does.

## Retro

- Corrections:
- Escaped:

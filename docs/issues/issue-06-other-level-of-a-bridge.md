---
id: ISSUE-06
state: open
date: 2026-12-12
---
# ISSUE-06 — What is on the other level of a bridge is taken as being on the player's

[Docs](../index.md) · [Issues](index.md)

## Symptom

Found by the reviews of [ISSUE-05](issue-05-way-off-a-bridge.md), not seen in the real game. With a person
or a thing on a bridge's tile, or under it:

- G can say "Aquí", or a way along the bridge, to something underneath, which can't be reached from there;
  and the reverse from underneath.
- G can say "No hay camino", or a longer way, because of someone standing on the other level.

## Root cause

Written after diagnosis, before any fix.

Seen from the code: a way's ends and what blocks it are matched by tile alone (`WayOfMap`). The game only
collides when the heights differ by less than 2 (`src/map_object_move.c`, `sub_02063F00`). How to tell the
level of a thing that never walked onto its bridge isn't traced: its status bit 28 may not be set.

## Workaround

None.

## Goal

What is on the other level neither blocks a way nor ends one.

## Retro

- Corrections:
- Escaped:

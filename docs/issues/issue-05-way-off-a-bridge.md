---
id: ISSUE-05
state: resolved
date: 2026-12-12
---
# ISSUE-05 — On a bridge, G says a way off its side, to what is underneath

[Docs](../index.md) · [Issues](index.md)

## Symptom

Observed by the user on 2026-12-12 with their Spanish Platinum, from the save state in slot 1: standing
on a bridge, J says "Poké Ball 2, 2 a la izquierda" and G says "2 a la izquierda". The ball is on the
ground under the bridge, and the player can't step off the bridge's side.

## Root cause

The way is worked out on flat ground. `Terrain.Allows` looks only at the walls, water, ledges and
one-direction tiles of the ROM, and `WayFinder` searches tiles with no notion of which level the player is
on. The tiles beside a bridge are open floor, of the ground underneath, so they are taken as one step away.

How the game keeps the two levels apart (pret/pokeplatinum, commit `79f40c4`, `src/map_object_move.c`,
`MapObject_DetermineElevatedBridgeStatus` and `MapObject_IsOnElevatedBridge`;
`include/constants/field/map_tile_behaviors.h`):

- Behaviour `0x70` is a bridge's end and `0x71`-`0x7D` are the bridge. Stepping on `0x70` puts the walker
  up on the bridge, stepping off the bridge's tiles brings them down, and the player's map object keeps it
  in bit 28 of its status.
- Up on a bridge, the walker only goes along it or to an end; the sides are a change of height. Underneath,
  it can't go up through an end, a bridge over water (`0x73`, `0x78`, `0x7C`) is water, and a bike bridge
  is passed under.

Reproduced from a copy of the save in slot 1, with the installed core on the dumped memory: J says
"Poké Ball 2, 2 a la izquierda" and G "2 a la izquierda". The memory has the player at tile (206, 618),
height 14, with bit 28 set, on behaviour `0x71`; the ball at (204, 618), height 10, on plain ground.

ST-43's plan listed bridges as a risk (section 4) and said that none was traced.

## Workaround

None: the player has to find the way round by hand.

## Goal

G says only ways the player can walk: none leaves a bridge by its side, or goes from under a bridge up
onto it. What can't be reached that way is reached round, or G says "No hay camino"
([ST-43](../stories/st-43-way-to-selected.md), criteria 1 and 6).

## Resolution

The way is searched with the walker's level: `Terrain.Step` says where a step takes them and whether up
on the bridge, from the player's status bit 28 and the bridge behaviours. Scenarios in
[ways.feature](../../tests/features/ways.feature), marked `# ISSUE-05`. Checked on 2026-12-12 from a copy
of the save in slot 1: the fixed core says "2 a la derecha, 16 abajo, 9 a la derecha, 14 arriba,
13 a la izquierda, 2 arriba", and walking it in the game (hidden, people taken out of the copy) ends
beside the ball.

Checked by ear by the user on 2026-12-12, with the fixed version installed in their own game.

Review findings: what stands or lies on the other level of a bridge is still taken as being on the
walker's ([ISSUE-06](issue-06-other-level-of-a-bridge.md), the user's choice); `Terrain` now both reads
the land and applies the movement rules, to split if ST-44's rules grow it further.

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: ST-43's planning listed bridges as a risk with none traced; no step asked to trace one before
  the story closed.
- Gates: `scripts/check --no-pending`.
- Friction: walking the way in the real game needed retries for wild battles.

# The Hearthome Gym's trainer rooms

[Docs](../index.md) · [Implementation notes](index.md)

Facts found building [ST-71](../stories/st-71-hearthome-gym-doors.md), from pret/pokeplatinum (commit 79f40c4)
and a hidden trace of the player's Spanish Platinum (slot 1, room 1, 2026-12-19).

## The puzzle's data

- Room 1 is map 89 and room 2 map 90; the entrance room is map 88. Red doors are warps in row 2:
  room 1 at x 4, 8 and 12 (circle, square, triangle, door ids 0-2); room 2 at x 4, 9, 14, 19 and 24
  (sun, ring, moon, star, heart, ids 3-7) (`gym_features.c:143-151`, `:3756-3770`).
- The tile is somewhere inside the room: offset (1, 3), 15×8 tiles in room 1 and 27×20 in room 2
  (`gym_features.c:3693-3711`).
- When the player comes in, `HearthomeGym_DynamicMapFeaturesInit` rewrites every wrong door's warp to the
  entrance room (`gym_features.c:3844-3856`), so the warps in RAM leak nothing about the right door by name:
  the doors are named by tile.

## Where the saved game keeps the tile

`MiscSaveBlock.persistedMapFeatures` is at misc page + 0x700: a 4-byte id, then a 32-byte buffer at + 0x704.
With id 2 (`DYNAMIC_MAP_FEATURES_HEARTHOME_GYM`) the buffer is `HearthomeGymPersistedFeatures`: four `s16`:
initialized, right door's id, tile x, tile z. The misc page is page 10 of the page table, as for the rival's
name (+ 0x724).

Traced: id 2, initialized 1, right door 1 (square), tile (10, 8); warps (8, 10)→88, (4, 2)→88, (8, 2)→90,
(12, 2)→88. The location's x and z are the warps' coordinates. After pressing Up the location changed 6 frames
later (the step's start), not 2 as the fake game does.

## Frame by frame

Traced from slot 1 (hidden, `scripts/trace`): the player on map 89 at (8,10) with features id 2, initialized 1, right door 1 (square) and the tile at (10,8). Walking up twice and right until the player stood on (10,8) left the features unchanged in every dump. Not captured: the step onto the tile frame by frame, and a room change (the keys pressed did not move the player as expected); the by-ear check covered both.

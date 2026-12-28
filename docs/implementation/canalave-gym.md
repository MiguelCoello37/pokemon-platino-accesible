# The Canalave Gym's floors and lifts

[Docs](../index.md) · [Implementation notes](index.md)

Facts found refining [ST-91](../stories/st-91-canalave-gym-lifts.md), from pret/pokeplatinum (commit 79f40c4)
and hidden traces of the player's Spanish Platinum (slot 1, 2026-12-28). The gym is map 35, one land (225) of 32×32
tiles. Running isn't allowed in it (`header.json`).

## Floors and walls

- Four floors at heights 0, 160, 320 and 480 (`pos.y` of the map object, + 0x74, 12 bits of fraction); floor =
  height / 160. The coarse height at + 0x68 is 0, 20, 40 and 60, but after going up or down it keeps the old value
  until the next step: right after a ride only + 0x74 is right.
- The walls aren't in the land's terrain, which has no wall inside the gym: they are `sCanalaveGymCollisionMaps`
  (`src/overlay008/gym_features.c:881`), 32×32 for each floor, 1 a wall. Until ST-91, G's way goes through them.
- They are in overlay 8, which the game loads with the gym (`src/overlay005/fieldmap.c`) at `0x02249B80`, file 8 of the
  cartridge, uncompressed. In the Spanish Platinum they start at `0x0224D255`, 4096 bytes. A dump of the player's game in
  the gym has the whole overlay equal to the cartridge's (2026-12-28).
- With them the game asks nothing of the terrain: they alone say whether a tile stops the player
  (`TerrainCollisionManager_WillPlayerCollide`).
- Every open tile of every floor has a BDHC height of that floor, so the ground's height decides nothing more.
- Each person's + 0x74 is their floor's height too, 0, 160, 320 or 480 (same dump).
- A map object is in the way only if its coarse height is less than 2 from the walker's (`sub_02063F00`,
  `src/map_object_move.c`).

## The lifts

- `sCanalavePlatformPaths` (`gym_features.c:1020`): 24, each with its ends A and B (x, height in tiles, z). By index: 0
  and 19 are red and go between the first and the fourth floor; 1 to 9 and 11 go up or down one floor; 10, 12 to 15, 20
  and 21 slide in x; 16 to 18, 22 and 23 in z.
- In memory the table is at `0x0224CD88` (Spanish Platinum), 16 bytes each: the model (4 bytes), A and B (x, height in tiles
  and z, a byte each), the floor of A and of B (a byte each) and whether it starts at B (2 bytes).
- No two lifts share an end, and every tile between the ends of a sliding one is a wall of its floor.
- The saved game's map features ([hearthome-gym.md](hearthome-gym.md)) have id 3 (`DYNAMIC_MAP_FEATURES_CANALAVE_GYM`),
  and the buffer's first 4 bytes have a bit for each lift: 1, it is at B. Coming in from the city sets `0x00AD0DC0`
  (`src/persisted_map_features_init.c:22`).
- Ending a step on a lift that is at that end rides it, before anything else a step does (`Field_ProcessStep`,
  `src/overlay005/field_control.c`). Coming off a ride doesn't start another: to ride it back, step off and on.
- Where a lift is away, its tile is plain floor on the first floor. On the other floors nobody can get there.

## A ride, frame by frame

| What | When |
|---|---|
| The step onto the lift | The map object takes the tile; the location follows 2 frames later. |
| 14 to 16 frames after the location | A task runs (`FieldSystem + 0x10`) and the lift's bit has already changed. |
| Up or down | The tile doesn't change. 44 frames of task for one floor, 124 for three. |
| Sliding | The map object and the location cross every tile in between, one each 4 frames. The task ends some 5 frames after the last. |

The lift's own data (`dynamicMapFeaturesData`) isn't needed: the bits and the table say where each one is.

## The ways

A throwaway search over tile, floor and bits, with the gym's people in the way:

- From coming in there are 2768 states and only 52 combinations of the bits; it takes under a second in Python.
- From all of them there is a way to the Leader and to the exit: the player can't get stuck.
- From the exit to the Leader, 13 rides: lifts 4, 8, 5, 10, 9, 16, 12, 13, 17, 18, 11, 6 and 0.
- Three ways from (10,13) were walked in the real game, with the trainers' `trainerType` (map object + 0x18) set to 0 so
  that they didn't fight: to the Leader (168 steps), to the trainer at (27,5) on the second floor (141) and to the one
  at (14,3) there (12). The tile, the height and the bits were the search's after every step.
- With the trainers as they are, they stop the character on the way: the one at (22,16) at (22,13).
- A trainer who sees the lift's end takes the character 3 frames after the ride's task ends, before another step: the
  trainer of (22,16) was put two and three tiles from the end of lift 1, and two from the end of the one at (24,13), on
  the second floor (map object: tiles + 0x4C, + 0x58 and + 0x64, position + 0x70, height + 0x74, direction + 0x28).
- A direction pressed by the player during a ride does nothing: the lift finishes and the character stays at its end.

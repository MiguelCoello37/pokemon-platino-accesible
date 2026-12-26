# The Pastoria Gym's buttons and water

[Docs](../index.md) · [Implementation notes](index.md)

Facts found refining [ST-78](../stories/st-78-pastoria-gym-buttons.md), from pret/pokeplatinum (commit 79f40c4)
and hidden traces of the player's Spanish Platinum (slot 1, 2026-12-26). The gym is map 122, a matrix of one land wide
and two high: lands 223 and 224.

## The buttons

- They are coord events of the map (`res/field/maps/pastoria_city_gym/events.json`), not map objects:
  orange at (3,34) (9,14) (19,22) (23,31); green at (10,30) (17,9) (19,13) (19,24); blue at (3,6) (9,24). The scripts
  call the orange ones yellow; the model is `pastoria_gym_orange_button`, and on screen it is orange.
- A coord event runs only if its colour isn't the one pressed (`VAR_MAP_LOCAL_0x01` to `0x03`), so stepping on a button
  of the colour already pressed does nothing.

## Where the saved game keeps the water

The persisted map features ([hearthome-gym.md](hearthome-gym.md)) have id 1 (`DYNAMIC_MAP_FEATURES_PASTORIA_GYM`), and the
buffer's first byte is the button pressed: 0 orange (water down), 1 green (middle), 2 blue (up). Coming in from the city
sets 1 (`src/persisted_map_features_init.c:49`).

Traced frame by frame, planning ST-78, with the three colours and the six changes from one level to another (the character
was moved next to some of the buttons and stepped on them):

| Frame | What changes |
|---|---|
| 0 | The character's map object takes the button's tile; the location follows 2 frames later. |
| 15 | A task runs (`FieldSystem + 0x10`). |
| 16 | The byte is the new one. |
| 109 to 111 (173 between down and up) | The ground takes the water's new height. |
| 2 later | No task: the character can walk. |

The character's height (`pos.y` of its map object, at + 0x74, 12 bits of fraction) stays the same meanwhile. The water's
plate in memory is the first of the manager at `FieldSystem + 0xA0`: its count, then a pointer to x, z, width, depth and
height, 4 bytes each. It keeps the old height until the end; the byte doesn't.

## What can be walked

The ground's height decides it, with the tile's behaviour (`src/terrain_collision_manager.c`,
`src/overlay008/gym_features.c:464`). Heights are in units of 16 a tile: the water is at 0, 32 or 64.

- A tile's height is its BDHC plate's, the nearest to the walker's where there are several; the land's member holds the
  BDHC after the terrain, the props and the model (`src/overlay005/bdhc.c`). The water is a plate over (1,2), 25 by 38
  tiles: a tile is at the water's height when that is over its own and nearer to the walker's, or when it has none.
- Not every plate over a tile counts, only those in the list of its strip: the land's BDHC has strips by z, and the game
  finds one with a binary search (`BDHC_FindStripIndexByScanline`). Looking at them all gives 14 tiles that can be
  walked, most of them of the crossings, a height the game doesn't use; five of them have none.
- After `BDHC` come six counts of 2 bytes (points, normals, constants, plates, strips, list) and then each in that
  order: 8, 12, 4, 8, 8 and 2 bytes. The points are from the middle of the land. Stairs are sloping plates: 56 and 40
  at the middle of their two tiles, 24 and 8 on the lower ones. A character standing there is at 56.03 or 23.98.
- A step can't change the height by 20 or more.
- A tile with behaviour `0x59` (`TILE_BEHAVIOR_DYNAMIC_HEIGHT_COLLISION`) can't be walked where its height is the
  water's, that is, where the water is over its own: it is under water. A walkway level with the water is dry
  (`TerrainCollisionManager_WillPlayerCollide` asks it only of a height that came from the water).
- `0x56`, `0x57` and `0x58` are walked only by a walker at height 0, 32 and 64 exactly; from any other height they are a
  wall. They are where walkways cross over or under another.
- The rest is as anywhere: bit 15 is a wall.

Without this, the way G says in the gym goes through the water and between levels.

A throwaway script with these rules gave the ways of ST-78's scenarios. Two were walked in the real game, (3,34) to
(6,28) and then to (17,9) with the water down, 55 steps in all with stairs, and the character ended where it said.
Planning ST-78, the way from (3,34) to (17,9) was walked again and the character's height was the model's on every tile;
and with the water up, the way from (3,6) to (13,5), below the Leader, with the trainer at (5,8) moved aside. With the
water down or at the middle, (13,8) can't be entered from (13,9).

## The puzzle

- From coming in, 6 buttons open the way to the Leader, at (13,4), and at each the best one is the only one: orange
  (3,34), green (17,9), blue (9,24), green (19,13), orange (23,31), blue (3,6).
- There are eight states (the water, and the part of the floor the player can walk), and the Leader can be reached from
  all of them. Orange (19,22) is the only detour: it leaves two tiles and green (19,24), which goes back.
- The trainers who walk up to the player are (11,33) and (7,22), facing down, and (21,33) and (5,8), facing left, 2 tiles
  each. Every walkway they stand on is wider than one tile.

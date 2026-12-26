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

Traced: 1 in slot 1; 0 after stepping on (3,34); 1 again after stepping on (17,9). Blue wasn't traced. Some 10 frames
after pushing towards the button the character was on its tile and the byte was still the old one; 60 frames later it was
the new one, with a running task (`FieldSystem + 0x10`); 240 more and there was no task.

## What can be walked

The ground's height decides it, with the tile's behaviour (`src/terrain_collision_manager.c`,
`src/overlay008/gym_features.c:464`). Heights are in units of 16 a tile: the water is at 0, 32 or 64.

- A tile's height is its BDHC plate's, the nearest to the walker's where there are several; the land's member holds the
  BDHC after the terrain, the props and the model (`src/overlay005/bdhc.c`). The water is a plate over (1,2), 25 by 38
  tiles: a tile is at the water's height when that is over its own and nearer to the walker's.
- A step can't change the height by 20 or more.
- A tile with behaviour `0x59` can't be walked at the water's height: it is under water.
- `0x56`, `0x57` and `0x58` are walked only by a walker at height 0, 32 and 64 exactly; from any other height they are a
  wall. They are where walkways cross over or under another.
- The rest is as anywhere: bit 15 is a wall.

Without this, the way G says in the gym goes through the water and between levels.

A throwaway script with these rules gave the ways of ST-78's scenarios. Two were walked in the real game, (3,34) to
(6,28) and then to (17,9) with the water down, 55 steps in all with stairs, and the character ended where it said.

## The puzzle

- From coming in, 6 buttons open the way to the Leader, at (13,4), and at each the best one is the only one: orange
  (3,34), green (17,9), blue (9,24), green (19,13), orange (23,31), blue (3,6).
- There are eight states (the water, and the part of the floor the player can walk), and the Leader can be reached from
  all of them. Orange (19,22) is the only detour: it leaves two tiles and green (19,24), which goes back.
- The trainers who walk up to the player are (11,33) and (7,22), facing down, and (21,33) and (5,8), facing left, 2 tiles
  each. Every walkway they stand on is wider than one tile.

# Iron Island's lifts

[Docs](../index.md) · [Implementation notes](index.md)

Facts found refining [ST-92](../stories/st-92-iron-island-lifts.md), from pret/pokeplatinum (commit 79f40c4,
`src/platform_lift.c`), the cartridge's lands, and hidden traces of the player's Spanish Platinum (slot 1, B3F,
2026-12-30).

## The rooms

Heights are in units of 16 a tile. In the three, the lift goes between 16 and 144.

| Room | Matrix | Lands | Lift's 3×2 tiles, from | Tile that rides it |
|---|---|---|---|---|
| B1F right room | 82 | 502 | (10,23) | (11,23) |
| B2F left room | 84 | 504 to 507 | (18,44) | (19,44) |
| B3F | 85 | 508 | (8,11) | (9,11) |

- The high part is at 128 and 144, with sloping tiles at 136 between them. The low part is all at 16.
- The parts touch only at the lift: north of its upper row is the high part, at 144, and its own tiles are at 16 in the
  land's BDHC. No bit 15 stops a step between them: the game does, because a step can't change the height by 20 or more
  ([pastoria-gym.md](pastoria-gym.md)). The terrain G uses today doesn't mind the height, so its way goes through.
- While the lift is up its six tiles are at 144 for a walker up there: it is a plate of the ground's dynamic heights
  (`DynamicTerrainHeightManager`, plate 0).

## Where the saved game keeps the lift

The persisted map features ([hearthome-gym.md](hearthome-gym.md)), with the id of `DYNAMIC_MAP_FEATURES_PLATFORM_LIFT_ROOM`
(7, traced), have in their buffer: where the lift is (2 bytes: 0 down, 1 up), which lift it is (2 bytes: 0 B1F, 1 B2F,
2 B3F, 3 to 8 the Pokémon League's), whether it hasn't been used since coming in (4 bytes) and its kind (4 bytes).

- Coming into the room sets it in the part of the door used (`PersistedMapFeatures_InitForPlatformLift`), and each ride
  moves it with the player. So the lift is always in the player's part.
- It changes as the ride starts, not as it ends.

## The ride

- A coord event at the one tile starts it, whatever the lift's other five do. It runs on stepping onto the tile, so to
  ride it back the character steps off and on: traced up, down and up again.
- The player's tile stays the same during the ride; the map object's height (+ 0x74) goes 1 unit every 2 frames, so a
  ride takes some 270 frames. The game ignores the directions meanwhile.
- Not traced: a ride on the bike, which the cave allows.

## Riley

The player can't reach the lift of B2F with Riley following: the only way crosses (21,40) and (21,41), where the script of
the Galactic grunts runs and ends with Riley no longer following (`iron_island_b2f_left_room/scripts.s`).

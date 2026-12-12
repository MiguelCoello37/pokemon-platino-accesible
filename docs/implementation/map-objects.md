# The map's objects in memory

[Docs](../index.md) · [Implementation notes](index.md)

Where the game keeps the people and things standing or walking on the map, as read from the
user's Spanish Platinum on 2026-12-09 (a hidden BizHawk from the save state in slot 3, in Twinleaf
Town; delivery of ST-35). The layout is the decompilation's (pret/pokeplatinum, commit `79f40c4`);
every offset below was seen in the real game.

- `FieldSystem` is the pointer at `0x021BF880` (the running screen's data, as the doors read it). At
  `FieldSystem + 0x38` is `mapObjMan`.
- `mapObjMan + 0x04` is the array's size (64 in Twinleaf Town); `mapObjMan + 0x124` is the array
  (a pointer), and each record is `0x128` bytes long.
- In a record: `status` `0x00`, `localID` `0x08`, `mapHeaderID` `0x0C`, `graphicsID` `0x10`, `facingDir`
  `0x28` (0 north, 1 south, 2 west, 3 east), initial tile `0x4C` and `0x54`, current tile `0x64` and `0x6C`
  (signed, 4 bytes). The tile is the same global one the player's location uses.
- A free slot has `status` 0. A used one has bit 0 set; the hidden flag is bit 9 (`0x200`) and none was seen.
  Bit 28 (`0x10000000`) is set while the walker is up on a bridge (`MAP_OBJ_STATUS_ON_ELEVATED_BRIDGE`); seen
  on the player on 2026-12-12, from the save state in slot 1. The height is at `0x68`, between the two
  tile coordinates: 14 on that bridge and 10 on the ground under it (ISSUE-05).
- The player is `localID` 255 and `mapHeaderID` 1, not the map's number: its tile is the player's.
- The others have the map's number in `mapHeaderID` (411 in Twinleaf Town, the same as the location's).
- A `localID` can repeat: two records had 3 (a person, and graphics 94 with `status` bit 25 set, a
  thing). People never shared one in the traces.
- A person who walks changes tile and `facingDir` in the record; the initial tile stays.

Not traced: whether the records of the map just left stay in the array after crossing to the next
(`mapHeaderID` filters them anyway). The walk to Route 201 didn't get out of Twinleaf Town in the two traces.

## A Poké Ball on the ground

Seen on 2026-12-09 on a hidden BizHawk from the save state in slot 6, on Route 204 (map 345; delivery of ST-36).

- An item on the ground is a record like any other: `status` `0xC021` (in use, shown), `graphicsID` 87, the same one
  generated/object_events_gfx.txt gives the Poké Ball (line 88). Three stood on that map, each with its own `localID`
  (7, 8 and 9).
- Picked up with A, facing it: the game paused the objects (`status` bit 6 set) while the message ran, and by the end of it
  the ball's record was free again (`status` 0). The other two kept their records, still in use.
- The player was put next to the ball by writing the player's tile in the location and in its own record; walking there
  was blocked by people and terrain.

## A rock to break

Seen on 2026-12-11 on a hidden BizHawk from the save state in slot 6, in the Ravaged Path (map 259; delivery of ST-37).

- The map had rocks to break (`graphicsID` 85, nine of them) and rocks to push (84, two), each with `status` `0xC021`
  and its own `localID`, also far from the player. The ids are those of generated/object_events_gfx.txt.
- Broken with A, facing it: the game paused the object (`status` bit 6 set) during the messages and the animation, and
  then its record was free (`status` 0). The others kept their records.
- Cutting a tree and pushing a rock weren't traced.

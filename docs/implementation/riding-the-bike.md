# Riding the bike

[Docs](../index.md) · [Implementation notes](index.md)

Facts found planning [ST-65](../stories/st-65-walk-on-the-bike.md), from pret/pokeplatinum (commit 79f40c4,
`src/player_move.c`) and hidden traces of the player's Spanish Platinum (slot 1, on the bike in Canalave City,
map 33, 2026-12-27).

## In memory

`PlayerAvatar` is at `FieldSystem + 0x3C`:

| Offset | What |
|---|---|
| `0x00` | Movement flags. Bit 3 (`0x8`): on Cycling Road (read in the decompilation, not traced). |
| `0x1C` | State: 1 on the bike (traced). |
| `0x24` | Speed, 0 to 3 (traced). |
| `0x38` | Pointer to `PlayerData`: the gear, 2 bytes at `0x00`: 0 the slow one, 1 the fast one (traced). |

## The two gears

- B changes the gear, once per press, at any moment. A press of one frame can be missed: the overworld looks at the
  buttons every two frames (traced; 4 frames work).
- **Slow**: 6 frames a tile, 7 the first. Letting go stops the bike on the tile it is entering (traced).
- **Fast**: the first steps take 13, 8 and 6 frames, and from there 4 a tile. Running on foot takes 8.
- **In the fast gear, letting go rolls on**: with the speed read when the map object takes a tile, `speed - 1` tiles
  more: 2 at speed 3, 1 at speed 2, none at speed 1 (traced). In both gears the location follows the map object by
  1 or 2 frames.
- The speed goes up or down one frame before the map object takes the next tile (traced).
- Changing the held direction as soon as the map object is on the corner turns exactly there, in both gears and also at
  speed 3 (traced). From rest, another facing turns first, about 6 frames.
- A wall, a person or a door stops the bike dead and sets the speed to 0, also when turning into it at speed 3
  (traced with a wall and a door).
- A door is gone through as on foot: the task starts on being pushed, and the state is still 1 (traced).

## Stopping on a tile in the fast gear

With `room` the tiles left to the one to stop on, hold the direction while `room >= min(3, speed + 1)`, and let go
otherwise. What is too short to brake in has to be entered slowly: a last stretch of 1 or 2 tiles asks for a stop at the
corner before it, by the same rule. Traced with 11 routes in each gear (straight ones of 1 to 5 tiles, corners with 1 to
4 tiles after them, two corners in a row): all ended on their tile, with no tile off the route. Three of them without
the rule went 2 tiles too far.

Traced again with the walk itself (ST-65): eight walks that had to brake, all exact. Let go at any other frame, at full
speed, the bike goes on 2 tiles or 3: the third when it was already entering the next one, 2 frames or so before the map
object takes it.

## Where it can't go

From `PlayerAvatar_CheckBikeCollision` and `PlayerAvatar_WillBeOnBikeBridge`, not traced:

- Very tall grass (`0x03`), snow (`0xA1`–`0xA3`, `0xA8`, and underneath a bridge over it, `0x75`) and mud
  (`0xA4`–`0xA7`) are walls on the bike.
- Up on a bike bridge, which on foot is a wall, a tile is entered only along it: `0x76`–`0x79` up and down,
  `0x7A`–`0x7D` left and right.

## Cycling Road (Route 206)

Not traced; the walk there went well by ear (the user, 2026-12-27). Up on its bridge, with no direction held, the game takes the bike down the slope at speed 3 until something
stops it, in either gear (`PlayerAvatar_TileMove_CyclingRoadDown`). With a direction held it rides as anywhere else. The
flag is set by a script. On the bridge there are only trainers on bikes and the gates' doors
(`res/field/maps/route_206/events.json`).

## Not traced

Surfing from the bike: nothing in A's check nor in the task asks for the state (`src/overlay005/field_control.c`,
`src/overlay005/ov5_021DFB54.c`), and it leaves the player surfing, so on foot once ashore.

# The furnishings: what A examines

[Docs](../index.md) · [Implementation notes](index.md)

Where the game says what the player examines with A in front of a PC, a TV, a bookshelf or a trash can. Read in
pret/pokeplatinum at commit `79f40c4` and traced on the user's Spanish Platinum on 2026-12-20 (planning of ST-40).

## Two sources

- **The map's bg events**, in RAM: the first kind of event in `MapHeaderData` (`include/map_header_data.h`), the same
  buffer the doors are read from. A `BgEvent` (`include/struct_defs/events.h`) is 20 bytes: script 2, type 2, x 4,
  z 4, y 4, `playerFacingDir` 2, padding 2. Type 0 facing, 1 wall sign, 2 hidden item
  (`generated/bg_event_types.txt`). Dir 0 north, 1 east, 2 west, 3 south, 4 all, 5 west and east, 6 north and south
  (`generated/bg_event_dirs.txt`): the way the player must face.
- **The tile's behaviour**, in the ROM's land data (the low byte of each tile): `Field_TileBehaviorToScript`
  (`src/overlay005/field_control.c:652`). PC 0x83 and TV 0x86 only facing north; town map 0x85; bookshelves 0xE0,
  0xE1, 0xE2, 0xEA; trash can 0xE4; mart shelves 0xE5, 0xEB, 0xEC; all of these from any side.

A tries a map object in front first, then a bg event on the tile in front whose dir allows the player's facing
(`src/unk_0203C954.c:101`; a hidden item takes A until it is picked up), then the tile's behaviour.

The ROM's bg event holds a script number of its map, not what it is: what a bg event shows is known only from the
script's name in `res/field/maps/*/events.json`. 77 bg events in 14 maps are furnishings (TVs, PCs, three fridges,
sinks, three posters in Veilstone's Gym, bookshelves, the Mining Museum's display cases). No radio is examined anywhere:
no bg event, behaviour or map object.

## The map matrix's cells

`MapMatrix` (`include/map_matrix.h`): width 1 byte, height 1, matrix id 1, then its data — height, width, then the map
header of each cell (2 bytes, from offset 6, 900 cells), the altitudes, and the land ids at 0xA92.

## Traced: Solaceon Town's Pokémon Center

A hidden BizHawk from a copy of slot 2, map 435, the player on (8,12):

- No bg events (6 objects, 3 warps). The matrix is 1 by 1, matrix id 116; its cell has header 435 and land 191.
- The PC is behaviour 0x83 on (12,2) and (12,3), both blocked (`0x8083`); (12,4) below it is floor.
- A town map 0x85 on (13,2) and (14,2); a bookshelf 0xE1 on the 2 by 2 tiles from (3,2); a mart shelf 0xE5 on (10,2)
  and (10,3), behind the counter (0x80).

## Traced: Solaceon Town outdoors

The same copy of slot 2, walked out of the Pokémon Center (2026-12-20, delivery of ST-40): the map is 433 and the player
is on (566, 657). The matrix is 30 by 30 cells; the cell the player stands in has header 433, and the other cells hold the
neighbouring routes' numbers (472, 373, 340, ...) or 0 where there is no land (731 of 900). So a map's own cells are the
ones whose header is its number, and a town doesn't list the next route's furnishings (plan core/st-40, D4).

## What else A examines

Read in the decompilation and traced on 2026-12-26 (refinement of ST-82).

- `FurnishingEvents` lists by hand the bg events that are heard, only of the kinds ST-40 names. The others of type 0
  (facing) are in the same RAM buffer; only their name is missing. Their scripts' names in
  `res/field/maps/*/events.json` say what most of them are.
- Traced in the user's slot 1, in front of Celestic Town's cave painting: map 449, the player on (9, 3). Its two bg
  events, both of script 1 and type 0, are on (9, 2) and (10, 2), examined facing north. A wide thing is thus several
  events of one script side by side; the Game Corner's slot machines, also side by side, each have their own script.
- Some are map objects, not bg events, by their looks (`generated/object_events_gfx.txt`): the book 183, the briefcase
  174, the air vent 182, the mossy rock 190, the icy rock 191, the Galactic HQ's door 202 (hidden by a flag once
  opened), Mt. Coronet's cave painting 203 and its shards 250 and 251. A Galactic HQ door is two objects side by side.
- Not things to examine, though they have an event: `OreburghCity_CoordEvent_Youngster` and script 45 of Oreburgh City,
  the `OnFrame_Init` of Hearthome City's lifts and the receptionist's of Jubilife TV's lift. Bollards (192) have no
  script; the snowballs of Snowpoint Gym and the Elite Four's doors have a dummy one.
- The bg events of the doors of Canalave City, the Survival Area and the Valley Windworks are ST-61's places.

Read in the decompilation and in the user's ROM on 2026-12-26 (planning of ST-82):

- Only three maps move a bg event by script (`SetBgEventPos`): Canalave City and the Valley Windworks, with their doors, and
  Rotom's room, whose five appliance spots go to (4, 1) when the event that opens it hasn't been received. An appliance
  Rotom isn't in is a map object on its spot, and takes A first.
- A `MapObject`'s `script` is at 0x20. It is 0 for an object with nothing behind A (the Villa's book) and 0xFFFF for a copy of a
  neighbour map's object, seen from across the border (Route 212's vents, from its south half).
- The tile of a bg event isn't always blocked in the land data: Rotom's spots, a side of some beds, the Villa's order
  form and Canalave Gym's statues are open, so a push towards them can step onto them.
- In the ROM the matrix archive is `fielddata/mapmatrix/map_matrix.narc`; the map headers are 24 bytes each at 942256 of
  the user's ARM9, the matrix number in their second 2 bytes.
- Two more things are examined with A and are neither bg events, behaviours nor map objects: the honey trees
  (`HoneyTree_TryInteract`) and the furniture bought for the Villa (`src/overlay005/villa_furniture.c`).

# The region map: Fly, the Map of the Bag and the wall map

[Docs](../index.md) · [Implementation notes](index.md)

Read in pret/pokeplatinum at commit `79f40c4` (`src/applications/town_map/`, `include/applications/town_map/defs.h`)
and traced on the user's Spanish Platinum on 2026-12-26 (refinement of ST-75 to ST-77), from a copy of slot 1.

## Where it is

One application for the three. Its `TownMapAppData` is the running screen's data (`0x021BF880`) while it is open; the
address was `0x022BFC5C` in every trace. What was read there:

| Offset | Field |
|---|---|
| `0x00` | mode, 1 byte: 0 the Map of the Bag, 1 Fly, 2 the wall map |
| `0x08` | main state: 4 in the main loop (`TownMapAppState`) |
| `0x20`, `0x24` | the player's square, x and z |
| `0x2C` | `TownMapContext`: what can be flown to and which descriptions have their condition met |
| `0x34` | `TownMapGraphicsManager`: `showingZoomedInMap` 1 byte at `0x10`, the cursor's x and z at `0x18` and `0x1C`, the map header under it at `0x20` |
| `0x40` | the block list: a count and a pointer to 24-byte `TownMapBlock` records, 182 of them |

## What it does

- The cursor starts on the player's square. An arrow held moves it one square every few frames, diagonally too. x goes
  from 1 to 28 and z from 6 to 28.
- A square has a name only when it has a block; a block with `hiddenLocationFlags` counts only once that place is
  revealed. The name is the map header's in the main matrix. Mt. Coronet and the gate of the Fight Area are not in the
  matrix: `LoadMapName` has their squares in a table.
- `TownMapBlock`: x, z, `signpostType` (0 towns and cities, 1 routes and Eterna Forest, 2 the rest), then at the fifth
  and sixth halfwords the two paragraphs of the description, `0xFFFF` for none, and the revealing flags at the eleventh.
- The descriptions are in the text bank `TEXT_BANK_TOWN_MAP`, whose first two messages are Fly's question and the
  guide map's title. Each paragraph can have a condition: the player has been there, or a flag.
- Twenty fly destinations (`sFlyLocations`). Two of them share the Pokémon League's header, (26,17) and (26,18), and
  Pal Park's is the square (9,28) of Route 221; those three are matched by their exact square, the others by header.
- A on a square that can't be flown to does nothing and makes no sound. The wall map takes no touch, and has neither
  magnifier nor descriptions.

## Traced

- Fly from Veilstone City, player on (21,18). (21,18) has both paragraphs, (22,18) only the city's.
- Sunyshore City, not visited: name and signpost, no description; A does nothing.
- A on Hearthome City (14,21): the flight, and the character in front of its Pokémon Center.
- B goes back to the team screen from Fly's map, to the Bag from the Map, and to the overworld from the wall map.

## Traced per frame (planning of ST-75, 2026-12-26)

The same in the three maps, from slot 1, Hearthome City's Pokémon Center and its Bag:

- The map is the child of the `FieldSystem`'s process manager; its arguments are the `TownMapContext`, which its data
  point to at `0x2C`. The manager's own state (`procState`) isn't used.
- More fields. `TownMapAppData`: `0x88` the name under the cursor, a `String`. `TownMapGraphicsManager`: `0x13` the stage
  of the cursor's movement, `0x9C` the fly destinations, `0xA0` the cursor's block, 0 for none.
- The fly destinations: the count (2 bytes), at `0x08` a pointer to 0x1C-byte entries — map header at `0x00`, special
  number at `0x0A` (1 Pal Park, 2 and 3 the two squares of the Pokémon League), whether it can be flown to at `0x14`.
- Opening: state 0, 1 (the cursor is set, then the block, then the name), 3 while it fades in, with everything
  written, and 4. Closing: 6 from the frame after A or B, 8, 7, and the map is gone some thirty frames after the press.
- Moving: a square every six frames with the arrow held. In the first frame the cursor, the header and the block are the
  new ones, the stage is 2 and **the name is empty**; it is written in the next. Then stages 1 and 0, two frames each.
  When the arrow is released the name is emptied for one frame and written again, with the stage at 0.
- Fly's question is entry 0 of bank 615 of the Spanish ROM, the bank's place in `generated/text_banks.txt` counted from 0.
- The Pokémon League's header is only on its two fly squares, and Route 221's on (7,28), (8,28) and (9,28).

## The list of places (planning of ST-76, 2026-12-30)

Read from the player's Spanish ROM and from two earlier memory dumps; what comes from pret/pokeplatinum alone says so.

- **Blocks**: `data/tmap_block.dat`, file 251 of the ROM: the count, 182, and that many 24-byte `TownMapBlock`. Each square
  has one block at most. Two-byte fields: x `0x00`, z `0x02`, signpost type `0x04`, hidden place flags `0x14`.
- **Hidden places**: Fullmoon Island 1, Newmoon Island 2, Spring Path 4, Flower Paradise and Seabreak Path 8. From the
  decompilation, `TownMapAppData` keeps the revealed ones at `0x02` (2 bytes), and a block with a flag not in them has no
  name (`TownMap_GetMapBlockAtPosition`, src/applications/town_map/map_blocks.c).
- **Map header of a square**: from the decompilation, `TownMapAppData` `0x30` points to 30 by 30 two-byte headers, by rows
  (`MainMapMatrixData`). In the ROM they are entry 0 of `fielddata/mapmatrix/map_matrix.narc` (file 322).
- **Name of a header**: `sMapHeaders`, 24 bytes a header, is at `0x020E60B0` in fixed code (`0xEA0B0` in the ROM), the same
  in both dumps. Its byte `0x12` is the entry of the name in bank 433.
- Header 0 is 13 squares, which `LoadMapName` (src/applications/town_map/graphics.c) names from a table: (20,12) is the
  gate to the Fight Area, "Frente Batalla", and the other twelve Mt. Coronet.
- The squares have 63 names. Routes 204, 205, 210, 211 and 212 have two headers each with one name.
- Signpost type 0 is the 20 towns, cities and areas, with the League; type 1 the routes, the Eterna Forest and Seabreak
  Path; type 2 the rest.
- `HandleInput` reads the arrows only when no movement is queued, and none while the magnifier opens or closes
  (`zoomedInMapTransitionStage` over 1): from the decompilation.

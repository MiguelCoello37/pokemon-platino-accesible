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

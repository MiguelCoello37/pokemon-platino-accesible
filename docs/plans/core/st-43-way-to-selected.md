# Plan — P says the walking way to what J and L have selected (ST-43)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-43 — Hear with P the way to what J and L have selected](../../stories/st-43-way-to-selected.md) · **Other plans:** not decided yet

Draft: planning stopped on 2026-12-10 at Q1.

## 1. Current state

- `PointSpeech` holds the selection J, K and L move; `PointsOfMap.Read` lists every kind of it
  (`src/AccessiblePlatinum.Core/PointSpeech.cs`, `src/AccessiblePlatinum.Core/PointsOfMap.cs`).
- `OverworldView` reads the map objects (people, Poké Balls) and the land of a cell of the outdoors
  (`src/AccessiblePlatinum.Core/OverworldView.cs:68`). Nothing reads walls or water.
- `RomArchive` already reads files of the loaded ROM (`src/AccessiblePlatinum.Core/RomArchive.cs`).

### Where the game keeps walls and water

Read in `pret/pokeplatinum` (commit `79f40c4`: `include/terrain_attributes.h`, `src/terrain_attributes.c`,
`include/overlay005/land_data.h`, `src/field_map_change.c`); not yet traced in the real game.

- A tile is 2 bytes: bit 15 stops the player, the low byte is its behaviour. A cell of 32 by 32 tiles is
  `0x800` bytes at offset `0x10` of its land's file in the land data archive of the ROM.
- In the ordinary overworld RAM holds only 4 cells, the 2 by 2 window around the player
  (`LandDataManager.loadedMaps`), re-centred as the player walks: in some direction as little as 16 tiles.
- A few map load modes keep the whole matrix in RAM (`FieldSystem.terrainAttributes`); which maps use them
  isn't verified.

So a door or a connection of a town or route can be outside what RAM holds.

For the trace: the user has a save state in slot 6 on Route 203, with water, Poké Balls, ledges and
trainers (said on 2026-12-10; slots change, check it first).

## 2. Design

Waits for Q1.

## 6. Steps

Waits for Q1.

## 7. Open questions

- **Q1** — Where do the walls and water of the whole map come from? Options: A (recommended) the loaded ROM,
  with each cell's land read from the map matrix in RAM, so the paths the game opens and closes stay right.
  [Decision 0003](../../architecture/decisions/0003-read-the-rom.md), point 2, asks for a new decision
  first (architect). B: only what RAM holds, so P can't guide to what is far; that changes criteria 1 and
  6 (product owner). ST-44 and ST-45 depend on the answer too.
  The user chose A on 2026-12-10;
  [decision 0005](../../architecture/decisions/0005-terrain-from-the-rom.md) accepts it.

## 8. Decisions

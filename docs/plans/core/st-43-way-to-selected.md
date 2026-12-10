# Plan — The core says the walking way to what J and L have selected (ST-43)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-43 — Hear with G the way to what J and L have selected](../../stories/st-43-way-to-selected.md) · **Other plans:** [tool](../tool/st-43-way-to-selected.md) (the G key)

## 1. Current state

- `PointSpeech` holds the selection J, K and L move (`src/AccessiblePlatinum.Core/PointSpeech.cs:20`,
  `:51`) and orders the points by their nearest tile (`:58`); `PointsOfMap.Read` lists every kind
  (`src/AccessiblePlatinum.Core/PointsOfMap.cs:13`).
- A point of interest gives only its nearest tile (`src/AccessiblePlatinum.Core/IPointOfInterest.cs:13`).
- `OverworldView` reads the map objects (`src/AccessiblePlatinum.Core/OverworldView.cs:68`) and the land
  of a cell of the outdoors, with a fixed row of 30 cells (`:71`). Nothing reads walls or water.
- `RomArchive.TryFindMember` finds a member of an archive in the loaded ROM
  (`src/AccessiblePlatinum.Core/RomArchive.cs:57`); the file numbers are in `RomTable`
  (`src/AccessiblePlatinum.Core/RomVersions.cs:27`).
- `Steps.To` says the straight steps, sideways first (`src/AccessiblePlatinum.Core/Steps.cs:11`).
- The shortcuts are `Shortcut` (`src/AccessiblePlatinum.Core/Shortcut.cs:4`), dispatched in
  `GameSession.Press` (`src/AccessiblePlatinum.Core/GameSession.cs:73`).

### Where the game keeps walls and water

Read in `pret/pokeplatinum` (commit `79f40c4`; a clone is in `~/.cache/ap/pokeplatinum`), checked with a
script over the user's Spanish ROM and traced in the running game on 2026-12-10.

- The land data archive, `fielddata/land_data/land_data.narc`, is file **321** of the ROM (666 members).
  A member holds a cell of 32 by 32 tiles as 2 bytes each, by rows, at offset `0x10`, `0x800` bytes
  (`include/constants/field/map.h`). Bit 15 stops the player; the low byte is the tile's behaviour.
- The map matrix in RAM (`include/map_matrix.h`): width in cells (1 byte at `0x00`), height (`0x01`), and
  the land of each cell (2 bytes each, from `0xA92`), indexed `z * width + x`. The player's tile is
  counted in the same matrix, indoors too.
- Behaviours (`include/constants/field/map_tile_behaviors.h`, `src/map_tile_behavior.c`):
  - Water, the behaviours flagged surfable, is mostly **open** by bit 15: the game stops the walker by
    behaviour (`src/player_move.c`, `PlayerAvatar_WillBeOnWater`). The flag also holds for bridges over
    water, which are walked on while the player is on the bridge (`MapObject_IsOnWater`).
  - Ledges (`0x38`–`0x3B`) are blocked by bit 15.
  - Doors (`0x69`) are blocked by bit 15 and entered by pressing into them. Other warps have their own
    behaviours (`0x65` mats, `0x6A`, `0x6E` seen), some open.
  - A counter is behaviour `0x80`, blocked.
- Some behaviours stop a step in one direction (`0x30`–`0x37`, `0x49`, `0x4A`): a step is stopped when
  the tile left blocks that direction or the tile entered blocks the opposite one
  (`src/map_object_move.c`, `sub_02064004`; `src/map_tile_behavior.c`, `TileBehavior_BlocksMovement*`).
- Bike bridges (`0x76`–`0x7D`) can't be walked on (`src/player_move.c`, `PlayerAvatar_WillBeOnBikeBridge`).
- Talking across a counter: when the tile faced is a counter, the game takes the object one tile beyond
  (`src/unk_0203C954.c`, `sub_0203C9D4`).

### What the trace showed

A hidden, silent BizHawk loaded copies of the user's save states (slots 2 to 8), read the matrix and the
map objects, and held each direction from the state.

- Outdoors the matrix is 30 by 30; indoors (maps 7 and 29) it is 1 by 1, and the player's tile falls
  where the screenshot shows it.
- On Route 203 (map 344), indoors on map 29 and on map 7, where the player walked, the walk stopped
  where the ROM's terrain, or a map object, says.
- On map 7 the three attendants stand 2 tiles behind a row of `0x80`, as criterion 4 expects of a counter.
- Not traced: water, a bridge, a one-direction tile and the walk through a door.

## 2. Design

Four pieces, each with one reason to change.

- **`LandData`** (new): the 1024 tiles of one land, read from the ROM (`RomTable.LandDataFile = 321`,
  Spanish Platinum), through `IRom`.
- **`Terrain`** (new): built for one press from the map matrix in RAM (width, height, lands) and
  `LandData`, reading each cell once and only when the search reaches it. It answers *can a step go from
  this tile in this direction?* A tile outside the matrix, or in a cell with no land (`0xFFFF`), is a
  wall. Stops a step: bit 15 of the tile entered; surfable behaviour other than the bridge over water
  (D3); ledges (until ST-44); bike bridges; the one-direction behaviours, on either tile. A matrix or a
  ROM that can't be read is a result that ends in the unreadable-memory message, never "no way".
  `OverworldView` gives the matrix's size and uses its width in `ReadLand`, which outdoors is the same
  30 `HiddenPaths` reads today.
- **`WayFinder`** (new, pure): from a start tile, a step rule, the blocked tiles and the **ends**, gives
  the stretches, or none. An end is a tile and the directions in which the last step may enter it. A
  last step is taken whatever the tile's terrain or what stands on it; every other step obeys the rule
  and the blocked tiles. A breadth-first search back from the ends keeps, for each tile and direction,
  the fewest stretches of a shortest way that starts that way; the way is then rebuilt from the player,
  taking among equals the first of left, right, up, down (D6). It stops once the start's distance is
  complete.
- **`WaySentence`** (new): the stretches with the step messages (`StepsLeft`, `StepsRight`, `StepsUp`,
  `StepsDown`) joined by `Joined`; no stretch is `Here`; no way is a new message `NoWay`
  ("No hay camino" / "No way there").

Around them:

- `IPointOfInterest` gives all its tiles and whether it is reached across a counter (only a person). The
  ends of a point are its tiles, entered from any direction; for a person, also each counter tile next to
  them, entered only towards them (D7).
- Blocked: the current tile of every map object in use and not hidden, but the player, whatever map it
  belongs to; every warp event of the map; the tiles of every access of the map, hidden paths included
  (D2, D5).
- `PointSpeech` keeps the selection. A new `PressWay()` reads the map as J does, takes the selected point
  of the category, or the nearest as K does and selects it, and says the way; with none, what K says.
- `Shortcut.Way` and `GameSpeech.Way()`, dispatched in `GameSession.Press`, whose summary gains the line.

## 3. Constitution checklist

- atdd: ok
- core-puro: ok
- adaptadores-finos: n/a
- lenguaje-del-dominio: ok
- fallos-esperados-sin-excepciones: ok
- solid: ok
- god-module: ok
- magic-address: ok
- literal-speech-text: ok

## 4. Risks

Where the way can be wrong, as [decision 0005](../../architecture/decisions/0005-terrain-from-the-rom.md)
asks the plan to say:

- What the game changes on top of the ROM's terrain while it runs: gym mechanisms and other dynamic map
  features (`src/dynamic_map_features.c`).
- Bridges walked over and under, and height differences with no blocked tile: the way may cross a bridge
  where the player can only pass under it.
- Ice and sliding floors, which move the player on their own.
- Warps entered from one side (stairs, mats): the last step said may not be the press that enters.
- A connection tile that is water: the last step is taken whatever the terrain, so the way may end into
  the sea (kept so by the user, 2026-12-10).
- Bike slopes (`0xD9`, `0xDA`) pass as floor, but on foot the game pushes the player back down
  (`src/player_move.c`, `PlayerAvatar_TileMove_BikeSlope`): left for later
  ([proposals](../../proposals/index.md)), the user, 2026-12-10.
- The partner that walks behind the player in some places is a map object, so it blocks.
- A way is worked out on the tool's thread inside a key press. A map is small (a city is a few thousand
  tiles), but each new cell is a ROM read of 2 KB.

## 5. Tests

- `tests/features/ways.feature`, the scenarios of ST-43. The fake needs the matrix's width and height and
  a synthetic land data archive built from the drawing (`FakeRom`), with a counter, water and walls as
  their behaviours, and everything past the drawing blocked.
- "The way to a connection ends on its tile": the access has several tiles; put the C on the access's
  last tile so the other floor tiles of its row aren't a shorter end.
- Unit tests of `WayFinder`: ties (D6), a last step in a required direction, no way, start on an end.
- No scenario for stepping on another connection (the drawing places one): a unit test of the blocked tiles.
- Unit tests of `Terrain`: bridge over water walkable, one-direction tiles from both sides, bike bridge,
  cell with no land, matrix of width 1, unreadable ROM.

## 6. Steps

- [x] `WayFinder` and its unit tests.
- [x] `LandData`, `Terrain`, the matrix size in `OverworldView`, `RomTable.LandDataFile`; unit tests.
- [x] The fake's matrix and land data; the first scenario passes: `Shortcut.Way`, `PressWay`,
  `WaySentence`, the ends of a place.
- [x] Blocked tiles: map objects, doors, accesses; water.
- [x] People and the counter; "here", no way, nothing selected, nothing in the category.
- [x] Interrupting, outside the overworld, working it out again; every scenario of ST-43 without
  `@pending`.
- [x] On the user's game, hidden: the way from a save state, walked tile by tile by holding each stretch,
  ends where it says. Note in section 9 what water, a bridge and a door did.

## 7. Open questions

## 8. Decisions

- **D1** — The walls and water of the whole map come from the loaded ROM, each cell's land read from the
  map matrix in RAM
  ([decision 0005](../../architecture/decisions/0005-terrain-from-the-rom.md); the user, 2026-12-10).
- **D2** — No walking way is searched beyond the player's map: every access is blocked but the goal's.
- **D3** — Water is told by its behaviour, not by bit 15. A bridge over water is floor.
- **D4** — The way ends on whichever tile of the selected place or connection is reached first, not only
  the one nearest in a straight line: "No hay camino" means none of them can be walked to.
- **D5** — Doors are every warp event of the map, the closed ones too.
- **D6** — Sideways first is read move by move: left, right, up, down.
- **D7** — A counter is a second end of a person: the counter tile, entered towards them. One search
  covers both, so the shorter wins without a special case.

## 9. Implementation

- `WayFinder` searches forwards from the player, one layer of steps at a time, not backwards from the ends:
  backwards, the tiles beyond a connection's tile lie on the next map, and a goal that can't be reached
  would flood the whole outdoors. The result is the one of section 2, D4 and D6.
- A heading is `Heading`, apart from `Direction`, which is J, K and L's previous, current and next.
- "Aquí" is its own message, `WayHere`: `Here` is the lowercase one that follows a name.
- `WayOfMap` holds the ends and the blocked tiles, so `PointSpeech` only keeps the selection.
- The tests of `Terrain` go through the tool, in `WayTests`, as `HiddenPathsTests` do: the core's types stay
  internal. The ties of `WayFinder` (D6) are covered by its two scenarios, and a last step in a required
  direction by `WayTests`; it has no tests of its own.
- Holding G, a closed door drawn as floor, a Poké Ball as the goal and what stands on the map are in
  `WayTests`. With the start menu open and during a conversation G goes the way of J, K and L (ST-26), with
  no scenario of its own.
- On the user's game (hidden BizHawk, copies of the save states, 2026-12-10): the core, run over the
  dumped memory, gave the ways, and each stretch was held in the game. 13 ways ended where they said: two
  doors of Jubilife City, entered by the last step; people and a Poké Ball indoors, faced and not walked
  into; two attendants across their counter; and the stairs down of that room. On Route 203 wild Pokémon
  stopped every walk after two steps, so no long way was walked there. No water, bridge or one-direction
  tile was on any of these ways: not tried.

## 10. Review

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| 1 | generic-standards | hard | `ways.feature` | The scenarios are still `@pending` | Not a finding: the tag comes off at the close |
| 2 | standards-core, spec | judgement | this plan, section 6 | No unit tests of `WayFinder` | Recorded in section 9; the case of a required direction tested |
| 3 | standards-core | judgement | `Terrain.cs` | Takes the whole `OverworldView` for two members | Kept: the view is the one reader of the matrix, and `HiddenPaths` takes it the same way |
| 4 | generic-standards | judgement | `WayTests.cs` | The unreadable cartridge didn't check the selection | Fixed |
| 5 | generic-standards | judgement | `WayOfMap.cs` | A hidden map object had no test | Fixed |
| 6 | spec | hard | `WayFinder.cs` | A water tile of a connection can end the way | Kept, the user's choice; in section 4 |
| 7 | spec | hard | `Terrain.cs` | Bike slopes pass as floor | Left for later, the user's choice; proposal |
| 8 | spec | hard | `ways.feature` | The other-door scenario passes without blocking doors | Fixed with a test of an open door |
| 9 | spec | judgement | `ways.feature` | Selection, moving objects, held key and a Poké Ball goal untested | Fixed in `WayTests` |
| 10 | spec | judgement | story, criterion 4 | A wide connection may end on another tile than J and L count to | Criterion reworded, the user's choice |

## 11. Retro

### Planning

- Corrections: the user asked for a free key instead of P; G.
- Repeated questions: none.
- Escaped: the story's key was P, BizHawk's "Quick Load", already ruled out in ST-10; found in planning.
- Gates: `scripts/sanchin check`.
- Friction: planning stopped once for the counter (product owner) and resumed the same day.

### Delivery

- Corrections: the user kept the way into a water tile of a connection, and left bike slopes for later.
- Repeated questions: none.
- Escaped: none after the reviews.
- Gates: `dotnet test`, `dotnet format --verify-no-changes`, `scripts/sanchin check`, the end-to-end suite (21 green).
- Friction: the scenarios were written green before being seen red; run red afterwards by unplugging G. The hidden
  walk on the user's saves needed the conversations closed first.

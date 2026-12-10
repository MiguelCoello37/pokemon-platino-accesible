# Plan — P says the walking way to what J and L have selected (ST-43)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-43 — Hear with P the way to what J and L have selected](../../stories/st-43-way-to-selected.md) · **Other plans:** tool (the P key), not written yet

Draft: planning stopped on 2026-12-10 at Q2, a question for the product owner. The design below is
researched and holds apart from it.

## 1. Current state

- `PointSpeech` holds the selection J, K and L move (`src/AccessiblePlatinum.Core/PointSpeech.cs:20`,
  `:46`); `PointsOfMap.Read` lists every kind of it (`src/AccessiblePlatinum.Core/PointsOfMap.cs`).
- `OverworldView` reads the map objects (`src/AccessiblePlatinum.Core/OverworldView.cs:68`) and the land
  of a cell of the outdoors, with a fixed row of 30 cells (`:71`). Nothing reads walls or water.
- `RomArchive.TryFindMember` already finds a member of an archive in the loaded ROM
  (`src/AccessiblePlatinum.Core/RomArchive.cs:43`).
- The tool's keys are in `src/AccessiblePlatinum.Tool/ShortcutKeys.cs:33`.

### Where the game keeps walls and water

Read in `pret/pokeplatinum` (commit `79f40c4`; a clone is in `~/.cache/ap/pokeplatinum`) and checked
with a script over the user's Spanish ROM on 2026-12-10; not yet traced in the running game.

- The land data archive, `fielddata/land_data/land_data.narc`, is file **321** of the ROM (666 members).
  A member holds a cell of 32 by 32 tiles as 2 bytes each, by rows, at offset `0x10`, `0x800` bytes
  (`include/constants/field/map.h`). Bit 15 stops the player; the low byte is the tile's behaviour.
- The map matrix in RAM (`include/map_matrix.h`): width in cells (1 byte at `0x00`), height (`0x01`), and
  the land of each cell (2 bytes each, from `0xA92`), indexed `z * width + x`. The outdoor matrix is 30 by
  30. A map's own matrix is smaller, so the row of 30 of `OverworldView.ReadLand` only holds outdoors.
- In the ROM's outdoor matrix, the tiles of Twinleaf Town's access to Route 201, (110–113, 863), are
  exactly the open ones of their row.
- Behaviours in the ROM, with and without bit 15 (`include/constants/field/map_tile_behaviors.h`,
  `src/map_tile_behavior.c`):
  - Water (the behaviours flagged surfable) is mostly **open** by bit 15: the game stops the walker by
    behaviour (`src/player_move.c`, `PlayerAvatar_WillBeOnWater`).
  - Ledges (`0x38`–`0x3B`) are all blocked by bit 15.
  - Doors (`0x69`) are blocked by bit 15 and entered by pressing into them.
  - A counter is behaviour `0x80`, blocked.
- Some behaviours stop a step in one direction only (`0x30`–`0x37`, `0x49`, `0x4A`;
  `src/map_object_move.c`, `sub_02064004`).
- Bike bridges can't be walked on (`src/player_move.c`, `PlayerAvatar_WillBeOnBikeBridge`).
- Talking across a counter: when the tile faced is a counter, the game takes the object one tile beyond
  (`src/unk_0203C954.c`, `sub_0203C9D4`).

For the trace: the user has a save state in slot 6 on Route 203, with water, Poké Balls, ledges and
trainers (said on 2026-12-10; slots change, check it first).

## 2. Design

- **The terrain** (new module): says for a tile whether it can be walked into from a direction. The cell's
  land comes from the map matrix in RAM and its tiles from the ROM (file number in `RomTable`), each cell
  read once per press. A cell outside the matrix or with no land is a wall; a matrix or a ROM that can't be
  read is a result that ends in the unreadable message. Blocked: bit 15, water (D3), ledges until ST-44,
  bike bridges, and the one-direction behaviours.
- **The way** (new module, pure): the shortest path over the terrain, from the player's tile to any tile of
  the selected point (D4). Also blocked: every shown map object but the player, every door, and the tiles
  of every access of the map (D5); the goal's own tiles are entered whatever their terrain.
- **Choosing among equal ways** (D6): a breadth-first search back from the goal over (tile, direction),
  keeping the fewest stretches per distance; then rebuilt from the player, taking at each step the first of
  left, right, up, down that keeps the best way.
- **Speech:** the stretches with the messages of the steps (`Steps`), joined; "Aquí"; a new "no way"
  message.
- **P:** a new shortcut, `Keys.P` in the tool; `PointSpeech` keeps the selection and K's nearest rule and
  asks the way module for the sentence.

## 4. Risks

Where the way can be wrong, as [decision 0005](../../architecture/decisions/0005-terrain-from-the-rom.md)
asks the plan to say (not traced yet):

- What the game changes on top of the ROM's terrain while it runs: gym mechanisms and other dynamic map
  features (`src/dynamic_map_features.c`).
- Bridges walked over and under, and height differences with no blocked tile.
- Ice and sliding floors, which move the player on their own.
- The partner that walks behind the player in some places is a map object, so it blocks.

## 5. Tests

- `tests/features/ways.feature`. The acceptance suite's fake needs the matrix's width and height and a
  synthetic land data archive built from the drawing.
- "The way to a connection ends on its tile" holds only if the drawing's other floor tiles in the C's row
  aren't tiles of the same access: put the C on the access's last tile.

## 6. Steps

Waits for the story to be ready again.

## 7. Open questions

- **Q2** — Behind a counter (the Pokémon Center's nurse, the Poké Mart's clerks) there's no tile next to
  the person. The user chose on 2026-12-10 that the way ends in front of the counter, facing them. Waits
  for the criterion (product owner).

## 8. Decisions

- **D1** — The walls and water of the whole map come from the loaded ROM, each cell's land read from the
  map matrix in RAM
  ([decision 0005](../../architecture/decisions/0005-terrain-from-the-rom.md); the user, 2026-12-10).
- **D2** — No walking way is searched beyond the player's map: every access is blocked but the goal's.
- **D3** — Water is told by its behaviour, not by bit 15.
- **D4** — The way ends on whichever tile of the selected place or connection is reached first, not only
  the one nearest in a straight line: "No hay camino" means none of them can be walked to. Once there, J
  and K already say "here".
- **D5** — Doors are every warp event of the map, the closed ones too.
- **D6** — Sideways first is read move by move: left, right, up, down.

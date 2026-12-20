# Plan — J, K and L point at the furnishings, in "Aparatos y muebles" and in "Todos", and G and Shift+G end in front of them (ST-40)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-40 — Find the PC, the TV and the furniture of the map with J and L, and go to them with G and Shift+G](../../stories/st-40-furnishings.md) ·
**Other plans:** none; the tool and the launcher don't change (J, K, L, Shift+J, K, L, G and Shift+G already reach `GameSpeech`).

## 1. Current state

- `PointSpeech` (`src/AccessiblePlatinum.Core/PointSpeech.cs:11`) is the selection J, K, L, G and Shift+G move, over
  `IPointOfInterest` (`IPointOfInterest.cs:18`). It forgets the selection and the numbers on a map change
  (`PointSpeech.cs:232`) and reads the whole list on each press (`PointSpeech.cs:212`) and on each step of a walk
  (`PointSpeech.cs:152`).
- `PointsOfMap.Read` (`PointsOfMap.cs:13`) is the one module that lists every kind; `PointKind` (`Place.cs:7`) ends
  with `BlueTile`. `Category` has its rows in order at `Category.cs:18`, `Obstacles` last, and `All` names each kind
  (`Category.cs:11`). ST-38 ("Carteles") and ST-39 ("Bayas") are ready, not built, and now come after this story's
  category and depend on it.
- A way ends on any tile of the point, entered from any side (`WayOfMap.cs:57`), or across a counter. `WayFinder.Find`
  already takes, per end tile, the headings the last step may take into it, and takes that step whatever the tile's
  terrain (`WayFinder.cs:22`). `WalkEnd.Facing` (`IPointOfInterest.cs:6`) makes the walk stop one step short and press
  towards the point (`Walking.cs:72`), as for a Poké Ball.
- `Overworld.TryReadDoors` (`Overworld.cs:106`) walks the map's four kinds of events in RAM (bg, object, warp, coord) to
  find the warps; the bg events, kind 0, are passed over. `OverworldView` reads the map matrix's size and each cell's
  land (`OverworldView.cs:94`), not which map each cell belongs to.
- `Terrain` (`Terrain.cs:18`) reads each cell's tiles from the ROM's land data only when a step reaches it, and keeps
  the behaviour byte of each tile (`Terrain.cs:20`); nothing lists the tiles of a map by behaviour.
- **What A examines** (pret/pokeplatinum, commit 79f40c4): first a map object in front, then a bg event on the tile in
  front whose `playerFacingDir` allows the player's facing (`src/unk_0203C954.c:101`, `:139`); a hidden item there
  takes A while it hasn't been picked up. Then the tile in front's behaviour
  (`src/overlay005/field_control.c:652`, `Field_TileBehaviorToScript`): PC 0x83 and TV 0x86 only facing north;
  bookshelves 0xE0, 0xE1, 0xE2, 0xEA, trash can 0xE4, mart shelves 0xE5, 0xEB, 0xEC and town map 0x85 from any side.
- **Bg events with a furnishing:** 77 entries in 14 maps, found by their script's name in
  `res/field/maps/*/events.json` (TV, PC, refrigerator, kitchen sink, poster, bookshelves, the Mining Museum's
  display cases). The script's name isn't in the ROM: the ROM's event holds only a script number of its map. No
  radio is examined anywhere (no bg event, behaviour or map object), so the story dropped it (D1).
- **Traced** on 2026-12-20 on the user's game (hidden BizHawk, copy of slot 2, Solaceon Town's Pokémon Center, map
  435): no bg events; a 1 by 1 matrix whose cell has header 435; the PC on (12,2) and (12,3), 0x83 and blocked; a
  town map on (13,2) and (14,2); a bookshelf 0xE1 on 2 by 2 tiles at (3,2); a mart shelf 0xE5 behind the counter at
  (10,2) and (10,3). Written in [the furnishings note](../../implementation/furnishings.md).

## 2. Design

**Where a furnishing comes from.** Two sources, both already allowed: the map's bg events from RAM (decision 0003,
"RAM first") and the tiles' behaviours from the ROM's land data (decision 0005, point 2: an aid to moving around).

- `OverworldView.ReadBgEvents()`: the bg events, in the game's order, as `BgEvent(int Index, Tile Tile, int Type,
  IReadOnlyCollection<Heading> Sides)` — a `BgEvent` (`include/struct_defs/events.h`) is 20 bytes: script 2, type 2,
  x 4, z 4, y 4, `playerFacingDir` 2, padding 2. Type 0 facing, 1 wall sign, 2 hidden item
  (`generated/bg_event_types.txt`); dir 0 north, 1 east, 2 west, 3 south, 4 all, 5 west-east, 6 north-south
  (`generated/bg_event_dirs.txt`); a side is the heading the player faces, north `Up`. `Overworld.TryReadDoors` keeps
  the bg events' address and count, as it keeps the warps'.
- `OverworldView.ReadCellMaps()`: the map header of every cell in one read, `MapMatrix` + 6, 2 bytes each, by rows
  (`include/map_matrix.h`; 900 cells, so the land ids at 0xA92 follow). `Terrain.TilesOf(uint map, behaviours)`: every tile of
  the cells whose header is the map and whose behaviour is one of those, with it; null when a cell can't be read (D4).
- `FurnishingKinds` (a static table): by behaviour, its name and sides — 0x83 PC and 0x86 TV `Up` only; 0x85 map;
  0xE0, 0xE1, 0xE2, 0xEA and the mart shelves 0xE5, 0xEB, 0xEC bookshelf; 0xE4 trash can, all from any side.
- `FurnishingEvents` (a static table, as `NamedPeople`): by map number and bg event index, its name — the 77 entries
  of section 1, listed by `ref/pokeplatinum/res/field/maps/*/events.json` at commit 79f40c4, the Mining Museum's
  display cases as bookshelves (D2).

**Which tiles, from which sides.** For each tile: the sides of its behaviour, if a furnishing's, less the sides of a
facing or wall-sign bg event on it that isn't a furnishing (A runs that one first), plus the sides of a furnishing
bg event on it. Hidden items are left out: they aren't seen, and counting them would tell which trash can hides one
(criterion 4). A tile with no side left isn't a furnishing's.

**One furnishing per block.** Tiles with the same name that touch, up, down, left or right, are one furnishing, its
tiles and their sides together (D3): a 2-tile TV, a 2 by 2 bookshelf, a row of bookshelves. It is heard at its tile
nearest the player, as a place.

- `Furnishing : IPointOfInterest`, `PointKind.Furnishing`, `WalkEnd.Facing`, not across a counter; its key's number is
  its position on the map in the numbering order. Numbered among those with the same name, by their leftmost tile,
  then topmost (criterion 5); a name that isn't repeated has none. Furnishings never move or go, so the list is read
  once per map: `FurnishingsOfMap` keeps it until `PointSpeech.Follow` sees another map, which makes the numbers
  fixed and spares a scan of the ROM on every press and every step of a walk.
- `IPointOfInterest.LastSteps(Tile tile)`: the headings the last step of a way may take into that tile. Every other
  point gives all four; a furnishing gives its tile's sides. `WayOfMap.Ends` uses it in place of `Headings.All`. Unreachable
  furnishings stay in the list; G says "No hay camino" for them (D5).
- `Category.Furnishings` ("Aparatos y muebles", empty "No hay aparatos ni muebles") right after `Obstacles` in `Category.InOrder` (D6), and
  `PointKind.Furnishing` in `All`. Names and category texts are message ids, Spanish and English in `Messages`.
- `PointsOfMap.Read` adds the furnishings; `GameSpeech` builds `FurnishingsOfMap` with the ROM and the land data file
  and gives it to `PointSpeech`.

**Built before ST-38 and ST-39** (D6). The order is Obstáculos, Aparatos y muebles, Carteles, Bayas: ST-40 inserts
its row right after `Obstacles`, and ST-38 and ST-39 later add theirs after it, so no scenario of this story changes
when they come. ST-40 builds the bg events, `LastSteps` and `Terrain.TilesOf` itself; ST-38 (signs and mailboxes are
bg events or objects) and ST-39 (berry patches are a behaviour, 0xA0) reuse them.

## 3. Constitution checklist

- atdd: ok — the story's scenarios, red before code; the "Objetos" row of "A trash can doesn't say what it hides"
  passes on today's code and guards criterion 4
- core-puro: ok — memory and ROM reads through `IMemory` and `IRom`, the rest pure
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "furnishing" is in the glossary; "bg event" and the behaviours stay in comments and the
  implementation note
- fallos-esperados-sin-excepciones: ok — an unreadable bg event, cell or land is a null list, said as today
- solid: ok — `Furnishing`, `FurnishingsOfMap` and the two tables each one notion; `WayOfMap` gains one call
- god-module: ok — the furnishing rules stay out of `PointSpeech` and `Terrain`, which only lists tiles
- magic-address: ok — offsets, behaviours, types and dirs named and cited to the decompilation
- literal-speech-text: ok — ten message ids, Spanish and English in their tables

## 4. Risks

- **The cells' map headers outdoors** weren't traced: inside, the one cell had the map's number. Step 3 traces a town
  (Solaceon Town, from slot 2's Pokémon Center, walking out) before relying on it.
- **A tile with both sources** (a bg event on a PC behaviour, as in the Pokétch Company) follows the order A uses;
  unit tests cover each combination.
- **Joining touching tiles** may join two furnishings a sighted player sees apart, such as two shelves side by side
  (D3, the user's choice).
- The fakes of the acceptance suite write two filler bg events today (`tests/AccessiblePlatinum.Core.Acceptance/PlacesGame.cs:41`);
  they must not be furnishings, or every scenario on that map changes.

## 5. Tests

- `tests/features/furnishings.feature`, every scenario. The fakes draw "P" as a blocked 0x83 tile, "b" a blocked 0xE1
  and "t" a blocked 0xE4 (a bookshelf is examined from any side; in the feature's drawings the wall beside it and
  the edge above leave only below, as its header says); "the map has a fridge / sink / poster" puts the map on a number of `FurnishingEvents` and a
  bg event at its index; the display cabinet is a mart shelf, 0xE5. The fake map matrix writes each cell's header.
- "A poster is a furnishing, a sign isn't" needs a sign on the fake map though "Carteles" isn't built: the poster is
  map 133's bg event 2 (Veilstone's Gym, facing north), and the sign a wall-sign bg event (type 1) at an index
  `FurnishingEvents` doesn't name, which is what a sign is in the game's data. The step that places it is ST-40's;
  ST-38 reuses it when it reads signs. The scenario fails if the sign is taken for a furnishing ("Aparatos y
  muebles, 2").
- Units: `FurnishingsOfMap` — touching tiles join, apart ones don't; sides of behaviour and bg event combine, a
  non-furnishing bg event takes its sides away, a hidden item changes nothing; numbering by leftmost then topmost;
  a cell of another map isn't read. `OverworldView.ReadBgEvents` — sizes and dirs. `WayOfMap` — a PC's way never
  ends beside it.

## 6. Steps

- [x] Step 1 — Fakes and steps: the drawn characters, bg events at an index, the cells' headers, the "the map has a
  …" steps for furnishings; every scenario red for the right reason (the category doesn't exist). `@pending` stays
  until the close.
- [x] Step 2 — `ReadBgEvents` in `Overworld` and `OverworldView`, with its unit test.
- [x] Step 3 — `ReadCellMap` and `Terrain.TilesOf`, with their unit tests; trace Solaceon Town
  outdoors with `scripts/trace` and write the cells' headers into the furnishings note.
- [x] Step 4 — `FurnishingKinds`, `FurnishingEvents`, `Furnishing` and `FurnishingsOfMap`, with the unit tests of
  section 5.
- [x] Step 5 — `IPointOfInterest.LastSteps` and `WayOfMap.Ends`.
- [x] Step 6 — `PointKind.Furnishing`, `Category.Furnishings`, the messages, `PointsOfMap` and the wiring in
  `GameSpeech` and `PointSpeech`; the scenarios green.
- [x] Step 7 — By ear (criterion 10): copy the DLLs into the user's install, slot 2 (check what it holds first).

## 7. Open questions

## 8. Decisions

- **D1** — No radio is examined in Platinum, so "Radio" left the story, its scenario row and the glossary (user,
  2026-12-20: a small correction, without going back to the product owner).
- **D2** — The mart shelves and the Mining Museum's display cases are bookshelves, as the story's display cabinet;
  the shelf behind a Pokémon Center's counter counts too.
- **D3** — Touching tiles with the same name are one furnishing (user, 2026-12-20): the game doesn't say where one
  bookshelf ends, and a library would otherwise be twelve.
- **D4** — Only the cells whose header is the current map are scanned, so a town doesn't list the next route's.
- **D5** — Furnishings with no way stay in the list and G says "No hay camino" (user, 2026-12-20: hiding them would
  go against criteria 2 and 8 and change the numbers with where the player stands).
- **D6** — ST-40 is built before ST-38 and ST-39, its category right after "Obstáculos" (user, 2026-12-20, through
  the product owner, commit 77c90be), and it builds the shared pieces itself. Replaces the first D6, which built it
  after them.

## 9. Implementation

Deviations from the design:

- `Terrain.TilesOf(map, behaviours)` takes the behaviours to list, instead of every tile: a town is up to 900 cells of
  1024 tiles, and only the furnishings' behaviours are wanted.
- `OverworldView.ReadCellMaps()` reads every cell's header in one read, instead of `ReadCellMap(cellX, cellZ)` per cell.
- `IPointOfInterest.LastSteps` is a plain interface member, with the same line in `Place`, `NumberedThing`, `Person` and
  `BlueTile`: the target runtime has no default interface methods.
- `FurnishingBlocks` (joining and numbering) is its own class, apart from `FurnishingsOfMap` (reading and keeping the list).
- `FurnishingsOfMap` keeps its list until `Forget`, which `PointSpeech.Follow` calls on a map change; there is no other
  invalidation.
- The fake game shows another map for a frame when a scene is made on the map it already runs (`PlacesGame.Show`): the
  game never shows one map twice in a row, and the furnishings are read once per map.
- Traced on 2026-12-20 (hidden BizHawk, slot 2 walked out of the Pokémon Center): Solaceon Town is map 433, 30 by 30
  cells, the player's cell has header 433 (note furnishings.md). The Core run over those dumps says "Aparatos y muebles, 4"
  inside (two bookshelves, the PC, a map), "0" outside, and G to the PC ends below it.

## 10. Review

Generic review (`generic-*`) and the sanchin reviewer (`project-*`), over 17143aa..HEAD.

- `generic-standards`: unreadable furnishings fail every category ("memory unreadable"). Kept: a part missing would make
  the list wrong without saying so (plan core/st-35, D6). Not changed.
- `generic-spec`: bg events default to an empty list when the events' counts don't check. Not a bug: then `Overworld.TryRead`
  gives no view at all, so nothing is read. Not changed.
- `generic-standards`: `FurnishingKinds.Of(...)!.Value`; `Category.Furnishings` declared apart; `ReadCellMaps` on a 0 by 0
  matrix. Fixed (a skip, the declaration with the others, an empty list).
- `generic-spec`: no test of the cache on a map change, none of several bg events. Fixed (`FurnishingTests`). Unreadable
  memory returning null stays covered by the other categories' tests of the same chain.
- `generic-spec`: mart shelves behind a counter are listed and G says "No hay camino" for them. Already D2 (user).
- `project-spec`: deviations not recorded, steps unticked. Fixed (section 9, section 2, steps).
- `project-standards` (god-module): `FurnishingsOfMap` read, cache, sides and joining. Fixed: `FurnishingBlocks` split out and
  one invalidation. `Terrain.TilesOf` knowing the cells' owners: kept, it is a listing of tiles of a map.
- `project-standards` (magic-address, lenguaje-del-dominio, fallos-esperados): `CellMapSize` named, the local `furniture`
  renamed `furnishings`, the `!` removed; the fake's bg event offsets named.
- `project-spec`: `ReadBgEvents` stride with several events. Fixed (a test with five).

## 11. Retro

### Planning

- Corrections: the user first chose to hide unreachable furnishings, then kept them when told it changed the story.
- Repeated questions: none.
- Escaped: the story named a radio, which no map has; it depended on ST-38 without saying it, and the user then
  moved the category before signs and berries so it is built first (D6, replanned the same day).
- Gates: `scripts/sanchin check`.
- Friction: none; the trace kit answered where the PC is in one run.

### Delivery

- Corrections: none from the user. The reviews changed the code's shape (`FurnishingBlocks` split out) and the tests, not what is heard.
- Repeated questions: none.
- Escaped: none by the user's ear (criterion 10 checked on slot 2 and heard right). One generic finding was a false alarm (empty bg events when the counts don't check: no view exists then).
- Gates: `dotnet format`, `dotnet test` (with and without `@pending`), `scripts/sanchin check`, `scripts/dated-rules`.
- Friction: the same map number reused by a scenario's drawing after its Background showed the cache a stale list (the fake now leaves the map for a frame); `ref/st40` helper scripts of the planning kept the 77-entry table reproducible; the worktree has no ROM, so the trace kit ran from the main checkout.

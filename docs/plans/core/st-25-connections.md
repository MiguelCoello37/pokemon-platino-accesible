# Plan — The core says the connections of the map among its places (ST-25)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-25 — Hear the connections of the map among its places](../../stories/st-25-connections.md) · **Other plans:** none: the tool already passes J, K and L, and doesn't change

## 1. Current state

- `PlaceSpeech.Press` (`src/AccessiblePlatinum.Core/PlaceSpeech.cs:38`) takes the places from `MapPlaces.Of`, orders
  them by their nearest door and remembers the selected one by its first door (`_selected`, an `int`).
- `Place` holds only doors (`src/AccessiblePlatinum.Core/Place.cs:23`), and `PlaceSentence` counts the steps to a
  `Door` and numbers with `PlaceNumbered` (`src/AccessiblePlatinum.Core/PlaceSentence.cs:23`).
- `Overworld` reads `FieldSystem` up to `location` (`src/AccessiblePlatinum.Core/Overworld.cs:19`). Nothing reads the
  map's edges, and no table has the names of the towns and routes.
- ST-19's made-up scenarios put their doors on Jubilife City and Sandgem Town
  (`tests/AccessiblePlatinum.Core.Acceptance/PlacesSteps.cs`, `MadeUpTowns`), which have connections.

### How the game crosses from one map to the next

Read in `pret/pokeplatinum` (commit `79f40c4`: `src/overlay005/fieldmap.c`, `src/map_matrix.c`,
`src/field_map_change.c`, `include/map_matrix.h`, `include/field/field_system.h`, `src/terrain_collision_manager.c`):

- All the outdoors is one grid of 30 by 30 cells of 32 by 32 tiles; each cell belongs to a map. Walking into a cell of
  another map changes the map: the player's tile, the map and its events change in one call, so no frame
  has the new tile with the old map.
- Two paths appear during the game. When the overworld loads, the game changes the land of some cells: Spring
  Path's four cells are covered with land 176 until it opens, and Route 224's get new land once Seabreak Path opens.

| Structure | Field | Offset |
|---|---|---|
| `FieldSystem` | `mapMatrix` (pointer) | `0x2C` |
| `MapMatrix` | the land of each cell (2 bytes each), by rows of 30 | `0xA92` |

| Path | Cell (x, z) that tells | Land when open | Land when hidden |
|---|---|---|---|
| Spring Path, from Route 214 | (23, 22) | 161 | 176 |
| Seabreak Path, from Route 224 | (28, 15) | 119 | 115 |

Checked on 2026-12-08 in the memory kept in the user's save states of slots 3 and 6: both offsets hold, and the grid is the ROM's except
Spring Path's four cells, at 176.

### The accesses

Listed from the user's ROM on 2026-12-08, outside the repository, with the game's own rules for a step: the collision bit, the
height of the ground, the tiles that block one direction, ledges, Surf, Waterfall, Rock Climb and the bicycle's ramps.
An access counts when the player can get to it from some door of the outdoors. That left out
Pastoria City's and Route 213's shared sea, Sunyshore City's corner with Route 222, the Pokémon League's with Route 224,
the closed pockets between Routes 216 and 217, and the enclosed sea of Routes 219 to 223.

128 accesses. The tiles are those that **enter** the other map, as (x, z), already in the order of their numbers:

| From | To | Accesses |
|---|---|---|
| `JUBILIFE_CITY` (3) | `ROUTE_202` (343) | (170–177, 800) |
| | `ROUTE_203` (344) | (192, 757–760) |
| | `ROUTE_204_SOUTH` (345) | (172–175, 735), (182–183, 735) |
| `OREBURGH_CITY` (45) | `ROUTE_207` (353) | (297–302, 735) |
| `ETERNA_CITY` (65) | `ROUTE_205_NORTH` (349) | (287, 527–536) |
| | `ROUTE_211_WEST` (365) | (352, 531–535) |
| `PASTORIA_CITY` (120) | `ROUTE_212_SOUTH` (371) | (575, 844–851) |
| `SUNYSHORE_CITY` (150) | `ROUTE_223` (468) | (852–861, 735) |
| `SNOWPOINT_CITY` (165) | `ACUITY_LAKEFRONT` (340) | (351, 238) |
| `POKEMON_LEAGUE` (172) | `ROUTE_223` (468) | (841–851, 608) |
| `FIGHT_AREA` (188) | `ROUTE_230` (471) | (672, 432–437) |
| `VALLEY_WINDWORKS_OUTSIDE` (200) | `ROUTE_205_SOUTH` (347) | (223, 654–657), (223, 662–663) |
| `ETERNA_FOREST_OUTSIDE` (202) | `ROUTE_205_SOUTH` (347) | (214–215, 576) |
| | `ROUTE_205_NORTH` (349) | (256, 532–533) |
| `FUEGO_IRONWORKS_OUTSIDE` (204) | `ROUTE_205_SOUTH` (347) | (192, 587–588), (192, 592), (192, 604–605) |
| | `FLOAROMA_TOWN` (426) | (178–183, 608) |
| `STARK_MOUNTAIN_OUTSIDE` (262) | `ROUTE_227` (403) | (740–742, 256), (746–750, 256), (756–761, 256), (765–766, 256) |
| `FLOWER_PARADISE` (274) | `SEABREAK_PATH` (472) | (910–912, 224) |
| `VERITY_LAKEFRONT` (334) | `ROUTE_201` (342) | (96, 846–847), (96, 850), (96, 852–855) |
| `VALOR_LAKEFRONT` (336) | `ROUTE_213` (373) | (685–715, 800), (721, 800) |
| | `ROUTE_214` (380) | (728–731, 735) |
| | `ROUTE_222` (395) | (736, 769–770), (736, 773–774), (736, 777–778), (736, 787–793) |
| `ACUITY_LAKEFRONT` (340) | `SNOWPOINT_CITY` (165) | (352, 238) |
| | `ROUTE_217` (385) | (310–311, 256) |
| `SPRING_PATH` (341) | `ROUTE_214` (380) | (735, 706–707) |
| `ROUTE_201` (342) | `VERITY_LAKEFRONT` (334) | (95, 846–847), (95, 850), (95, 852–855) |
| | `TWINLEAF_TOWN` (411) | (110–113, 864) |
| | `SANDGEM_TOWN` (418) | (160, 843–847) |
| `ROUTE_202` (343) | `JUBILIFE_CITY` (3) | (170–177, 799) |
| | `SANDGEM_TOWN` (418) | (184–189, 832) |
| `ROUTE_203` (344) | `JUBILIFE_CITY` (3) | (191, 757–760) |
| `ROUTE_204_SOUTH` (345) | `JUBILIFE_CITY` (3) | (172–175, 736), (182–183, 736) |
| `ROUTE_204_NORTH` (346) | `FLOAROMA_TOWN` (426) | (168, 671), (170–172, 671) |
| `ROUTE_205_SOUTH` (347) | `VALLEY_WINDWORKS_OUTSIDE` (200) | (224, 654–657), (224, 662–663) |
| | `ETERNA_FOREST_OUTSIDE` (202) | (214–215, 575) |
| | `FUEGO_IRONWORKS_OUTSIDE` (204) | (191, 587–588), (191, 592), (191, 604–605) |
| | `FLOAROMA_TOWN` (426) | (191, 659–662) |
| `ROUTE_205_NORTH` (349) | `ETERNA_CITY` (65) | (288, 527–536) |
| | `ETERNA_FOREST_OUTSIDE` (202) | (255, 532–533) |
| `ROUTE_206` (350) | `ROUTE_207` (353) | (302–307, 704) |
| `ROUTE_207` (353) | `OREBURGH_CITY` (45) | (297–302, 736) |
| | `ROUTE_206` (350) | (302–307, 703) |
| `ROUTE_209` (356) | `SOLACEON_TOWN` (433) | (557–563, 671) |
| `ROUTE_210_SOUTH` (362) | `ROUTE_210_NORTH` (363) | (563–565, 543) |
| | `ROUTE_215` (382) | (576, 592–603) |
| | `SOLACEON_TOWN` (433) | (557–563, 640) |
| `ROUTE_210_NORTH` (363) | `ROUTE_210_SOUTH` (362) | (563–565, 544) |
| | `CELESTIC_TOWN` (442) | (479, 528–532) |
| `ROUTE_211_WEST` (365) | `ETERNA_CITY` (65) | (351, 531–535) |
| `ROUTE_211_EAST` (366) | `CELESTIC_TOWN` (442) | (448, 526–530) |
| `ROUTE_212_NORTH` (367) | `ROUTE_212_SOUTH` (371) | (456–461, 832) |
| `ROUTE_212_SOUTH` (371) | `PASTORIA_CITY` (120) | (576, 844–851) |
| | `ROUTE_212_NORTH` (367) | (456–461, 831) |
| `ROUTE_213` (373) | `VALOR_LAKEFRONT` (336) | (685–715, 799), (721, 799) |
| `ROUTE_214` (380) | `VALOR_LAKEFRONT` (336) | (728–731, 736) |
| | `SPRING_PATH` (341) | (736, 706–707) |
| `ROUTE_215` (382) | `ROUTE_210_SOUTH` (362) | (575, 592–603) |
| `ROUTE_216` (383) | `ROUTE_217` (385) | (304–305, 383) |
| `ROUTE_217` (385) | `ACUITY_LAKEFRONT` (340) | (310–311, 255) |
| | `ROUTE_216` (383) | (304–305, 384) |
| `ROUTE_219` (391) | `SANDGEM_TOWN` (418) | (180–185, 863) |
| | `ROUTE_220` (467) | (168–181, 896) |
| `ROUTE_221` (392) | `ROUTE_220` (467) | (223, 903–905), (223, 908–916), (223, 921–924) |
| `ROUTE_222` (395) | `VALOR_LAKEFRONT` (336) | (735, 769–770), (735, 773–774), (735, 777–778), (735, 787–793) |
| `ROUTE_224` (399) | `SEABREAK_PATH` (472) | (910–912, 479) |
| `ROUTE_225` (400) | `SURVIVAL_AREA` (450) | (640, 333–337) |
| `ROUTE_227` (403) | `STARK_MOUNTAIN_OUTSIDE` (262) | (740–742, 255), (765–766, 255) |
| | `ROUTE_226` (469) | (748–757, 320) |
| `ROUTE_228` (406) | `ROUTE_229` (407) | (784–787, 416) |
| `ROUTE_229` (407) | `ROUTE_228` (406) | (784–787, 415) |
| | `RESORT_AREA` (457) | (802–804, 448) |
| | `ROUTE_230` (471) | (767, 436–437) |
| `TWINLEAF_TOWN` (411) | `ROUTE_201` (342) | (110–113, 863) |
| `SANDGEM_TOWN` (418) | `ROUTE_201` (342) | (159, 843–847) |
| | `ROUTE_202` (343) | (184–189, 831) |
| | `ROUTE_219` (391) | (180–185, 864) |
| `FLOAROMA_TOWN` (426) | `FUEGO_IRONWORKS_OUTSIDE` (204) | (178–183, 607) |
| | `ROUTE_204_NORTH` (346) | (168, 672), (170–172, 672) |
| | `ROUTE_205_SOUTH` (347) | (192, 659–662) |
| `SOLACEON_TOWN` (433) | `ROUTE_209` (356) | (557–563, 672) |
| | `ROUTE_210_SOUTH` (362) | (557–563, 639) |
| `CELESTIC_TOWN` (442) | `ROUTE_210_NORTH` (363) | (480, 528–532) |
| | `ROUTE_211_EAST` (366) | (447, 526–530) |
| `SURVIVAL_AREA` (450) | `ROUTE_225` (400) | (639, 333–337) |
| | `ROUTE_226` (469) | (672, 323–324), (672, 337–339) |
| `RESORT_AREA` (457) | `ROUTE_229` (407) | (802–804, 447) |
| `ROUTE_220` (467) | `ROUTE_219` (391) | (168–181, 895) |
| | `ROUTE_221` (392) | (224, 903–905), (224, 908–916), (224, 921–924) |
| `ROUTE_223` (468) | `SUNYSHORE_CITY` (150) | (852–861, 736) |
| | `POKEMON_LEAGUE` (172) | (841–851, 607) |
| `ROUTE_226` (469) | `ROUTE_227` (403) | (748–757, 319) |
| | `SURVIVAL_AREA` (450) | (671, 323–324), (671, 337–339) |
| `ROUTE_230` (471) | `FIGHT_AREA` (188) | (671, 432–437) |
| | `ROUTE_229` (407) | (768, 436–437) |
| `SEABREAK_PATH` (472) | `FLOWER_PARADISE` (274) | (910–912, 223) |
| | `ROUTE_224` (399) | (910–912, 480) |

Every access is a straight line. Stark Mountain has four towards Route 227 and only two back: the other
two are ledges, jumped down.

## 2. Design

No contract changes: `Shortcut` and `GameSession.Press` stay as they are.

- `Tile` (new, value) — x and z, with `StepsFrom`. `Door` has one in place of its x and z.
- `Access` (new) — the map it leads to and its line of tiles, with the nearest tile to the player.
- `Connections` (new, data) — the table of §1: the accesses of each map, in order.
- `HiddenPaths` (new, data) — the second table of §1: for an access of a map, the cell and the land that show it open.
- `Overworld` reads `mapMatrix` with the other pointers, and `OverworldView.ReadLand(cellX, cellZ)` gives a cell's land, or null
  when it can't be read. It is asked only on a press on Routes 214 and 224. The pointer doesn't take part in telling the
  overworld apart. One that leaves main RAM counts as memory that can't be read.
- `MapConnections` (new, pure) — from a map, and whether each hidden path is open, to its connections as `Place`s:
  one per access, numbered among those to the same map, with no number when there is only one.
- `ConnectionNames` (new, data) — the `PlaceNameId` of each map a connection leads to. The texts go in `PlaceNames`, as
  every place's name: §5 has those that aren't a route. 202 is `OutsideEternaForest`, its own id.
- `Place` — its name, its number, its tiles or access behind one `NearestTile(Tile player)`, and what it is remembered by:
  its kind (door or connection) with its first door, or its access's position in the map's table.
- `PlaceSpeech` — joins `MapPlaces` and `MapConnections` in one list, ordered by steps; equal ones, the doors first, then by
  position. Land that can't be read is `MemoryUnreadable`, and the selection stays.
- `PlaceSentence` — takes the tile in place of the door, and numbers a connection with `MessageId.AccessNumbered`: "{0}, acceso {1}",
  "{0}, access {1}".

"Aquí" can't be heard of a connection: its tiles belong to the other map (§1).

## 3. Constitution checklist

- atdd: ok — the story's scenarios; unit tests only for the tables
- core-puro: ok — the tables are code
- adaptadores-finos: n/a — the tool doesn't change
- lenguaje-del-dominio: ok — "connection" and "access" are in the glossary; the layout keeps the game's names
- fallos-esperados-sin-excepciones: ok — land that can't be read is said on the press
- god-module: ok — the data, the numbering, the names and the speech are separate
- magic-address: ok — offsets, cells, lands and map numbers are named and cite their source
- literal-speech-text: ok — every name has a `PlaceNameId`, and the number a `MessageId`

## 4. Risks

- **Some accesses lead to a corner with no way on**: three of the four between Route 222 and Valor Lakefront, the second between Jubilife
  City and Route 204, one between Route 204 and Floaroma Town. From inside the larger map they are heard too. The
  user wants them all (D4).
- **The two hidden paths can't be checked by ear yet**: the user's game is far from them. Only their hidden state was seen in memory.
- **ST-21 is in progress** in another worktree and adds messages too: expect a small conflict in `MessageId` and `Messages`.

## 5. Tests

`tests/features/connections.feature`. ST-19's scenarios stay as written; their steps change:

- `MadeUpTowns` moves to maps with no connections: the first to Canalave City (33), the second to Veilstone City (132). The doors still lead to
  the same buildings. "A door that is out of use" is Canalave's, (59, 712), in `WhenTheGameMovesTheMartsDoor`.
- `PlacesGame` writes `mapMatrix` at `0x2C` and the grid, with plain numbers. Both paths are hidden unless a scenario opens them.
- Crossing to another map is one frame, with no frames out of the overworld in between: not `GoTo`, which is for doors.
- "A person stands between the player and Route 201" writes the object event's tile there.
- "At the edge with" another map stands the player one tile before the access, on tiles written by hand in the
  steps, not taken from `Connections`.
- `GameDoors` has only the maps with doors: those without, as Routes 202 and 219, take their number from `MapKinds` and no doors.

Unit tests: 128 accesses; each map's accesses to one destination are sorted and leave a gap between them; each access has
its opposite one tile away, except Stark Mountain's two ledges; every destination has a name.
`EveryNameHasItsText` covers the texts.

The names that aren't a route, read from the ROM's Spanish texts and the decompilation's English ones:

| Map | Spanish | English |
|---|---|---|
| 3, 45, 65 | Ciudad Jubileo, Ciudad Pirita, Ciudad Vetusta | Jubilife City, Oreburgh City, Eterna City |
| 120, 150, 165 | Ciudad Pradera, Ciudad Marina, Ciudad Puntaneva | Pastoria City, Sunyshore City, Snowpoint City |
| 411, 418, 426 | Pueblo Hojaverde, Pueblo Arena, Pueblo Aromaflor | Twinleaf Town, Sandgem Town, Floaroma Town |
| 433, 442 | Pueblo Sosiego, Pueblo Caelestis | Solaceon Town, Celestic Town |
| 172, 188 | Liga Pokémon, Zona de Combate | Pokémon League, Fight Area |
| 450, 457 | Zona Sobrevivir, Zona de Descanso | Survival Area, Resort Area |
| 200, 204 | Valle Eólico, Forja Fuego | Valley Windworks, Fuego Ironworks |
| 202 | Exterior del Bosque Vetusto | Outside Eterna Forest |
| 262, 274 | Montaña Dura, Paraíso Floral | Stark Mountain, Flower Paradise |
| 334, 336, 340 | Orilla Veraz, Orilla Valor, Orilla Agudeza | Verity Lakefront, Valor Lakefront, Acuity Lakefront |
| 341, 472 | Vía Manantial, Vía Costera | Spring Path, Seabreak Path |

A route is "Ruta 201" ("Route 201"); in two parts, "Ruta 204 sur" ("Route 204 south").

By ear, from the launcher, with NVDA and the save state in slot 3 (F3), in Twinleaf Town:

1. L until "Ruta 201", and walk there with K. The last step is "1 arriba", never "aquí".
2. Across the edge, K: "Pueblo Hojaverde, 1 abajo".
3. On Route 201, L all around: Orilla Veraz with its three accesses, and Pueblo Arena.

The end-to-end suite gets no scenario: it presses no keys. It must stay green.

## 6. Steps

- [x] 1 — ST-19's made-up scenarios on maps with no connections, still green.
- [x] 2 — The new steps and `PlacesGame`'s grid. ST-25's scenarios are red because no connection is heard.
- [x] 3 — `Tile`, and `Place` with what it is remembered by. ST-19 still green.
- [x] 4 — `Access`, `Connections`, `ConnectionNames` and the texts, with their unit tests.
- [x] 5 — `MapConnections`, the joined list, and the numbered accesses. Green but for the hidden paths.
- [x] 6 — `mapMatrix`, `ReadLand` and `HiddenPaths`. All green; `dotnet test` and `dotnet format --verify-no-changes` clean.
- [x] 7 — `stack.md`: the checks by ear of §5 under "Hear the places".
- [x] 8 — On Windows: the launcher built, the end-to-end suite green, and the checks with the user.

## 7. Open questions

None.

## 8. Decisions

On 2026-12-08. D3 and D4 are the user's; the others, the tech lead's.

- **D1** — The accesses are a table of the project's, as ST-19's closed doors (its D6): decision 0003 doesn't allow reading the ROM's
  maps while playing, and the tiles in memory cover only the four cells around the player.
- **D2** — The names are in the project's table, as ST-19's D2: decision 0003 lets the ROM give words only for what is on screen, and
  the name of the next map isn't.
- **D3** — A hidden path is heard only once the game has opened it (criterion 10). It is told by the land in memory, not by the saved flag:
  that is the ground the player is walking on.
- **D4** — Accesses that lead to a corner with no way on are heard and numbered like the rest.
- **D5** — One story: the data is already listed here, and the eight steps fit the 2 days.

## 9. Implementation

On 2026-12-08. Deviations from §2 and §5, none of them a change of design:

- `IsExternalInit` (internal): the core targets netstandard2.0, which lacks the type records need. `Tile`, `PlaceKey` and
  `HiddenPath` are records for their value equality.
- `OutdoorMaps` (new) names the map numbers the three tables share, as magic-address asks.
- `Tile`, `Access`, `Connections`, `ConnectionNames` and `OutdoorMaps` are public, as `ClosedDoors` and `DoorNames`: the
  acceptance project's unit tests see only public types.
- `Access` gives its `Tiles`; `Place.NearestTile` picks among them for doors and accesses alike, so there is one nearest tile.
- `HiddenPaths.StillHiddenFrom(view)` reads the lands and decides, not `PlaceSpeech` (review R1).
- `ConnectionsSteps` writes the map numbers and tiles by hand, so a wrong core table can't pass (review R5).
- The read of `mapMatrix` landed with step 3, and land that can't be read has a test in `HiddenPathsTests`, in the
  manner of `MovesMenuTests` (review R14).

## 10. Review

On 2026-12-08, over `520da14...` (the branch point). The user kept R7 as it is and left the rest to the developer, who took
every proposed action: R1, R2, R5, R8, R10, R14 and R16 fixed; the others justified as written.

| # | Source | Kind | Where | Finding | Proposed action |
|---|---|---|---|---|---|
| R1 | standards-core | hard | `PlaceSpeech.cs` `StillHidden` | god-module: the rule of when a hidden path is still hidden lives in the speech | fix: into `HiddenPaths` |
| R2 | standards-core | hard | `HiddenPaths.cs`, `OverworldView.ReadLand` | lenguaje-del-dominio: "hidden path" is a new term with no glossary entry; "cell" and "land" too | fix: glossary entry for hidden path; cell and land are the game's memory layout, as offsets |
| R3 | standards-core | judgement | `HiddenPaths.cs`, `Connections.cs` | magic-address: cells, lands and tiles cite the plan, not pret or the ROM | justify: they were read from the ROM and memory, outside pret; §1 is their source, as ST-19's closed doors |
| R4 | standards-core | judgement | `OutdoorMaps`, `ConnectionNames`, `Connections`, `PlaceNames` | a new outdoor map touches four tables | justify: the outdoors are fixed by the game; each table has one reason to change |
| R5 | standards-core | judgement | `ConnectionsSteps.cs:17` | the reason given for the steps' own map numbers no longer holds | fix: record the real reason, a wrong core table can't pass |
| R6 | generic-standards, spec | judgement | `connections.feature:110`, `ConnectionsSteps.cs:141` | the person in the way can't fail today: nothing reads people for places | justify: it guards against a future filter by reachability |
| R7 | generic-standards | judgement | `PlaceSpeech.cs:53` | on Routes 214 and 224, land that can't be read silences the doors too | justify: §2 says so; it is what ST-19 does with doors that can't be read |
| R8 | generic-standards | judgement | `Access.cs`, `Place.cs:40` | an access with its first tile after its last would have no tiles, and `NearestTile` would throw | fix: a table test that every access runs forward |
| R9 | generic-standards | judgement | `MapConnections.cs:24` | `!.Value` would throw for a destination with no name | justify: `EveryMapAConnectionLeadsToHasAName` covers it |
| R10 | generic-standards | judgement | `PlaceSentence.cs:8`, `PlaceSpeech.cs:7` | the comments speak only of doors and ST-19 | fix |
| R11 | standards-core | judgement | `IsExternalInit.cs` | a polyfill only for three records | justify: records give value equality for free; the polyfill is internal |
| R12 | spec | hard | `connections.feature` | the scenarios are still `@pending` | none: the tag comes off in the close commit |
| R13 | spec | judgement | `connections.feature:103` | the water scenario checks the table, not logic | justify: the table is the behaviour; it fails if a sea access is missing |
| R14 | spec | judgement | `PlaceSpeech.StillHidden` | no scenario for land that can't be read | fix: a scenario, as ST-19 has for doors |
| R15 | spec | judgement | `OverworldView.ReadLand` | only the pointer is checked against main RAM | justify: the read beyond it fails and is the same "can't read" |
| R16 | spec | judgement | `places.feature:44` | "A map with no places" now also stands for ST-25's criterion 1 | fix: cite ST-25 AC 1 on it |
| R17 | spec | judgement | `Connections.cs` | no Route 218, 208 or Veilstone connections | none: those are crossed through gates, doors of ST-19; the walk of §1 found no edge |
| R18 | spec | judgement | `connections.feature` | holding and interrupting aren't covered for a connection | justify: one code path with places, covered by ST-19 |

## 11. Retro

### Planning

- Corrections: none; the user took both recommendations.
- Repeated questions: none.
- Escaped: the story didn't say what happens with the two paths the game hides. The user decided it here, and the tech lead
  wrote criterion 10 and its scenario with their approval, without sending the story back.
- Gates: `scripts/sanchin check`.
- Friction: none; walking the whole outdoors with the game's rules settled which accesses of the sea can be reached, and the
  save states gave the memory layout with no need to run BizHawk.

### Delivery

- Corrections: none; the user took the recommendation on R7 and left the internal findings to the developer.
- Repeated questions: none.
- Escaped: none found by ear. The review found the hidden-path rule placed in the speech (R1) and a term missing from the
  glossary (R2); the plan's §2 named `HiddenPaths` as data only, which invited it.
- Gates: `dotnet format --verify-no-changes`, `dotnet test` (840 with `@pending`), the end-to-end suite on Windows (21), the
  launcher built, `scripts/sanchin check`.
- Friction: the core targets netstandard2.0, so records needed `IsExternalInit` and `MinBy` wasn't there; a plan that
  adds a record could say so. Two reviewer sub-agents gave 18 findings, 7 of them fixed; the spec review checked all 128
  accesses against §1.

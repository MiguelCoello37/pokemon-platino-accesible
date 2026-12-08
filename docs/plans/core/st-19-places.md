# Plan — The core says the places of the map and goes through them (ST-19)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-19 — Go through the places of the map with J and L](../../stories/st-19-places.md) · **Other plans:** [tool](../tool/st-19-places.md)

## 1. Current state

- `GameSession.Press` knows two shortcuts, T and C
  (`src/AccessiblePlatinum.Core/GameSession.cs:56`).
- The only reader of the overworld is `StartMenu`, through `AddressTable.ScreenData`
  (`src/AccessiblePlatinum.Core/StartMenu.cs:51`). Nothing reads the map or where the
  player stands.

### How the game keeps the doors

Read in `pret/pokeplatinum` (commit `79f40c4`: `include/field/field_system.h`,
`include/location.h`, `include/struct_defs/events.h`, `src/map_header_data.c`,
`src/overlay005/fieldmap.c`, `include/savedata.h`, `include/savedata_misc.h`):

| Structure | Field | Offset |
|---|---|---|
| `FieldSystem` | `saveData`, `mapHeaderData`, `location` (pointers) | `0x0C`, `0x14`, `0x1C` |
| `Location` | `mapHeaderID`, `x`, `z` (4 bytes each): the map and the player's tile | `0x00`, `0x08`, `0x0C` |
| `MapHeaderData` | how many bg, object, warp and coord events (4 bytes each) | `0x00` |
| | where each kind starts (pointers; 0 when there are none) | `0x10` |
| | the events: each kind is its count (4 bytes), then its entries | `0x20` |
| events | size of a bg, object, warp and coord event | `0x14`, `0x20`, `0x0C`, `0x10` |
| `WarpEvent` | `x`, `z`, `destHeaderID`, `destWarpID` (2 bytes each) | `0x00` |
| `SaveData` | the body; the page of `MiscSaveBlock`, number 10: its `pageID` and `location` | `0x14`; `0x200C4`, `0x200CC` |
| | the page of `PlayerSave`, number 1: its `pageID` and `location` | `0x20034`, `0x2003C` |
| `PlayerSave` | `info.gender` (1 byte): 0 a boy, 1 a girl | `0x1C` |
| `MiscSaveBlock` | `rivalName`: up to 8 characters, ended by `0xFFFF` | `0x724` |

- A door is a warp event. Outdoors the tiles count across all Sinnoh; indoors, from the
  room's corner. The map's number and its events change in the same frame.
- The player enters a building by stepping into its door's tile, and leaves by standing
  on the exit's tile and pressing towards the street: that is "aquí".
- 593 maps, at most 20 doors each. Their names in the decompilation
  (`generated/map_headers.txt`, in the order of their numbers) tell what each one is
  and its floor: `_POKECENTER_`, `_MART`, `_HOUSE`, `_1F`, `_B1F`, `_ELEVATOR`. With the map's type
  (town, outdoors, indoors, cave) they settle every stair of the buildings.
- **A door works only on a tile that lets the player through.** The tile's behaviour, in the ROM's
  `land_data`, is a door, stairs, an entrance, an escalator or a panel (`0x5E`, `0x5F`, `0x62` to
  `0x65`, `0x67`, `0x69` to `0x6F`). Listed for every door of the ROM: 41 doors of maps
  in use are on any other tile and can never be walked through. They are the two of Jubilife City, those to
  `UNUSED_` maps, what Platinum kept of Diamond's gyms in Eterna and Hearthome, the ways back in the Pokémon League,
  and a few more.
- **Scripts move the doors not in use** (`SetWarpEventPos`) to such a tile, always: Lake
  Verity is two maps, with high and low water, and the lakefront keeps one pair of doors at z 843
  and the other, in a wall, at z 840. The same at the other lakes, Route 214, Route 228, Iron Island,
  Mt. Coronet and Spear Pillar, and for doors still closed (Canalave's inn, the windworks).

The 41 doors that never work, by map:

| Map | Tiles (x, z) |
|---|---|
| `JUBILIFE_CITY` (3) | (128, 736), (129, 736) |
| `JUBILIFE_CITY_SOUTH_HOUSE_2F` (20) | (0, 0) |
| `JUBILIFE_CITY_CONDOMINIUMS_2F` (25) | (0, 0) |
| `OREBURGH_CITY_NORTHWEST_HOUSE_2F` (51) | (1, 1) |
| `OREBURGH_CITY_NORTH_HOUSE_2F` (55) | (1, 1) |
| `OREBURGH_CITY_EAST_HOUSE_2F` (62) | (1, 1) |
| `ETERNA_CITY_GYM` (67) | (11, 0) |
| `ETERNA_CITY_CONDOMINIUMS_3F` (78) | (1, 1) |
| `HEARTHOME_CITY_GYM_ENTRANCE_ROOM` (88) | (11, 7), (12, 7) |
| `HEARTHOME_CITY_GYM_LEADER_ROOM` (91) | (1, 17), (3, 17), (5, 17) |
| `SUNYSHORE_CITY` (150) | (832, 750), (832, 751) |
| `POKEMON_LEAGUE_ELEVATOR_TO_AARON_ROOM` (176) | (4, 15) |
| `POKEMON_LEAGUE_AARON_ROOM` (177) | (8, 11) |
| `POKEMON_LEAGUE_ELEVATOR_TO_BERTHA_ROOM` (178) | (4, 15) |
| `POKEMON_LEAGUE_BERTHA_ROOM` (179) | (8, 11) |
| `POKEMON_LEAGUE_ELEVATOR_TO_FLINT_ROOM` (180) | (4, 15) |
| `POKEMON_LEAGUE_FLINT_ROOM` (181) | (8, 11) |
| `POKEMON_LEAGUE_ELEVATOR_TO_LUCIAN_ROOM` (182) | (4, 15) |
| `POKEMON_LEAGUE_LUCIAN_ROOM` (183) | (8, 11) |
| `POKEMON_LEAGUE_ELEVATOR_TO_CHAMPION_ROOM` (184) | (4, 23) |
| `POKEMON_LEAGUE_CHAMPION_ROOM` (185) | (8, 18) |
| `POKEMON_LEAGUE_HALLWAY_TO_HALL_OF_FAME` (186) | (5, 23) |
| `POKEMON_LEAGUE_HALL_OF_FAME` (187) | (8, 15) |
| `PAL_PARK` (251) | (24, 52), (25, 52) |
| `GALACTIC_HQ_1F` (305) | (41, 14) |
| `LAKE_VALOR` (315) | (51, 7), (51, 8) |
| `LAKE_ACUITY` (318) | (11, 50), (12, 50) |
| `PAL_PARK_LOBBY` (393) | (7, 7) |
| `BATTLE_FRONTIER` (559) | (23, 34), (36, 62), (60, 62), (73, 34) |
| `DISTORTION_WORLD_1F` (573) | (31, 53) |

The tiles where the scripts leave a door out of use:

| Map | Tiles (x, z) |
|---|---|
| `CANALAVE_CITY` (33) | (59, 712) |
| `VALLEY_WINDWORKS_OUTSIDE` (200) | (243, 650) |
| `MT_CORONET_6F` (215) | (1, 5) |
| `MT_CORONET_1F_NORTH_ROOM_2` (217) | (17, 16) |
| `IRON_ISLAND_B3F` (294) | (17, 1) |
| `VALOR_CAVERN` (316) | (10, 29) |
| `VERITY_LAKEFRONT` (334) | (80, 840), (81, 840) |
| `VALOR_LAKEFRONT` (336) | (713, 760), (713, 761) |
| `ACUITY_LAKEFRONT` (340) | (305, 229), (306, 229) |
| `ROUTE_214` (380) | (710, 670) |
| `ROUTE_228` (406) | (783, 339) |
| `SURVIVAL_AREA` (450) | (652, 336) |

### In the user's ROM

Traced on 2026-12-08 on a hidden BizHawk 2.11.1, from a copy of the save state in slot 3:

- Every offset is as above. Twinleaf Town is map 411, with its four doors in this order:
  rival's (105, 875), player's (116, 885), northeast (116, 875), southwest (106, 885).
- The check of §2 held in each frame in the town, with the start menu open and in the
  rival's house (map 412), and never while the game faded or in the start menu's first screen, for 270 frames.
- `x` and `z` change once per step, when the step begins. Entering the house: 58 frames with no
  overworld, then the new map with its own doors. Never a mix of the two.
- The rival's name was read whole. The player's gender was read from the save state in slot 3: the page is
  where the table says, with the player's name before it and the language after it (7, Spanish).
- The ROM's own table of maps has the 593 in the decompilation's order: each one's text bank matches.

The names the Spanish game shows, read from the ROM's texts. Signs: "Laboratorio Pokémon",
"Edificio Jubileo", "Poké-reloj S.A.", "Dojo PKMN", "Jubileo TV", "Terminal Global". Areas:
"Lago Veraz", "Caverna Veraz", "Senda Desolada", "Puerta Pirita", "Bosque Vetusto", "Prado Aromaflor", "Lago
Valor", "Lago Agudeza", "Isla Plenilunio", "Isla Lunanueva", "Fuente Despedida". Rooms, as the TV
station's staff call them: "Sala de Clasificación de Grupo", "Sala de Clasificación Global".

## 2. Design

### The contract with the tool

`Shortcut` gets `PreviousPlace`, `SelectedPlace` and `NextPlace`. `GameSession.Press` doesn't change
its signature.

### Modules

- `Overworld` (new, static) — the layout of §1. `static bool TryRead(IMemory, AddressTable, out
  OverworldView? view)`, as `RowanScreen.TryRead`: false when the memory can't be read; a null view when the
  running screen isn't the overworld. It is the overworld when the four event pointers are
  exactly where the counts put them, and no kind has more events than fit. `ReadDoors`,
  `ReadRivalName` and `ReadPlayerGender` are asked only on a press.
- `OverworldView` (new) — the map, the player's tile and where the doors are.
- `MapKinds` (new, data) — for each map with doors its kind (outdoors, natural area, Pokémon Center, Poké
  Mart, building, cave, lift) and its floor, one line per map with its name in the decompilation.
  Made once from the decompilation's names and types, then read by eye. By hand: the windworks, the
  ironworks, the Old Chateau and Snowpoint Temple are buildings and Celestic Town's is a cave,
  whatever their type; Newmoon Island is outdoors; the Galactic warehouse is on floor 1.
- `ClosedDoors` (new, data) — the tiles of §1 where a door can't be walked through, by map: the 41, and
  those where the scripts put a door.
- `PlaceNames` (new, data) — the reviewed names as `PlaceNameId`, with one text table per language through
  `Translations`: by the map a door leads to, seen from outside; by room; and by the pair of maps
  for the exits and gates that say where they lead. Their English is the English game's.
- `DoorNames` (new, pure) — the name of a door, from the map it is on and the one it leads to. The first that applies:
  1. The pair has a reviewed name: the gate to Route 218, Oreburgh Gate and Ravaged Path.
  2. It leads to a named room: the room. It is on one: "Salida al Centro Pokémon" in the Union Room,
     "Salida a Jubileo TV" in the others.
  3. On a lift: "Salida".
  4. Outdoors, or on a natural area towards a building or a cave: the reviewed name, the area's,
     "Centro Pokémon", "Tienda Pokémon", "Cueva", or "Edificio" for the rest (criterion 14: also the houses
     beyond Jubilife City).
  5. Towards outdoors or a natural area: "Salida". Towards a lift: "Ascensor".
  6. Both maps with a floor, and different: the stairs up or down.
  7. "Puerta" in a building, "Paso" in a cave.
- `MapPlaces` (new, pure) — from the map, its doors and those modules to its places: drops the closed
  doors, joins those that are one place, and numbers the repeated names in the order
  the game keeps the doors. Two doors are one place (criterion 9) on the same tile; or when they lead to the same
  map and are on touching tiles, or go from outdoors or a natural area into a building or a lift, or are
  exits of a building to outdoors or a natural area with the same z, that is, in the same wall (D7). That gives "Casa 1" to the northeast house, wherever the player is.
- `PlaceSpeech` (new) — the selected place, what the three keys do, and what is said.
- `MessageId`: the generic names, "Salida", the stairs, the lift, the steps in each direction,
  "aquí", "No hay lugares", "Ahora no".

### What the keys do

1. Memory that can't be read: `MemoryUnreadable`. Not the overworld: "Ahora no", and the selected place is kept.
2. The places are read again at each press. None: "No hay lugares".
3. They are ordered by the steps to their nearest door; equal ones, as the game keeps
   them. With none selected, or the selected one gone, the first. Otherwise L takes the
   next one, J the one before, both going round, and K the same.
4. The place is said interrupting. T never reads it: `GameSpeech.Repeat()` doesn't change.

After each frame `PlaceSpeech` looks only at the map's number: another map, in the overworld,
leaves none selected. So leaving a town and coming back with no press in between
selects none (criterion 5), and a battle or the Bag keeps it.

## 3. Constitution checklist

- atdd: ok — the story's scenarios; unit tests only for the tables
- core-puro: ok — the tables are code, nothing is read from disk
- adaptadores-finos: n/a — in the tool's plan
- lenguaje-del-dominio: ok — "place" is in the glossary; the layout module keeps the game's names
- fallos-esperados-sin-excepciones: ok — unreadable memory is said on a press; in a frame nothing is said, as for C
- god-module: ok — layout, data, the names, the list of places and the speech are separate
- magic-address: ok — no new address; offsets and map numbers are named and cite their source
- literal-speech-text: ok — every name and message has an id; the rival's name is the game's text

## 4. Risks

- **A hidden door is heard before it opens**: the one to Rotom's room in Eterna City's Galactic building is on a
  door's tile from the start. Beyond Jubilife City, for the review of those names.
- **Only the Spanish Platinum was traced.**

## 5. Tests

`tests/features/places.feature`, and unit tests: every map a door leads to has a kind; each door that joins two
floors goes up one way and down the other; every `PlaceNameId` has its text in both languages.
A prototype of these rules over every door of the ROM gave each one a name, and the names the scenarios expect.

- `PlacesGame` (new, beside `StartMenuGame`) writes the structures with plain numbers and other
  events before the doors, so a wrong size can't pass. "Goes to a battle" and "the Bag" go through
  no screen's data, then another structure whose counts and pointers don't match.
- `StartMenuGame` writes its own overworld: the scenario with the start menu open needs both
  in one `FieldSystem`.
- Twinleaf Town, Jubilife City, Oreburgh City and the interiors use the real map numbers and
  tiles: they are the decompilation's facts, not the game's text.

By ear: in the [tool's plan](../tool/st-19-places.md).

## 6. Steps

- [x] 1 — The three shortcuts, the steps and `PlacesGame`. ST-19's scenarios are red because no place is heard.
- [x] 2 — `Overworld`, and the keys' answers with no places, outside the overworld and with unreadable memory.
- [x] 3 — `MapKinds` and `ClosedDoors` with the unit tests, `DoorNames`, `MapPlaces`, and the generic names with their numbers.
- [x] 4 — `PlaceSpeech`: the steps, the order, going round, and the selected place across frames.
- [x] 5 — `PlaceNames`: Twinleaf Town to Jubilife City, the rooms, the areas, and the rival's and the assistant's names. All green; `dotnet test` and
  `dotnet format --verify-no-changes` clean.
- [x] 6 — The tool's plan.

## 7. Open questions

None.

## 8. Decisions

The tech lead's, on 2026-12-08. The user confirmed that day "Edificio" for the houses beyond Jubilife City.

- **D1** — What each map is comes from a table of the project's, not from the game's memory: the
  game doesn't tell a Poké Mart from a house, nor up from down.
- **D2** — The names on signs are in the project's text table, worded as the game does. The
  sign's whole text never enters the repository, and the game doesn't keep the name of
  another map in memory to read it from there.
- **D3** — The overworld is told by its events pointing where they must, not by the address of its
  code, as in ST-17's D1.
- **D4** — The selected place is remembered by its first door in the order the game keeps them, not by its
  position among the places, which changes as the player walks, nor by where it leads: Victory Road has
  three stairs up to the same floor.
- **D5** — One story: the six steps fit the 2 days, as the 593 kinds are made from the
  decompilation's names and only about a dozen names are reviewed by hand.
- **D6** — The doors that can't be walked through are a table, not read from the tiles in memory: the
  list is short and complete, and the game keeps the tiles of four loaded areas behind several more pointers.
- **D7** — "The same side of the building" is told by the exits' z inside: in every building of the game with
  exits apart to the same map, the same z inside is the same wall outside (the Pokétch Company, the Galactic
  headquarters) and another z the opposite one (Cycling Road's south gate, the lobby on Route 213).

## 9. Implementation

- **Every place's name is a `PlaceNameId`**, the generic ones too ("Salida", the stairs, "Edificio"), in
  `PlaceNames`' tables; `MessageId` keeps only the steps, the numbering, "aquí", "No hay lugares" and "Ahora
  no". One type for a name lets `MapPlaces` number repeated names and `PlaceSpeech` say them alike. The two
  mailboxes are ids too (`RivalsHouse`, `AssistantsHouse`), resolved when said from the saved game.
- **`Overworld.TryRead` is false whenever memory it needs can't be read**, the structures the running screen's
  data leads to too: a key then says `MemoryUnreadable` (the user's choice in the review, finding 16). Another
  screen is told by a pointer out of main RAM or events that don't match (D3), and is "Ahora no". In a frame,
  a read that fails is let go: the next key reads again and says it. A mailbox that can't be read says
  `MemoryUnreadable` too, and leaves the selection as it was.
- **The readers are split by layout** (findings 7, 23): `Overworld` finds the structures; `OverworldView` holds
  the map, the tile and reads the doors; `SavedGame` reads the rival's name and the player's gender
  (`ReadPlayerIsGirl`, not the plan's gender reader). `PlaceSpeech` keeps the selection and the order,
  `PlaceSentence` the wording; `Door.StepsFrom` counts the steps for both the order and `MapPlaces`.
- **`ReviewedPlaces` holds the maps' reviewed names** (what a door leads to, the rooms, the pairs);
  `PlaceNames` only their text in each language (finding 18). `AssistantsHouse`'s own text, never said, is
  neutral.
- **`DoorNames` rule 4 from a natural area** names only doors to a building or a cave, as the plan says; from
  outdoors, every door to what isn't outdoors.
- **The data are generated once** from `~/.cache/ap/pokeplatinum` (79f40c4), by a script outside the
  repository: `MapKinds` (593 maps, 21 by hand) and, for the tests, `GameDoors` (every door of every map, 498
  maps). Each map number in `ClosedDoors` and `PlaceNames` was checked against `MapKinds`' names.
- **`StartMenuGame` doesn't change**: `PlacesGame` writes its pointers into the same `FieldSystem` in every
  frame, after the start menu's fake has filled it.
- `KnownMap`, `MapKind`, `Door`, `Place`, `OverworldView`, `SavedGame`, `PlaceSentence` and `PlaceNameId` have
  a file each; `MapKinds`, `DoorNames`, `PlaceNames`, `ReviewedPlaces` and `ClosedDoors` are public, as
  `GamePage`, for their unit tests.

## 10. Review

Over `b5656c4...d2431c6`. Source, kind, where, and the action. Every fix was made and every justification stands; the scenarios added are in the story's delta.

| # | Source | Kind | Where | Finding | Action |
|---|---|---|---|---|---|
| 1 | generic-spec | hard | `PlacesGame.GoToAnotherScreen` | The other screen leaves the save pointer as filler, so D3's check of the events is never reached. | fix: a valid save pointer in the fake |
| 2 | generic-spec | hard | `places.feature` | No scenario needs `PlaceSpeech.AfterFrame`: leaving a map and coming back with no press in between. | fix: a scenario (AC 5) |
| 3 | generic-spec | hard | `places.feature:96`, `:87` | Walking 4 steps keeps the house third: remembering the position would pass too (D4). | fix: walk 6 steps, so its rank changes |
| 4 | generic-spec | judgement | `PlaceSpeech.Press` | The place is selected before a mailbox's name fails to be read. | fix |
| 5 | generic-standards, standards-core | hard | glossary | "door", "step", "map" and "mailbox" have no entry (lenguaje-del-dominio). | fix |
| 6 | generic-standards | judgement | `Overworld`, `PlacesGame` | "warp" and "location", which the glossary avoids. | justify: the decompilation's names for its structures, as `StartMenu` |
| 7 | generic-standards | judgement | `OverworldView` | Reads the doors and the saved game: two layouts. | fix: `SavedGame` |
| 8 | generic-standards | judgement | `PlaceSpeech` | Selection, order and wording in one module. | fix: the wording to `PlaceSentence` |
| 9 | generic-standards | judgement | `Overworld.TryRead` | Reads the screen's pointer by hand, not with `MainRam.TryReadPointer`. | justify: that one can't tell memory that can't be read from a pointer out of main RAM |
| 10 | generic-standards | judgement | `PlaceSpeech.Steps`, `MapPlaces` | (x, z) travel together; steps computed twice. | fix: `Door.StepsTo` |
| 11 | generic-standards | judgement | `ClosedDoors` | Map numbers with names in comments. | justify: a table by map, as `MapKinds` |
| 12 | generic-standards | judgement | `MessageId.Joined`, `Of`, `KnownMap` | Names that say little. | justify: `Joined` joins any two parts; `Of` reads with its class |
| 13 | generic-standards | judgement | `PlacesGame` | Named offsets mixed with plain ones. | justify: fakes use plain numbers on purpose |
| 14 | generic-standards | judgement | `PlacesSteps` | A comment above the wrong constant. | fix |
| 15 | standards-core | hard | `PlaceSpeech.AfterFrame` | A frame whose memory can't be read is dropped silently (fallos-esperados). | fix: say why in the code: a press says it |
| 16 | standards-core | judgement | `Overworld.TryRead` | A structure that can't be read inside the overworld is "Ahora no", not "No puedo leer la memoria". | fix (the user's choice): "No puedo leer la memoria del juego"; recorded in §9 |
| 17 | standards-core | judgement | `MapPlaces` | Also numbers the names. | justify: the plan's module |
| 18 | standards-core | judgement | `PlaceNames` | Map numbers and wording in one module (god-module). | fix: the maps' names to `ReviewedPlaces` |
| 19 | spec | hard | AC 3 | No scenario tells steps sideways plus ahead from another measure. | fix: an example with doors to the side |
| 20 | spec | hard | AC 5 | No scenario for a selected place that stops being one of the map's. | fix: a scenario |
| 21 | spec | judgement | `PlacesSteps` (staircases) | `SupersetOf` lets more stairs up pass. | fix: exactly three |
| 22 | spec | hard | §6 of both plans | Steps not ticked. | fix |
| 23 | spec | hard | `OverworldView` | The readers moved off `Overworld`, and `ReadPlayerIsGirl` renamed, not in §9. | fix: record (with 7) |
| 24 | spec | judgement | `ClosedDoors` | No unit test, though step 3 names one. | fix: each door that never works is a door of its map |
| 25 | spec | judgement | `DoorNames` rule 4 | Wider than the plan from a natural area. | fix: towards a building or a cave only |
| 26 | spec | judgement | `PlaceNames` | `AssistantsHouse` has a text never said, feminine. | fix: neutral |
| 27 | spec | judgement | `PlacesTests` | Checks "fr" too. | justify: the fallback to English, as `MessagesTests` |
| 28 | spec | judgement | `PlacesTests` | A test §5 doesn't list. | justify: harmless |

## 11. Retro

### Planning

- Corrections: the tech lead recommended leaving criterion 9 as written and the rule for separate stairs
  for later; the user wants it in this story. The three cycles ran in one session, at the user's request.
- Repeated questions: none.
- Escaped: the story was set ready without listing the doors of the game: doors
  between rooms, the inside of caves and the assistant's mailbox had no name in the criteria.
- Gates: `scripts/sanchin check`.
- Friction: listing every door with a script over the decompilation's `events.json` took minutes and
  found all the gaps but one; naming them all with a prototype of the rules, in the second planning, found
  that criterion 9 hides stairs and that "unused" was too short a list of closed doors. It would have served the refinement too.

### Delivery

- Corrections: the user asked for the launcher to be built before the first commit, to hear the places
  first; and chose "No puedo leer la memoria del juego" over "Ahora no" for a structure of the overworld
  that can't be read (finding 16).
- Repeated questions: none.
- Escaped: the review found scenarios that passed with the wrong rule: the walk that kept the house's rank,
  no scenario for coming back to a map, none for steps along the way rather than across, and a superset where
  exactly three stairs were meant. All were strengthened before closing.
- Gates: `dotnet format --verify-no-changes` and `dotnet test` in WSL, the tool and the launcher built and
  formatted on Windows, the end-to-end suite green (21), `scripts/sanchin check`; the user checked the places by ear.
- Friction: the `sanchin:reviewer` skill wasn't loaded in the Windows session, so its briefs ran by hand as
  sub-agents. Quoting commands through PowerShell into WSL cost several retries (a trailing `\r`, and `R`
  being PowerShell's alias of `Invoke-History`).

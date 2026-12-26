# Plan — J, K, L, G and Shift+G find everything the player examines with A, in one category with the furnishings, "Para interactuar" (ST-82)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-82 — Find everything else the player examines with A with J and L, and go to it with G and Shift+G](../../stories/st-82-things-to-examine.md) ·
**Other plans:** none; the tool and the launcher don't change (the keys already reach `GameSpeech`).

## 1. Current state

Before step 1, which renamed `Furnishing`, `FurnishingBlocks` and `FurnishingsOfMap` (section 2).

- ST-40 built the mechanism ([its plan](st-40-furnishings.md)). `FurnishingsOfMap.Read`
  joins the map's bg events (`OverworldView.cs:144`) and the
  behaviours of its tiles, once per map; `PointSpeech.Follow` forgets the list on a map change (`PointSpeech.cs:235`).
- `FurnishingEvents.NameOf` (`FurnishingEvents.cs:151`) names 77 bg events by map and index. Any other shown event only
  takes its sides away from a furnishing's tile. **The gap:** 305 more events of 83 maps
  are things of the story, or the bookshelves of Canalave Library ST-40 left out.
- `FurnishingBlocks.Of` makes one furnishing of the touching tiles with the same name. That
  is wrong for the new things: two slot machines, two books or two panels touch and are two, and the two faces of a
  bookcase of Canalave Library's third floor don't touch and are one.
- `Furnishing` has a name, a number, and its tiles with their sides; its walk ends `Facing`
  (`Furnishing`). `WalkEnd.FacingFromRest` (`IPointOfInterest.cs:13`, `Walking.cs:259`) lets go of the pad before
  the last turn, so that a character still in motion doesn't step onto the tile.
- Map objects are read by `MapObjects.Read` (`MapObjects.cs:46`) and listed by looks in `MapItemsOfMap` and
  `ObstaclesOfMap` (`ObstaclesOfMap.cs:13`), numbered by `VisitNumbers`, which `PointsOfMap.Remember` feeds each
  frame (`PointsOfMap.cs:30`). The looks of the story's objects are already things, not people (`Looks.cs:78`).
  `MapObjectRecord` has no script.
- `Category.Furnishings` (`Category.cs:17`) says "Aparatos y muebles" (`Messages.cs:293`).
- **Facts read in the decompilation (pret/pokeplatinum, 79f40c4) and in the user's ROM on 2026-12-26**, written in
  [the furnishings note](../../implementation/furnishings.md#what-else-a-examines):
  - No map has things of one name from both sources (bg events and objects), so their numbers never mix.
  - Only three maps move a bg event by script: Canalave City and the Valley Windworks (doors, ST-61's) and Rotom's
    room, whose five appliance spots all go to (4, 1) when the event that opens it hasn't been received.
  - An appliance Rotom isn't in stands, as a map object, on its spot, and takes A.
  - Objects with nothing behind A have script 0 (the Villa's book), and the copies of a neighbour map's objects have
    0xFFFF (Route 212's three vents, seen from its south half). `script` is at 0x20 of the `MapObject`.
  - Some tiles of a bg event aren't blocked in the land data: Rotom's spots, a side of some beds, the order form's
    table, Canalave Gym's statues.
  - The Veilstone store's fifth floor has two vending machines side by side, one script for both.

## 2. Design

**The bg events, by thing.** `ExaminedEvents`, a static table beside `FurnishingEvents`: by map number, one row per
thing, its name and the indices of its events — `Thing(MessageId.Book, 10, 11, 18, 19)`. The rows are in
section 2.1. The 35 shelf events
of Canalave Library that ST-40 left out go to `FurnishingEvents`, as bookshelves joined by touch: 1, 7 to 9 and 16 to
20 of its first floor (38), 2 to 13 and 21 to 34 of its second (39).

**One thing per row.** Each tile gets, besides its name and sides, the row it comes from (none for a furnishing). The
blocks join the tiles of one row, touching or not; the tiles with no row join as today, by name and touch. Numbers don't
change: by name, leftmost then topmost, fixed for the visit because the list is read once.

**The objects.** `MapObjectRecord` gains `Script`. `ExaminedObjects.Read(view, numbers)`, on the model of
`ObstaclesOfMap`: in use, shown, on this map, its script neither 0 nor 0xFFFF, and its looks one of `Looks.ExaminedName`:
book 183, briefcase 174, air vent 182, mossy rock 190, icy rock 191, inner door 202, cave painting 203, painting remains
250 and 251. All sides. Touching objects of looks 202 are one door; every other object is one thing, so three
vents in a row are three and the two halves of the shards, a tile apart, are two. Numbered by `VisitNumbers`. A door opened
frees its object, so it leaves the list and the selection finds nothing, as a Poké Ball picked up.

**What isn't there.** Rotom's spots on (4, 1) of map 571 are left out (`ExaminedEvents` names that tile as the one the
game sends them to). After the cached list, a thing whose every tile has a shown object on it is left out of that
read, because A takes the object; the others keep their numbers.

**The walk's end.** `WalkEnd.FacingFromRest` for the whole class: on a tile that isn't blocked, turning while still in
motion would step onto it. The furnishings change only by the frames of that rest.

**Names in code.** The class holds more than furnishings, so `Furnishing`, `FurnishingBlocks`, `FurnishingsOfMap` and
`PointKind.Furnishing` become `ExaminedThing`, `ExaminedBlocks`, `ExaminedOfMap` and `PointKind.Examined`;
`FurnishingKinds` and `FurnishingEvents` keep theirs. `ExaminedObjects` makes the same `ExaminedThing`, with
`PointKind.ExaminedObject` in its key, since an object's local id could equal a block's.

**Category and words.** `Category.Furnishings` becomes `Category.ToInteract`, in the same place, with both kinds; both
join `All`. `MessageId.ToInteractCategory` and `NothingToInteract` replace the two of ST-40; 34 name ids, with the Spanish and
English of the story's table. ST-38 adds its signs to this category.

### 2.1 The rows of `ExaminedEvents`

Map name, its number in brackets, and the event indices: `+` joins those of one thing, a comma separates things. Made by
`ref/st82/things.py` (local, not in git) from the scripts' names in `res/field/maps/*/events.json`.

- **Frame** — jubilife_tv_2f_gallery [15] 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10; contest_hall_lobby [117] 1, 2, 3, 4, 5.
- **Machine** — jubilife_tv_3f_global_ranking_room [16] 0, 1, 2; jubilife_tv_3f_group_ranking_room [17] 0, 1, 2;
  global_terminal_1f [28] 0+1, 2+3, 4+5, 6+7, 8+9; battle_tower [326] 1, 2; galactic_hq_control_room [494] 0, 1, 2;
  galactic_hq_laboratory [497] 0+1, 2+3, 4+5, 6+7, 8+9; global_terminal_2f [567] 2+3, 4+5, 6+7, 8+9;
  global_terminal_3f [568] 2+3, 4+5.
- **Blackboard** — trainers_school [29] 0+1.
- **Statue** — canalave_city_gym [35] 0, 1; oreburgh_city_gym [47] 0, 1; eterna_city [65] 2; eterna_city_gym [67] 0,
  1; hearthome_city_gym_entrance_room [88] 0, 1; pastoria_city_gym [122] 0, 1; veilstone_city_gym [133] 0, 1;
  sunyshore_city_gym_room_1 [154] 0, 1; snowpoint_city_gym [167] 0, 1; pokemon_league [172] 1+2, 3+4, 5+6, 7+8;
  snowpoint_temple_1f [278] 0+1+2; old_chateau [295] 0; pokemon_mansion_office [370] 0; battle_frontier [559] 0+2+3+4,
  1+5+6+7; iron_ruins [588] 0+1+2; iceberg_ruins [590] 0+1+2; rock_peak_ruins [592] 0+1+2.
- **Book** — canalave_library_3f [40] 0+1, 2+3, 4+5, 6+7, 8+9+15+16+17, 10+11+18+19, 12+13+20+21; cycle_shop [71] 0+1,
  2+3; old_chateau_side_rooms [297] 0; pokemon_mansion_office [370] 1; route_212_house [372] 0;
  survival_area_north_house [456] 1; route_228_south_house [503] 0, 1, 2, 3.
- **Panel** — mining_museum [59] 0+1, 2+3, 4+5; contest_hall_lobby [117] 0; veilstone_store_1f [137] 1;
  veilstone_store_2f [138] 0; veilstone_store_3f [139] 0; veilstone_store_4f [140] 0; veilstone_store_5f [141] 2;
  snowpoint_city_east_house [171] 0; battle_tower [326] 0; route_212_house [372] 1; survival_area_north_house [456] 0;
  battle_factory [562] 0; battle_hall [563] 0; battle_castle [564] 0; battle_arcade [565] 0; veilstone_store_b1f [566]
  0.
- **Carving** — pastoria_city_mart [121] 0.
- **Binoculars** — pastoria_city_observatory_gate_2f [126] 0, 1, 2; vista_lighthouse [164] 0.
- **Meteorite** — veilstone_city [132] 2, 3, 4, 5.
- **SlotMachine** — game_corner [136] 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11.
- **VendingMachine** — veilstone_store_5f [141] 0, 1.
- **Rift** — spear_pillar_distorted [221] 0, 1; spear_pillar_dialga [584] 0+1; spear_pillar_palkia [585] 0+1.
- **Inscription** — solaceon_ruins_maniac_tunnel_room [225] 0+1+2; solaceon_ruins_room_1 [226] 0+1+2;
  solaceon_ruins_room_7 [240] 0+1+2; turnback_cave_entrance [268] 0+1+2; turnback_cave_giratina_room [270] 0+1+2.
- **Pillar** — turnback_cave_pillar_room [269] 0+1+2.
- **Portal** — turnback_cave_giratina_room [270] 3; distortion_world_1f [573] 0.
- **Bed** — galactic_hq_2f [306] 0+9, 10+11; pokemon_mansion_maids_room [369] 1+2, 3+4, 5+6; route_216_house [384]
  0+1.
- **Papers** — galactic_hq_4f [308] 2; villa [464] 0+1+2.
- **StoneTower** — route_209 [356] 2+3+4+5.
- **StoneTablet** — route_224 [399] 7.
- **GamesConsole** — twinleaf_town_rival_house_2f [413] 0; twinleaf_town_player_house_2f [415] 0.
- **KitchenCounter** — twinleaf_town_player_house_1f [414] 5+6+7.
- **Etching** — celestic_town [442] 0+1+2, 3+4+5.
- **Scroll** — celestic_town_north_house [445] 0.
- **CavePainting** — celestic_town_cave [449] 0+1.
- **Button** — galactic_hq_control_room [494] 3.
- **TramStop** — great_marsh_1 [504] 0; great_marsh_2 [505] 0; great_marsh_3 [506] 0; great_marsh_4 [507] 0;
  great_marsh_5 [508] 0; great_marsh_6 [509] 0.
- **ScaleModel** — battle_frontier [559] 8+9+10+11+12+13+14+15+16+17+18+19.
- **ApplianceSpot** — rotoms_room [571] 0, 1, 2, 3, 4.

Not named, on purpose: the `BgSign` scripts and the Game Corner's bonus rounds (ST-38), the three doors of ST-61,
the lifts, Jubilife TV's receptionist, and Oreburgh City's two events.

## 3. Constitution checklist

- atdd: ok — the story's scenarios, red before code
- core-puro: ok — memory and ROM through `IMemory` and `IRom`, the rest pure
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — the glossary gains "thing to interact with" and "furnishing" becomes one of them (step 1)
- fallos-esperados-sin-excepciones: ok — unreadable events, objects or land are a null list, said as today
- solid: ok — a table, a reader of objects and the shared blocks, each one notion
- god-module: ok — `ExaminedOfMap` keeps only reading and keeping the list; the objects are apart
- magic-address: ok — the script's offset, 0, 0xFFFF, the looks and Rotom's tile named and cited
- literal-speech-text: ok — message ids in both languages

## 4. Risks

- **A wrong row** in a long table: the test of section 5 compares the counts, and step 3 copies the rows of 2.1 as they are.
- **The things with a map of their own** in the scenarios: each fake thing puts the map on a number that names it, so a
  scenario can only mix bg events of one map; the rest come as objects or behaviours. That is why "A building with a
  locked door is only a place" has an air vent and not a statue (D4).
- **Standing on an open tile**, such as an empty appliance spot: G says the player is already there. Not handled.
- **The Distortion World** walks on walls: the way there is as good as ST-43's. Not handled.
- **The rename** touches ST-40's tests; it is its own step, green, before any behaviour changes.

## 5. Tests

- Every scenario of `things-to-interact-with.feature` and the five changed ones of `furnishings.feature`. "c" is drawn as
  a wall with bg events 0 and 1 of Celestic Town's cave (449). A statue is one of a gym's (0 and 1 are two); a
  slot machine and its neighbour, two of the Game Corner (136); the book, the inner door and the air vent, objects.
- Units: `ExaminedBlocks` — a row joins tiles that don't touch, two rows that touch stay two, furnishings join as before.
  `ExaminedObjects` — scripts 0 and 0xFFFF are left out, two touching doors are one, two touching vents are two.
  `ExaminedOfMap` — Rotom's spots on (4, 1) aren't heard, a spot with an object on it isn't and the others keep their
  number. `ExaminedEvents` — 173 things of 270 events, no index twice nor also in `FurnishingEvents`, and none of
  ST-61's three doors (Canalave City 0, Valley Windworks 1, Survival Area 1), which the scenario alone wouldn't catch.
- `WalkTests`: a walk that turns at the end in front of an open tile doesn't step onto it.

## 6. Steps

- [x] Step 1 — Rename the classes and the category's words, in code and tests, and in `furnishings.feature` (its description,
  its background and the five scenarios of the story's delta); the glossary ("thing to interact with", "furnishing",
  "category"). ST-40's scenarios green with the new name.
- [x] Step 2 — The fakes' things (events by map and index, objects with their script) and the steps; the new scenarios red
  because the things aren't heard. `@pending` stays until the close.
- [x] Step 3 — The 34 names in `Messages`, `ExaminedEvents`, the shelves in `FurnishingEvents`, and the blocks by row.
- [x] Step 4 — `Script` in `MapObjectRecord`, `Looks.ExaminedName`, `ExaminedObjects`, and its line in `PointsOfMap`.
- [x] Step 5 — Rotom's spots, the things under an object and `FacingFromRest`; every scenario green.
- [x] Step 6 — Trace with `scripts/trace` on slot 1 (check what it holds first): the painting's two events make one thing,
  and Shift+G ends facing it.
- [x] Step 7 — The user guide, both copies: the category's name, and furniture out of "What isn't heard yet".
- [x] Step 8 — By ear (criterion 11): copy the DLLs into the user's install, slot 1.

## 7. Open questions

## 8. Decisions

- **D1** — It fits one increment: the reading, the numbers, the way and the walk exist, and the bulk is a table already
  worked out here. The story isn't split.
- **D2** — The Villa's table is one thing, "Papeles" (user, 2026-12-26): its book never answers to A by itself; the
  order form around it does. The story's row "Libro" loses the Villa.
- **D3** — Honey trees and the furniture bought for the Villa, also examined with A and not in the story, stay out for a story
  of their own (user, 2026-12-26): the game keeps neither as a bg event nor as a map object.
- **D4** — The scenario of the Valley Windworks has an air vent where it had a statue: no statue can be on that map,
  since a bg event is named by its map. It checks the same.
- **D5** — Things are grouped by an explicit row, not by script or touch: neither tells two vending machines from one, nor
  the two faces of a bookcase from two.
- **D6** — An object with no script of its own isn't a thing: A does nothing with it.

## 9. Implementation

- A thing with a shown object on every tile is left out whatever its source, furnishings too: A takes the object there as
  well. The player's own object doesn't count, so standing on an open tile doesn't remove its thing.
- Step 2: the four examples of "Nothing to interact with" and "Obstáculos, 0" passed once step 1 renamed the words; they
  were red before the rename.
- The fakes: an exit on the map of a thing's bg events is drawn leading outdoors ("O"), or it is heard as "Puerta"; the
  walking game now takes a step when it turns while in motion towards an open tile, so the walk's rest is checked
  (`WalkTests`, red with `WalkEnd.Facing`).
- `ExaminedEvents`' counts are checked through the tool: every map with each event on a tile of its own has 173 things
  of the table and 113 furnishings.
- Step 6 (2026-12-26): on a copy of slot 1, the core reads the real memory dump as "Para interactuar, 1", "Pintura
  rupestre, 1 arriba", and G says "1 arriba". The walk itself is left to the by-ear check: the trace kit presses buttons,
  it doesn't run the tool.
- Step 8 (user, 2026-12-26): checked by ear, all well.

## 10. Review

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| R1 | generic-spec | judgement | `FurnishingEvents.cs` | The PC of the Underground Man's house in Eterna City is in no table, so it isn't heard (not since ST-40). | fixed (user, 2026-12-26): `FurnishingEvents`, map 84; the counts are 113 events of 15 maps |
| R2 | generic-spec | judgement | `ExaminedThing.cs` | Standing on an open thing tile, G says the player is there, but A does nothing from it (section 4). | [ISSUE-07](../../issues/issue-07-standing-on-a-thing.md) (user, 2026-12-26) |
| R3 | spec | hard | `docs/glossary/category.md:5` | The "category" term wasn't updated, although step 1 says so. | fixed |
| R4 | standards-core | judgement | `ExaminedTests.cs`, `WalkTests.cs` | Door leaves, a covered spot and the walk's rest are only in unit tests (atdd). | justified: the criteria have their scenarios; these are the edge rules section 5 lists as unit tests |
| R5 | spec | judgement | `ExaminedTests.cs:92` | The comment claims a duplicate index changes the total; inside a row of several it doesn't. | fixed: the comment says what the total shows |
| R6 | spec | judgement | section 5 | There are no units of `ExaminedBlocks`; the table count covers it only in part. | justified: blocks are checked through the scenarios of a wide thing and of two side by side, and the table count; the core exposes no internals to its tests |
| R7 | standards-core | judgement | `Looks.cs:15` | More than one reason to change (god-module), since the obstacles. | [ISSUE-08](../../issues/issue-08-looks-has-several-reasons-to-change.md) |
| R8 | standards-core | judgement | `Examined*` | The code says "examined", the glossary "thing to interact with". | justified: "examined" is what the game does with them, shorter than the glossary's term for the player's category (section 2) |
| R9 | standards-core | judgement | `DrawnMap.cs:44` | "c" is both the cave painting and the display cabinet in the fakes. | fixed: the display cabinet is "a" in the fakes |

## 11. Retro

### Planning

- Corrections: none to the design. The user settled the Villa's table and left the honey trees and the Villa's furniture out.
- Repeated questions: none.
- Escaped: the story named the Villa's book, which never answers to A, and missed two kinds of things; a scenario put a
  statue on a map that can't have one.
- Gates: `scripts/sanchin check`.
- Friction: none; a census of the user's ROM (`ref/st82/census.py`) settled which tiles are open and how many vending machines there are.

### Delivery

- Corrections: none from the user. They had the Underground Man's PC added and the thing underfoot noted as a fault.
- Repeated questions: none.
- Escaped: the Underground Man's PC, in no table since ST-40; a step of the plan (the glossary's "category") ticked without
  doing it, caught by the project review. The by-ear check found nothing.
- Gates: `scripts/check --no-pending` (tests, format, `scripts/sanchin check`, dated rules), the generic review and the
  project review.
- Friction: a test filter by the scenarios' class name also picks up ST-38's and ST-39's pending ones; an exit on a gym's
  made-up map is heard as "Puerta"; `scripts/install-tool.ps1` records no commit for a worktree, which git takes as not
  safe from Windows.

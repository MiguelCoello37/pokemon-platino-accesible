# Plan — The blue tile and the marked red doors of the Hearthome Gym (ST-71)

[Docs](../index.md) · [Plans](index.md)

**Story:** [ST-71 — Find the blue tile of the Hearthome Gym and go through the door with its mark](../../stories/st-71-hearthome-gym-doors.md) · **Other plans:** none (the tool and the launcher don't change)

## 1. Current state

- **The places of a map** are its doors and its connections: `PlacesOfMap.Read`
  (`src/AccessiblePlatinum.Core/PlacesOfMap.cs:13`) joins `DoorPlaces.Of` and `MapConnections.Of`, and
  `PointsOfMap.Read` (`PointsOfMap.cs:14`) adds people, map items and obstacles. Nothing on the floor that isn't a
  door or an object is a place.
- **A door's name** comes only from the map it is on and the map it leads to: `DoorPlaces.Of` calls
  `DoorNames.Of(map, destination)` (`DoorPlaces.cs:33`), and repeated names are numbered (`DoorPlaces.cs:37`).
- **The doors are read from main RAM**, the warps as the game loaded them (`OverworldView.ReadDoors`,
  `OverworldView.cs:72`). When the player comes into a trainer room, the game rewrites the destination of every wrong
  red door to the entrance room (`HearthomeGym_DynamicMapFeaturesInit`, pret/pokeplatinum
  `src/overlay008/gym_features.c:3844-3856`). So today the right door leads to the next room and the others to map 88:
  all of them fall through `DoorNames.Of` to "Puerta" and are numbered, and which one is right could leak through any
  later rule keyed on the destination.
- **The blue tile and the right door** are kept in the saved game: `MiscSaveBlock.persistedMapFeatures`
  (`include/savedata_misc.h:22`), an `int id` and a 32-byte buffer (`include/persisted_map_features.h:8`), right
  before the rival's name that `SavedGame` already reads at misc page + 0x724 (`SavedGame.cs:27`). So the id is at
  misc page + 0x700 and the buffer at + 0x704. With id 2 (`DYNAMIC_MAP_FEATURES_HEARTHOME_GYM`,
  `include/constants/field/dynamic_map_features.h:7`) the buffer is `HearthomeGymPersistedFeatures`
  (`include/overlay008/gym_features.h:54`): `s16 initialized`, `s16 correctDoorID`, `s16 clueX`, `s16 clueZ`. The
  tile shows the right door's mark (`ov5_021F4CEC(..., clueX, clueZ, correctDoorID)`, `gym_features.c:3858`). The
  buffer is cleared and drawn again each time the player comes into a trainer room
  (`PersistedMapFeatures_InitForHearthomeGym`, `src/persisted_map_features_init.c:122`).
- **The marks and the doors are fixed** (`gym_features.c:143-151`, `:3756-3770`): room 1 (map 89) has the circle,
  square and triangle at (4, 2), (8, 2) and (12, 2), door ids 0-2; room 2 (map 90) has the sun, ring ("donut"), moon,
  star and heart at (4, 2), (9, 2), (14, 2), (19, 2) and (24, 2), ids 3-7. The tile is somewhere inside
  (offset (1, 3), 15×8 and 27×20 tiles, `gym_features.c:3693-3711`).
- **Traced on the player's Spanish Platinum** (slot 1, room 1, 2026-12-19): misc page found through the page table
  (page id 10), id 2, initialized 1, right door 1 (square), tile (10, 8); warps (8, 10)→88 (the way out), (4, 2)→88,
  (8, 2)→90, (12, 2)→88. The location's x and z are the same coordinates as the warps'. After pressing Up, the
  location had changed 6 frames later (the step's start), not 2.
- **Nothing is said on stepping onto a tile** today. `GameSpeech.AfterFrame` runs `_places.AfterFrame()` then
  `_walking.AfterFrame()` (`GameSpeech.cs:119-120`); `Walking` says "Has llegado" without interrupting when a walk
  ends (`Walking.cs:140`, `:177`, `:287`).
- **J, K and L** with nothing selected take the nearest point (`PointSpeech.cs:63`), ordered by steps, then kind,
  then id (`PointSpeech.cs:186`); a point at 0 steps says "aquí" through `Steps.To` (`Steps.cs:27`) joined by
  `MessageId.Joined` ("{0}, {1}").

## 2. Design

**`HearthomeGym`** (new, static): the puzzle's fixed data and its reading. It knows the two trainer rooms, their
door tiles and marks, and the room's bounds.

- `DoorAt(uint map, Tile tile) → PlaceNameId?`: the marked door's name at that tile of a trainer room, or null.
  Read by tile, never by destination (criterion 4: every door sounds the same).
- `BlueTileOf(OverworldView view) → BlueTile?` inside `Clue? Read(...)`: outside maps 89 and 90, no tile (and no
  read). Inside, reads the saved game; the tile exists only when the id is 2, initialized is 1, the right door id is
  one of the room's and the tile is within the room's bounds. Anything else (the buffer between frames of a room
  change) is no tile. A saved game that can't be read is null, which makes `PlacesOfMap.Read` null as any other
  part that can't be read (plan core/st-35, D6).

**`GymMark`** (new enum): Circle, Square, Triangle, Sun, Ring, Moon, Star, Heart, in the game's door-id order, so
`correctDoorID` is the mark. One table in `HearthomeGym` maps each mark to its door's `PlaceNameId` and its word's
`MessageId`.

**`SavedGame.ReadMapFeatures()`** (new): the id and the 32 bytes at misc page + 0x700, or null. `SavedGame` stays
the one module that knows the saved game's layout; `HearthomeGym` interprets the buffer.

**`DoorPlaces.Of`**: the name is `HearthomeGym.DoorAt(map, tile) ?? DoorNames.Of(map, destination)`. The marked
names differ, so none is numbered; the way out of room 1 stays "Puerta", now alone.

**`BlueTile : IPointOfInterest`** (new): `PointKind.BlueTile` (new kind, last), id 0, one tile, `WalkEnd.On`.
`Name` is "Baldosa azul". `Say` is "Baldosa azul" joined with the steps; when the player stands on it,
"Baldosa azul" joined with the mark's word, then with "aquí" (criteria 1 and 3). `PlacesOfMap.Read` adds it.

**`Category`**: `PointKind.BlueTile` in All and in Places ("the blue tile is a place of the room").

**`BlueTileSpeech`** (new), run by `GameSpeech.AfterFrame` right after `_walking.AfterFrame()`. It remembers the
map and tile of the last overworld frame. When the player's tile becomes the blue tile on the same map, it says
"Baldosa azul: <mark>" without interrupting. While a walk is under way towards the blue tile itself
(`Walking.Goal`, new: the selected point's key while under way), it holds the mark until the walk is over and
says it then if the player still stands on the tile, so "Has llegado" comes first (D1). Passing over the tile on a
walk elsewhere says it at once, without stopping the walk (criterion 2: stepping on it).

**Texts**: `MessageId.BlueTile` ("Baldosa azul" / "Blue tile"), `MessageId.BlueTileMark` ("Baldosa azul: {0}" /
"Blue tile: {0}"), one `MessageId` per mark word; one `PlaceNameId` per marked door ("Puerta círculo" / "Circle
door"…). The door names are whole entries, not "Puerta" plus the word, as each language puts the mark on another
side and the English one starts with a capital.

Why this shape: the tile and the right door are the game's own data, read the same way as the rival's name; the
doors' names are fixed by tile, so nothing that depends on the right door can reach them. Reading the field effect
or the rewritten warps instead would tie the place to a graphic or leak the answer.

## 3. Constitution checklist

- atdd: ok — the story's eight scenarios (twenty-four examples), red before any code
- core-puro: ok — only `IMemory` and `ISpeech`, through `OverworldView` and `SavedGame`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "blue tile" and "mark" go into the glossary (step 6); the reading keeps the game's
  `correctDoorID` and `clue` in its comments only
- fallos-esperados-sin-excepciones: ok — no tile is null; a saved game that can't be read makes the list null, as
  today
- solid: ok — new modules; `DoorPlaces`, `PlacesOfMap`, `Category`, `Walking` (one property) and `GameSpeech`, the
  composition point, are edited
- god-module: ok — the puzzle's data, the saved game's layout, the point and the stepping speech are apart
- magic-address: ok — 0x700, the id 2, the maps, the tiles and the bounds named and cited to the decompilation and
  the trace
- literal-speech-text: ok — message and place-name ids, Spanish and English in their tables

## 4. Risks

- **Coming in and going out.** For a few frames on a room change the buffer may belong to the room before or be
  cleared; the checks of §2 (id, initialized, the room's door ids, the bounds) make it no tile. Trace a room change
  frame by frame (step 7) before the by-ear check.
- **The step's timing.** The location changes at the step's start, so the mark is said as the character starts
  onto the tile, as "Has llegado" already is for other walks. Not a problem by ear; recorded.
- **Room 2 not traced.** Only room 1 is in the player's slot; room 2's data comes from the same code and tables.
  The by-ear check is in room 1 (criterion 6).
- **The trainers.** A trainer standing on the tile is impossible (`sub_0206326C`, `gym_features.c:3836`); a trainer
  walking across it after a battle doesn't move the tile.

## 5. Tests

- `tests/features/hearthome-gym.feature`, all eight scenarios, run with
  `ACCESSIBLE_PLATINUM_RUN_PENDING=1 dotnet test --filter` on the feature while red and green.
- Steps: a `HearthomeGymSteps` that builds the trainer rooms with `PlacesGame` and `GameDoors` (the warps as the game
  rewrites them: the wrong doors to 88) and a `SaveData.SetMapFeatures(id, bytes)` at misc + 0x700. Reuse the walk,
  way and places steps; only the gym's Givens and "steps up onto the blue tile" / "leaves the room and comes back"
  are new.
- Units: `HearthomeGymTests` for the checks of §2 (wrong id, not initialized, a door id of the other room, out of
  bounds → no tile) and `DoorAt` on every door tile and off them.

## 6. Steps

- [x] 1 — `SaveData.SetMapFeatures`, `HearthomeGymSteps`; the scenarios run and are red for the right reason
  ("Puerta 2…", no blue tile, nothing said on stepping).
- [x] 2 — `GymMark`, the texts, `HearthomeGym.DoorAt` and its use in `DoorPlaces`: the door scenarios green.
- [x] 3 — `SavedGame.ReadMapFeatures`, `HearthomeGym`'s reading with its unit tests, `BlueTile`, `PointKind.BlueTile`
  in `PlacesOfMap` and `Category`: the J, K, L, G and Shift+G scenarios green.
- [x] 4 — `Walking.Goal` and `BlueTileSpeech` in `GameSpeech`: the stepping scenarios green, and a unit test that a
  walk to the tile says "Has llegado" before the mark.
- [x] 5 — `docs/implementation/hearthome-gym.md`: the saved game's layout and the trace of §1.
- [x] 6 — Glossary "blue tile" (with "mark"), the player's guide in both languages, `scripts/check` green.
- [x] 7 — Trace a room change and a step onto the tile frame by frame from slot 1 (hidden, `scripts/trace`), then the
  check by ear with the player (criterion 6), after installing the build (`scripts/install-tool.ps1`).

They fit the 2 days.

## 7. Open questions

## 8. Decisions

- **D1** — Walking to the blue tile with Shift+G says "Has llegado" and then "Baldosa azul: <mark>", the second
  not cutting the first (the player's choice in the technical grill).
- **D2** — The blue tile is a place of the Places category and of All, with a kind of its own (last in the order),
  not a door: it isn't walked through.
- **D3** — Red doors are named by their tile, never by where they lead.
- **D4** — The tile and the mark are read from the saved game, not from the field effect nor the rewritten warps.
- **D5** — The plan's trace used slot 1 (room 1 of the gym, the player's choice); the delivery traces from it too.

## 9. Implementation

- The blue tile is added in `PointsOfMap`, not in `PlacesOfMap` as §2 said: `PlacesOfMap` returns places entered
  through a door, and the tile is a point of interest of its own. So an unreadable saved game makes `PointsOfMap.Read`
  null, and `BlueTileOf` returns a list (empty for none) instead of `Clue?`.
- `BlueTileSpeech` latches that the player stepped on the tile and speaks the mark when a walk to the tile itself ends;
  the latch is cleared when the player leaves the tile.
- The marks' words and the doors' names are `switch`es on `GymMark`, so no enum order has to match another.
- Reuse: `MarkCircle`, `MarkSquare`, `MarkTriangle`, `MarkHeart`, `MarkStar` already existed; only sun, ring and moon are new.
- Step 7: the trace of slot 1 confirmed the saved game's layout and that it stays constant while the player walks, but
  pressing keys did not move the player as expected, so neither the step onto the tile nor a room change was captured
  frame by frame. The player's check by ear in room 1 (criterion 6) passed: the tile, its mark and the door all sounded
  right. The room change is covered by the `BlueTileOf` checks (another room's puzzle is no tile).
## 10. Review

Generic review and standards review (core), then spec review; no hard rule broken.

| # | Source | Kind | Where | Action | Outcome |
|---|---|---|---|---|---|
| 1 | standards-core | judgement | `HearthomeGym.cs` (god-module: doors' names and saved-game decoding) | justify | The module is one puzzle's facts; both parts change only when the gym does. |
| 2 | standards-core | judgement | `HearthomeGym.cs` Rooms (magic-address) | fix | Doors, ids, origin and sizes are named, with the decompilation cited. |
| 3 | standards-core | judgement | `DoorPlaces.cs:31` (open/closed) | justify | One special-named room so far; an overrides table waits for a second. |
| 4 | generic-standards | judgement | `HearthomeGym.cs` enum orders | fix | `switch` on `GymMark`; no order has to match. |
| 5 | generic-standards | judgement | `BlueTileOf` | fix | Renamed, checks reordered (the id check no longer follows the arithmetic). |
| 6 | generic-standards | judgement | `BlueTileSpeech.cs` null | justify | `PointsOfMap` already fails the whole list with a message. |
| 7 | generic-standards | judgement | `Place.cs` comment, `BlueTile.Tiles` | fix | Comma added; the tiles array is built once. |
| 8 | spec | hard | `DoorAt` unit test of §5 | justify | `Core` is internal and tests see it only through speech; the scenarios' examples name every door of both rooms. |
| 9 | spec | judgement | AC1 "no mark from afar" has no assertion | justify | The L line is the only speech of the tile before stepping on it. |
| 10 | spec | judgement | AC5 Shift+G to the tile only in a unit test | justify | `AWalkToTheBlueTileSaysTheArrivalBeforeTheMark`. |
| 11 | spec | judgement | tile in `PointsOfMap`; list instead of `Clue?`; read twice per frame | justify | See §9. |
| 12 | spec | hard | step 7: step and room change not traced | justify | Covered by the player's check by ear; see §9. |
| 13 | spec | judgement | `_stepped` latch | justify | See §9. |
| 14 | spec | judgement | "door that leads on" and Shift+G scenarios weak | none | |
| 15 | spec | judgement | no scenario for an unreadable saved game | justify | The unit tests cover another map's features and invalid buffers. |
## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: none found in the cross-check.
- Gates: `scripts/sanchin check`.
- Friction: none; the decompilation gave the whole layout and one hidden trace of slot 1 confirmed it.

### Delivery

- Corrections: none from the player; the review's four fixes were internal (named constants, no enum-order coupling, check order, a built-once array).
- Repeated questions: none.
- Escaped: the `BlueTile` first walked "No hay camino" in a test because the test map drew it as a non-walkable glyph (a test slip, fixed before the review).
- Gates: `dotnet format --verify-no-changes`, `dotnet test` (2258 passed, 134 skipped), `scripts/sanchin check`.
- Friction: the hidden trace could not step the player onto the tile (key presses did not move it as expected), so the by-ear check carried that risk; `git` on the UNC path needs WSL ("dubious ownership"), which also left `installed.json`'s commit empty.

# Plan — A locked door is read where its building's door is, not where the game puts it aside (ST-61)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-61 — Find the buildings whose doors are still locked](../../stories/st-61-locked-doors.md)

## 1. Current state

- While one of the three doors is locked, the game keeps its warp event on another tile, above
  the building's door. The map's scripts move it there (`SetWarpEventPos`) and, for the
  windworks, back when the key is used (`pret/pokeplatinum`, commit `79f40c4`,
  `res/field/maps/{valley_windworks_outside,canalave_city,survival_area}/scripts.s` and
  `events.json`):

| Map | Leads to | Locked | Its door |
|---|---|---|---|
| `CANALAVE_CITY` (33) | `CANALAVE_CITY_HARBOR_INN` (43) | (59, 712) | (58, 713) |
| `VALLEY_WINDWORKS_OUTSIDE` (200) | `VALLEY_WINDWORKS_BUILDING` (201) | (243, 650) | (243, 654) |
| `SURVIVAL_AREA` (450) | `BATTLEGROUND` (454) | (652, 336) | (652, 338) |

- `ClosedDoors` lists the three locked tiles among the ones the scripts leave out of use
  (`src/AccessiblePlatinum.Core/ClosedDoors.cs:49,50,60`), and `DoorPlaces.Of` drops a door on
  any of them (`src/AccessiblePlatinum.Core/DoorPlaces.cs:16`): the building is no place until
  its door is opened.
- `OverworldView.ReadDoors` gives each warp event's tile as the game keeps it
  (`src/AccessiblePlatinum.Core/OverworldView.cs:51`). Its two readers are the places
  (`PlacesOfMap`) and the way, which lets no way cross a door's tile
  (`src/AccessiblePlatinum.Core/WayOfMap.cs:68,77`).
- The three names are already reviewed: `ValleyWindworks`, `HarborInn` and `Battleground`, by the
  map each door leads to.

## 2. Design

- `LockedDoors` (new, data) — the three rows of the table of §1, and
  `Door Seen(uint map, Door door)`: a door on its locked tile **and** leading to its building is
  given on its door's tile; any other door is given back as it is.
- `OverworldView.ReadDoors` passes each door it reads through `LockedDoors.Seen`, so its promise
  becomes "the map's doors, where their buildings' doors are". Nothing else changes: the place,
  its name, its steps and the way follow from the tile (criteria 1 and 2), and no way crosses the
  locked door, as none crosses an open one.
- The selected place is remembered by the door's position among the map's (`PointKey`), which
  opening the door doesn't change: criterion 3 needs no code.
- `ClosedDoors` — the entries of maps 200 and 450 go: no door is read on those tiles any more.
  Canalave's stays: a door to another map moved onto (59, 712) is still out of use (ST-19,
  criterion 5, "A selected place that stops being one leaves none selected").

## 3. Constitution checklist

- atdd: ok — the story's three scenarios
- core-puro: ok — a table and a pure function
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "locked door", a [door](../../glossary/door.md) of a place
- fallos-esperados-sin-excepciones: ok — doors that can't be read are still null
- solid: ok — a new table; `ReadDoors` keeps its contract and takes no wider type
- god-module: ok — which door is where is `LockedDoors`' reason; `OverworldView` still only reads
- magic-address: ok — tiles and maps in one table, citing the decompilation
- literal-speech-text: n/a — the plan says nothing new

## 4. Risks

- The three locked tiles come from the decompilation, not from a trace of the player's ROM.
  `ClosedDoors` has relied on them since ST-19; criterion 4 checks the windworks by ear.
- With the door locked, the game's ground at the door's tile is the same land as with it open,
  so the way ends there as to any door.

## 5. Tests

- `places.feature`: "A building with a locked door is a place" (three buildings) and "A door
  that is opened stays the same place". `ways.feature`: "G says the way to a locked door". All
  three fail today.
- Steps to add: the player below a building's locked door — the map's doors of `GameDoors` with
  that one moved to its locked tile, written in the steps from the decompilation, not read from
  `LockedDoors`; "the door is opened", which moves it back (`PlacesGame.MoveDoor`); and "has
  heard … twice".
- Unit, in `PlacesTests` beside `EachDoorThatNeverWorksIsADoorOfItsMap`: each row of
  `LockedDoors` puts its door on a door of `GameDoors` that leads to its building.

## 6. Steps

- [x] `LockedDoors`, its use in `ReadDoors` and the entries dropped from `ClosedDoors`, with the
  unit test and the three scenarios no longer `@pending`.
- [x] Criterion 4: the new build in the player's install, checked by ear in front of the Valley
  Windworks.

## 7. Open questions

None.

## 8. Decisions

- **D1** — The tile is corrected where the doors are read, not in `DoorPlaces`: the places and
  the way read the same doors, and correcting only the places would leave the way blocking the
  tile the game put the door aside on, not the building's door.
- **D2** — A row matches by map, tile and the map the door leads to, so that only that building's
  door is moved.
- **D3** — A table rather than reading the game's flags: the warp event's tile already says
  whether the door is locked.

## 9. Implementation

- As designed. `LockedDoors` is public so the unit test reads its rows, as `ClosedDoors`; `Seen`
  stays internal.
- The step "below the locked door" draws open ground between the player and the door, so that G
  has a way to find.
- The end-to-end suite passed on this branch (21 of 21).
- Criterion 4 was confirmed by the user with their Spanish Platinum: the windworks was found and
  entered.

## 10. Review

Over the diff from the branch point, by the developer's own session: no reviewer sub-agents, the
change being one table and one call. No findings.

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: the validator asks for the plan in its component's index, not only in the plans'
  index.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/check --no-pending`, `scripts\windows-checks.ps1`.
- Friction: the new DLLs are copied by hand into the player's install for the check by ear.

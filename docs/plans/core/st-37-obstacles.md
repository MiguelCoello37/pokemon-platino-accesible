# Plan — J, K and L point at the trees to cut and the rocks, in "Obstáculos" and in "Todos" (ST-37)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-37 — Find the trees to cut and the rocks of the map with J and L](../../stories/st-37-obstacles.md) ·
**Other plans:** none; the tool and the launcher don't change (J, K, L, Shift+J, K, L and G already reach `GameSpeech`).

## 1. Current state

- `PointSpeech` (`src/AccessiblePlatinum.Core/PointSpeech.cs:11`) is the selection J, K, L and G move, over
  `IPointOfInterest`. It reads the Poké Balls after every overworld frame (`PointSpeech.cs:43`) and resets their
  numbers on a map change (`PointSpeech.cs:181`). A selected key no longer found means the nearest is said.
- `PointsOfMap.Read` (`PointsOfMap.cs:13`) is the one module that lists every kind. `PointKind` (`Place.cs:7`) is
  `Door`, `Connection`, `Person`, `MapItem`.
- `Category` has its rows in order at `Category.cs:18`, `MapItems` last; `All` names each kind (`Category.cs:11`).
- `MapItemsOfMap.Read` (`MapItemsOfMap.cs:14`) takes the map objects in use, shown, of this map, with the Poké Ball
  looks; `MapItemNumbers` (then in its own file) keeps every one seen on the visit and numbers them by initial tile.
- The three looks of this story are already things, so none is a person: 84, 85 and 86 in `Looks.ThingIds`
  (`Looks.cs:77`).
- `WayOfMap` already blocks every standing object, obstacles among them (`WayOfMap.cs:74`).

Where the game keeps them (pret/pokeplatinum, commit `79f40c4`, generated/object_events_gfx.txt): an obstacle is a
map object whose looks is `OBJ_EVENT_GFX_STRENGTH_BOULDER` (84), `OBJ_EVENT_GFX_ROCK_SMASH` (85) or
`OBJ_EVENT_GFX_CUT_TREE` (86).

The gap: no kind, category, wording or numbering for them.

## 2. Design

**An obstacle is one more point of interest.** `PointKind` gets `Obstacle`, after `MapItem`.
`Obstacle : IPointOfInterest` has the key `(Obstacle, localID)`, its current tile, its name and its number or none;
it says `Joined(name, steps)`, the name numbered with `PlaceNumbered` when it has a number. Not reached across a
counter. No facing.

**Reading them.** `ObstaclesOfMap.Read(view, numbers)` takes the records of `view.ReadMapObjects()` in use, not
hidden, of `view.Map`, with one of the three looks (`Looks.ObstacleName(id)`, a `MessageId` or none, with the three
ids named next to the Poké Ball's). Null when the records can't be read. `PointsOfMap.Read` adds them after the map
items.

**Numbers fixed on the visit (AC 4).** Obstacles need what Poké Balls have, one number per name. `MapItemNumbers` (since renamed `VisitNumbers`)
becomes `VisitNumbers`: it remembers every record shown to it by `(looks, localID)` and numbers among those of the
same looks, by initial tile, left to right then top to bottom. For Poké Balls, all of one looks, nothing changes. A
pushed rock keeps its initial tile, so its number (AC 6); a cut tree stays among the seen, so the others keep
theirs (AC 5). `PointSpeech` feeds it from both readers each frame and resets it on a map change.

**Category.** `Category.Obstacles` ("Obstáculos", empty: "No hay obstáculos") goes after `MapItems`; `All` also
holds `Obstacle`. New `MessageId`s: `ObstaclesCategory` ("Obstáculos" / "Obstacles"), `NoObstacles` ("No hay
obstáculos" / "No obstacles"), `TreeToCut` ("Árbol para cortar" / "Tree to cut"), `RockToBreak` ("Roca para
romper" / "Rock to break"), `RockToPush` ("Roca para empujar" / "Rock to push").

*Why this shape:* obstacles are map objects, like the Poké Balls, and the selection, order, categories and G hold for
them as they are. Only the name and the numbering are theirs, and the numbering is the Poké Balls' rule.

## 3. Constitution checklist

- atdd: ok — `obstacles.feature` goes red first, for the right reason ("Obstáculos" doesn't exist) (step 2)
- core-puro: ok — reading, numbering and wording are core, through `IMemory`
- adaptadores-finos: n/a — the tool doesn't change
- lenguaje-del-dominio: ok — "obstacle" is in the glossary; the code says `Obstacle`, `ObstaclesOfMap`
- fallos-esperados-sin-excepciones: ok — unreadable records make `ObstaclesOfMap.Read` null, and the press says
  `MemoryUnreadable`
- god-module: ok — `PointSpeech` only feeds one more reader; reading, numbering and wording are their own modules
- solid: ok — the new kind plugs in at `PointsOfMap`, a `PointKind` entry and a `Category` row
- magic-address: ok — no new address; the three looks ids are named constants citing pret/pokeplatinum and the trace
- literal-speech-text: ok — every wording is a `MessageId`

## 4. Risks

- The looks ids, the removal of a broken rock and the tile of a pushed one are the decompilation's. Step 1 traces a
  broken rock in the Spanish ROM, from the save state in slot 6 or the saved game, both next to a rock to break
  (user, 2026-12-11), on the hidden desktop. Cutting and pushing aren't traced unless a save next to one is at hand:
  they are the same record and the same fields.
- The removal of an obstacle may take frames (its animation): until the record is free it is still heard, which is
  what the screen shows.
- `AfterFrame` reads the map objects once more per frame (twice today for people and Poké Balls). If a frame grows
  slow, one read can be shared by the three; not done ahead of need.

## 5. Tests

- Scenarios: all of `tests/features/obstacles.feature` (the story's delta). No other scenario changes: none counts
  the categories.
- Fake game: add obstacles by looks; cutting and breaking remove the object as the Poké Ball pick-up does
  (`PlacesGame.cs:309`); pushing changes the current tile and keeps the initial one.
- Units, at acceptance level as `MapItemTests` (the acceptance project sees only the public surface): numbers per
  name, kept after one is removed, an unused or hidden one not heard, an unreadable record. `MapItemTests` stays
  green over `VisitNumbers`.

## 6. Steps

- [x] 1 — Trace: in BizHawk, from slot 6, read the map objects, find the rock's looks and local id, break it and read
  again. Write the findings in Implementation and in the map objects note. If no rock stands there, stop and ask.
- [x] 2 — Scenarios red: run `obstacles.feature` without `@pending`, add the fake obstacles and the steps.
- [x] 3 — `MapItemNumbers` → `VisitNumbers`, per looks, existing tests green.
- [x] 4 — `Looks.ObstacleName`, `ObstaclesOfMap`, `Obstacle`, `PointKind.Obstacle`.
- [x] 5 — `Category.Obstacles`, the `MessageId`s, `PointsOfMap`, `PointSpeech` feeding the numbers. Scenarios green.
- [x] 6 — Whole suite green; AC 9 checked by ear.

## 7. Open questions

## 8. Decisions

- **D1** — One `VisitNumbers` for Poké Balls and obstacles instead of a second class with the same rule.
- **D2** — No player-facing choice was open after the story: the technical choices were the tech-lead's.
- **D3** — Only the core plan: the keys already reach `GameSpeech`.

## 9. Implementation

- Trace (step 1, 2026-12-11, hidden BizHawk, slot 6, Ravaged Path, map 259): rocks to break are objects with looks 85
  and rocks to push 84; a broken rock's record is paused and then free. Written in
  [map objects](../../implementation/map-objects.md#a-rock-to-break). Cutting and pushing weren't traced.
- Deviation: the scenario "An obstacle isn't a person nor an object" pressed Shift+K after choosing the category,
  which says the count a second time, so "1 time" could never hold. The Shift+K step was removed; what it checks is
  the same.
- Deviation: `WayTests.WhatStandsOnTheMapBlocksOnlyWhileItIsThere` used a tree as the thing in the way. The tree is
  now a point and the nearest one, so the test selects the door first.
- `PeopleSteps` also puts the obstacles a "the map has" list names, since a list may mix them with people and Poké Balls.

## 10. Review

Generic review (two sub-agents) and project review (in the session), 2026-12-11. No correctness bug found.

| Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|
| generic-standards | hard | `docs/glossary/category.md`, `point-of-interest.md` | Neither names obstacles | Fixed |
| generic-standards | hard | `PointSpeech.cs`, `AfterFrame` | A new numbered kind edits the selection (solid, O) | Fixed: `PointsOfMap.Remember` |
| generic-standards | judgement | `Obstacle.cs`, `MapItem.cs` | Duplicated class | Fixed: `NumberedThing` |
| generic-standards | judgement | `ObstaclesOfMap.cs`, `VisitNumbers.cs` | Name looked up twice; looks and local id travel together | Fixed |
| generic-standards | judgement | `ObstacleSteps.cs` | `Kind` is a pattern | Fixed |
| generic-standards | judgement | `MapItemsOfMap.cs`, `ObstacleSteps.cs`, `PeopleSteps.cs` | Same filter and step shape repeated; one "the map has" step for every kind | Kept: a few lines each, and the step must be one for mixed lists |
| generic-standards | judgement | `Looks.cs` | Looks ids outside the address table | Kept: they don't change with the ROM version, as `PokeBallLooks` |
| generic-spec | judgement | G on an obstacle | The story leaves guiding to an obstacle out | Kept (user, 2026-12-11): G works as on any point; test added |
| generic-spec | judgement | `PointSpeech.cs` | A removed obstacle stays as the selected key | Kept: a cut or broken one doesn't come back on the same visit |
| generic-spec | judgement | `ObstacleTests.cs` | AC 4, 5 and 6 weakly guarded | Fixed: tests added |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: none seen. AC 9 names the Ravaged Path; the user's saves stand next to a rock to break, which step 1 uses.
- Gates: `scripts/sanchin check`.
- Friction: a claim command with a broken heredoc hung and had to be stopped; scripts written to a file first.

### Delivery

- Corrections: none from the user; AC 9 heard right on the Ravaged Path (2026-12-11).
- Repeated questions: none.
- Escaped: two the plan didn't see: a scenario whose own steps said the count twice, and a `WayTests` test that used a
  tree as a mere thing in the way.
- Gates: `scripts/check --no-pending`, `scripts\windows-checks.ps1`, `scripts/sanchin check`.
- Friction: Python isn't on Windows, so edit scripts run through WSL.

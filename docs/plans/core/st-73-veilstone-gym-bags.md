# Plan — The punching bags and tyres of the Veilstone Gym, where each bag goes and what a hit did (ST-73)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-73 — Find the punching bags and tyres of the Veilstone Gym and hear where each bag goes](../../stories/st-73-veilstone-gym-bags.md) · **Other plans:** none (the tool and the launcher don't change)

## 1. Current state

- **Obstacles** are the map objects in use, shown and with one of three looks
  (`src/AccessiblePlatinum.Core/ObstaclesOfMap.cs:23`). The gym's bags and tyres have the invisible looks and the
  hidden flag, so nothing lists them.
- **The way** is blocked only by objects not hidden (`src/AccessiblePlatinum.Core/WayOfMap.cs:106`): today G and
  Shift+G go through bags and tyres.
- **Identity.** A point is selected by its kind and an id (`src/AccessiblePlatinum.Core/Place.cs:22`), the object's
  `localID`; `VisitNumbers` numbers by looks and `localID` (`src/AccessiblePlatinum.Core/VisitNumbers.cs:14`). All
  twenty objects of the gym have the same looks and `localID` 253: neither tells them apart. `MapObjectRecord` doesn't
  keep the word that tells a bag from tyres.
- **The numbers** of the visit belong to `PointSpeech` (`src/AccessiblePlatinum.Core/PointSpeech.cs:21`).
- **What an obstacle says** is its name and its steps (`src/AccessiblePlatinum.Core/NumberedThing.cs:41`).
- **The walk** ends next to a thing when one step is left and the character faces it
  (`src/AccessiblePlatinum.Core/Walking.cs:71`), and it turns by holding the direction
  (`src/AccessiblePlatinum.Core/Walking.cs:277`).
- **After a frame**, `GameSpeech` runs the points, the walk and the blue tile
  (`src/AccessiblePlatinum.Core/GameSpeech.cs:126`). `OverworldView` says whether a task runs, not which.

### What the game does

The rails, the hits and the traces of 2026-12-25 (slot 1) are in
[the gym's note](../../implementation/veilstone-gym.md). What the design rests on:

- A hit is a task of the overworld whose data hold the direction and the tile of the bag hit, the same for a bag that
  moves and for one that doesn't.
- The bag's tile changes once, when it stops; the tyres' record is free 98 frames later, and the task ends after that.
- **A walk that reaches the bag's side and turns to it without stopping hits it**, even letting go in the first frame
  that shows the character facing it. As `Walking` works today, criterion 8 fails. Turning from rest, or arriving
  already facing the bag, doesn't hit it.

## 2. Design

**`VeilstoneGym`** (new, static): the gym's facts and its reading, as `HearthomeGym` is for the other gym. The map
(133), the `localID` (253), the rails by tile (32×32, from `sVeilstoneTileBehaviors`) and:

- `Stands(record)`: whether an object is one of the gym's bags or tyres, drawn although hidden.
- `Reach(bag, heading, tyres)`: how many tiles a hit sends a bag, and whether tyres stop it. The game's rule
  (`VeilstoneGym_CalculateDistanceBagWillTravel`): none if its tile doesn't let it go that way, the next tile isn't a
  rail or has tyres; otherwise it goes on until the first tile where that is so, or a stop tile. Tyres stop it wherever
  they are, also off the rail. Outside the 32×32 tiles there is no rail.
- `ObstaclesOf(view, numbers)`: the bags and tyres in use, as points; empty on any other map, without reading.
- `HitOf(view)`: the hit under way (the bag's tile and the direction), or null. A task is a hit when its direction is
  the way the player faces and its tile is the one in front of them.

**Identity.** The id of a bag or tyres is `0x100 + z × 32 + x` of its **initial** tile, which never changes and is
above every `localID` (a byte). So a bag keeps its selection and its number wherever it stops, and tyres knocked down are simply
not found any more, as a rock broken.

**`VisitNumbers`** takes what it numbers as a name, an id and an initial tile (`VisitThing`), instead of a map object's
record: Poké Balls and obstacles give their `localID`, the gym its id. The rule doesn't change. `GameSpeech` makes it
and gives it to `PointSpeech`, which goes on filling and resetting it, and to the hits' speech, which only asks.

**`PunchingBag : IPointOfInterest`** (new), `PointKind.Obstacle`: a `NumberedThing` for the name and the steps, plus
where it goes, worked out when the list is read. `Say`: "{name}, {steps}. Se mueve: {moves}" or "… No se mueve". Tyres
are plain `NumberedThing`s.

**`PointsOfMap`** adds the gym's obstacles in `Read` and in `Remember`. **`WayOfMap`** also blocks what
`VeilstoneGym.Stands`.

**The walk.** `WalkEnd.FacingFromRest` (new) is the bag's: next to it, facing it, without pushing it. It ends as
`Facing`; the difference is one step from the end with the character looking another way: the walk holds nothing for
24 frames after the last change of tile, and only then turns. Arriving straight on, nothing changes.

**`BagHitSpeech`** (new), run by `GameSpeech` after the walk. Each frame, in the gym:

1. A hit that wasn't there in the frame before: the bag on its tile, its name from the numbers, and its `Reach`. With
   no reach it says "No se mueve" at once, and is done with that hit.
2. Otherwise it waits for the bag to stand where it was going: with no tyres it says "{name}, {steps travelled}"; with
   tyres, it waits for their record to be free and adds "neumáticos derribados".
3. The task over, the map changed or the overworld gone: whatever it waited for is forgotten, unsaid.

It doesn't interrupt, as everything said after a frame (plan core/st-63, D7). A frame that can't be read is let go.

**`OverworldView.ReadTaskData(length)`** (new): the first bytes of the running task's own data (the pointer at task
`+ 0x0C`), null without a task or when they can't be read. `MapObjectRecord` gains `Data`, the word at `0x38`.

**Texts** (`MessageId`): `PunchingBag`, `Tyres`, `ItMoves` ("{0}. Se mueve: {1}" / "{0}. It moves: {1}"),
`ItDoesntMove` ("{0}. No se mueve" / "{0}. It doesn't move"), `DoesntMove` (alone), `GoesLeft`, `GoesRight`, `GoesUp`,
`GoesDown` ("derecha {0}" / "right {0}"), `UpToTyres` ("{0} hasta neumáticos" / "{0} up to tyres"), `TyresKnockedDown`
("{0}, neumáticos derribados" / "{0}, tyres knocked down"). What it travelled uses `Steps.To`.

## 3. Constitution checklist

- atdd: ok — the story's eleven scenarios, red before any code
- core-puro: ok — only `IMemory`, `ISpeech` and `IPad`, through what exists
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — punching bag and tyres are in the glossary; "obstacle" gets them in step 6
- fallos-esperados-sin-excepciones: ok — objects that can't be read make the list null, as today; a task that can't be read is no hit
- solid: ok — new modules; edited are the composition points (`GameSpeech`, `PointsOfMap`), what every new way of
  ending a walk touches (`WalkEnd`, `Walking`), one filter of `WayOfMap` and the narrower input of `VisitNumbers`
- god-module: ok — the gym's facts, the bag as a point and the speech of a hit are apart
- magic-address: ok — the map, ids, offsets, rails and the 24 frames are named, citing the decompilation and the note
- literal-speech-text: ok — message ids, in both languages

## 4. Risks

- **The pause before turning** rests on the length of a step: 16 frames walking, 8 running. Traced: 16 frames of pause
  are enough walking, 8 running; 14 and 6 aren't. 24 leaves a margin and is far from the 60 that end a walk.
- **A bag against which a direction is held** is hit again as soon as the swing ends, every 110 frames: "No se mueve"
  is heard for each hit, about every two seconds.
- **The reach is worked out twice**, by the project for the sentence and by the game for the hit. The rails are a copy
  of the game's table: a unit test goes over every tile's reach against the numbers in the note.
- **Where a bag goes counts every direction**, also from a side the player can't reach today (criterion 2 as written).
- **Loading a saved game** made inside the gym with tyres already down numbers those left from 1, as any obstacle
  gone before the visit.
- **A bag that stops over another's rail** isn't stopped by the other bag: the game only looks at rails and tyres.

## 5. Tests

- `tests/features/veilstone-gym.feature`, all eleven, with `ACCESSIBLE_PLATINUM_RUN_PENDING=1` and a filter on the
  feature.
- The rails are fixed, so "the bag's rail lets it go…" chooses a real tile with that reach (worked out over the game's
  table). Those with tyres put one stack more:

  | Rail | Bag | Tyres |
  |---|---|---|
  | 4 right up to tyres | 15,26 | 20,26 |
  | 4 right | 15,26 | — |
  | 4 left | 19,26 | — |
  | 3 down and 5 left | 8,17 | — |
  | 2 up up to tyres, and 1 right | 3,19 | 3,16 and 3,20 |
  | nowhere | 8,7 | 9,7 |
  | 3 up | 8,20 | — |

- Fakes: `PlacesGame` gets room for 64 objects (the game's), objects told apart by slot and not by `localID`, and the
  word at `0x38`; a task whose data can be read. `WalkingGame` gets the hit with the traced frames: from rest, the
  facing first and the hit 6 frames later; in motion, facing at the end of the step and **the hit in the next frame
  even if the pad has let go**; the bag's tile at the end, the tyres 98 frames later.
- Units, through the tool: a walk that turns to the bag, walking and running, doesn't hit it (it fails without the
  pause); a walk to tyres; the reach of every rail tile; the camera's object (`localID` 0, invisible) isn't an
  obstacle; another task in the gym says nothing; a hit cut short by a loaded state says nothing; a second hit is said
  again; objects of other maps with `localID` 253 change nothing; the English wording.
- `ObstacleTests`, `MapItemTests` and `WalkTests` stay green over `VisitNumbers` and `Walking`.

## 6. Steps

- [x] 1 — The fakes and `VeilstoneGymSteps`; the scenarios red for the right reason ("No hay obstáculos", a way
  through the bag, nothing said on a hit). `@pending` stays until the close.
- [x] 2 — `VisitThing` in `VisitNumbers`, made by `GameSpeech`: the whole suite green, nothing heard changes.
- [x] 3 — `VeilstoneGym` (rails, `Reach`, obstacles), `PunchingBag`, the texts, `PointsOfMap`: criteria 1, 2, 3.
- [x] 4 — `WayOfMap` and `WalkEnd.FacingFromRest`: criteria 7 and 8, with the units of the turn.
- [x] 5 — `ReadTaskData`, `HitOf`, `BagHitSpeech`: criteria 4, 5, 6.
- [x] 6 — Glossary (`obstacle`), the player's guide in both languages, `scripts/check` green.
- [x] 7 — On the player's game, hidden, from slot 1: the core over the real memory says the hits and walks to the bag
  at 15,26 from below-left, turning, without hitting it. Then the build installed (`scripts/install-tool.ps1`) and
  criterion 9 by ear.

They fit the 2 days.

## 7. Open questions

## 8. Decisions

- **D1** — The bags and tyres are read from the map objects, not from the gym's own structure: the same records the
  list, the way and the walk already read, and the only ones traced across a hit and a screen opened and closed.
- **D2** — Their id comes from their initial tile, the only thing of each that is its own and doesn't change.
- **D3** — A hit is recognised by its data (direction and tile in front of the player), not by the address of the
  game's function: nothing to find again for another ROM version.
- **D4** — "No se mueve" is said when the hit starts; what a bag travelled, when it has stopped and the tyres are gone.
- **D5** — Before turning to a bag, the walk stops for 24 frames. Only bags: a person or a Poké Ball isn't pushed by it.
- **D6** — No player-facing choice was open after the story; the technical ones were the tech-lead's.

## 9. Implementation

Built as designed, in one session without sub-agents, on 2026-12-25. Deviations:

- `OverworldView.TryReadTaskData(length, out data)` and `VeilstoneGym.TryReadHit(view, out hit)` instead of
  `ReadTaskData` and `HitOf`: a null couldn't tell "no task" from "memory unreadable", and a frame that can't be read
  is let go without forgetting the hit.
- The reach's unit test goes over every tile against a table generated from the decompilation, apart from the core's;
  the note doesn't hold the numbers.
- Step 7 ran a throwaway copy of the tool, in a hidden and silent BizHawk, over a copy of slot 1: the hits and
  their sentences, the way past the fallen tyres and the walk that turns to the bag without hitting it.
- Criterion 9: the player checked it by ear on 2026-12-25 and it was as written. Playing on, they couldn't clear the
  gym without help, which is another story.
- Known and left: a saved state loaded in the middle of a hit, taken in the middle of the same hit, keeps what was
  travelled by the first one, or its silence.

## 10. Review

Two sub-agents for the generic review (standards and spec), then the project's review in the session.

| Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|
| generic-spec | hard | `BagHitSpeech.cs` | A frame that can't be read in the middle of a hit wasn't let go: "No se mueve" twice, or the result lost. | Fixed, with a unit test. |
| generic-spec | judgement | `BagHitSpeech.cs` | A state loaded mid-hit, saved mid-hit of the same bag, keeps the old travel or its silence. | Kept, noted in Implementation (the user's choice). |
| generic-spec | judgement | `VeilstoneGymTests.cs` | The unit of another task didn't exercise D3. | Fixed. |
| generic-standards | judgement | `src/`, tests | Three comments saying what the code does. | Fixed. |
| generic-standards | judgement | `PunchingBag.cs`, `BagHitSpeech.cs` | The numbered name built twice. | Fixed: `NumberedThing.Named`. |
| generic-standards | judgement | `VeilstoneGym.cs` | `Rails.Length` used as the width; the data word compared in several places; a brace's format. | Fixed. |
| generic-standards | judgement | `WayOfMap.cs` | The gym's own condition in the way's filter. | Kept: declared in the constitution checklist. |
| generic-standards | judgement | `VeilstoneGym.cs` | Offsets and rails outside the version's table. | Kept: named and cited, as `HearthomeGym`. |
| generic-standards | judgement | `VeilstoneGym.cs` | The module may hold too much. | Kept: one reason to change, the gym (plan's design). |
| generic-spec | judgement | `tests/` | The turn, a hit cut short and a second hit only in units. | Kept: the scenarios are the product owner's. |
| standards-core | judgement | `Walking.cs` | solid: a new kind of walk end would edit `Walking`. | Kept: `WalkEnd` is what every new way of ending a walk touches. |
| standards-core | judgement | `VeilstoneGym.cs` | lenguaje-del-dominio: `IsBag`, `BagHit`, `BagReach` shorten "punching bag", near the player's Bag. | Kept: inside the gym's module the bag is only the punching one. |

## 11. Retro

### Planning

- Corrections: none. The user asked for story 63, already implemented; the gym in slot 1 pointed to ST-73, and they
  confirmed it.
- Repeated questions: none.
- Escaped: none found in the cross-check. Criterion 8 has a scenario only for a straight walk; the turn, where the bag
  would be hit, is covered by a unit.
- Gates: `scripts/sanchin check`.
- Friction: placing the character by writing its tile (the kit's `put`) let it walk into the bag's tile, which the
  real game doesn't; only walking there from the slot's own place gave the truth.

### Delivery

- Corrections: none from the user. After the check by ear they asked for help to solve the puzzle, outside this story.
- Repeated questions: none.
- Escaped: the frame that can't be read during a hit, found by the review.
- Gates: `scripts/check --no-pending`, `scripts/sanchin check`, the dated rules.
- Friction: the test of the unreadable frame first passed for the wrong reason (nothing left to wait for without
  tyres); the project's review was nearly skipped, the two generic sub-agents having read the standards and the story.

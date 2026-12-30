# Plan — The ways and the walk ride the lifts of Iron Island's cave (ST-92)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-92 — In Iron Island's cave, Shift+G and G take the lifts that lead to what is selected](../../stories/st-92-iron-island-lifts.md) ·
**Other plans:** none (the keys and the pad already reach the core; the tool and the launcher don't change)

## 1. Current state

- **The ground.** `WayOfMap.TryReadGround` picks a map's ground (`src/AccessiblePlatinum.Core/WayOfMap.cs:125`). In the
  three rooms it gives the terrain, or the water's over it for a player who can surf (`src/AccessiblePlatinum.Core/WayOfMap.cs:150`).
  Neither minds the height of a step on land (`src/AccessiblePlatinum.Core/Terrain.cs:118`), so G goes through the cliff.
- **The heights** of a land are read already, with the game's own rule for a step, 20 or more turns it back
  (`src/AccessiblePlatinum.Core/Terrain.cs:31`): only the Pastoria Gym's ground and the water's use them.
- **The rides** of ST-91 are ready in the search and in the words: `Spot.Lifts`, `Move.Ride`, `Stretch.Ride`, `WaySentence`.
  `WayOfMap.MoveOf` tells the ride by the lifts that changed (`src/AccessiblePlatinum.Core/WayOfMap.cs:167`).
- **The walk** knows of lifts only through `LiftWatch`, which reads the Canalave Gym's alone
  (`src/AccessiblePlatinum.Core/LiftWatch.cs:7`). Anywhere else a ride's busy frames end the walk in silence.
- **A ride is asked for on the first busy frame** (`src/AccessiblePlatinum.Core/Walking.cs:240`) and can last 200
  (line 10 of the gym's ride, renamed `LiftRide` by this story). In the cave the lift moves in the second, and the ride takes 262.
- **The bike** isn't allowed in the gym, and is here: `BikeBrake` minds the water and not a ride
  (`src/AccessiblePlatinum.Core/BikeBrake.cs:23`).

The facts of the game are in [the lifts' note](../../implementation/iron-island-lifts.md), with what planning traced: the
three lifts frame by frame, and the rides on the bike.

A throwaway search with section 2's rules and `WayFinder`'s order for ties, over the cartridge's lands, gives every way of
the scenarios word for word. In the three rooms, the heights stop only the steps between the lift and the other part.

## 2. Design

**`RoomLift`** (new, a value): a lift that joins the high and the low part of a room. It has its map, the `Lift` it is and
the first of its 3 × 2 tiles. **`RoomLifts`** (new, static) has the three, by map, with the game's constants, cited:

| Map | Its number in the saved game | Lift's tiles, from | Ridden from | Ends' heights |
|---|---|---|---|---|
| 291, B1F's right room | 0 | (10,23) | (11,23) | 16 and 144 |
| 293, B2F's left room | 1 | (18,44) | (19,44) | 16 and 144 |
| 294, B3F | 2 | (8,11) | (9,11) | 16 and 144 |

- `Of(map)`: null on any other map.
- `TryReadBits(view, out bits)`: bit 0, 1 with the lift up. False when the saved game can't be read, its features' id isn't
  7, they are another lift's, or where it is is neither 0 nor 1.

**`Lift` and `LiftRide`**: `GymLift` and `GymRide`, renamed, as they are no longer the gym's alone. A room's lift is a
`Lift` of number 0 whose ends are the same tile at its two heights, so `EndOf`, `OtherEnd`, `Moved` and `Crosses` serve as
they are. `LiftRide` allows 320 busy frames.

**`LiftSet`** (new, a value): some lifts and their bits, with `LiftAt`, `LiftOver` and `LiftMoved`, which leave `GymFloors`.
`GymFloors` keeps the walls and has a `LiftSet`.

**`MapLifts`** (new): whose lifts a map has, the gym's, a room's or none. `TryReadBits(view, out bits)`, cheap enough for each
frame, and `TryRead(view, out LiftSet)`. `LiftWatch` asks it instead of `CanalaveGym`.

**`RoomLiftGround : IGround`** (new), over the terrain, the room's lift and whether it is up:

| Asked | Answer |
|---|---|
| `Start` | On the tile that rides, the end the bit says, also in the middle of a ride. Elsewhere, the tile's height nearest to the player's. |
| `Step` | The terrain's, if the next tile's height is less than `Terrain.TooHigh` away. Onto the tile that rides, its other end, with the bit changed. |
| `Jump` | None: the rooms have no ledges. |
| `AtGoalsLevel` | True: no tile but the lift's has two heights. |
| `CanEnd` | The terrain's, if the next tile has no height or it is less than `TooHigh` away. |

A tile's height is its own nearest to the walker's. With the lift up its six tiles also have the high end's, taken if it is
nearer: that is the game's rule for them.

**`WayOfMap`** picks it in `TryReadGround`, before looking at the water: the rooms have none. People and doors are
shut by tile, as on any map: no tile is in both parts but the lift's.

**The walk.**

- `LiftWatch.IsAboutToMove(view, player)` (new): on a busy frame, whether the player is on a tile where a lift rested in
  the last free frame, for 4 busy frames at most (1 traced).
- `Walking`, on a busy frame with no ride begun, asks it after `Started`. While it holds, the D-pad is held empty, a
  direction of the player's stops the walk, and nothing ends. Past it, the walk ends in silence, as today.
- The rest is ST-91's: the wait on the lift's tile until the ride, the announcement, and the way worked out again after it.

**`BikeBrake`**: with a ride in the way, nothing before it is braked for. The lift stops the bike dead at any speed.

**Why this shape.** For the search and the walk, a room's lift is one of the gym's with both ends on one tile. What differs is where
its state is kept and what ground is around it: a table's row and a ground. Those of the Pokémon League
([ST-93](../../stories/st-93-pokemon-league-lifts.md)) are the same feature, with other heights and never going down: they
would be rows, and a property of the row that `Step` minds.

## 3. Constitution checklist

- atdd: ok — the story's scenarios, red before any code
- core-puro: ok — `IMemory`, `IRom`, `ISpeech` and `IPad`, through what exists
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "room lift" enters the glossary, and "ride" is said of both
- fallos-esperados-sin-excepciones: ok — a lift or a height that can't be read ends in the message of the unreadable memory
- solid: ok — a new ground at the one place that picks them, and a source of lifts at the one that picks those
- god-module: ok — the table, the rule of a step and the source of the lifts are apart; `LiftSet` takes from `GymFloors` what isn't about walls
- magic-address: ok — maps, tiles, heights, ids and frames are named and cited; there is no new address
- literal-speech-text: ok — no new message

## 4. Risks

- **The gym's lifts change hands** in steps 2 and 3, `GymFloors` to `LiftSet` and `LiftWatch` to `MapLifts`: ST-91's
  scenarios and units stay green, with no change in what they expect.
- **The 4 frames of `IsAboutToMove`** count in the gym too, where the lift moves on the first. A battle on a lift's
  tile there ends the walk 3 or 4 frames later, in the same silence.
- **G between stepping on the lift and its ride**, some 15 frames, answers as if the ride were over, as in the gym.
- **A wild Pokémon** ends the walk, as on any map. On the lift's tile, too: the bit doesn't move.
- **The land's heights are read from the cartridge** when a way is worked out, once for each cell of a walk. B2F has four cells:
  step 6 looks at the time of a press there.

## 5. Tests

- `tests/features/iron-island.feature`, with `ACCESSIBLE_PLATINUM_RUN_PENDING=1` and a filter for this story.
- **Red on today's code**: G says a way with no ride; the walks hear no "Ascensor", or end in silence as the ride's task
  starts, and "Parado" isn't heard.
- **The rooms of the scenarios** are made up ([decision 0003](../../architecture/decisions/0003-read-the-rom.md)): the lift's
  six tiles and one corridor to each door, with a sloping tile at 136 between 144 and 128 in B3F's high one. Everything
  else is wall, except beside the lift, where the cliff is open floor at the other height, as in the game: what stops a
  step there is the height.
- **`IronIslandGame`** (new) in the suite, an `IWalkingGym`: writes the features and plays a ride with the note's frames. Counted from the frame the
  character takes the tile, the task on foot is at 15, the bit at 16, then a unit of height every 2 frames, and 262 frames of
  task. By a rule of its own it says which step the heights allow, so that a wrong one in the core doesn't hide.
- **Units:**
  - The ground: G in the middle of a ride, up and down, says the way from its end; a lift that is up can't be stepped on
    from the low part, nor one that is down from the high one; something faced on the other side of the cliff has no way
    through it.
  - Memory: another map's features, another lift's number and a place that is neither 0 nor 1 give the message of the unreadable memory.
  - The walk: a battle on the lift's tile ends it in silence; a direction in the busy frame before the lift moves says
    "Parado"; a ride of the player's own, with no walk, says nothing.
  - The bike: in the fast gear, a way with 1 or 2 steps after the ride isn't braked before it; a walk by bike rides the lift and arrives.

## 6. Steps

- [x] 1 — The suite's rooms, their game and the steps: the scenarios red for the right reason. `@pending` stays until the close.
- [x] 2 — `Lift`, `LiftRide` and `LiftSet`, out of the gym's: nothing heard changes, the whole suite green.
- [x] 3 — `RoomLifts` and `MapLifts`, with the units of memory; `LiftWatch` over `MapLifts`.
- [x] 4 — `RoomLiftGround` in `WayOfMap`: G's scenarios green (criterion 3).
- [x] 5 — `IsAboutToMove`, the ride's frames and `BikeBrake`: Shift+G's scenarios green (criteria 1, 2, 4 and 5).
- [x] 6 — With the player's permission, [the trace kit](../../implementation/trace-kit.md) with `-Tool`, hidden and silent: in B3F, G
  and Shift+G to the exit and to the stairs, on foot and by bike in both gears, the ride back and a direction during a
  ride; in B2F, Shift+G from one stairs to the other, and the time of a press. What a slot holds is looked at first: the
  player changes them.
- [x] 7 — The glossary, the player's guide in both languages, `scripts/check` green, the build installed
  (`scripts/install-tool.ps1`) and criterion 6 by ear.

They fit the 2 days.

## 7. Open questions

## 8. Decisions

- **D1** — The three lifts are a table in the core, as the Pastoria Gym's buttons are: a few constants of the game's
  code each, not one of its maps ([decision 0003](../../architecture/decisions/0003-read-the-rom.md)); reading them from RAM would
  need an address for each version.
- **D2** — The height is minded only in these rooms. On every map it would change ways the player trusts, with grounds nobody
  has traced; [ISSUE-06](../../issues/issue-06-other-level-of-a-bridge.md) is still where that belongs.
- **D3** — A room's lift is a `Lift` with both ends on one tile, not a kind of its own: the search, the words, the ride's
  watch and G during a ride need nothing new.
- **D4** — The ride is still known by the bit that changed. The busy frame before it is waited out, not taken for a ride:
  a trainer or a wild Pokémon on that tile is never announced as a lift.
- **D5** — One limit of frames for every ride, 320, and one of 4 for the wait: what ends a ride is the character being at its
  end, and the limits are only a way out.
- **D6** — No player-facing choice was open after the story; the technical ones are the tech-lead's, as the player asked.

## 9. Implementation

As planned, with these differences:

- **A lift left in the other part gives no ride.** `RoomLiftGround.Step` also asks for the tile's height to be that of
  the lift's end. With section 2's rule alone, a walker below would step onto a lift that is up, at the land's own height,
  and ride it down to where they are. The game never leaves a lift in the other part.
- The suite tells a room's two doors apart by where they are from the player, not by name: the real maps name them by
  their own tables. `WalkSteps`'s "the character has gone ..." now takes only ways that start with a number, so that
  "has gone through the door at" is the cave's.
- Section 1 no longer cites the gym's ride by its path: this story renamed it.

**Traced** (2026-12-30, with the trace kit, hidden and silent, on copies of the player's slot 1): in B3F, from 10,11, G
and Shift+G to the exit, out of the cave; Shift+G down from on top of the lift to the stairs; a direction during the ride
("Parado", and the character stays on the lift at the top); the exit by bike in both gears. In B2F's left room, Shift+G
from the stairs at 14,48 to those going up, through B2F into B1F, stopped once by the Repel's end and taken up again. A G
press took under 0.1 s in both rooms. In B1F's right room, Shift+G from 6,26 to the stairs going up rode the lift and went
on in the high part; that walk was not followed to its end.

## 10. Review

Two generic reviews (standards and spec) and the project's, over `9fe56de..HEAD`. The player left the internal findings to
the developer.

| Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|
| spec | hard | `IronIslandTests` | The bike's unit walked to a person, whom nothing is braked for: it passed without the change. | Fixed: it faces a bookshelf and asks the D-pad to stay held up to the lift; red without the change. |
| standards-core, generic-standards | hard | `RoomLifts.TryReadBits` | A loose offset beside a named one. | Fixed: `WhereOffset`. |
| generic-standards | judgement | `MapLifts.TryRead` | A check of the gym's map that reading the gym already makes. | Fixed. |
| generic-standards | judgement | `WayOfMap`, `Walking.Rides` | A comment left unwrapped, and a variable for nothing. | Fixed. |
| generic-standards | judgement | `IronIslandTests` | Shift+G was tested only in B3F. | Fixed: a case for each of the other two rooms. |
| standards-core, generic-standards | judgement | `WayOfMap`, `MapLifts` | Which lifts a map has is asked in three places. | Kept: `WayOfMap` is the one place that picks grounds, and ST-93's lifts are rows of the table. |
| generic-standards | judgement | `IronIslandTests` | No unit for a saved game or heights that can't be read during a walk. | Kept: they go through the paths ST-91 and ST-43 already test. |
| standards-core | judgement | `IronIslandGame`, the feature | The cave is no gym, yet its fake is an `IWalkingGym`; the feature says "the cave's lift", not "room lift". | Kept: the interface is the suite's for any floor with a puzzle, and the feature's words are the story's. |
| spec | judgement | `BikeBrake` | Corners before the lift aren't braked for either. | Kept, the player's choice (2026-12-30): it is the plan's rule, and the way is worked out again after an overshoot. |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the refinement had the lift's state changing as the ride starts; it changes one frame later, and the
  walk would have ended there in silence. Logging each frame showed it.
- Gates: `scripts/sanchin check`.
- Friction: the refinement's press of Y was too short to take the bike out, and was noted as if the bike couldn't be tried. B1F's
  right room had no save state: a trace walked there from B3F, and the end of a Repel stopped it halfway.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: nothing to the check by ear (2026-12-30). One rule of the design let a walker below ride down a lift left
  above, and a unit asked for the tile's height too. The bike's unit passed without the change; the reviews caught it.
- Gates: `scripts/check`, with `--no-pending` and, for this story's scenarios, with the pending ones run, and both
  reviews. The end-to-end suite was not run: the tool and the launcher don't change.
- Friction: commands quoted through `wsl.exe` were expanded twice, and one left a stray file in the worktree.
  `scripts/install-tool.ps1` still records no commit from a worktree.

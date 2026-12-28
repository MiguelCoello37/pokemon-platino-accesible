# Plan — The ways and the walk ride the lifts of the Canalave Gym (ST-91)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-91 — In the Canalave Gym, Shift+G and G take the lifts that lead to what is selected](../../stories/st-91-canalave-gym-lifts.md) ·
**Other plans:** none (the keys and the pad already reach the core; the tool and the launcher don't change)

## 1. Current state

- **The ground.** `WayOfMap.TryReadGround` is the one place that picks a map's ground
  (`src/AccessiblePlatinum.Core/WayOfMap.cs:112`). In this gym it gives the terrain of the cartridge, or the water's
  over it, which have no wall inside the gym: G goes through the walls, and knows no lift.
- **What is shut and where a way ends** are kept by tile alone: `Blocked` (`src/AccessiblePlatinum.Core/WayOfMap.cs:212`)
  and `Ends` (`src/AccessiblePlatinum.Core/WayOfMap.cs:187`). Someone on the fourth floor shuts the first. And
  `WayFinder.Find` answers that the player is there as soon as the tile is the end's
  (`src/AccessiblePlatinum.Core/WayFinder.cs:47`).
- **A place of the search** is a `Spot` (`src/AccessiblePlatinum.Core/Terrain.cs:10`), with the height already in it
  since ST-78. Nothing in it changes when the player uses something of the map.
- **A move** is one step and one kind (`src/AccessiblePlatinum.Core/WayFinder.cs:26`), and a stretch is steps in a
  heading. `WaySentence` words both (`src/AccessiblePlatinum.Core/WaySentence.cs:23`).
- **The walk** ends, silent, on the first busy frame that isn't going ashore, starting to surf or entering
  (`src/AccessiblePlatinum.Core/Walking.cs:153`), and when the player's location jumps more than one tile between two
  free frames (`src/AccessiblePlatinum.Core/Walking.cs:186`), as a sliding ride does.
- **The height** `MapObjects` reads is the fine one, + 0x74 (`src/AccessiblePlatinum.Core/MapObjects.cs:32`): the one
  that is right after a ride. Nothing reads the coarse one.
- **The saved game's features** are read already (`src/AccessiblePlatinum.Core/SavedGame.cs:86`).

The facts of the game are in [the gym's note](../../implementation/canalave-gym.md). Found while planning, in the dump of
the player's game made for the story, and written there:

- The walls and the lifts' table are in RAM while the gym is on screen, in overlay 8, equal to the cartridge's byte by
  byte: the walls at `0x0224D255`, 4 floors of 32 × 32 bytes; the table at `0x0224CD88`, 24 entries of 16 bytes.
- In the gym the game asks only those walls whether a tile stops the player, never the terrain's
  (`TerrainCollisionManager_WillPlayerCollide`).
- Every person's fine height is their floor's: 0, 160, 320 or 480.
- No two lifts share an end, and every tile a lift slides over between its ends is a wall of its floor.

A throwaway copy of `WayFinder`, with its order for ties, run over that dump with section 2's rules gives, word for word,
every way of the scenarios, and the Leader's 13 rides in the scenario's order, in milliseconds.

## 2. Design

**`CanalaveGym`** (new; `IMemory` and `AddressTable`): the gym as the game keeps it. Map 35, features id 3, 160 of height
a floor.

- `TryRead(view, out GymFloors)`: the walls, the lifts and their bits, together. False when something can't be read, the
  features are another map's, or what is there isn't the gym's: a wall that is neither 0 nor 1, an end off the 32 tiles or
  off the four floors. That is what memory holds before the overlay is loaded.
- `TryReadLifts(view, out bits)`: the bits alone, cheap enough for each frame; null outside the gym.
- `AddressTable` gains `canalaveWalls` and `canalaveLifts`.

**`GymFloors`** (new, a value): `IsWall(tile, height)`; `LiftAt(tile, height, bits)`, the lift that rests there;
`EndOf(lift, bits)`. **`GymLift`**: its number and its ends A and B, each a tile and a height.

**`Ride`** (new enum): `LiftUp`, `LiftDown`, `PlatformLeft`, `PlatformRight`, `PlatformUp`, `PlatformDown`, told by one
function from where it starts and where it ends: by the height if it changes, by the tile if not.

**`Spot` gains `uint Lifts = 0`**, the bits of the lifts, 0 on every other map. With the height, which is the floor's, a
spot of the search is a tile, a floor and where each lift is.

**`CanalaveGround : IGround`** (new), over the terrain, the floors, the people standing and the height of the goal:

| Asked | Answer |
|---|---|
| `Start` | The tile, the floor of the height and the bits. A height between two floors, or a tile that is a wall, is a player being carried: the end of the lift that has them on its line, so G in the middle of a ride says the way from where it leaves them. |
| `Step` | None into a wall, off the floor or onto someone of that floor. Onto a lift that rests there, its other end, with its bit changed. Otherwise the next tile. |
| `Jump` | None. |
| `AtGoalsLevel(spot)` | Whether the spot's floor is the goal's. |
| `CanEnd` | `AtGoalsLevel`. |

- `AtGoalsLevel` is new in `IGround`; the other three grounds answer true, so nothing changes in them.
- The terrain is asked only for `Unreadable`; `WayOfMap` still asks it for the exit's push, as on any map.

**`WayOfMap`** picks it in `TryReadGround`, before looking at the water: indoors nobody surfs or rides the bike. There,
people leave the tiles shut for every floor and are given to the ground with their height; the exit's tile stays shut, being open only
on the first floor. The goal's height is that of the map object of the person selected, by its local id; for anything
else, 0: the exit and the statues are on the first floor. "Already there" moves from `WayFinder` to `WayOfMap`: the tile
is an end **and** `AtGoalsLevel(start)`. In the search, an end's tile on another floor is refused by `lastStep` and falls
to an ordinary step, as the code already does.

**A ride in the way.** `Move` and `Stretch` gain `Ride? Ride = null`. `MoveOf` sets it when the step changes `Lifts`, from the
tile stepped on to the spot it leads to. In `WayFinder`:

- The step onto the lift joins the stretch before it, if it can, and its ride adds one stretch; the step after a ride
  always begins another. The number of steps doesn't change, so the search stays by layers.
- The key that joins two walks into one gains the ride.
- `StretchesOf` gives the ride as a stretch of its own, with 0 steps. It is never the first of a way nor the last.

`WaySentence` words it with six new messages: "ascensor sube", "ascensor baja", "plataforma a la izquierda", "plataforma a
la derecha", "plataforma arriba", "plataforma abajo" ("lift goes up", "lift goes down", "platform left"…). What the walk
announces is the same message with its first letter in capitals, from one function of `WaySentence`.

**The walk.** `LiftWatch` (new) is all `Walking` knows of the lifts:

- `See(view)`, each free frame of the walk: keeps the bits.
- `RestsAt(player)`: whether a lift rests where the player's map object is.
- `Started(view, player)`, on a busy frame: the `GymRide` of the lift whose bit has changed since the last free
  frame and has the player on its line; null if none. The game changes the bit and starts the task in one call.

`GymRide` (new, beside `Landing`) keeps the end and the `Ride`, and answers whether the task can still be the ride: up to
200 busy frames until the player's tile and fine height are the end's (124 traced), and 12 more from there (5 traced).

`Walking.AfterFrame`, on a busy frame, before the branch that ends the walk:

1. With no ride under way, it asks `Started`. A new one is said, without interrupting, as "Has llegado" is.
2. While it can still be the ride: the D-pad is held empty and the location is followed, so the jump of tiles isn't
   another place. A direction of the player's stops the walk as ever; the lift goes on by itself.
3. When it can't, as today: the walk ends in silence. That is a trainer who takes the character as the lift stops.

On the first free frame after it, the ride is forgotten, and so is the way: it is worked out again even if the tile is the
same, which is what going up or down leaves.

**Stepping on.** From the frame the character takes the lift's tile until the ride, some 16 to 18 frames, memory looks just
as it does after a ride. The search would then answer from a lift that isn't going to move, and could even say "Has
llegado" beside the goal. So when the player's tile changes during the walk to one where a lift rests, the walk holds the
D-pad empty and waits for the ride, with the limit of 60 frames without moving that the walk already has.

**Why this shape.** The lifts are part of where the walker is, not of the ground: one search gives the shortest way, also
when a lift has to be brought back. The ride is recognised by the lift that moved, not by what the walk expected, so it
can't be taken for a battle, nor the reverse. Every other map keeps its ground, its spots and its ways.

## 3. Constitution checklist

- atdd: ok — the story's scenarios, red before any code
- core-puro: ok — `IMemory`, `ISpeech` and `IPad`, through what exists
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — gym lift and ride are in the glossary
- fallos-esperados-sin-excepciones: ok — walls or lifts that aren't there end in the message of the unreadable memory
- solid: ok — a new ground picked at the one place that picks them; `AtGoalsLevel` holds for the four grounds
- god-module: ok — the gym's memory, the rule of a step, the watch of the lifts and a ride's time are apart; `Walking` gains one branch
- magic-address: ok — both addresses go in the version's table, cited; map, id, floor height and frames are named
- literal-speech-text: ok — message ids, in both languages

## 4. Risks

- **Every way goes through `WayOfMap` and `WayFinder`.** Steps 2 and 3 change them with the gym out of play: the suites of
  ways, walks and the other gyms' hints stay green before the gym's ground is added.
- **A trainer as the lift stops.** If their task follows the ride's with no free frame between, the D-pad stays held empty
  for up to 12 frames and the walk then ends in silence. Step 7 looks at it in the real game.
- **G in the frames between stepping on a lift and its ride** answers as if the ride were over: some 16 frames,
  while the player walks. The walk isn't affected.
- **Shift+G pressed in those same frames** starts from the lift's tile; the ride is recognised all the same.
- **The overlay's addresses** are the Spanish version's. Another version without them can't be supported in this gym, as with any address.
- **Reading 4.5 KB each time the way is worked out**, once a step: step 7 looks at the time of a press inside BizHawk.
- **Someone on the other level of a bridge** ([ISSUE-06](../../issues/issue-06-other-level-of-a-bridge.md)) stays as it is:
  `AtGoalsLevel` could serve it one day, but other maps' heights aren't traced for this.

## 5. Tests

- `tests/features/canalave-gym.feature`, with `ACCESSIBLE_PLATINUM_RUN_PENDING=1` and a filter for this story.
- **Red on today's code**, each for its own reason: no way or no ride (the rides, the exit, the trainer who stops the walk,
  the direction during a ride); G through the walls; "6 a la derecha, 3 abajo" in the one of the walls, as sideways goes
  first in a tie; the Leader in the way on the second floor; "Has llegado" under the Leader.
- **The floors of the scenarios** are made up: open only where the scenarios' ways go, and wall everywhere else
  ([decision 0003](../../architecture/decisions/0003-read-the-rom.md)). They aren't the gym's. The throwaway search gives
  on them the same ways as on the real ones. 32 × 32 each; rows not listed are all wall:

  ```
  floor 1
   9 ################..........######
  13 ########....####.####....#######
  14 ########.#..####.####.##########
  15 ########.#..####.####.##########
  16 ########...............#########
  17 ########.#######################   (and rows 18 to 21)
  22 ########.############.#######.##   (and rows 23 and 24)
  25 ########.############.#####...##
  26 ########.........####.........##
  27 ########.........###############
  floor 2
   3 ###########........#############
   4 ###########......######.......##
   5 ###########.###########.#####.##   (and rows 6 to 8)
   9 ###########.###########...###.##
  10 ###########.####################   (and rows 11 and 12)
  13 ###########.############......##
  14 #############################.##   (and rows 15 to 20)
  21 ##.......####################.##
  22 ##.#####....######....#######.##
  23 ##.#############################   (and rows 24 and 25)
  26 ##....##########################
  floor 3
   3 #####....#######################
   4 #####......###......##.....#####
   5 #####.####################.#####   (and rows 6 to 9)
  10 #####.####################.##.##   (and rows 11 to 16)
  17 ##....##########################
  18 ##.#############################   (and row 19)
  22 ##.#######################.##.##   (and row 23)
  24 ##.#######################....##
  25 ##.#############################
  26 ##....##########################
  floor 4
   3 ################.###############   (and rows 4 to 9)
  ```

- **`CanalaveGymGame`** (new) in the suite, an `IWalkingGym`: writes the walls, the lifts' table, the bits, `0x00AD0DC0`
  on coming in, and the features' id. The scenarios ride 14 lifts, by number and ends: 0, 1, 4, 5, 6, 8, 9, 10, 11,
  12, 13, 16, 17 and 18; the others go on walls. It plays a ride with the note's frames: the task and the bit 16 frames after the location, 44 or 124
  frames up or down with the height changing, a tile each 4 frames sliding and 5 more to end. By a rule of its own
  it says which step a floor allows, so that a wrong one in the core doesn't hide. The exit's mat is on the drawn map.
- `PlacesGame`: an object gains a height, and `Occupied` counts only who is on the player's floor. `WalkingGame.MostFrames`
  is too short for the walk to the Leader, 186 steps and 13 rides: it becomes the walk's own limit, longer here.
- **Units:**
  - `WayFinder`: a ride adds no step; two ways of the same length, one with a ride more, take the one with fewer
    stretches; the step after a ride in the same heading begins a stretch.
  - The gym's ground: a lift that is away is plain floor; the goal's tile on another floor is walked over; a statue on the first
    floor has a way from the second; G in the middle of a ride, up and sliding, says the way from its end.
  - Memory: another map's features, a wall of 2 or an end off the floors give the message of the unreadable memory.
  - The walk: a battle that starts on a lift's tile without its bit changing ends it in silence; a trainer who takes the
    character as the lift stops too; Shift+G during a ride says "Parado"; the ride back beside the goal doesn't say
    "Has llegado" before the ride; a ride of the player's own, with no walk, says nothing.
  - The wording in English, on the message table.

## 6. Steps

- [x] 1 — The suite's gym, its floors and the steps: the scenarios red for the right reason. `@pending` stays until the close.
- [x] 2 — `AtGoalsLevel` in `IGround` and "already there" in `WayOfMap`: nothing heard changes, the whole suite green.
- [x] 3 — `Spot.Lifts`, and `Ride` in `Move`, `Stretch` and `WayFinder`, with its units; the messages and `WaySentence`.
- [x] 4 — `CanalaveGym`, `GymFloors` and the addresses, with the units of memory.
- [x] 5 — `CanalaveGround` in `WayOfMap`: G's scenarios green (criteria 3 to 6).
- [x] 6 — `LiftWatch`, `GymRide` and the walk: Shift+G's scenarios green (criteria 1, 2 and 7 to 9).
- [x] 7 — With the player's permission, [the trace kit](../../implementation/trace-kit.md) with `-Tool`, hidden and silent, over
  slot 1: G and Shift+G to the trainer at 14,3 and to the Leader, with a ride of each direction, what is said and when; a
  trainer beside a lift; and the time of a press. What a slot holds is looked at first: the player changes them.
- [x] 8 — The player's guide in both languages, `scripts/check` green, the build installed (`scripts/install-tool.ps1`)
  and criterion 10 by ear.

They fit the 2 days.

## 7. Open questions

## 8. Decisions

- **D1** — The walls and the lifts are read from RAM. [Decision 0003](../../architecture/decisions/0003-read-the-rom.md) puts
  RAM first and keeps the game's maps out of the repository;
  [0005](../../architecture/decisions/0005-terrain-from-the-rom.md) speaks of a land's terrain, which here has no walls, and
  named the gyms' mechanisms as what it left out. No table of either goes in the core.
- **D2** — The search carries the lifts' bits. Leaving them out, and working the way out again after each ride, would give
  ways that count on a lift the way itself has moved. There are 2768 places to search at most.
- **D3** — A ride belongs to the step that leads onto the lift, not to a step of its own: the search stays by layers and
  criterion 6 comes out of it.
- **D4** — A ride is known by the bit that changed, not by the task's function nor by what the walk expected: no more
  addresses, and a trainer on a lift's tile is still a trainer.
- **D5** — G during a ride answers from its end, as in the Pastoria Gym it answers for the level the water goes to: the
  bit says it from the first frame, and criterion 5 counts each lift where it is now.
- **D6** — The rides are said without interrupting, so that "Caminando a…" is heard whole when the first lift is a step away.
- **D7** — People on their own floor only in this gym, by their fine height. Doing it on every map would change ways the
  player trusts, with heights nobody has traced.
- **D8** — No player-facing choice was open after the story; the technical ones are the tech-lead's, as the player asked.

## 9. Implementation

Built as designed. What changed against the plan:

- **The floors of section 5** had a wall at the third floor's end of lift 11, (29,9): the row of the walls goes from 9 to
  16, not from 10. The game's own tile is open. With the wall the Leader had no way.
- **The way back of "The way rides a lift from where the player left it"** is "3 a la izquierda, 9 abajo…", not "2 a la
  izquierda, 10 abajo…". The walk works its way out again after each step, as on any map, and of two ways as short takes
  the one that goes sideways first: it ends under the trainer, not to their left. The steps and the rides are the same.
- `FloorTile`, a tile and a height, is what a lift's ends, the people standing and the player's place are; `GymRide` is
  given the lift and the bits, and works out its end and its `Ride`.
- `CanalaveGym.TryReadLifts` is false when the saved game keeps another map's features while in the gym.
- In the suite, a gym takes the walk when it is shown, not when it is made: a step of another gym's took it.
- `GymFloors` keeps the lifts by their ends: the search asks for one at every step, and going through the 24 made the
  frame of each step of a far walk take 22 ms (25.8 the longest).

What step 7 saw in the real game, over slot 1, hidden and with the player's permission:

- **The walk to the Leader**, with the trainers calmed: the 13 rides in the scenario's order and "Has llegado". To the
  trainer of the second floor and back out of the gym: "Ascensor sube", "Has llegado"; "Ascensor baja", "Has llegado".
- **A trainer as the lift stops**: there are 3 free frames before their task, the walk ends in silence with the D-pad
  released and the trainer's words are read.
- **A direction during the ride**: "Parado", the lift finishes and the character stays at its end.
- **The time**: G answers in 4 to 25 ms, 56 the first time. In the walk to the Leader, the 80 frames that took over 8 ms
  have a median of 11.1 ms and a longest of 15, under the 16.7 of a frame.

## 10. Review

Over `d82468c...a7aa47a`. The generic review's two briefs, given this project's standards, story and plan; then the
project's pass, by the developer, over the constitution, the scenario delta and the superseded criterion: nothing new.

| Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|
| generic-standards | hard | `LiftWatch`, `Walking.Start` | The lifts' bits outlived a walk: a lift the player rode between two walks could be taken for the next one's ride. | Fixed, with a test: a walk begins by forgetting them. |
| generic-standards, generic-spec | hard | `Walking.AfterFrame` | People who can't be read during a ride ended the walk in silence. | Fixed, with a test: it says so. |
| generic-standards, generic-spec | hard | `LiftWatch.Started`, `RestsAt` | A gym that can't be read is "no ride" and "no lift". | Justified: the busy frame may be the exit's, with the gym already going from memory, and a false message there is worse; on a free frame the way, worked out on that same frame, says it. |
| generic-spec | judgement | `GymRide.CanStillBe` | A state loaded during a ride, itself with the character taken, was followed as the ride. | Fixed, with a test: off the lift's line it isn't the ride. |
| generic-standards | judgement | `CanalaveGround.Start` | On an end's own tile, in the frames before the lift moves off, G answers from that tile. | Justified: section 4 has it as a risk; there the tile alone doesn't tell a rider from who walks over it. |
| generic-standards | hard | `PastoriaGymSteps` | The Leader's name was chosen by the map. | Fixed: each gym says its own Leader. |
| generic-standards | judgement | `WayOfMap`, `Walking` | A second reason to change: the gyms' rules, and the lifts. | Justified: `TryReadGround` is the one place that picks a ground, and what a ride is lives in `LiftWatch` and `GymRide`; the walk only waits. |
| generic-standards | judgement | `LiftEnd` | It also named where people stand, and tile and height still went loose. | Fixed: `FloorTile`, passed whole. |
| generic-standards | judgement | `WayOfMap.MoveOf`, `LiftWatch.Started` | Both work out the ride. | Fixed in part: `GymRide` does it from the lift. `MoveOf` keeps its own: the search has spots, not lifts. |
| generic-standards | judgement | `Walking`, `CanalaveGym`, `CanalaveGymSteps` | Comments that said what. | Fixed. |
| generic-standards | judgement | `CanalaveGymTests`, `CanalaveGymSteps` | The same wait twice. | Fixed: `WalkingGame.WaitUntil`. |
| generic-spec | judgement | Both guides | They read as if every ride were said "Ascensor sube". | Fixed. |

The final code was walked again to the Leader in the real game, hidden: the same 13 rides.

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the story's note placed the walls in the game's code but not where they can be read; a dump kept from the
  refinement settled it with no new trace.
- Gates: `scripts/sanchin check`.
- Friction: none; the search written again with `WayFinder`'s own order for ties checked every way of the scenarios.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: nothing to the check by ear. One scenario of the way back expected a way as short but in another order: the plan
  had worked it out in one go, and the walk does it again after each step. The reviews found three defects in unusual
  moments, a lift ridden between two walks, people who can't be read and a state loaded during a ride.
- Gates: `scripts/check`, with and without the pending scenarios, and both reviews. The end-to-end suite was not run: the
  tool and the launcher don't change.
- Friction: the kit was copied and extended again, now to log each frame, to calm the trainers and to put one beside a
  lift; which person was the goal changed with where they stood, and two runs were lost to it. `scripts/install-tool.ps1`
  still records no commit from a worktree.

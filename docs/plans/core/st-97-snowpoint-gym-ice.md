# Plan — In the Snowpoint Gym the way is a search of its own over the ice, and the walk lets go while the character slides (ST-97)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-97 — In the Snowpoint Gym, Shift+G and G take the slides that lead to what is selected](../../stories/st-97-snowpoint-gym-ice.md) ·
**Other plans:** none (the tool and the launcher don't change)

## 1. Current state

- **The way** is found by `WayOfMap.TryFind` (`src/AccessiblePlatinum.Core/Walk/WayOfMap.cs:37`) with `WayFinder.Find`
  (`src/AccessiblePlatinum.Core/Walk/WayFinder.cs:47`): one tile a move, the fewest steps and then the fewest stretches. A
  `Spot` has no room for the snowballs left. Ice (`0x20`) is a floor like any other, and a snowball is shut, as any map object.
- **A map with rules of its own** can give its ground, `IMapWithGround` (ST-95). That isn't enough here: `IGround.Step` is one
  tile, and the order of criterion 3 is another one.
- **The heights** are read at the centre of a tile (`src/AccessiblePlatinum.Core/Map/LandHeights.cs:85`). Comparing the centres
  of two tiles gives the wrong slope in 24 of the gym's pairs of ice tile and direction.
- **The walk** looks for its way again on every tile the character takes (`src/AccessiblePlatinum.Core/Walk/Walking.cs:319`) and
  pushes at once: during a slide it would look from a tile where nobody stops. It ends when the location jumps more than
  one tile between two frames (`src/AccessiblePlatinum.Core/Walk/Walking.cs:172`).
- **G and Shift+G** (`src/AccessiblePlatinum.Core/Map/PointSpeech.cs:89`, `src/AccessiblePlatinum.Core/Map/PointSpeech.cs:114`)
  don't know of a character in motion.

**What the game keeps while sliding**, traced for this plan and written in
[the Snowpoint Gym](../../implementation/snowpoint-gym.md#a-slide-in-memory): no task runs, bit 0 of the avatar's movement flags is on
from the second tile to the frame the character rests, and the location follows the map object tile by tile, also at full speed.

## 2. Design

### The rule of a push: `IceFloor` (new, `Walk/`)

The floor as one search needs it, built once for it: the tiles that can be stepped on from the player's, numbered, and for
each one and each heading the tile next to it or none, whether it goes up or down, whether it is ice and which breakable
object stands on it. The walls and one-way tiles are `Terrain.Step`'s; the shut tiles, `WayOfMap`'s, without the breakable
objects. After that a push asks nothing of the terrain.

`Push(state, heading)` gives the state at rest and the tiles covered, or none when the character doesn't move. A state is the
tile's number and one bit for each object broken, up to 32; any more stay shut. It is the rule of the implementation note: the
first tile without breaking anything; then, on ice, break with speed 1, turn back or stop if what is next is shut, take or
give speed by the slope.

The slope is the game's own question: the height 4 units ahead of the centre of the tile under the character against the
height at its centre. `LandHeights.At` takes an offset from the centre, none by default, and `Terrain.SlopeTowards(tile,
heading)` gives -1, 0 or 1.

### The search: `SlideFinder` (new, `Walk/`)

By layers of pushes. In a layer each state keeps its way over the fewest tiles and, of those, the first. A layer is sorted by
the order of the state before and then by heading, which is the order left, right, up, down over the whole way. A press towards
an end, by `WayOfMap`'s `ends` and `LastStepOf`, is a push over one tile; the first layer that has one ends the search.

It gives stretches, as `WayFinder`:

- A push that leaves the character on the next tile is a `Step`, also when it got there by sliding back: 4,176 of the
  gym's pushes do.
- Any other is the new `MoveKind.Slide`. Slides in a row in one heading are one stretch, `Steps` being how many.

### Which maps: `IMapWithIce` and `SnowpointGym` (new, `MapsWithRules/`)

```csharp
/// A map whose ice sends the character sliding, asked only on it.
internal interface IMapWithIce : IMapWithRules
{
    /// Whether a slide with speed breaks this map object and goes on.
    bool Breaks(MapObjectRecord each);
}
```

`SnowpointGym` is map 167 and breaks what has looks 118. One line in `GameSpeech`'s list. `WayOfMap.TryFind` asks for an
`IMapWithIce` where it calls `WayFinder` and, if there is one, calls `SlideFinder` with the same ends; everything before
and after is shared. On any other map nothing changes.

### When the character slides

`OverworldView.ReadMotion()` reads the avatar's movement flags, move state (`+0x14`) and player move state (`+0x18`).
`WayOfMap.TryReadSliding(view, cells, out sliding)` is false on a map without `IMapWithIce`; on one with it, the character slides when
the move state is 1 and either

- the forced movement bit is on, or
- they are on an ice tile and the player move state isn't 0 or the location hasn't reached the map object's tile: the first
  tile of a push, before the game forces anything. Its first frame has only the second sign.

The move state has to be 1 because a trainer who stops a slide leaves the forced bit on and the move state at 0. Pushing
against a wall is move state 1 with none of the other signs, so it isn't a slide.

### The walk: `Sliding` (new, `Walk/`), a takeover

As [ST-101's plan](st-101-walk-by-what-takes-it-over.md) foresaw, one file and one line in `GameSpeech`; `Walking` doesn't change.

| Asked | Answer |
|---|---|
| `OnFree`, sliding | `HoldNothing`: no search and no push |
| `OnFree`, the first frame at rest after it | `LookAgain`: one search, from where the character really is |
| `OnFree`, motion that can't be read | `Unreadable` |
| `OnTaken` | null: a trainer or a battle ends the walk in silence |

- **Holding nothing matters**: with a direction held as a slide stops, the game starts the next push without rest (traced).
- **A slide isn't a jump of the location**: the walk still follows the location on each frame of the slide, and it never
  moves more than one tile. A save state loaded does, and ends the walk as today.
- **It isn't "no way" either**: the 60 still frames count from the last tile taken. The longest wait on one is 32 frames, sliding
  back.
- **The player's direction** is looked at before the slide's answer, so it says "Parado" at once; the D-pad stays held empty until
  they let go, and the game ends the slide (criterion 7).

### The keys and the words

`PointSpeech` asks `TryReadSliding` in `PressWay` and `PressWalk` before choosing a point, and says "Ahora no". Shift+G during a
walk never gets there: it stops it.

Eight messages: a slide in each direction, and the same with how many, "desliza arriba {0} veces" ("slide up {0} times"). One slide
is said without a number. `WaySentence` chooses between them by the stretch's `Steps`.

### What it costs

The search written as above, over the real floor on .NET Framework, the tool's runtime:

| Way | States seen | Time |
|---|---|---|
| To a trainer or the exit | 15 to 107 | 0.1 ms |
| From coming in to the Leader | 26,703 | 29 ms |
| No way: every state | 34,222 | 35 ms |

A press costs two frames at most. A walk looks once or twice for each push, always at rest: once as the slide ends and once if
the character turns. So nothing is kept from one search to the next (D3).

### For the stories after it

- [ST-98](../../stories/st-98-snowpoint-gym-snowballs.md): `SnowpointGym` gains `IMapWithPoints`. A way to a snowball must not break it:
  the goal's own stays shut, a condition where `WayOfMap` gives the breakable objects.
- [ST-99](../../stories/st-99-snowpoint-gym-hint.md): an `IGymHint` that says the first push of `TryFind`'s way to the Leader.
- [ST-100](../../stories/st-100-snowpoint-temple-ice.md): another `IMapWithIce`, that breaks nothing.

## 3. Constitution checklist

- atdd: ok — the eight scenarios of the story; units for the rule of a push and for the frames of a slide
- core-puro: ok — `IMemory`, `IRom` and `IPad`, through what exists
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "slide" and "snowball" are in the glossary; "way" and "takeover" gain the slide
- fallos-esperados-sin-excepciones: ok — motion, land or objects that can't be read say that the memory can't be read
- solid: ok — one line in the list of maps and one in the takeovers, in `GameSpeech`; `IMapWithIce` has one question
- god-module: ok — the rule of a push, the search, the gym and the walk's wait are four modules; `WayOfMap` only chooses the search
- magic-address: ok — the avatar's offsets and bits, the ice's behaviour, the map and the looks are named and cited where they are read
- literal-speech-text: ok — eight message ids, in both languages

## 4. Risks

- **The costly search written with the types of the other one.** `Spot`, a `Terrain` call for each tile and a delegate for each
  move, over some 100,000 pushes, would take many times longer and be heard as a cut in the sound at each push. That is why
  `IceFloor` numbers its tiles first. Step 5 measures it in the tool: over 50 ms, it is made faster before closing.
- **A fake that slides by the core's rule** would prove nothing. The suite's gym has its own rule and the frames of the trace.
- **Someone who stands elsewhere in the middle of a slide**: the way is looked for again at each rest, so it is wrong for one slide at
  most. In the gym nobody walks.
- **A trainer met on the way** leaves the character at rest on the ice. A battle makes the avatar anew, at rest (read in
  `PlayerAvatar_Init`, not traced: it needs a battle won). The check by ear goes through it.
- **A point that is stepped on, in the middle of the ice**, would be passed over by a slide, and the search takes it for reached. The
  gym has none: the exit is on snow.
- **Nothing of the real floor goes into the repository** ([decision 0003](../../architecture/decisions/0003-read-the-rom.md)). The
  tests' is made up; section 5 has it, checked.

## 5. Tests

- **Scenarios**: the eight of ST-97 in `snowpoint-gym.feature`.
- **Their floor**, made up, columns 0 to 31 from row 4. `.` is snow, `X` the exit's mat, `i` ice, `<` a one-way tile (`0x31`), `u`, `l` and `r`
  ice that goes down towards up, left and right, at 40; the rest is at 32 and `#` is wall. The people and the 19 snowballs are at
  the gym's own tiles, as in the scenarios; those on a `#` are never reached.

```
####..#####.#####.##############
####ii#####.#####i##############
####.iiiiiii.####.##############
#####i#####.i####i##############
#.riiiiiiiiiii.##i##############
#i#i#i#####ii####i##############
#i#i#i#####.i####i###.##########
#i#i#.riiiiiii.##i###i##########
#i#i###i###ii####i###i##########
#i#i###i###.i####i###i##########
#i.i###.riiii.i.#i###i##########
#iii#######ii##i#i###i##########
#iii####.i.iiil.#i.##i##########
#iii####i##ii####ii##i##########
#iii####i##.i####ii##i##########
#iii<ii..##ii####ii##i##########
#iiii######.i####ii##i##########
#iiii######ii####ii##i##########
#...iiiiiii.iiiiii.##i##########
###########.u####u###i##########
###########ii####i###i##########
###########..iiii.iii.##########
###########.####################
###########.####################
###########X####################
```

  The simulation gives over it, word for word, the ways of all the scenarios of ST-97, the 33 pushes to the Leader among them, and
  each walk's end. ST-98 and ST-99 may need to add to it.
- **The suite's slide**, `SnowpointGymGame`, an `IWalkingGym`: the first tile is a step; then 8 frames a tile at speed 0, 6 at
  speed 1, 4 at 2 and 3, and 32 to slide back one. It sets the forced bit, both move states and the speed as traced, and leaves the forced
  bit on with the move state at 0 when a trainer stops the character. `LandBdhc` gains slopes from north to south.
- **Units**:
  - `IceFloor`, through G on small drawn floors: a slope up from rest, from speed 1 and into a wall; a snowball with and without speed, and
    one right after the slope, which the speed doesn't break yet; a one-way tile; snow that stops a slide; sliding back onto the
    next tile, said as a step.
  - The order: two ways of the same pushes and different tiles; of the same tiles and different first direction.
  - The walk: on no frame of a slide is a direction held; a slide at speed 3 doesn't end it; a location that jumps in the middle of one does.
  - G in the middle of a slide of Shift+G says "Ahora no" and the walk goes on (D5); G at rest with the forced bit left on says the way.
  - Motion that can't be read: G, Shift+G and a walk say that the memory can't be read.

## 6. Steps

Each ends with `scripts/check` green, and is a commit. The scenarios keep `@pending` until the story closes.

- [x] 1 — The suite's floor and snowballs, slopes from north to south, and the steps of the scenarios: the eight are red for the right reason.
- [x] 2 — The slope 4 units ahead, `IceFloor`, `SlideFinder`, `IMapWithIce`, `SnowpointGym`, `MoveKind.Slide` and its words: G says the
  ways (criteria 1 to 4).
- [x] 3 — `ReadMotion`, `TryReadSliding` and "Ahora no" (criterion 8).
- [x] 4 — The suite's slides, and `Sliding` in the walk (criteria 5 to 7).
- [x] 5 — The real game, hidden and silent, with the [trace kit](../../implementation/trace-kit.md) and `-Tool`, from
  `snowpoint-gym-ice-edge`: G to everyone; the walk to 17,3; the walk to the Leader with `calm on`, each rest against the simulation's;
  the exit; a direction in mid-slide. The time of the search is measured there. A tour of the gym joins `scripts/trace/tours/`, and
  `compare.ps1` shows that the other tours say the same.
- [x] 6 — The user guide in both languages, the glossary's "way" and "takeover", and the check by ear of criterion 9.

They fit the 2 days: the rule is known, the floor of the tests is drawn and checked, and the walk already has the place for it.

## 7. Open questions

## 8. Decisions

- **D1** — A search of its own, not `WayFinder` with more options. The order, the state and the cost are others; only the ends
  and the stretches are shared.
- **D2** — `IMapWithIce` and not `IMapWithGround`: a ground answers for one tile, and a slide isn't one. It asks only what differs
  between maps with ice, so ST-100 adds a file.
- **D3** — The way is looked for again at each rest and nothing is kept. It costs 30 ms at most, and a walk that trusted an old way
  would need to check where each slide ended.
- **D4** — The character slides as the game itself says, by its forced movement bit, and not by watching tiles go by. Only the first tile
  needs the ice under it.
- **D5** — G during a slide of Shift+G says "Ahora no" too, and the walk goes on. Criterion 8 left it out; the user chose it over
  saying the way that is left (2027-01-01).
- **D6** — The floor of the tests is made up, as in the other gyms, with the people and the snowballs where the scenarios put them.
- **D7** — No check of heights 20 apart: no two open neighbours of the gym are, and `Terrain` doesn't check it either.

## 9. Implementation

As designed, in the steps' order. What differs:

- **Three scenarios passed before any code**, because a walk that looks for its way again on every tile also gets to some
  places over the ice. They were changed so that they fail without it, and ask the same of the walk: "Shift+G slides to a
  trainer" goes to the one at 3,6, "Shift+G leaves the gym over the ice" starts at 11,4, next to the Leader, and "A direction
  during a slide stops the walk" starts at 11,25.
- **`SlideFinder` doesn't sort its layers.** Taken in order, a layer gives the next one in order; a way replaced by one over
  fewer tiles is left out when its turn comes. The first version, which sorted, took 50 ms in the tool.
- **`AvatarMotion`** is what `ReadMotion` gives: forced, moving and under way.
- `HeightsAt` and `LandHeights.At` take the offset from the centre as two numbers of units.
- "The character has left the gym", a step of ST-91's, now asks for the map the exit leads to: it passed in any other gym.

**In the real game** (hidden and silent, `snowpoint-gym-ice-edge`, 2027-01-01):

- G's ways to the six trainers and the Leader are, word for word, the scenarios' or, for the trainers without one, the simulation's.
- The walk to the Leader, with `calm on` (altered: nobody challenges): each of its 33 rests is on the simulation's tile, and it
  ends next to her with "Has llegado". From there, the walk to the exit ends outdoors.
- Without `calm`, the trainer at 3,6 stops that walk at 4,6, in silence.
- G in the middle of a slide of Shift+G says "Ahora no" and the walk goes on; during a slide of the player's own, both keys do.
- A direction at 17,15 says "Parado" and the slide ends at 17,6; Shift+G from there ends at 17,4.
- `compare.ps1` over the fifteen tours: the fourteen that were there say the same as `main`; only the gym's differs.
- The search to the Leader takes 30 ms in the tool, and 80 the first time after BizHawk opens; a way to a trainer takes about 4.

**Criterion 9 was played by Claude, at the user's request, instead of heard by the user** (2027-01-01), with the kit's `live.ps1`
from the same state:

- Shift+G to the Leader, unaltered, was stopped at 4,6 by the trainer at 3,6, and her two Pokémon were beaten there, on the ice.
- After it the character rests: the forced flag is off, and the move state and the speed are 0, as the scenario of criterion 6 supposes.
  G says the way from 4,6, and Shift+G goes on from there to 11,4, next to the Leader, with "Has llegado".
- That second walk was played with `calm on` (altered), as the user said that the other battles could be skipped: a second trainer who stops the same walk
  wasn't played.
- What was read is the text the tool gives to be spoken. Nobody has heard it through NVDA in this gym.

## 10. Review

Fixed point: `0521e74`. No review found the tool doing anything wrong.

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| 1 | generic-standards | hard | `Map/OverworldView.cs` | The avatar's flags and states stand under a citation that doesn't hold them. | Fixed: a group of their own, with theirs |
| 2 | generic-standards | hard | `Map/Terrain.cs`, `Ice` | No source beside it. | Kept: the header of the behaviours cites it, as the others |
| 3 | generic-standards | judgement | `Walk/WayOfMap.cs`, `TryReadSliding` | A second reason to change. | Kept: section 2 puts it there |
| 4 | generic-standards | judgement | `Walk/SlideFinder.cs`, `StretchesOf` | Repeats the shape of `WayFinder`'s. | Kept: that one also joins rides, and never a move that isn't a step |
| 5 | generic-standards | judgement | `Map/Terrain.cs`, `SlopeTowards` | A `Tile` holds an offset in units, and two numbers travel together. | Kept: one use, private to two methods |
| 6 | generic-standards | judgement | `Stretch.Steps` | It counts slides too. | Kept: its summary says so |
| 7 | generic-spec | judgement | section 4 | The first search after BizHawk opens takes 80 ms, over the limit of 50. | Kept: accepted by the user (2027-01-01); it is once per session, and only to the farthest goal |
| 8 | standards-core | hard | `SnowpointGymTests.cs` | G during a slide of Shift+G, which the player hears, has only a unit test. | Fixed: a scenario in its place, red without the "Ahora no"; also found by spec |
| 9 | standards-core | judgement | `MapsWithRules/IMapWithIce.cs` | `Breaks` takes a whole record and reads one field. | Kept: what breaks is a map object |
| 10 | spec | judgement | `SnowpointGymGame.cs` | Its comment says the fake's rule hides no mistake of the core's, but both come from one note. | Fixed: the comment says what proves them |
| 11 | spec | judgement | the story, "Supersedes" | Criteria 1 and 2 of ST-43 stop holding in the gym too. | Fixed |
| 12 | spec | judgement | section 9 | It says that all the ways are the scenarios'; three trainers have none. | Fixed |
| 13 | spec | judgement | `docs/user-guide.md`, both languages | "Parado" is only for a slide of Shift+G, and Shift+G also says "Ahora no". | Fixed |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: criterion 8 didn't say what G does during a slide of Shift+G; the user chose "Ahora no".
- Gates: `scripts/sanchin check` and `scripts/dated-rules`.
- Friction: the worktree the app makes can't be used from WSL, so another was created. The simulation of the refinement wasn't kept
  and was written again.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: three scenarios passed before any code, because a walk that looks for its way again on each tile gets to some places over
  the ice anyway; and the half of criterion 8 that the plan's grill added had no scenario, which the review found.
- Gates: none failed.
- Friction: the battle on the ice was left for the check by ear because a list of actions can't be written for it beforehand; played live,
  one command after another, it took a few minutes.

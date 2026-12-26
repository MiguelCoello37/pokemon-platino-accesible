# Plan — While surfing, the way and the walk go over the water and ashore (ST-83)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-83 — While surfing, G and Shift+G go over the water and ashore](../../stories/st-83-surf-to-selected.md) ·
**Other plans:** none; the tool and the launcher don't change (the keys and the pad already reach the core).

[ST-84](../../stories/st-84-surf-from-land.md) builds on section 2: how a spot knows it is on the water, the kinds of a
move, and how a walk outlives a task it caused.

## 1. Current state

- The search of a way asks an `IGround` for steps, jumps and ends (`src/AccessiblePlatinum.Core/IGround.cs:4`).
  `WayOfMap.TryReadGround` is the one place that picks it: the `Terrain`, or `PastoriaGround` over it
  (`src/AccessiblePlatinum.Core/WayOfMap.cs:109`).
- Every water tile is a wall for `Terrain.Step`, whoever walks (`src/AccessiblePlatinum.Core/Terrain.cs:138`). Its water
  set (`src/AccessiblePlatinum.Core/Terrain.cs:34`) has the waterfall, `0x13`. A `Spot` has a tile, a bridge flag and a
  height that only the Pastoria Gym uses (`src/AccessiblePlatinum.Core/Terrain.cs:10`). So G, surfing, says "No hay
  camino" unless the end is one press away.
- `Move` and `Stretch` tell a jump with a `bool` (`src/AccessiblePlatinum.Core/WayFinder.cs:8`); `WaySentence` picks one
  of two wordings with it (`src/AccessiblePlatinum.Core/WaySentence.cs:19`). The last step onto an end is always a plain
  one (`src/AccessiblePlatinum.Core/WayFinder.cs:49`).
- `OverworldView.ReadOnFoot` only tells on foot from anything else (`src/AccessiblePlatinum.Core/OverworldView.cs:113`),
  so Shift+G answers "Ahora no" while surfing (`src/AccessiblePlatinum.Core/PointSpeech.cs:120`; plan core/st-63, D8).
- A walk ends, silent, on the first frame the overworld is busy, except into a door
  (`src/AccessiblePlatinum.Core/Walking.cs:128`).
- `LandHeights` already reads the ground's heights from the cartridge (`src/AccessiblePlatinum.Core/LandHeights.cs:12`).

### What the game does

Read in pret/pokeplatinum `79f40c4` and in the player's ROM, and traced on Route 218 on 2026-12-26; the details are in
[surfing](../../implementation/surfing.md).

- Surfing, a step is taken where there is no collision, or only the one of water; ashore, where there is none at all.
  A height that changes by 20 or more is a collision (`TerrainCollisionManager_WillPlayerCollide`), whatever the
  behaviour. Route 218's water is at height 8 and its landing stage at 16; every raised bridge beside water in the ROM is
  24 or more above it. So height alone settles `0x71`, and also cliffs above the water.
- Every open shore tile in the ROM, outdoors and in caves, has a height of its own. Some water of two matrices (256 and
  274) has none, and the game takes it as 0 (`GetHeight`).
- Going ashore: the task starts with the player's tile still the water one; the map object takes the shore's tile on
  the **next** frame; the task ends 15 frames after it started, and the avatar's state is 0 on that same frame. A
  direction held all along goes on walking.
- A wild battle on the water: a task starts and the player's tile doesn't change.
- The sea goes on from one map to the next with no access listed, as the list keeps only those reached on foot
  (plan core/st-25, D1).

## 2. Design

### On the water: `Spot.OnWater` and `WaterGround`

- `Spot` gains `bool OnWater = false`. Its `Height` counts only on the water and in the Pastoria Gym; on land it stays 0,
  so that one tile of land is still one spot.
- **`WaterGround`** (new, `IGround`, over `Terrain` as `PastoriaGround` is) is the ground of a surfing player:

  | Asked | From the water | From land |
  |---|---|---|
  | `Step` | onto water or under a bridge over water, at the level → a spot on the water with that height; else the terrain's own step, at the level → a spot on land | the terrain's: water is a wall, so once ashore the way never goes back |
  | `Jump` | none | the terrain's |
  | `CanEnd` | the terrain's, and at the level | the terrain's |

  *At the level*: of the next tile's heights, the nearest to the walker's differs by less than 20. No height at all counts
  as 0 for a step, as in the game, and is always at the level for an end, which may be a wall.
- `Start` puts the walker on the water when the tile is water and they aren't up on a bridge, at the tile's height
  nearest to their map object's. So a G pressed while the game takes them ashore starts from land.
- A step into a cell of another map is none (D3).
- `Terrain` gives it what it lacks: `Float(from, heading)`, the step onto water with the terrain's own walls and one-way
  tiles; `IsWater(tile)`; and `MapOf(tile)`, from `ReadCellMaps`. `Terrain` splits its set in two: the surfable water, and
  the waterfall, a wall for everyone (criterion 5).
- `WayOfMap.TryReadGround` picks `WaterGround` when the avatar surfs. `OverworldView.ReadOnFoot` becomes
  `ReadAvatarState()`: `OnFoot`, `Surfing`, `Other`, or null when unreadable. Null makes G and Shift+G say the memory
  can't be read.

### What a move is: `MoveKind`

`enum MoveKind { Step, Jump, Ashore }` replaces the `bool` of `Move` and `Stretch`. Only `Step` joins the stretch before
it; any other kind is a stretch of its own, and counts as one when ways tie.

- `WayOfMap.MoveOf` tells the kind from the two spots: from the water to land is `Ashore`. The grounds don't know kinds.
  ST-84 adds the opposite case.
- `WayFinder.Find` takes `Func<Spot, Heading, MoveKind?> lastStep` in place of `canEnd`: null where the way can't end.
  `WayOfMap` answers `Ashore` when the walker is on the water, the end's tile isn't water and the point isn't faced
  (`WalkEnd.On` or `Through`); a faced point is a press, so a plain step (criterion 2).
- `WaySentence` maps kind and heading to a message. New ids `AshoreLeft`, `AshoreRight`, `AshoreUp`, `AshoreDown`:
  "a tierra a la izquierda", "a tierra a la derecha", "a tierra arriba", "a tierra abajo"; "ashore left", "ashore
  right", "ashore up", "ashore down".

### The walk outlives the task it caused: `Landing`

`Walking` keeps `Landing? _landing`, set in `Push` when the stretch to push is `Ashore`, with the shore's tile, and null
for any other push. **`Landing`** (new, small) only answers, on each busy frame, whether the task can still be the
landing, given the player's map object's tile:

- up to 4 busy frames, whatever the tile (traced: 1);
- after them, only if the tile is the shore's, and up to 60 busy frames (traced: 15).

On a busy frame, `AfterFrame` asks it before anything else:

1. It is the landing: the direction stays held. If the player holds one, the walk stops as ever, "Parado". Otherwise it
   waits. The frames don't count towards the 60 without moving.
2. It isn't: as today. Into a door, `Passing`; else the walk ends, silent. That is a battle, a trainer or an event, on the
   water or on the shore.

When the task is over the walk goes on by itself: the state is 0, the ground is the terrain, and the way is worked out
again from the shore's tile. No list of what was left is kept (plan core/st-63, D2).

A task the walk causes with buttons, as ST-84's, needs its own class beside `Landing`, asked in the same place; `Walking`
only knows "the task under way is mine".

`PointSpeech.PressWalk` refuses only `Other` and a busy overworld.

### Why this shape

A ground over the terrain keeps the land's rules, and everything that walks on foot, as they are: only a surfing player
gets the new one. Adding heights to every way was left out: on land they aren't traced, and it would change ways the
player already trusts ([ISSUE-06](../../issues/issue-06-other-level-of-a-bridge.md) stays open).

## 3. Constitution checklist

- atdd: ok
- core-puro: ok
- adaptadores-finos: n/a
- lenguaje-del-dominio: ok
- fallos-esperados-sin-excepciones: ok
- solid: ok
- god-module: ok
- magic-address: ok
- literal-speech-text: ok

## 4. Risks

- A battle that starts on the last water tile while the walk pushes ashore: the pad stays held for 4 frames, then the
  walk ends. Nothing on screen takes a direction that soon.
- An event waiting on the shore's tile keeps the direction held until 60 busy frames pass, if its task follows the
  landing's with no free frame between.
- A trainer on the water isn't traced. They take the character with the same overworld task as on land
  (`FieldSystem + 0x10`), which already ends a walk.
- In Sinnoh, four maps (392, 399, 467 and 472) have waters joined only through the next map: between them G says "No hay
  camino" (D3).
- A door entered straight from the water isn't traced. `Landing` gives it up after 4 frames and the walk passes through
  it as from land.
- `WaterGround` reads heights, so a cartridge whose heights can't be read makes G say so while surfing, and only then.
- Reading the avatar's state on every G adds a way to fail that G didn't have: every fake overworld must give one.

## 5. Tests

- `tests/features/ways.feature` (7 scenarios) and `tests/features/walk.feature` (2), the story's delta.
- The fakes:
  - `DrawnMap` draws, for a surfing player, `@` as water, `P` as `0x71` (elsewhere it is a PC) and `F` as `0x13`. It
    writes heights as the game has them: water 8, land and landing stage 16, `W` both 8 and 48.
  - "the player is surfing" sets the avatar's state to 2 and the player's height to 8, and redraws; "the tile of the
    connection to Route 201 is water" redraws too.
  - `WalkingGame` moves over water at 8 frames a step and goes ashore as traced: busy at once, the tile on the next
    frame, state 0 and free 15 frames after it began. It never walks into the water from land.
- `WayTests`: a raised bridge beside water (`H` at 48) is a wall; a cliff above the water too; a waterfall reached from
  above and from below; water with no height; an end on the shore that is a connection says "a tierra", and a Poké Ball
  there doesn't; a step into another map's cell is none; on foot, the same drawing still goes round the water; heights or avatar state that can't be read.
- `WalkTests`: a battle on the last water tile while pushing ashore ends the walk in silence and the pad is released; a
  task that outlasts the landing too; a direction and Shift+G during the landing; a door straight from the water; the bike
  still says "Ahora no".

## 6. Steps

- [x] `MoveKind` in place of the `bool`, with `lastStep` in `WayFinder`; nothing heard changes.
- [x] `ReadAvatarState`; Shift+G still refuses surfing until the walk step.
- [x] The fakes' water, heights and surfing player; the 7 scenarios of `ways.feature` red for the right reason.
- [x] `Spot.OnWater`, `Terrain.Float`, `IsWater` and `MapOf`, `WaterGround`; the messages; the 7 scenarios and `WayTests`.
- [x] `WalkingGame` on the water; `Landing`; Shift+G accepts surfing; the 2 scenarios of `walk.feature` and `WalkTests`.
- [x] `docs/user-guide.md` and `docs/user-guide.es.md`: what G and Shift+G do while surfing, and "a tierra".
- [x] On the player's game, hidden (`surf.State`, [the trace kit](../../implementation/trace-kit.md)): the core walks from
  the water onto the landing stage and on. Then by ear, criterion 7.

## 7. Open questions

## 8. Decisions

- **D1** — Height, not behaviour, decides where the way goes ashore: it is the game's rule, and the ROM has a height on every
  open shore tile, outdoors and in caves.
- **D2** — The landing is told from a battle by the player's tile, not by the task's function: a function's address would be
  one more number per ROM version, and the tile says it one frame later.
- **D3** — On the water the way stays on the player's map, as on land every access but the goal's is shut (plan core/st-43,
  D2), and between two such waters G says "No hay camino" (the user, 2026-12-26). A walk that crossed would end, silent, at
  the border.
- **D4** — Nothing is said when the walk goes ashore: criterion 6 keeps what ST-63 says, and G has already said where.
- **D5** — Shallow water, puddles and sand are land: the character stops surfing on them, so it is "a tierra".

## 9. Implementation

- The scenario "the way goes round what stands out of the water" is drawn mirrored: the access to Route 201 covers the
  tiles west of the marked one too, so water there ended the way sooner. Same behaviour, east of it.
- D3 applies to every step taken from the water, the one ashore too.
- Fakes: `DrawnMap` puts the player surfing and floods the connection by drawing the map again; a test can give a
  character a height, or none.
- Hidden BizHawk, 2026-12-26, `surf.State`, a throwaway copy of the tool and of BizHawk that pressed the shortcuts
  itself and wrote the speech to a file: on Route 218 G said "4 a la derecha, a tierra a la derecha, 10 abajo, 18 a la
  derecha, 1 abajo" and Shift+G surfed to (102,747), went ashore onto the landing stage (the task 15 frames, the tile on
  the second) and walked on into the gatehouse, "Has llegado". A walk the other way was ended, silently, by a wild
  Shellos on the water. The two fishermen with "No hay camino" stand by a pond shut off by rocks.
- `@pending` comes off at close.
- Criterion 7 (the user, 2026-12-26): checked by ear, all well.
- Section 4, the door straight from the water: it holds for a door the character enters without its object taking the
  door's tile; if it takes it, `Landing` holds the direction until the map changes or 60 busy frames, then the walk
  passes through as from land. The walk ends the same either way.
- `Terrain.TooHigh` is the one collision height, for `WaterGround` and `PastoriaGround`.

## 10. Review

| Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|
| generic-standards | judgement | glossary/way.md | "going ashore" not in the glossary | fixed |
| generic-standards | judgement | Landing.cs | "landing" also names a ledge jump's end; `CanStillBe` counts | kept: the plan's name, which ST-84 builds on; the counting is said in its doc |
| generic-standards | judgement | Walking.cs | the player's object is read as in `Go` | kept: two lines, and `Go` needs the objects too |
| generic-standards | judgement | tests | numbers repeated between `DrawnMap`, `WalkingGame`, `WayTests` | fixed |
| generic-standards | judgement | WaySentence, WayFinder, Walking | `MoveKind` branched on in three places | kept: each asks its own question of the kind |
| generic-standards | judgement | Walking.cs, WaterGround.cs, WalkingGame.cs | comments saying what | fixed |
| generic-standards | judgement | Walking.cs | objects unreadable as a battle starts would say so | kept: the traced battle ended the walk in silence |
| generic-standards | judgement | tests | no case at 19 and 20 of height, nor a blocked water tile | fixed |
| generic-spec | judgement | story AC1 | waters joined only through the next map say "No hay camino" | kept: D3, the user's decision |
| generic-spec | hard | AC7 | not yet evidenced | hidden run recorded in section 9; by ear before closing |
| generic-spec | judgement | WayOfMap.TryReadFloor | the Veilstone hint reads the avatar's state too | kept: one ground picker; the failure is said |
| generic-spec | judgement | WayOfMap.MoveOf | someone on a bridge deck shuts the water below | kept: tiles are shut by tile on land too (ISSUE-06's family) |
| generic-spec | judgement | plan section 4 | the door from the water and `Landing` | fixed: section 9 |
| standards-core | hard | WayOfMap.LastStepOf | took a point for one of its values (solid, I) | fixed |
| standards-core | judgement | WaterGround, PastoriaGround | `TooHigh` twice | fixed |
| standards-core | judgement | WaySentence.Wording | switch on `MoveKind` (solid, O) | kept: the sentence's own table of kinds, as the plan has it |
| spec | — | — | nothing beyond the above | — |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: the trace kit's `track` logs neither the task nor the avatar's state, so a copy with a per-frame `watch` was
  written in the scratchpad, as in ST-75.

### Delivery

- Corrections: none from the user.
- Repeated questions: none.
- Escaped: a scenario's drawing that the real table of accesses made impossible (the access to Route 201 is four tiles
  wide), found on the way to green. The by-ear check found nothing.
- Gates: `scripts/check --no-pending` (tests, format, `scripts/sanchin check`, dated rules), the generic review and the
  project review.
- Friction: the trace kit presses buttons and can't run the tool, so a throwaway copy of the tool and of BizHawk was
  built to walk on the real game.

# Plan — The way and the walk jump down ledges (ST-44)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-44 — The way G says and the walk of Shift+G jump down ledges](../../stories/st-44-way-down-ledges.md) · **Other plans:** none; the tool and the launcher don't change (the walk holds the D-pad as today)

## 1. Current state

- `Terrain.Step` refuses any step into a ledge, from every side (`src/AccessiblePlatinum.Core/Terrain.cs:107`); the
  four ledge behaviours are `0x38`–`0x3B` (`src/AccessiblePlatinum.Core/Terrain.cs:30`). So criterion 2 already
  holds: today a ledge is a wall both ways.
- `WayFinder.Find` searches move by move, one tile each: a move is what `step` returns, a `Spot?`
  (`src/AccessiblePlatinum.Core/WayFinder.cs:25`, `:54`). An end is checked on the next tile before the step, and
  is entered whatever it holds (`:45`–`:47`). A move in the heading of the one before stays in its stretch
  (`:46`), and stretches are built back from the end by the same rule (`:93`). `Stretch` is a heading and a count
  (`:8`).
- `WayOfMap.TryFind` gives `WayFinder` its step: the terrain's, unless a person, a door or an access stands on the
  next tile (`src/AccessiblePlatinum.Core/WayOfMap.cs:51`).
- `WaySentence` says each stretch as "{n} abajo"… (`src/AccessiblePlatinum.Core/WaySentence.cs:15`, `:19`).
- The walk holds the first stretch's heading (`src/AccessiblePlatinum.Core/Walking.cs:252`), works the way out again
  each time the player's map object moves (`:210`, `:224`), and takes a location more than one tile from the last
  one for a save state loaded, ending the walk in silence (`:139`).
- The acceptance fake moves the character only onto floor, doors and exit mats; a ledge stops it like a wall
  (`tests/AccessiblePlatinum.Core.Acceptance/WalkingGame.cs:23`, `:137`). The drawn map's `v` is already the
  behaviour `0x3B` (`tests/AccessiblePlatinum.Core.Acceptance/DrawnMap.cs:26`).
- The user guides say G's way doesn't jump ledges yet (`docs/user-guide.md:150`, `docs/user-guide.es.md:148`).

### What the game does (pret/pokeplatinum `79f40c4`)

- The behaviours are `TILE_BEHAVIOR_JUMP_EAST`, `_WEST`, `_NORTH`, `_SOUTH`, in that order: `0x38` right, `0x39`
  left, `0x3A` up, `0x3B` down (`include/constants/field/map_tile_behaviors.h`).
- The player jumps when the next tile, in the direction pushed, is the ledge of that direction
  (`src/player_move.c`, `PlayerAvatar_WillJump`). The jump wins over every other collision of that tile, and the
  tile beyond isn't looked at (`PlayerAvatar_SetMovement_NormalOverworld`). Not while surfing.
- The jump is `MOVEMENT_ACTION_JUMP_FAR_*`: 16 frames, two tiles. The map object takes the ledge's tile as it
  starts and the landing tile 8 frames later (`src/unk_020655F4.c`, `MovementAction_InitJumpCustomSound`,
  `MovementAction_Jump_Step1`): one tile at a time, like two steps. Not traced yet: whether the location also
  follows one tile at a time, and whether running changes it (step 1).

## 2. Design

**Terrain.** `Terrain.Jump(Spot from, Heading heading)` gives the landing spot of a jump, or null: the next tile is
the ledge of that heading (the jump is taken whatever else that tile has, as the game does), the walker isn't up
on a bridge, and the tile beyond is one a step could enter from the ledge in that heading (readable, not
blocked, not water, not another ledge, not blocking that heading). The landing is never on a bridge. `Step`
keeps refusing every ledge, so a ledge stays a wall from its other sides (criterion 2).

**Moves.** `WayFinder`'s `step` returns a `Move?` instead of a `Spot?`: `Move(Spot To, bool Jump)`.
`WayOfMap` gives it the terrain's step and, where that is null, the terrain's jump; a jump also needs no person,
door or access on the landing tile (on the ledge none can stand). A jump is one move, so the breadth-first
layers count it as one step (criterion 3, ST-43's rules unchanged). A jump is always a stretch of its own: the
move after it starts another stretch even in the same heading, and two moves arriving at a spot are told apart
by heading and by whether they jumped.

**Ends.** The landing is an end when it is one of `ends` entered in that heading; since the landing has to be
enterable and free, a jump never ends on a door, a counter or a person. The end check before a move stays as
today for the next tile (so an access drawn on a ledge, as at Stark Mountain, is still reached by stepping on it).

**Stretch.** `Stretch(Heading Heading, int Steps, bool Jump = false)`; a jump is `Steps` 1. `WaySentence` says it
with its own message ids, by heading: "salta a la izquierda", "salta a la derecha", "salta arriba", "salta abajo";
in English "jump left", "jump right", "jump up", "jump down" (D1). "1 abajo, salta abajo, 1 abajo".

**Walk.** Holding the jump stretch's heading is what makes the game jump: `Walking.Push` doesn't change. A lone
jump stretch is one step left (`OneStepLeft`), as it should for `_lastStep`. While the character is in the air
the map object is on the ledge's tile; the way worked out from there is the straight step on, which holds the
same heading (input is ignored mid-jump anyway). The load check at `Walking.cs:139` stays at one tile if the
trace (step 1) shows the location moving one tile at a time; if it moves two at once, a change of two tiles in the
heading of a jump being held is the jump, not a load (D3).

## 3. Constitution checklist

- atdd: ok — the story's four scenarios, red before code; "A ledge is never climbed" passes on today's code and
  guards the jump (D4)
- core-puro: ok — only the ROM and memory reads already in `Terrain` and `WayOfMap`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "ledge" and "jump" go into the glossary (step 7), with the game's
  `TILE_BEHAVIOR_JUMP_*` only in comments
- fallos-esperados-sin-excepciones: ok — no jump is a null `Move?`, as a refused step is today
- solid: ok — `Terrain`, `WayFinder`, `WayOfMap`, `WaySentence` and `Stretch` grow one notion each; `Walking` only if
  D3 needs it
- god-module: ok — the ledge rule stays in `Terrain`, the search in `WayFinder`
- magic-address: ok — the four ledge behaviours named and cited to the decompilation, as today
- literal-speech-text: ok — four message ids, Spanish and English in their tables

## 4. Risks

- The location may follow the jump two tiles at once: the walk would end in silence on landing. Settled by the
  trace in step 1 before the walk's code (D3).
- `WayFinder`'s tie-breaking keeps ST-43's and ST-63's scenarios green only if a jump never merges into a
  stretch; the ways scenarios of ST-43 run unchanged.
- Bridges (ISSUE-05, ISSUE-06): a jump is refused up on a bridge and never lands on one, so the levels aren't mixed.

## 5. Tests

- `tests/features/ways.feature`: "The way jumps down a ledge and says where", "A ledge is never climbed", "A jump
  counts as one step".
- `tests/features/walk.feature`: "The walk jumps down a ledge". `WalkingGame` jumps as the game does: on a push
  into a ledge of that heading, the map object goes to the ledge's tile, and to the landing 8 frames later; the
  location follows each 2 frames later (or as the trace shows); 16 frames in all, walking or running.
- Unit: `Terrain.Jump` with a ledge of each heading, from the wrong side, onto water and onto a wall; `WaySentence`
  with a jump stretch of each heading in both languages.
- Criterion 5 by ear: the user's save in Solaceon Town, Solaceon Ruins selected, G then Shift+G; ask which slot
  holds it before using it.

## 6. Steps

- [x] Step 1 — With the user's OK and their Solaceon Town slot, trace a ledge jump with `scripts/trace` (hidden,
  silent), walking and running: per frame, the player map object's tile and the location. Note it in
  `docs/implementation/map-objects.md`; settle D3.
- [x] Step 2 — `Terrain.Jump` and its unit tests.
- [x] Step 3 — `Move`, `Stretch.Jump`, `WayFinder` and `WayOfMap`: the three ways scenarios green, ST-43's still green.
- [x] Step 4 — The jump messages and `WaySentence`.
- [x] Step 5 — `WalkingGame` jumps; the walk scenario green; the load check only if D3 says so.
- [x] Step 6 — User guides, both copies: G's way and the walk jump down ledges; trees still not.
- [x] Step 7 — Glossary: "ledge" (a tile jumped over one way, a wall from the others) and its row in the index.
- [x] Step 8 — Copy the new DLLs into the user's install and ask them to check criterion 5 by ear.

## 7. Open questions

## 8. Decisions

- **D1** — A jump is said like a stretch, with the direction worded as the steps are: "salta a la izquierda",
  "salta a la derecha", "salta arriba", "salta abajo" (user, grill 2026-12-19).
- **D2** — A jump lands only where a step could enter and nobody stands, though the game doesn't look at the
  landing tile: a way that jumps onto a person or into water would be one the player can't follow.
- **D3** — The walk's load check changes only if the trace shows the location moving two tiles at once; then a
  two-tile change in the heading of the jump being held is not a load.
- **D4** — "A ledge is never climbed" passes on today's code, where a ledge is a wall both ways. It stays as the
  guard that the jump doesn't open the way up; the developer notes it green from the start, not red.

## 9. Implementation

- Step 1 (trace, 2026-12-20, recorded in docs/implementation/map-objects.md): the player's map object takes the ledge's tile as the jump starts and the landing **16** frames later (not 8, as the plan read the decompilation); the location follows each change 2 frames later, one tile at a time, walking and holding B. D3: the walk's load check stays at one tile; `Walking` is unchanged. The kit gained `track` and `put` actions.
- Step 2: `Terrain.Jump` has no unit tests of its own: the acceptance project is the only test project and `Terrain` is internal (no `InternalsVisibleTo`); the three ways scenarios and the walk scenario cover its landing and wall rules through the drawn map. A deviation from section 5.
- Step 3: `WayOfMap.MoveOf` builds the `Move`: the terrain's step, or its jump onto a tile nobody stands on (D2). `WayFinder` keys the layer's ways by spot, heading and jump, and a jump landing on an end ends the way.
- Step 5: `WalkingGame` jumps as the trace shows, except that the jump takes 18 frames in all (16 and the location's 2) so the next push starts after the location has landed.

- Step 8: installed with `scripts/install-tool.ps1`; by ear (criterion 5) the user heard the way jump in Solaceon Town towards Solaceon Ruins and Shift+G got there, on 2026-12-20.
- `@pending` comes off at close, not in step 1.

## 10. Review

| Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|
| generic-spec | judgement | `ways.feature`, `walk.feature`, `WalkingGame.cs` | Only jumps down are drawn; left, right and up (`LedgeOf`, `Jumping`, the three messages) have no scenario, and `WalkingGame` only jumps down. | Kept, user's decision (2026-12-20): noted, not added; the story's delta stays at four scenarios. |
| generic-spec | judgement | `Terrain.cs` `Jump`, `WayOfMap.cs` `MoveOf` | No test of a landing on a bridge, a wall, water or a person, nor a jump from a bridge. | Kept: the acceptance project is the only test project and `Terrain` is internal; the rules reuse `Step`'s, which ST-43's scenarios cover. Noted in section 9. |
| generic-spec | judgement | `WayFinder.cs` | A jump landing on an end sets `best` without `canEnd`. | Kept: the landing can't be a door or a person (`MoveOf` refuses a blocked landing), and `canEnd` only guards bridge levels, which a jump never changes. |
| generic-standards | judgement | `MessageId.cs` | `JumpRight`, `JumpUp` and `JumpDown` lacked a doc comment. | Fixed: each has one. |
| generic-standards | judgement | `Terrain.cs`, `WaySentence.cs` | A four-way switch repeated in `Wording`, `Jumping` and `LedgeOf`. | Kept: each maps a heading to a different thing (message, behaviour); a shared table would couple them. |
| generic-standards | judgement | `Messages.cs` | Jump texts take no `{0}`, so `Stretch.Steps` is ignored for a jump. | Kept: a jump is always one step by design (D1). |
| generic-standards | judgement | `scripts/trace/actions.lua` | Offsets duplicated from the core's reader. | Kept: Lua can't use the core; the offsets are documented in `map-objects.md`. |
| project-spec | judgement | the four scenarios | Still `@pending` at the time of review. | Per process: the tag comes off in the close commit; the scenarios were run red and green with `ACCESSIBLE_PLATINUM_RUN_PENDING=1`. |
| project-standards | judgement | `Terrain.cs` | `FirstLedge`/`LastLedge` live beside `LedgeOf`. | Kept: the first pair is the range `Step` refuses, the table is each heading's own. |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: a negative scenario ("A ledge is never climbed") that today's code already passes (D4).
- Gates: `scripts/sanchin check`.
- Friction: none; one plan, since the walk holds the D-pad as ST-63 left it.

### Delivery

- Corrections: none from the user. The first trace attempts swept for the ledge blind and missed it (a jump moves 2 tiles in 16 frames, not what my filter looked for); the user then saved a state at the ledge.
- Repeated questions: none.
- Escaped: the plan read the decompilation as the landing 8 frames in; the trace showed 16.
- Gates: `dotnet test`, `dotnet format`, `scripts/sanchin check`, by ear.
- Friction: finding the ledge in the user's town cost several hidden sweeps; the tile's behaviour should be readable from the ROM before tracing. `Terrain` is internal and the only test project is acceptance, so unit tests promised by the plan were not possible.

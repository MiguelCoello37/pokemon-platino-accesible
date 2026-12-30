# Plan — The way and the walk go through trees to cut and rocks to break, and say what is missing (ST-45)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-45 — G and Shift+G cut trees and break rocks on the way](../../stories/st-45-way-through-obstacles.md) ·
**Other plans:** none: the pad already holds A ([ST-84, tool](../tool/st-84-surf-from-land.md))

It is built on [ST-84's design](st-84-surf-from-land.md): a move of its own kind in the way, a rule read from the saved
game, and the walk's A answered by what the game shows.

## 1. Current state

- Every solid map object shuts its tile (`src/AccessiblePlatinum.Core/WayOfMap.cs:252`), trees and rocks among them, and
  `MoveOf` gives no move onto a shut tile (`src/AccessiblePlatinum.Core/WayOfMap.cs:182`).
- `WayFinder` searches by layers of one move each, and a move that isn't a plain step is a stretch of its own
  (`src/AccessiblePlatinum.Core/WayFinder.cs:112`). Every move changes the spot.
- `SurfRule` reads the badge and the team (`src/AccessiblePlatinum.Core/SurfRule.cs`). `MapObjectRecord` has the script
  that A runs on the object (`src/AccessiblePlatinum.Core/MapObjects.cs:35`), which only the examined things use.
- With no way, three places say `NoWay`: `src/AccessiblePlatinum.Core/WaySentence.cs:13`,
  `src/AccessiblePlatinum.Core/PointSpeech.cs:147` and `src/AccessiblePlatinum.Core/Walking.cs:498`.
- `StartingToSurf` presses A at the shore and answers the question, tied to script 10004 and to the surf's own task
  (`src/AccessiblePlatinum.Core/StartingToSurf.cs`). `Walking` asks it on busy frames
  (`src/AccessiblePlatinum.Core/Walking.cs:157`) and, on the first free one, takes a player who doesn't surf for a No
  (`src/AccessiblePlatinum.Core/Walking.cs:193`).

### What the game does

Traced on 2026-12-30 and read in the decompilation; frames and sources are in
[breaking obstacles](../../implementation/breaking-obstacles.md). What the design rests on:

- A tree runs script 10000 and a rock 10001, and the overworld's task is that script from the first busy frame to the
  last. The object is freed some 75 frames before the character is the player's again: 316 frames in all for a tree, 328 for
  a rock. A direction held on the first free frame walks onto the freed tile.
- On the bike it is the same, and the player stays on it.
- A does nothing unless the player and the object are at the same height, and the water is lower than its shore. From the
  water, A on a rock moved to the shore by hand did nothing.
- B answers No; the character is free two frames later and the object stands.
- One rock of the game, in Stark Mountain, has the looks of the others and no script: it can't be broken.

## 2. Design

### What each obstacle asks for: `ObstacleMove`

- **`ObstacleMove`** (new): a table with an entry for the tree and one for the rock. Each has its script (10000, 10001), its
  badge (Forest, 1; Coal, 0), its move (Cut, 15; Rock Smash, 249), its `MoveKind` and the message ids of the move and the
  badge. An obstacle is told by its **script**, not by its looks (D1).
- `ReadMissing(SavedGame)` gives what the player lacks for it, the move and then the badge, empty when they can use it, null
  when it can't be read. The team's part of `SurfRule` moves to a `SavedGame.ReadTeamKnows(int move)` that both use.
- It is read on each search, as `SurfRule` is, and only for the kinds that stand on the map.

### Through an obstacle: `WayOfMap` and `Spot`

- `Blocked` leaves out the solid, shown objects that are an `ObstacleMove`'s, and gives them apart, by tile. If anything else
  shuts that tile too, it stays shut. A rock to push stays among the shut ones (criterion 6).
- `Spot` gains `Cleared`, the tile of the obstacle just removed in front of it; null everywhere else.
- `MoveOf`, onto a tile with an obstacle the search may go through, when the ground would let the walker step there if it
  weren't for it, and neither end is on the water: a move that **stays on the spot**, with `Cleared` set, of kind `Cut` or
  `Break`. From a spot with `Cleared`, the only move is the step onto that tile, whose spot has none.
- So the cut is one move and the step after it another, which is criterion 2's count, and `WayFinder` doesn't change. A
  shortest way never needs to remember more than the last obstacle: it crosses each tile once.
- `Jump` never lands on an obstacle: the tile stays shut for it.
- `lastStep` doesn't change: a way to the obstacle itself still ends facing it.

### What is missing

- `TryFind` gives a **`FoundWay`** (new) instead of the bare stretches: the stretches or null, the way the player faces at its
  start, and what is missing, empty but with no way.
- The first search goes through the kinds the player can use. When it finds nothing and a kind they can't use stands on
  the map, a second one goes through both kinds. `Missing` is what each `Cut` and `Break` of that way lacks, in order, each
  thing once. With no way either, it is empty.

### The words: `WaySentence`

- `Cut` and `Break` are "corta el árbol" and "rompe la roca" when the player already faces the obstacle there, and
  otherwise say where it is: "corta el árbol a la izquierda" ("cut the tree on the left"), "a la derecha" ("on the
  right"), "arriba" ("above"), "abajo" ("below"). The player faces the heading of the stretch before, or, at the start of
  the way, where their map object looks. A message id for each, ten in all.
- With no way: `NoWay` alone; "No hay camino, hace falta {0}" with one thing missing; "No hay camino, hacen falta {0}" with
  more, joined by commas and "y" ("and") before the last. The names are "la MO Corte", "la MO Golpe Roca", "la medalla Bosque"
  and "la medalla Lignito", with their English ones, as in the story.
- `PressWay`, `PressWalk` and the walk's own end with no way all say `WaySentence.Of(FoundWay)`. The walk's other ends, the
  point gone and 60 frames without moving, keep the plain `NoWay`: there it isn't known that anything is missing.

### The walk: `UsingAMove`

- `StartingToSurf` becomes a case of **`UsingAMove`** (new, abstract): the pressing, the question and its answers stay in the
  base. Each case gives its script, whether a task that isn't a script may follow it, and `Worked(view)`: whether the
  move was used, asked on the first free frame, null when it can't be read. `SurfFrame` is renamed `MoveFrame`.
  - `StartingToSurf`: 10004, yes, the avatar surfs.
  - **`ClearingTheWay`** (new): the obstacle's script, no, and nothing with that script stands on its tile any more.
- `Walking` keeps one `UsingAMove?` where it keeps `_surfing`. `Push` makes it for a stretch of kind `Surf`, `Cut` or
  `Break`, and keeps the one under way only while the stretch is still the same. The rest of the frame's order is as it is:
  pushed towards the obstacle the character only turns, and facing it, A.
- On the first free frame: worked → the way is worked out again, the still frames count from 0, and the walk goes on; it
  didn't → the player answered No, and the walk ends, silent.
- `BikeBrake`: an obstacle stops the bike dead, as the water does, so nothing up to it is braked for; past it the way is a new
  one.

### Why this shape

The obstacle's script, badge, move and words change together, so they are one table; ST-94's rock to push is another entry's
worth. Removing the obstacle as a move that doesn't leave the spot keeps the search and its tie rules untouched. The
alternative, one move of cost two onto the freed tile, would break the layers and the count of the steps after it.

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

- The game answers A only when the player and the obstacle are within the same 8 units of height. The way doesn't look at it on
  land: where they differ, the walk ends with "No hay camino" after 60 frames. None is known.
- `Spot` gains a field used only by this: any code that makes a spot from another must not carry `Cleared` along. `MoveOf`
  clears it before asking the ground.
- With no way there are two searches. Over a sea each took under 10 ms once read (ST-84).
- The tree was traced as a rock of the player's game given a tree's script and looks: no slot has a real one near.
- Renaming `StartingToSurf`'s frame touches ST-84's walk. Its scenarios and `WalkTests` must stay green without changes.
- ISSUE-06 is still open: an obstacle on the other level of a bridge shuts the way, or is cut, as if on the player's.

## 5. Tests

- `tests/features/ways.feature` and `tests/features/walk.feature`, the story's delta. "A rock to push is a wall" and "With no way
  even breaking rocks, G says only that" are red only because the drawing has no obstacles yet: they pass with the first step.
- The fakes:
  - `DrawnMap` gains `T`, `R` and `S`: a tree, a rock to break and one to push, open floor under each, with the
    game's looks and scripts.
  - `SaveData`: a setter for each badge and one for the moves the team knows, so that Cut, Rock Smash and Surf can be given
    and taken apart. By default none, so every scenario already written keeps its ways. "The player gets the badge" gives
    the one the scenario took away.
  - The question that `SurfShore` plays (script, text, Yes/No, message that waits) moves to a class of its own, used by it and by
    a new fake for the obstacles: script 10000 or 10001 all along, the object freed before the task ends, B answers No.
    From the water it doesn't answer.
  - `WalkingGame` walks onto the tile of an obstacle once it is freed.
  - A step for the way the player faces: the drawn player looks down unless told.
- `WayTests`: the obstacle at the start of the way, faced and not; after a jump and after another obstacle; an egg that knows the
  move, a fainted Pokémon that does, someone travelling with the player; the badge and the team that can't be read, and that
  a map with no obstacles doesn't ask for them; a rock with no script is a wall and nothing is said to be missing; from the
  water it is a wall; a way to the obstacle itself; three and four things missing; the second search takes its shortest
  way, not the one that lacks the least; a person on the same tile keeps it shut.
- `WalkTests`: the game's texts are said; a direction and Shift+G during the question, the message and the picture; the player's B
  ends it in silence; another script ends it; a game that doesn't answer A ends in "No hay camino"; two obstacles in a row; an
  obstacle and then the water; on the bike, the player stays on it; an obstacle that appears on the only way in the middle of
  a walk, without the move, says what is missing.

## 6. Steps

- [x] The fakes' obstacles, badges and moves, with the steps that name them; the rock to push's scenario green.
- [x] `ObstacleMove` and `SavedGame.ReadTeamKnows`; `SurfRule` uses it.
- [x] `FoundWay`, `Spot.Cleared`, the kinds `Cut` and `Break`, and their words; the scenarios of `ways.feature` that go
  through, round and turn.
- [x] What is missing: the second search and its words, said by G and Shift+G; its scenarios.
- [x] `UsingAMove` out of `StartingToSurf`, with nothing changed for the player; ST-84's tests green.
- [x] `ClearingTheWay` in `Walking`, `BikeBrake`, the fake obstacle that answers A; the scenarios of `walk.feature` and
  `WalkTests`.
- [x] `docs/user-guide.md` and `docs/user-guide.es.md`: G and Shift+G through obstacles, what is missing, and out with "G's way
  doesn't cut trees yet"; the glossary's [way](../../glossary/way.md).
- [x] On the player's game, hidden, with `-Tool` ([the trace kit](../../implementation/trace-kit.md)): from slot 1 of
  2026-12-30, if it is still there, G to the four Poké Balls and Shift+G to one behind rocks, on foot and by bike; then,
  without the Coal Badge, what is missing. Then by ear, criterion 10.

## 7. Open questions

## 8. Decisions

- **D1** — An obstacle that can be removed is told by its script, not its looks: it is what A runs, and Stark Mountain has a rock
  that looks the same and can't be broken.
- **D2** — "Corta el árbol" says where the tree is only when the player has to turn to it (the user, 2026-12-30). At the start of
  the way it depends on where they look, so G can say it differently after they turn.
- **D3** — From the water an obstacle is a wall: the game asks for the same height (section 1; the user,
  2026-12-30). If a real one did answer, the way would only be longer than it could be, or missing.
- **D4** — On the bike the way goes through too and the player stays on it (traced; the user, 2026-12-30).
- **D5** — An answer of No ends the walk, silent, as with Surf (the user, 2026-12-30).
- **D6** — Three or more things missing are joined with commas and "y" before the last (the user, 2026-12-30).
- **D7** — What is missing is read again at each press, not kept: a badge or a move learned counts at the next G.

## 9. Implementation

What changed against this plan while implementing, and why.

- The search removes an obstacle through a predicate over `ObstacleMove`, not a set of `MoveKind`s; `FoundWay.Stretches`
  is null with no way, as the old `way` was.
- The fake's question is `FieldQuestion`, shared by `SurfShore` and the new `FieldObstacles`, which records what it
  removed: the map's objects are gone once the walk goes into the building.
- `DrawnMap` puts no obstacle on a `T`, `R` or `S` that a test draws with a terrain of its own.
- The fake saved game had the Coal and Forest Badges as its "other badges"; it has only the Cobble Badge now.
- Of the delta, "A way round shorter than cutting goes round", "A rock to push is a wall" and "With no way even
  breaking rocks, G says only that" passed in red: they guard against cutting when it shouldn't, and a wall already
  did.
- The guide also says that answering No stops the walk.
- On the player's game, hidden (2026-12-30): G gave ways through rocks, Shift+G surfed, went ashore and broke three of
  them, on foot and on the bike, and without the Coal Badge both said it was missing.
- Criterion 10 (the user, 2026-12-30): checked by ear on their game, it works well.

## 10. Review

Findings with source, kind, `file:line`, and what was done with each. The user left the internal ones to the developer
(2026-12-30). No review found a behaviour that goes against the story.

| Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|
| generic-standards | judgement | `ObstacleMove.cs`, `BikeBrake.cs`, `Walking.cs`, `WayOfMap.cs` | The move kinds of the obstacles are listed in several switches. | Fixed: they all ask `ObstacleMove.Of`. The words stay in `WaySentence`, as every other move's. |
| generic-standards | judgement | `ObstacleMove.cs` | Script numbers 10000 and 10001 bare in the table. | Justified: the table is their name, as `StartingToSurf.Question`. |
| generic-standards | judgement | `WaySentence.cs` | `Cutting` and `Breaking` have the same shape. | Justified: each maps to its own ids, as `Jumping` and `GoingAshore`. |
| generic-standards | judgement | `WayOfMap.cs` | `Spot` fields copied by hand. | Fixed: `with`. |
| generic-standards | judgement | `ClearingTheWay.cs` | The script kept twice. | Fixed. |
| generic-standards | judgement | tests | Script numbers repeated in the fakes. | Justified: the fakes keep their own plain numbers, so a wrong one in the core doesn't hide. |
| generic-standards | judgement | `Walking.cs` | A comment that says what. | Fixed. |
| generic-standards, generic-spec | judgement | `Walking.cs` | The way is worked out again after Surf too. | Justified: the player has moved, so it was already. |
| generic-standards | judgement | `WayOfMap.cs` | What is missing can name more than a longer way would need. | Justified: criterion 5 asks for the shortest way's. |
| generic-spec | judgement | `Walking.cs` | A direction after the game's Yes says "Parado", and the rock still breaks. | Kept, as with Surf (the user, 2026-12-30). |
| generic-spec | judgement | plan §6 | The last step ticked before the check by ear. | Fixed: unticked until it. |
| standards-core | hard | `ObstacleMove.cs` | `Of` took a whole map object, and threw for four of six kinds. | Fixed: a script, and null for a move that removes nothing. |
| standards-core | judgement | `ObstacleMove.cs` | Badge and move numbers outside the address table. | Justified: they are the game's own ids, the same in every version, as `SurfRule`'s. |
| standards-core | judgement | `ObstacleMove.cs` | The game's data and the words for what is lacking change for two reasons. | Justified: a new obstacle changes both at once (plan §2). |
| standards-core | judgement | `WayOfMap.cs`, `Walking.cs` | Several reasons to change. | Justified: most of it was there; the story adds the second search to one and the choice of the move to the other. |
| standards-core | judgement | `SavedGame.cs` | Stale summary. | Fixed. |
| spec | judgement | `WayTests.Obstacles.cs` | "a la derecha" and "abajo" heard in no test. | Fixed: two cases. |
| spec | judgement | user guides | "It says what you need" with no other way, more often than it does. | Fixed. |

## 11. Retro

### Planning

- Corrections: the tech lead recommended "corta el árbol" with no direction, as the story had it; the user wants the
  direction when they have to turn. Criterion 1 and a scenario were added with their answer.
- Repeated questions: none.
- Escaped: a rock that looks breakable and isn't, and obstacles from the water, came from the game's files and a trace.
- Gates: `scripts/sanchin check`.
- Friction: the trace kit again needed a copy with a per-frame `watch`, taken from ST-84's work folder, plus writing fields
  of a map object: the fourth story that does.

### Delivery

- Corrections: none from the user; asked after the reviews, they kept that a direction after the game's Yes says
  "Parado" while the rock still breaks.
- Repeated questions: none.
- Escaped: nothing seen by ear. The reviews found that `ObstacleMove.Of` threw for most kinds of move, and that the
  guide promised what is missing more often than it is said.
- Gates: `scripts/check --no-pending`, the generic reviews and the project reviews.
- Friction: a hook refused writing to the scratchpad from a WSL project; `install-tool.ps1` run on the WSL checkout
  records an unknown commit, as Windows git calls its owner dubious.

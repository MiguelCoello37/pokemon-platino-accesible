---
id: ISSUE-10
state: resolved
date: 2026-12-31
---
# ISSUE-10 — The core reads the overworld many times in each frame

[Docs](../index.md) · [Issues](index.md)

## Symptom

Found by a code analysis on 2026-12-31. No player hears a difference.

Memory reads in one frame, counted with a throwaway counter in the acceptance suite's fake memory, whose map object
manager has room for 64 objects:

| The player | Reads in a frame |
|---|---|
| Stands still | 278 |
| Has a person selected | 343 |
| Walks with Shift+G | 417 |

`PointSpeech` alone makes 203 of the 278. Counted again on 2026-12-31 with
[ST-45](../stories/st-45-way-through-obstacles.md) merged, before the fix: the same figures, 480 during a hit in the
Veilstone Gym, and 813 in the frame a walk starts, which looks for the way.

Not measured in the real BizHawk, nor whether it is noticeable there.

## Root cause

Nothing in a frame holds what was read of the overworld: each module that says something of it reads it for itself, and
`OverworldView`, which stands for one frame, reads the map objects again each time it is asked for them.

Reproduced with a test that counts, in each frame, the reads of the player's location and of each map object. Standing
still they are 4 and 3; with a person selected, 4 and 4; walking, 5 and 5. Seen from the code:

- `PointSpeech.AfterFrame`, `BlueTileSpeech`, `WaterSpeech`, `BagHitSpeech` and, during a walk, `Walking` each call
  `Overworld.TryRead` on their own.
- `PointsOfMap.Remember`, which `PointSpeech` calls every frame, reads the map objects again for the map items, for the
  obstacles, for the examined objects and, in the Veilstone Gym, for its bags and tyres. A selected person adds another
  read, and so does the walk.
- `MapObjects.Read` makes one memory read for the manager and one for each object it has room for, the free ones too.
- In the tool, `BizHawkDomain` asks BizHawk for its list of domains before every read.

## Workaround

None needed.

## Goal

During a frame the overworld and its map objects are read once, and the modules that need them share what was read. What
the player hears doesn't change:

- A key pressed between frames, also with the game paused, still reads the memory afresh.
- A loaded save state is seen on the next frame.
- Memory that can't be read is still handled as each module does today.

## Resolution

`GameSpeech.AfterFrame` reads the overworld once and hands it to `PointSpeech`, `Walking`, `BlueTileSpeech`,
`WaterSpeech` and `BagHitSpeech`; nobody keeps it, and each key still reads its own. `OverworldView` reads the map objects
the first time they are asked for and gives the same ones to all who ask that view.

| The player | Reads in a frame, before | After |
|---|---|---|
| Stands still | 278 | 124 |
| Has a person selected | 343 | 124 |
| Walks with Shift+G | 417 | 125 |
| Starts that walk, which looks for the way | 813 | 131 |
| Hits a bag in the Veilstone Gym | 480 | 131 |

Of the 124, 65 are the map objects and 8 the overworld; the rest are the other screens' own. `OverworldReadsTests` asks
for one read of the location and of each map object in a frame, and holds the three points of the goal.

`BizHawkDomain` still asks for the list of domains before every read, now fewer: BizHawk 2.11.1 reads another domain in
silence when the name is unknown, and nothing tells the tool when the list changes. Not measured in the real game.

Review findings:

| Source | Kind | Where | Finding | Action |
|---|---|---|---|---|
| generic-spec | hard | `OverworldReadsTests.cs` | The test of the selection after an unreadable frame had one person, so it couldn't fail. | fixed |
| generic-spec | hard | `OverworldReadsTests.cs` | The test of a hit with an unreadable frame broke it before the bag moved, when a forgotten hit starts again. | fixed |
| generic-standards | judgement | `Walking.cs`, `BagHitSpeech.cs` | `readable` and `view` travel together. | left: two modules, and a type for them would be larger |
| spec | judgement | this issue | `BizHawkDomain` is in the root cause and isn't changed. | recorded above |
| spec | judgement | `OverworldReadsTests.cs` | The Pastoria and Hearthome Gyms aren't counted. | left: no other module reads the overworld in a frame |

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: each story added a module that read the overworld for itself; no gate looked at the reads until the analysis.
- Gates: `scripts/check --no-pending`. With the pending scenarios, the same 45 fail as before the fix, of stories not built yet.
- Friction: none.

---
id: ISSUE-10
state: in progress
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

## Retro

- Corrections:
- Escaped:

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

`PointSpeech` alone makes 203 of the 278. The analysis took [ST-45](../stories/st-45-way-through-obstacles.md), which
changes the walk, as not merged yet, so count again before the fix.

Not measured in the real BizHawk, nor whether it is noticeable there.

## Root cause

Written after diagnosis, before any fix.

Seen from the code:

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

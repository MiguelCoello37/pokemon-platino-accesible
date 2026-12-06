---
id: ST-04
state: pending
holder: po
kind: technical
---
# ST-04 — Local end-to-end suite against the real game

[Docs](../index.md) · [Stories](index.md)

Implements [decision 0001](../architecture/decisions/0001-stack.md), point 8
(end-to-end level).

## Acceptance criteria

1. On Windows, one command runs the end-to-end scenarios: it starts
   BizHawk 2.11.1 headless with a ROM and a save state given by local
   configuration, and captures the speech the tool produces.
2. One end-to-end scenario checks that the tool reports the ROM version
   detected (ST-03) for the player's Spanish Platinum.
3. ROMs, save states and the local configuration that points at them are
   ignored by git.
4. Without that local configuration, the end-to-end run fails with a
   message saying what is missing, rather than skipping silently.
5. [stack.md](../stack.md) says how to set up and run the suite.

## Out of scope

- Running the suite in CI.

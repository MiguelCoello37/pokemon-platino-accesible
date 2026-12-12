---
id: ST-04
state: implemented
date: 2026-12-06
kind: technical
plan: docs/plans/tool/st-04-end-to-end-suite.md
---
# ST-04 — Local end-to-end suite against the real game

[Docs](../index.md) · [Stories](index.md)

Implements [decision 0001](../architecture/decisions/0001-stack.md), point 8
(end-to-end level). Depends on ST-03.

**Plan:** [tool](../plans/tool/st-04-end-to-end-suite.md)

## Acceptance criteria

1. On Windows, one command runs the scenarios tagged `@e2e`: it starts
   BizHawk 2.11.1 with a ROM and a save state given by local configuration,
   with no interaction with any window, and captures the speech the tool
   produces.
2. One end-to-end scenario checks that, with the player's Spanish Platinum
   (`CPUS` revision 0), the tool announces it is ready naming the game and
   its language (ST-03, criterion 3).
3. ROMs, save states and the local configuration that points at them are
   ignored by git.
4. Without that local configuration, the end-to-end run fails with a
   message saying what is missing, rather than skipping silently.
5. [stack.md](../stack/index.md) says how to set up and run the suite.

## Out of scope

- Running the suite in CI.

## Retro

- Corrections: "headless" became "no interaction with any window"; how to
  get there is the tech-lead's call.
- Repeated questions: none.
- Escaped: the original checked an announcement no story promised (fixed
  in ST-03).
- Gates: none yet.
- Friction: none.

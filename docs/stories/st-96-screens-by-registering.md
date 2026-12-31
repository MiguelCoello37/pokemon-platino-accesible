---
id: ST-96
state: implemented
date: 2026-12-31
kind: technical
plan: docs/plans/core/st-96-screens-by-registering.md
---
# ST-96 — A new screen is heard by being added to one list

[Docs](../index.md) · [Stories](index.md)

**Plans:** [core](../plans/core/st-96-screens-by-registering.md)

Implements [decision 0004](../architecture/decisions/0004-solid.md), points 1
and 2: the open/closed principle of the
[solid](../architecture/standards/solid.md) standard, for the screens and menus
of the game that are heard.

Where all speech is wired stays the composition point, but today a new screen
edits it in four to eight places: what is said after a frame, what T says again,
and what each key does while the screen is shown, each with its own chain of
questions. [ST-76](st-76-region-map-places.md), already planned, adds the region
map to the chains of J, K, L, G and their Shift.

## Acceptance criteria

1. Every screen answers the same few things in the same way: whether it is on
   screen, what is said after a frame, what T says again and, only if it has an
   answer of its own, what a key says while it is shown. A screen with none for
   a key doesn't mention it.
2. Adding a screen touches only its modules and one list where speech is wired,
   besides the wording and the ROM version's numbers. The plan shows it by listing
   the files, and the places in them, that would change for ST-76.
3. T and the keys go to the screen that is shown by asking the list; none of them
   names a screen.
4. The order in which screens are asked is written once, with the reason of each
   one whose place matters. If after a frame and for T it can't be the same order,
   the plan says for which screens and why.
5. What every screen repeats today is written once: stopping what it was saying
   when it goes, and saying the option again when the player presses past an end of
   a list. A screen that does otherwise keeps its own rule, said in its module.
6. Every scenario and test passes with its expectations unchanged, and the player
   hears the same as before, in the same order and with the same interruptions.

## Out of scope

- A new screen, or a new answer to a key.
- One common module for how screens word things or decide what changed: those rules
  differ on purpose and stay with each screen.
- Saying that the memory can't be read where it is taken for a closed screen:
  [ISSUE-02](../issues/issue-02-lists-unreadable-memory.md), which changes what the
  player hears.
- What is heard of the overworld and its walk, except for which of them a key goes
  to when no screen takes it.

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: none.
- Friction: none.

---
id: ST-03
state: implemented
date: 2026-12-06
kind: technical
plan: docs/plans/core/st-03-rom-version-detection.md
---
# ST-03 — ROM version detection and the first address table

[Docs](../index.md) · [Stories](index.md)

Implements [decision 0001](../architecture/decisions/0001-stack.md), point 6.
Depends on ST-02.

**Plan:** [core](../plans/core/st-03-rom-version-detection.md)

## Acceptance criteria

1. The core identifies the ROM version from the game code and the revision
   in the ROM header.
2. Spanish Platinum, game code `CPUS` revision 0, is supported and maps to
   an address table; the table's entries are added by the stories that need
   them.
3. With a supported version, the player hears one short message when the
   tool is ready, naming the game and its language (for example "Listo.
   Platino, español").
4. Once a supported version is detected, the tool's own messages follow
   the ROM's language when a translation exists (vision principle 5).
5. With an unsupported game code or revision, the player hears that the
   version is not supported, naming its game code and revision, and
   nothing else is read.
6. Detection is covered by acceptance scenarios on the core, with
   synthetic headers; no game data enters the repository.

## Scenario delta

- ~ tests/features/announcements.feature: Speech fails
- − tests/features/announcements.feature: The memory can be read

## Out of scope

- Address tables for other versions or revisions — one technical story
  each.

## Retro

- Corrections: none; the user took every recommendation.
- Repeated questions: none.
- Escaped: the original story didn't announce a supported version, though
  ST-04 checked for that announcement; and it ignored revisions, which can
  move addresses.
- Gates: none yet.
- Friction: none.

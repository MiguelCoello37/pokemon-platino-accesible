---
id: ST-03
state: pending
holder: po
kind: technical
---
# ST-03 — ROM version detection and the first address table

[Docs](../index.md) · [Stories](index.md)

Implements [decision 0001](../architecture/decisions/0001-stack.md), point 6.

## Acceptance criteria

1. The core identifies the ROM version from the game code in the ROM
   header.
2. Spanish Platinum maps to an address table; the table's entries are
   added by the stories that need them.
3. With an unsupported ROM version, the player hears that the version is
   not supported, naming its game code, and nothing else is read.
4. Detection is covered by acceptance scenarios on the core, with
   synthetic headers; no game data enters the repository.

## Out of scope

- Address tables for other versions — one technical story each.

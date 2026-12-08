---
id: ST-32
state: pending
kind: technical
---
# ST-32 — A scenario starts the game and checks speech in one way

[Docs](../index.md) · [Stories](index.md)

Implements [decision 0004](../architecture/decisions/0004-solid.md), point 3:
the single-responsibility, open/closed and dependency-inversion principles
of the [solid](../architecture/standards/solid.md) standard, in the suite's
steps. Depends on ST-31.

## Acceptance criteria

1. The steps that check what the player hears, and when speech ends, are
   in one step class, which any screen's scenarios use.
2. Pressing a shortcut and reading what the tool's window shows is done in
   one place, not repeated per step class.
3. Steps and NUnit fixtures start the game session through one shared
   builder; a new argument of the session changes only that builder.
4. Setting up the game before the tool has started doesn't throw: frames
   do nothing until the session exists.
5. A new menu uses the generic menu steps by being registered, including
   the battle's grid menus, without copying their steps.
6. Every scenario passes unchanged.

## Out of scope

- The end-to-end suite, exempt from dependency inversion.

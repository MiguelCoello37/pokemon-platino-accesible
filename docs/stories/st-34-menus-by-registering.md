---
id: ST-34
state: pending
holder: po-st-34
kind: technical
---
# ST-34 — A new menu uses the suite's menu steps by being registered

[Docs](../index.md) · [Stories](index.md)

Implements [decision 0004](../architecture/decisions/0004-solid.md), point 3:
the open/closed principle of the
[solid](../architecture/standards/solid.md) standard, in the suite's steps.
Depends on ST-32.

## Acceptance criteria

1. A new menu uses the generic menu steps by being registered, without
   copying their steps.
2. The battle's grid menus use the generic menu steps the same way.
3. Every scenario passes unchanged.

## Out of scope

- The speech steps, the tool's window and the way a scenario starts the
  game: [ST-32](st-32-one-way-to-start-a-scenario.md).

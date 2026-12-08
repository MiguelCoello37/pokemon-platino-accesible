---
id: ST-28
state: pending
kind: technical
---
# ST-28 — The acceptance suite's speech behaves like the real one

[Docs](../index.md) · [Stories](index.md)

Implements [decision 0004](../architecture/decisions/0004-solid.md), point 3:
the substitution principle of the [solid](../architecture/standards/solid.md)
standard, in the suite's fake speech.

## Acceptance criteria

1. A text the fake speech fails to say is not recorded as heard: a scenario
   that checks what the player hears fails when speech failed.
2. The fake speech reports that it is speaking from the moment a text is
   said until the scenario lets the speech end; no step sets it by hand.
3. Every scenario that passed before passes, or its change is listed in
   the plan with why it was passing for the wrong reason.

## Out of scope

- The real speech adapters, which already keep the contract.

---
id: ISSUE-11
state: in progress
date: 2026-12-31
---
# ISSUE-11 — In a battle, the Bag says nothing until the player goes back and opens it again

[Docs](../index.md) · [Issues](index.md)

## Symptom

In a battle, the player chooses "BOLSA" and the Bag opens, but nothing is said. T says the battle's question again,
"¿Qué debería hacer TORTERRA?", as if the Bag weren't there. Going back to the actions menu and choosing "BOLSA" again,
the Bag is read (the user, 2026-12-31).

Traced on 2026-12-31 with [the trace kit](../implementation/trace-kit.md), in a battle against a trainer, from the saved
state `battle-ninja-boy-torterra`:

- The picture shows the Bag's first screen with the cursor on "Restaurar PS/PP", 150 frames after A.
- It is still silent while the player moves and presses A in it. The second opening wasn't traced.
- `scripts/trace/tours/screens-battle.txt` goes through it.
- It happens with the version before [ST-96](../stories/st-96-screens-by-registering.md) too.

In `battle-double-bag-pockets`, saved with the Bag already open in a double battle, the same screen is read.

## Root cause

Written after diagnosis, before any fix.

Not known. That T gives the battle's question means that `BattleBagSpeech` doesn't take the Bag as shown. What
[the Bag's note](../implementation/battle-bag-screen.md) says of finding it comes from traces that started with the Bag open or
from other battles.

## Workaround

Go back with B and choose "BOLSA" again.

## Goal

The Bag of [ST-72](../stories/st-72-battle-bag.md) is read the first time it is opened in a battle, as in the following ones.

## Retro

- Corrections:
- Escaped:

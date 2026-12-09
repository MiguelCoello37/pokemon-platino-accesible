---
id: ST-30
state: pending
holder: product-owner
kind: technical
---
# ST-30 — Which places a map has is found apart from how they are said

[Docs](../index.md) · [Stories](index.md)

Implements [decision 0004](../architecture/decisions/0004-solid.md), point 3:
the single-responsibility and open/closed principles of the
[solid](../architecture/standards/solid.md) standard, for the places of a
map. Needed before people or items become places.

## Acceptance criteria

1. Working out which places the current map has (doors, connections,
   hidden paths that are still hidden) lives in its own core module; the
   speech of places keeps only the selected place and category, and what
   is said.
2. A new kind of place is added to the kinds, to its category and to the
   module that finds places; the speech of places isn't edited.
3. Every scenario of places, connections and categories passes unchanged.

## Out of scope

- A new kind of place: this story only makes room for one.

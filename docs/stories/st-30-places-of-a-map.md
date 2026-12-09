---
id: ST-30
state: implemented
date: 2026-12-09
kind: technical
plan: docs/plans/core/st-30-places-of-a-map.md
---
# ST-30 — Which places a map has is found apart from how they are said

[Docs](../index.md) · [Stories](index.md)

**Plan:** [core](../plans/core/st-30-places-of-a-map.md)

Implements [decision 0004](../architecture/decisions/0004-solid.md), point 3:
the single-responsibility and open/closed principles of the
[solid](../architecture/standards/solid.md) standard, for the places of a
map. Needed before people or items become places.

Today the speech of places (J, K and L, and Shift+J, K and L) reads the
map's doors and its still-hidden paths itself and joins the doors and the
connections into one list. Adding a kind of place, such as people or items,
would mean editing the speech too, though what it says doesn't change.

## Acceptance criteria

1. Working out which places the current map has (its doors, its connections,
   and which hidden paths are still hidden) lives in its own core module,
   which says when the map's memory can't be read. The speech of places no
   longer reads doors or hidden paths, nor names the kinds of place: it
   keeps the selected place and category, their order by distance, and what
   is said.
2. Adding a kind of place touches only the kinds, the category that holds
   it and the module that finds places; the speech of places isn't edited.
   The plan shows it by listing, for a kind such as people, the files that
   would change.
3. Every scenario of places, connections and categories passes unchanged,
   and the player hears the same as before on every map, including when its
   memory can't be read.

## Out of scope

- A new kind of place: this story only makes room for one.
- Changing what J, K and L, or Shift+J, K and L, say or in which order.

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: `claim` from the main checkout needs `--as`; refining happens
  outside a worktree.

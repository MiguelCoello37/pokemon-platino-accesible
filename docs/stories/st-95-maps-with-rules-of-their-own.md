---
id: ST-95
state: implemented
date: 2026-12-31
kind: technical
plan: docs/plans/core/st-95-maps-with-rules-of-their-own.md
---
# ST-95 — A map with rules of its own is added in one place

[Docs](../index.md) · [Stories](index.md)

**Plans:** [core](../plans/core/st-95-maps-with-rules-of-their-own.md)

Implements [decision 0004](../architecture/decisions/0004-solid.md), points 1
and 2: the open/closed principle of the
[solid](../architecture/standards/solid.md) standard, for the maps whose
puzzle or lift changes what the player can walk on, ride or find: the gyms of
Hearthome, Veilstone, Pastoria and Canalave, and the rooms of Iron Island's
cave with a lift.

Today adding one of these maps means editing the search of the way, the lifts
of the walk and the list of what J, K and L go through, none of which changed
its reason. [ST-93](st-93-pokemon-league-lifts.md) adds five such maps, and the
gyms of Eterna, Snowpoint and Sunyshore are among the
[proposals](../proposals/index.md).

## Acceptance criteria

1. Each of these maps says in its own module, and only what it has of it: the
   ground its ways go over, what is in the way there besides or instead of
   what is on any map, its lifts, its points of interest and the names its
   doors have.
2. The search of the way, the walk and the list of points of interest name none
   of these maps: they ask the player's map, and a map with no rules of its own
   behaves as any other.
3. Adding a map with rules of its own touches only its module and the one place
   where these maps are listed, besides the wording and the glossary of what is
   new. The plan shows it by listing the files that would change for the lifts of
   the Pokémon League (ST-93).
4. When what a map's rules need can't be read, G, Shift+G, J, K, L and V say the
   same as before.
5. Every scenario and test passes with its expectations unchanged, and the player
   hears the same as before on every map.

## Out of scope

- A new map with rules of its own: this story only makes room for them.
- What is heard without pressing a key in these gyms (a bag hit, the water that
  stops, the blue tile): each keeps its own module, wired where all speech is.
- Splitting the walk by what can interrupt it.
- The tables with the names of the game's maps, doors and people, which list
  data and hold no rules.

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: none.
- Friction: none.

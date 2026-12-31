---
id: ST-101
state: pending
holder: st-101-walk-by-what-takes-it-over
kind: technical
plan: docs/plans/core/st-101-walk-by-what-takes-it-over.md
---
# ST-101 — What takes the character over during a walk is added in one place

[Docs](../index.md) · [Stories](index.md)

**Plans:** [core](../plans/core/st-101-walk-by-what-takes-it-over.md)

Implements [decision 0004](../architecture/decisions/0004-solid.md), point 1: the
open/closed principle of the [solid](../architecture/standards/solid.md) standard,
and the [god-module](../architecture/smells/god-module.md) smell, for the walk of
Shift+G.

On its way the game may take the character over: a door they enter, the shore
they step on, a move of the team's they use, a lift that carries them. Today the
walk keeps what each of those needs and asks about them one by one, in an order
that matters, among what it does on any way. Every story that added one edited it:
[ST-83](st-83-surf-to-selected.md), [ST-84](st-84-surf-from-land.md),
[ST-91](st-91-canalave-gym-lifts.md), [ST-92](st-92-iron-island-lifts.md) and
[ST-45](st-45-way-through-obstacles.md). The slides of
[ST-97](st-97-snowpoint-gym-ice.md), which is ready, would be the next one, and
the rocks to push of [ST-94](st-94-way-that-pushes-rocks.md) may be another.

## Acceptance criteria

1. Each thing that can take the character over says in its own module, and only of
   itself: when it may begin, whether a frame may still be part of it, what the pad
   holds meanwhile, what is said as it begins, and what the walk does once it is
   over.
2. The walk names none of them. It keeps what is the same on any way: where it goes,
   the next push, the player's own direction that stops it, and how its end is said.
3. Adding one touches only its module and the one place where they are listed,
   besides the way that leads to it, the wording and the glossary. The plan shows it
   by listing the files that would change in the walk for the slides of ST-97.
4. When two of them could explain the same frame, which one is asked first is written
   once, with its reason.
5. A walk that begins, ends or is stopped leaves nothing behind for the next one, and
   what one of them keeps is let go in one place.
6. What isn't any of them, such as a battle, an event or a save state loaded, still
   ends the walk, and memory that can't be read still ends it saying so.
7. Every scenario and test passes with its expectations unchanged, and the player
   hears the same and the pad holds the same, frame by frame, as before.

## Out of scope

- The slides of ST-97 and the rocks of ST-94: this story only makes room for them.
- The search of the way, and how a way is said.
- Riding the bike, which is how the walk pushes, not something that takes the
  character over.
- How many frames each of them may last: the traced limits stay.

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped:
- Gates:
- Friction:

---
id: ST-97
state: implemented
date: 2027-01-01
scenarios: tests/features/snowpoint-gym.feature
plan: docs/plans/core/st-97-snowpoint-gym-ice.md
---
# ST-97 — In the Snowpoint Gym, Shift+G and G take the slides that lead to what is selected

[Docs](../index.md) · [Stories](index.md)

As a player, I want Shift+G to slide over the ice of the Snowpoint Gym on its way
to what I have selected, and G to say that same way, so that I reach its trainers
and its Leader without having to see where each slide ends.

Depends on ST-43, ST-63 and [ST-95](st-95-maps-with-rules-of-their-own.md).

Almost all the gym's floor is ice. A push sends the character
[sliding](../glossary/slide.md) until something stops them. Going down a slope
gives speed, which going up another takes: without enough, the character slides
back. With speed, the character breaks the [snowballs](../glossary/snowball.md)
they run into and goes on. No order of slides shuts the player in. What the game
does was read in its code and traced in the player's game: [the Snowpoint Gym](../implementation/snowpoint-gym.md).

**Plans:** [core](../plans/core/st-97-snowpoint-gym-ice.md)

## Gherkin

- [tests/features/snowpoint-gym.feature](../../tests/features/snowpoint-gym.feature)

## Acceptance criteria

1. In the gym, G says the way to what is selected with each slide by its
   direction alone, "desliza arriba", "desliza abajo", "desliza a la izquierda",
   "desliza a la derecha" ("slide up", "slide down", "slide left", "slide
   right"), and the steps that don't slide as always: "1 a la derecha, desliza
   arriba, desliza a la izquierda". A push that leaves the character on the next
   tile is a step. The last step, as in ST-43, is the press towards a person.
2. Slides in a row in the same direction, each needing its own push, are said
   once with how many: "desliza arriba 6 veces" ("slide up 6 times").
3. The way is the one with the fewest pushes, a step being one too; of those, the
   one over the fewest tiles; of those, the first by left, right, up and down. It
   doesn't avoid the trainers who challenge the player.
4. The way counts on what stops each slide, on the speed the slopes give and take,
   and on the snowballs as they are now, those it breaks itself included.
5. Shift+G goes that way, one push after another, and ends as any walk does
   (ST-63): next to a person and facing them, or out through the exit.
6. A trainer who stops the character ends the walk, as in ST-63; Shift+G again,
   once the player is free, goes on from there.
7. A direction of the D-pad during a slide stops the walk: the player hears
   "Parado", and the character stops where that slide ends.
8. While the character slides without Shift+G, G and Shift+G say "Ahora no" ("Not
   now"). G says it also while Shift+G slides them, and the walk goes on.
9. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, in the gym, the player selects the Leader, presses
   Shift+G, again after each battle, until next to her.

**Supersedes:** criteria 1, 2 and 3 of [ST-43](st-43-way-to-selected.md), on
saying the steps of each stretch, going round all that stands on a tile, now but
the snowballs, and which way is the shortest, only in this gym

## Scenario delta

- + tests/features/snowpoint-gym.feature: G says the way with its slides
- + tests/features/snowpoint-gym.feature: The way counts on the snowballs already broken
- + tests/features/snowpoint-gym.feature: Shift+G slides to a trainer
- + tests/features/snowpoint-gym.feature: Shift+G breaks the snowballs of its way
- + tests/features/snowpoint-gym.feature: Shift+G leaves the gym over the ice
- + tests/features/snowpoint-gym.feature: After a trainer stops the walk on the ice, Shift+G goes on
- + tests/features/snowpoint-gym.feature: A direction during a slide stops the walk
- + tests/features/snowpoint-gym.feature: No way is said while sliding
- + tests/features/snowpoint-gym.feature: G during a slide of Shift+G doesn't stop the walk

## Out of scope

- The snowballs among the obstacles, and saying that they break:
  [ST-98](st-98-snowpoint-gym-snowballs.md). Until then the way already breaks them.
- A hint with V: [ST-99](st-99-snowpoint-gym-hint.md).
- Saying a slide the player takes on their own.
- The ice of Snowpoint Temple: [ST-100](st-100-snowpoint-temple-ice.md).

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none; a simulation of the ice gave the ways, and the trace kit slid
  the 33 pushes to the Leader in the player's game with no difference.

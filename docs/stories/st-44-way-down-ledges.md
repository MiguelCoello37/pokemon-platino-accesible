---
id: ST-44
state: implemented
date: 2026-12-20
scenarios: tests/features/ways.feature, tests/features/walk.feature
plan: docs/plans/core/st-44-way-down-ledges.md
---
# ST-44 — The way G says and the walk of Shift+G jump down ledges

[Docs](../index.md) · [Stories](index.md)

As a player, I want the way G says to jump down a ledge when that is shorter,
to tell me where I jump, and the walk of Shift+G to jump it too, so that I take
the short way the routes have, know why one step carried me two tiles, and
reach places that are only reached by jumping.

Depends on ST-43 and ST-63.

**Plans:** [core](../plans/core/st-44-way-down-ledges.md)

## Gherkin

- [tests/features/ways.feature](../../tests/features/ways.feature)
- [tests/features/walk.feature](../../tests/features/walk.feature)

## Acceptance criteria

1. The way can go down a ledge in the direction the game lets the player jump
   it, when that makes it shorter. The jump is said where it happens, with its
   direction, as one stretch of its own: "2 abajo, salta abajo, 1 abajo" ("2
   down, jump down, 1 down"); it lands two tiles further on.
2. A ledge is never climbed: from the side the game doesn't let the player jump
   it, it is a wall.
3. Ways with jumps are chosen by ST-43's rules: the fewest steps, a jump
   counting as one, then the fewest stretches.
4. Where the way says to jump down a ledge, the walk of Shift+G jumps it and
   goes on.
5. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
   the player's Spanish Platinum, in Solaceon Town, the player selects Solaceon
   Ruins, presses G and hears the way jump where it has to, then presses
   Shift+G and gets there.

## Scenario delta

- + tests/features/ways.feature: The way jumps down a ledge and says where
- + tests/features/ways.feature: A ledge is never climbed
- + tests/features/ways.feature: A jump counts as one step
- + tests/features/walk.feature: The walk jumps down a ledge

## Out of scope

- Jumping with the bike.

## Retro

- Corrections: the product owner recommended counting a jump as a plain step;
  the user wanted it said, "salta".
- Repeated questions: none.
- Escaped: the direction in "salta abajo" and a jump counting as one step were
  the product owner's.
- Gates: `scripts/sanchin check`.
- Friction: none; split from ST-43 to fit the increment.
- Refined (2026-12-19): the user moved the walk's ledge jump here from ST-64,
  so a story delivers jumps that are heard and walked; the check by ear moved
  from Route 202 to Solaceon Town, closer at hand.

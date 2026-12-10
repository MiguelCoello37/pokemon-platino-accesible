---
id: ST-44
state: pending
scenarios: tests/features/ways.feature
---
# ST-44 — The way P says jumps down ledges, and says when

[Docs](../index.md) · [Stories](index.md)

As a player, I want the way P says to jump down a ledge when that is shorter,
and to tell me where I jump, so that I take the short way the routes have, and
know why one step carried me two tiles.

Depends on ST-43.

## Gherkin

- [tests/features/ways.feature](../../tests/features/ways.feature)

## Acceptance criteria

1. The way can go down a ledge in the direction the game lets the player jump
   it, when that makes it shorter. The jump is said where it happens, with its
   direction, as one stretch of its own: "2 abajo, salta abajo, 1 abajo" ("2
   down, jump down, 1 down"); it lands two tiles further on.
2. A ledge is never climbed: from the side the game doesn't let the player jump
   it, it is a wall.
3. Ways with jumps are chosen by ST-43's rules: the fewest steps, a jump
   counting as one, then the fewest stretches.
4. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
   the player's Spanish Platinum, on Route 202, the player selects the
   connection to Sandgem Town from the north, presses P, and walks the way,
   jumping where it says.

## Scenario delta

- + tests/features/ways.feature: The way jumps down a ledge and says where
- + tests/features/ways.feature: A ledge is never climbed
- + tests/features/ways.feature: A jump counts as one step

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

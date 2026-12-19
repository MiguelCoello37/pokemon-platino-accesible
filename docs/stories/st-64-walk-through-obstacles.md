---
id: ST-64
state: ready
scenarios: tests/features/walk.feature
---
# ST-64 — The walk cuts trees and breaks rocks

[Docs](../index.md) · [Stories](index.md)

As a player, I want the walk of Shift+G to cut and break where the way of G
says to, so that it takes me to the end without handing the character back at
each obstacle.

Depends on ST-45 and ST-63.

## Gherkin

- [tests/features/walk.feature](../../tests/features/walk.feature)

## Acceptance criteria

1. Where the way says to cut a tree or break a rock, the walk faces it, uses the
   move, answers yes to what the game asks, and goes on once the game gives the
   character back. The game's texts are heard as always.
2. When the game doesn't let the player use the move, the walk ends in front of
   the obstacle: the player hears what the game says, and nothing is answered
   for them.
3. A direction of the D-pad or Shift+G stops the walk before the move is used,
   as in ST-63.
4. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
   the player's Spanish Platinum, in the Ravaged Path, the player selects a place
   past a rock to break, presses Shift+G and gets there.

## Scenario delta

- + tests/features/walk.feature: The walk cuts a tree and goes on
- + tests/features/walk.feature: The walk breaks a rock and goes on
- + tests/features/walk.feature: Without the move the walk ends at the obstacle
- + tests/features/walk.feature: A direction stops the walk before the move is used

## Out of scope

- Pushing rocks: [proposals](../proposals/index.md).

## Retro

- Corrections: the product owner recommended stopping in front of a tree or a
  rock; the user wanted the walk to cut it itself.
- Repeated questions: none.
- Escaped: ending in front of the obstacle without the move was the product
  owner's, accepted in the summary.
- Gates: `scripts/sanchin check`.
- Friction: none; split from ST-63, as it waits for ST-44 and ST-45.
- Refined (2026-12-19): the user moved the ledge jump to ST-44; this story
  keeps the obstacles that need a hidden move.

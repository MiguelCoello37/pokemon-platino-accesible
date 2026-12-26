---
id: ST-83
state: implemented
date: 2026-12-26
scenarios: tests/features/ways.feature, tests/features/walk.feature
plan: docs/plans/core/st-83-surf-to-selected.md
---
# ST-83 — While surfing, G and Shift+G go over the water and ashore

[Docs](../index.md) · [Stories](index.md)

**Plan:** [core](../plans/core/st-83-surf-to-selected.md)

As a player who is surfing, I want G to say the way over the water to what J and
L have selected, and Shift+G to take me there, so that I cross a lake or the sea
without bumping along the rocks and the shore to find where to go on.

Depends on ST-43 and ST-63.

What was seen in the player's game is in [surfing](../implementation/surfing.md).

## Gherkin

- [tests/features/ways.feature](../../tests/features/ways.feature)
- [tests/features/walk.feature](../../tests/features/walk.feature)

## Acceptance criteria

1. While the player is surfing, the way of G goes over the water, round rocks,
   walls and whatever stands on it, and ends as on land: at a connection, a door,
   a person or a Poké Ball. Everything else ST-43 says of the way holds.
2. Where the way leaves the water, it says so with the direction, as a stretch of
   its own: "2 arriba, a tierra arriba, 1 arriba" ("2 up, ashore up, 1 up").
   Going ashore is one step, the one that leaves the player on land. A press
   towards someone or something on the shore isn't going ashore: "2 arriba".
3. The way goes ashore wherever the game lets the player, also onto a landing
   stage from its side, and passes under a bridge over water.
4. Once ashore, the way goes on by land and doesn't go back into the water.
5. A waterfall is a wall, up and down.
6. While surfing, Shift+G goes by that way, goes ashore where it says and walks on
   to the end. What is said, where it ends and what stops it are as in ST-63.
7. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, surfing on Route 218, the player selects something on
   the other shore, G says the way with where it goes ashore, and Shift+G takes
   them there.

**Supersedes:** criterion 2 of [ST-43](st-43-way-to-selected.md), on going round
water, only while the player is surfing

## Scenario delta

- + tests/features/ways.feature: Surfing, the way goes over the water and says where it goes ashore
- + tests/features/ways.feature: Surfing, the way to a person on the shore ends facing them
- + tests/features/ways.feature: Surfing, the way goes round what stands out of the water
- + tests/features/ways.feature: Surfing, the way goes ashore from the side of a landing stage
- + tests/features/ways.feature: Surfing, the way passes under a bridge over water
- + tests/features/ways.feature: Once ashore, the way goes on by land
- + tests/features/ways.feature: Surfing, the way goes round a waterfall
- + tests/features/walk.feature: Surfing, the walk goes over the water, ashore and on
- + tests/features/walk.feature: A direction stops the walk on the water

## Out of scope

- Starting to surf from land: [ST-84](st-84-surf-from-land.md).
- Going up or down a waterfall: [proposals](../proposals/index.md).
- Surfing in the Distortion World.

## Retro

- Corrections: the product owner recommended not saying where the way leaves the
  water; the user wants to hear it.
- Repeated questions: none.
- Escaped: a press towards someone on the shore not being "a tierra", the landing
  stage's side and passing under a bridge were the product owner's.
- Gates: `scripts/sanchin check`.
- Friction: none; one request became two stories to fit the increment.

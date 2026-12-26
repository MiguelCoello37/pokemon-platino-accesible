---
id: ST-84
state: implemented
date: 2026-12-26
scenarios: tests/features/ways.feature, tests/features/walk.feature
plan: docs/plans/core/st-84-surf-from-land.md
---
# ST-84 — From land, G and Shift+G start surfing where that is shortest

[Docs](../index.md) · [Stories](index.md)

**Plans:** [core](../plans/core/st-84-surf-from-land.md) ·
[tool](../plans/tool/st-84-surf-from-land.md)

As a player who can use Surf, I want G to say ways that go into the water, and
Shift+G to start surfing there and go on, so that I reach what is across the water
and not "No hay camino".

Depends on ST-83.

What was seen in the player's game is in [surfing](../implementation/surfing.md) and
[starting to surf](../implementation/starting-to-surf.md).

## Gherkin

- [tests/features/ways.feature](../../tests/features/ways.feature)
- [tests/features/walk.feature](../../tests/features/walk.feature)

## Acceptance criteria

1. When the player can use Surf, the way of G can go into the water, and says
   where with the direction to face, as a stretch of its own: "1 arriba, surfea
   arriba, 1 arriba, a tierra arriba, 1 arriba" ("1 up, surf up, 1 up, ashore up,
   1 up"). Starting to surf is one step, the one that leaves the player on the
   water, so the steps after it count from there.
2. The way is always the shortest, by ST-43's rules, even when there is another by
   land. It can go into the water and ashore more than once, also when the player
   starts surfing.
3. The player can use Surf when the game would let them: they have the badge it
   needs, a Pokémon of the team knows it, and nobody is travelling with them.
   Otherwise water is a wall for a player on land, as until now, and why isn't
   said.
4. The way never goes into the water from up on a bridge, where the game doesn't
   let the player surf.
5. Where the way goes into the water, Shift+G faces it, presses A, answers yes to
   the game's question and goes on once the game gives the character back. The
   game's texts are heard as always.
6. A direction of the D-pad or Shift+G stops the walk before Surf is used, as in
   ST-63.
7. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, on land on Route 218, the player selects something on
   the other shore, G says where to surf, and Shift+G takes them there.

**Supersedes:** criterion 2 of [ST-43](st-43-way-to-selected.md), on going round
water; criterion 6 of [ST-63](st-63-walk-to-selected.md), on a conversation ending
the walk, only for the game's question about Surf; and criterion 4 of
[ST-83](st-83-surf-to-selected.md), on not going back into the water

## Scenario delta

- + tests/features/ways.feature: The way goes into the water and says where
- + tests/features/ways.feature: The way over the water is taken when it is shortest
- + tests/features/ways.feature: The way goes into the water only once the player can use Surf
- + tests/features/ways.feature: From up on a bridge, the way goes into the water further on
- + tests/features/walk.feature: The walk starts surfing and goes on
- + tests/features/walk.feature: A direction stops the walk before it starts surfing
- ~ tests/features/ways.feature: Once ashore, the way goes on by land

The changed scenario's player can use Surf, and hears "a tierra arriba, surfea
arriba, a tierra arriba".

## Out of scope

- Going up or down a waterfall: [proposals](../proposals/index.md).
- Starting to surf while on the bike: Shift+G there is
  [ST-65](st-65-walk-on-the-bike.md)'s.
- Surfing in the Distortion World.

## Retro

- Corrections: the product owner proposed the way and the walk from land as two
  stories; the user wanted one.
- Repeated questions: none.
- Escaped: nobody travelling with the player, and never surfing from up on a
  bridge, came from the game's code and were the product owner's.
- Gates: `scripts/sanchin check`.
- Friction: none.

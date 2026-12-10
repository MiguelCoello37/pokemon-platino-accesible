---
id: ST-45
state: pending
scenarios: tests/features/ways.feature
---
# ST-45 — The way P says cuts trees and breaks rocks, and says when

[Docs](../index.md) · [Stories](index.md)

As a player, I want the way P says to go through a tree to cut or a rock to
break when that is shortest, telling me where to cut or break it, so that I am
guided the whole way and not left with "No hay camino" where a sighted player
would cut through.

Depends on ST-37 and ST-43.

## Gherkin

- [tests/features/ways.feature](../../tests/features/ways.feature)

## Acceptance criteria

1. The way can go through a tree to cut or a rock to break, when that makes it
   shortest, even with a longer way round. Where the player reaches it, facing
   it, the way says what to do, as one stretch of its own: "3 arriba, corta el
   árbol, 3 arriba" ("3 up, cut the tree, 3 up") or "rompe la roca" ("break the
   rock"). The steps after it start counting from where the player stands to
   cut, so the tile it leaves free is one of them.
2. Cutting or breaking counts as one step when ways are compared, by ST-43's
   rules: the fewest steps, then the fewest stretches.
3. Whether the player can already use the move it needs isn't taken into
   account nor said, as with the obstacles of ST-37.
4. A rock to push is still a wall, as ST-43 says.
5. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
   the player's Spanish Platinum, in the Ravaged Path, the player selects a
   place past a rock to break, presses P, and walks the way, breaking it where
   it says.

**Supersedes:** criterion 2 of [ST-43](st-43-way-to-selected.md), on going round
trees to cut and rocks to break

## Scenario delta

- + tests/features/ways.feature: The way cuts a tree and says where
- + tests/features/ways.feature: The way breaks a rock when that is shortest
- + tests/features/ways.feature: A way round shorter than cutting goes round
- + tests/features/ways.feature: A rock to push is a wall

## Out of scope

- Pushing rocks on the way: [proposals](../proposals/index.md).

## Retro

- Corrections: the product owner recommended "No hay camino" where an obstacle
  blocks the way, and going round obstacles when possible; the user wanted the
  way through, "corta el árbol", and always the shortest.
- Repeated questions: none.
- Escaped: rocks to push staying walls was the user's; cutting counting as one
  step and the steps after it counting the freed tile were the product owner's.
- Gates: `scripts/sanchin check`.
- Friction: none; split from ST-43 to fit the increment.

---
id: ST-45
state: implemented
date: 2026-12-31
scenarios: tests/features/ways.feature, tests/features/walk.feature
plan: docs/plans/core/st-45-way-through-obstacles.md
---
# ST-45 — G and Shift+G cut trees and break rocks on the way

[Docs](../index.md) · [Stories](index.md)

**Plans:** [core](../plans/core/st-45-way-through-obstacles.md)

As a player, I want the way of G to go through a tree to cut or a rock to break
when that is shortest, Shift+G to cut or break it and go on, and to hear which
move or badge I need when I can't yet, so that I reach what is behind them and
know what to look for where something shuts the way.

Depends on ST-37, ST-43, ST-63 and ST-84.

What the game asks for, and what was seen in the player's game, is in
[breaking obstacles](../implementation/breaking-obstacles.md).

## Gherkin

- [tests/features/ways.feature](../../tests/features/ways.feature)
- [tests/features/walk.feature](../../tests/features/walk.feature)

## Acceptance criteria

1. When the player can use the move it needs, the way can go through a tree to
   cut or a rock to break. Where the player reaches it, facing it, the way says
   what to do, as one stretch of its own: "3 arriba, corta el árbol, 3 arriba"
   ("3 up, cut the tree, 3 up") or "rompe la roca" ("break the rock"). When the
   player has to turn to it, it also says where it is: "2 arriba, corta el árbol
   a la izquierda, 3 a la izquierda" ("2 up, cut the tree on the left, 3 left"),
   or "a la derecha", "arriba", "abajo" ("on the right", "above", "below"). The
   steps after it start counting from where the player stands to cut, so the
   tile it leaves free is one of them.
2. Cutting or breaking counts as one step when ways are compared, by ST-43's
   rules: the fewest steps, then the fewest stretches. So the way goes through
   whenever that is shortest, even with a longer way round.
3. The player can use the move when the game would let them: they have the badge
   it needs, the Forest Badge for Cut and the Coal Badge for Rock Smash, and a
   Pokémon of the team that isn't an egg knows it. Someone travelling with them
   doesn't matter.
4. Otherwise the tree or the rock is a wall, and when there is another way, G
   says that one and nothing else.
5. When there is no way, but there would be one if the player could use Cut and
   Rock Smash, G says what is missing, the move, the badge or both:
   - "No hay camino, hace falta la MO Golpe Roca" ("No way there, you need the HM
     Rock Smash");
   - "No hay camino, hace falta la medalla Lignito" ("No way there, you need the
     Coal Badge");
   - "No hay camino, hacen falta la MO Golpe Roca y la medalla Lignito" ("No way
     there, you need the HM Rock Smash and the Coal Badge").

   The others are "la MO Corte" ("the HM Cut") and "la medalla Bosque" ("the
   Forest Badge"). It says what the shortest of those ways needs, each thing
   once, in the order the way meets it. With no way even so, "No hay camino" as
   until now.
6. A rock to push is still a wall, as ST-43 says, and nothing is said of it.
7. Where the way cuts or breaks, Shift+G faces the obstacle, presses A, answers yes
   to the game's question and goes on once the game gives the character back. The
   game's texts are heard as always.
8. A direction of the D-pad or Shift+G stops the walk before the move is used, as
   in ST-63.
9. Where Shift+G finds no way, it says the same as G.
10. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
    the player's Spanish Platinum, on the foggy coast route with rocks where the
    player saved for this, the player selects a Poké Ball behind the rocks, G says
    where to break them, and Shift+G gets there.

**Supersedes:** criterion 2 of [ST-43](st-43-way-to-selected.md), on going round
trees to cut and rocks to break; and, of [ST-63](st-63-walk-to-selected.md),
criterion 6, on a conversation ending the walk, only for the game's questions about
Cut and Rock Smash, and criterion 8, on what is heard with no way, only where a move
or a badge is missing

## Scenario delta

- + tests/features/ways.feature: The way cuts a tree and says where
- + tests/features/ways.feature: Where the player has to turn to the tree, the way says where it is
- + tests/features/ways.feature: The way breaks a rock when that is shortest
- + tests/features/ways.feature: A way round shorter than cutting goes round
- + tests/features/ways.feature: A rock to push is a wall
- + tests/features/ways.feature: Without what the move needs, the way goes round
- + tests/features/ways.feature: With no way round, G says what is missing
- + tests/features/ways.feature: G says all that the way through would need
- + tests/features/ways.feature: With no way even breaking rocks, G says only that
- + tests/features/walk.feature: Where a move is missing, Shift+G says it too
- + tests/features/walk.feature: The walk cuts a tree and goes on
- + tests/features/walk.feature: The walk breaks a rock and goes on
- + tests/features/walk.feature: A direction stops the walk before the move is used

## Out of scope

- Pushing rocks on the way: [ST-94](st-94-way-that-pushes-rocks.md).
- Saying that Surf is what is missing: water stays a wall, as ST-84 says.

## Retro

- Corrections: the product owner recommended "No hay camino" where an obstacle
  blocks the way, and going round obstacles when possible; the user wanted the
  way through, "corta el árbol", and always the shortest.
- Repeated questions: none.
- Escaped: rocks to push staying walls was the user's; cutting counting as one
  step and the steps after it counting the freed tile were the product owner's.
- Gates: `scripts/sanchin check`.
- Friction: none; split from ST-43 to fit the increment.
- Refined (2026-12-30): it said "corta el árbol" also to a player who can't cut;
  after ST-84 the user first chose the wall, then asked to hear which HM is
  missing. The badge and the wording are the product owner's.
- Merged (2026-12-30): the walk was ST-64, now removed. The product owner kept them
  apart; the user joined them, as with Surf in ST-84, whose walk already uses a
  move by itself.
- Planned (2026-12-30): the tech lead asked how a tree to one side sounds, which
  criterion 1 didn't say; the user wants the direction only when they have to turn.

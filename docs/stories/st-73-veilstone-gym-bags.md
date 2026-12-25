---
id: ST-73
state: implemented
date: 2026-12-25
scenarios: tests/features/veilstone-gym.feature
plan: docs/plans/core/st-73-veilstone-gym-bags.md
---
# ST-73 — Find the punching bags and tyres of the Veilstone Gym and hear where each bag goes

[Docs](../index.md) · [Stories](index.md)

As a player, I want to find the punching bags and the stacks of tyres of the
Veilstone Gym, hear where each bag can go and what happened when I hit it, so
that I can clear the tyres out of the way and reach the Gym Leader.

Depends on ST-37, ST-43 and ST-63.

**Plans:** [core](../plans/core/st-73-veilstone-gym-bags.md)

The Veilstone Gym has nine punching bags hanging from rails and eleven stacks of
tyres that block the way. Walking against a bag hits it, and it slides away from
the player along its rail until the rail ends, stops it, or a stack of tyres is in
the way; the tyres it runs into fall and are gone. A bag its rail doesn't let go
that way only swings. Leaving the gym and coming back puts everything where it
was. A sighted player sees the rails and the tyres on the
screen, a short walk away.

## Gherkin

- [tests/features/veilstone-gym.feature](../../tests/features/veilstone-gym.feature)

## Acceptance criteria

1. Every punching bag and every stack of tyres standing in the gym is an obstacle,
   in "Obstáculos" and in "Todos", as ST-37 says of the others: heard with J, K
   and L from anywhere in the gym, counted and numbered. They are "Saco de boxeo"
   and "Neumáticos" ("Punching bag", "Tyres"): "Neumáticos 9, 6 a la derecha".
2. After the steps to it, a bag says where a hit would send it now: each
   direction it can go with the tiles it would travel, and "hasta neumáticos"
   ("up to tyres") where it would knock a stack down. "Saco de boxeo 5, 1 a la
   derecha. Se mueve: derecha 4 hasta neumáticos" ("It moves: right 4 up to
   tyres"). Several directions are said left, right, up, down: "Se mueve:
   izquierda 5, abajo 3".
3. A bag that no hit would move says so: "Saco de boxeo 5, 1 a la derecha. No se
   mueve" ("It doesn't move").
4. When a bag the player has hit stops, the player hears its name and what it
   travelled, without pressing anything: "Saco de boxeo 5, 4 a la izquierda" ("4
   left"). When it knocks a stack down, once the tyres are gone: "Saco de boxeo 5,
   4 a la derecha, neumáticos derribados" ("tyres knocked down").
5. Hitting a bag towards where it can't go says "No se mueve".
6. A bag that was hit is heard from where it stopped, with its number, and stays
   selected if it was. Tyres knocked down are no longer heard nor counted, and if
   they were selected nothing is left selected.
7. The way of G goes round bags and tyres, as round a rock to push, and "No hay
   camino" is heard where they close it.
8. G and Shift+G go to a bag or to tyres as to any obstacle, and the walk ends
   next to them, facing them, without hitting the bag.
9. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, by the entrance of the gym, L finds the bag and
   where it goes, the player hits it and hears the tyres fall, and G then says a
   way past where they were.

## Scenario delta

- + tests/features/veilstone-gym.feature: The bags and the tyres are obstacles of the gym
- + tests/features/veilstone-gym.feature: The bags and the tyres are numbered and counted
- + tests/features/veilstone-gym.feature: A bag says where a hit would send it
- + tests/features/veilstone-gym.feature: A bag that no hit would move says so
- + tests/features/veilstone-gym.feature: A bag that stops says what it travelled
- + tests/features/veilstone-gym.feature: Hitting a bag towards where it can't go
- + tests/features/veilstone-gym.feature: A bag is heard where it stopped
- + tests/features/veilstone-gym.feature: Tyres knocked down are no longer heard
- + tests/features/veilstone-gym.feature: The way goes round bags and tyres
- + tests/features/veilstone-gym.feature: Bags and tyres can close the way
- + tests/features/veilstone-gym.feature: Shift+G ends next to a bag without hitting it

## Out of scope

- Saying which bag to hit next, or the solution of the puzzle.
- Ways that hit bags to get through.
- The other gyms' puzzles.

## Retro

- Corrections: none; the user chose the bags among the obstacles, hearing where
  each can go with its end, and hearing what a hit did.
- Repeated questions: none.
- Escaped: the wording without a comma before "hasta neumáticos", the order of the
  directions, "No se mueve" for a bag nothing moves, and the walk ending without
  hitting the bag were the product owner's.
- Gates: `scripts/sanchin check`.
- Friction: none; the decompilation's `gym_features.c` held the whole puzzle, and
  the trace kit showed the hits in the player's game.

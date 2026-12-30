---
id: ST-98
state: pending
scenarios: tests/features/snowpoint-gym.feature
---
# ST-98 — Find the snowballs of the Snowpoint Gym and hear when they break

[Docs](../index.md) · [Stories](index.md)

As a player, I want to find the snowballs of the Snowpoint Gym and hear when I
break them, so that I know what closes the way and what I have opened.

Depends on ST-37 and [ST-97](st-97-snowpoint-gym-ice.md).

Nineteen [snowballs](../glossary/snowball.md) stand on the gym's floor. A character
who slides into one with speed breaks it and goes on; without speed it stops them.
Leaving the gym and coming back puts them all where they were. A sighted player
sees them a short walk away. Where they are and when they break: [the Snowpoint Gym](../implementation/snowpoint-gym.md).

## Gherkin

- [tests/features/snowpoint-gym.feature](../../tests/features/snowpoint-gym.feature)

## Acceptance criteria

1. Every snowball standing in the gym is an obstacle, in "Obstáculos" and in
   "Todos", as ST-37 says of the others: heard with J, K and L from anywhere in
   the gym, counted and numbered. It is "Bola de nieve" ("Snowball"): "Bola de
   nieve 5, 1 a la izquierda, 4 arriba".
2. When the character stops after breaking snowballs, the player hears it without
   pressing anything: "Bola de nieve rota" ("Snowball broken"), or how many, "3
   bolas de nieve rotas" ("3 snowballs broken"). It is heard once for each slide,
   also during Shift+G, and doesn't interrupt.
3. Snowballs broken are no longer heard nor counted; the others keep their number,
   and if a broken one was selected nothing is left selected.
4. G and Shift+G go to a snowball as to any obstacle, by a way that doesn't break
   it, and the walk ends next to it and facing it. To one the ice lets nobody stop
   next to, G and Shift+G say "No hay camino".
5. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, in the gym, the player finds a snowball with L,
   slides into the column at 17,25 and hears that four have broken.

## Scenario delta

- + tests/features/snowpoint-gym.feature: The snowballs are obstacles of the gym
- + tests/features/snowpoint-gym.feature: The snowballs are counted
- + tests/features/snowpoint-gym.feature: Broken snowballs are heard when the slide ends
- + tests/features/snowpoint-gym.feature: Snowballs broken by Shift+G are heard too
- + tests/features/snowpoint-gym.feature: Broken snowballs are no longer heard
- + tests/features/snowpoint-gym.feature: Shift+G ends next to a snowball without breaking it
- + tests/features/snowpoint-gym.feature: A snowball the ice lets nobody stop next to has no way

## Out of scope

- Walking to a snowball to break it: the way to a person breaks those it needs.
- Saying whether a snowball can be broken from where the player is.

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: eight of the snowballs can't be stopped next to on coming in; found
  by the simulation, the user chose "No hay camino" for them.
- Gates: `scripts/sanchin check`.
- Friction: none.

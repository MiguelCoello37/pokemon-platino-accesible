---
id: ST-37
state: ready
holder: tech-lead-st-37
scenarios: tests/features/obstacles.feature
plan: docs/plans/core/st-37-obstacles.md
---
# ST-37 — Find the trees to cut and the rocks of the map with J and L

[Docs](../index.md) · [Stories](index.md)

**Plan:** [core](../plans/core/st-37-obstacles.md)

As a player, I want J and L to go through the trees to cut and the rocks to
break or push on the map, so that I know what blocks the way and what it needs,
without bumping into every wall to find out.

Depends on ST-19, ST-26 and ST-36.

An [obstacle](../glossary/obstacle.md) is a tree to cut, a rock to break or a
rock to push that the game shows on the map. The vision allows pointing at the
visible objects of the whole map, also out of the screen, and names warning
about obstacles as a navigation aid (principle 2).

## Gherkin

- [tests/features/obstacles.feature](../../tests/features/obstacles.feature)

## Acceptance criteria

1. "Obstáculos" ("Obstacles") is the category right after "Objetos", and
   Shift+J and Shift+L go round the categories as ST-26 says. "Todos" has the
   obstacles too, in one list with everything else, ordered by distance.
2. "Obstáculos" has every obstacle the game shows on the map the player is on,
   also out of the screen. The category keys say how many there are:
   "Obstáculos, 3". With none, "Obstáculos, 0", and J, K and L say "No hay
   obstáculos" ("No obstacles").
3. An obstacle is heard by what it is, "Árbol para cortar", "Roca para romper"
   or "Roca para empujar" ("Tree to cut", "Rock to break", "Rock to push"), with
   the steps to its tile, sideways first, in a straight line, as for a place:
   "Roca para romper, 2 a la izquierda, 1 arriba". Whether the player can
   already use the move it needs isn't said.
4. Obstacles of one map with the same name are numbered: "Árbol para cortar 1",
   "Árbol para cortar 2", from left to right and, in the same column, from top
   to bottom. The numbers are set when the player enters the map and stay while
   they are on it. A name that isn't repeated has no number.
5. A tree the player cuts or a rock the player breaks is no longer heard, and the
   category's count goes down. If it was selected, nothing is left selected: the
   next J, K or L says the nearest entry.
6. A rock the player pushes is still heard, from the tile it is pushed to, with
   its number. If it was selected, it stays selected, and K says it again from
   where it is now.
7. An obstacle is never a person nor a map item: it isn't heard in "Personas"
   nor in "Objetos", nor counted there.
8. J, K and L select obstacles as ST-19 says of places, and everything ST-26 says
   of the keys holds with them: each press interrupts what is being spoken,
   holding a key counts as one press, T never says an obstacle, the keys work
   during a conversation and with the start menu open, and elsewhere say "Ahora
   no" ("Not now") and keep what is selected.
9. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, in the Ravaged Path, the player chooses
   "Obstáculos", L finds a rock to break, and the player walks to it.

**Supersedes:** criterion 1 of [ST-36](st-36-map-items.md), on "Objetos" being
the last category and on what "Todos" has

## Scenario delta

- + tests/features/obstacles.feature: An obstacle is heard by what it is and the steps to it
- + tests/features/obstacles.feature: Obstacles come right after the objects, and everything counts them
- + tests/features/obstacles.feature: Everything has the obstacles among the rest
- + tests/features/obstacles.feature: A map with no obstacles
- + tests/features/obstacles.feature: Obstacles out of the screen are heard
- + tests/features/obstacles.feature: Obstacles with the same name are numbered and keep their number
- + tests/features/obstacles.feature: A tree cut is no longer heard
- + tests/features/obstacles.feature: A selected rock broken leaves none selected
- + tests/features/obstacles.feature: A rock pushed is heard where it is now
- + tests/features/obstacles.feature: An obstacle isn't a person nor an object
- + tests/features/obstacles.feature: Outside the overworld the obstacles aren't heard

No scenario counts on how many categories there are or on which is the last
one: more will be added.

## Out of scope

- Water to surf, waterfalls and walls to climb: [proposals](../proposals/index.md).
- Saying whether the player can already use the move an obstacle needs.
- Being guided along the path to an obstacle, or round it.

## Retro

- Corrections: the product owner recommended the order "Carteles",
  "Obstáculos"; the user put the obstacles first, what blocks the way.
- Repeated questions: none.
- Escaped: the numbering, the count going down, a pushed rock staying selected
  and an obstacle never being a person or an object were the product owner's,
  accepted by the user in the summary.
- Gates: `scripts/sanchin check`.
- Friction: none; written with ST-38, ST-39 and ST-40 in one grill, from the
  proposal left by ST-26.

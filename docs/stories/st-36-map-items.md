---
id: ST-36
state: implemented
date: 2026-12-09
scenarios: tests/features/map-items.feature
plan: docs/plans/core/st-36-map-items.md
---
# ST-36 — Find the Poké Balls on the ground of the map with J and L

[Docs](../index.md) · [Stories](index.md)

**Plan:** [core](../plans/core/st-36-map-items.md)

As a player, I want J and L to go through the Poké Balls lying on the ground of
the map, so that I find the items to pick up without walking every corner to
find out whether there is one.

Depends on ST-19, ST-26 and ST-35.

A [map item](../glossary/map-item.md) is a Poké Ball the game shows on the
ground of the map, with an item inside. The vision allows pointing at the
visible objects of the whole map, also out of the screen, and leaves the hidden
items out (principle 2).

## Gherkin

- [tests/features/map-items.feature](../../tests/features/map-items.feature)

## Acceptance criteria

1. "Objetos" ("Objects") is the category right after "Personas", and Shift+J and
   Shift+L go round the categories as ST-26 says. "Todos" has the map items too,
   in one list with everything else, ordered by distance.
2. "Objetos" has every map item the game shows on the map the player is on, also
   out of the screen, and also one the player can't reach yet, such as behind a
   tree to cut or across water. A hidden item isn't heard. The category keys say
   how many there are: "Objetos, 2". With none, "Objetos, 0", and J, K and L say
   "No hay objetos" ("No objects").
3. A map item is heard as "Poké Ball" with the steps to its tile, sideways first,
   in a straight line, as for a place: "Poké Ball, 3 a la izquierda, 2 arriba".
   Next to it, "Poké Ball, 1 arriba". What is inside isn't said.
4. Map items of one map are numbered when there is more than one: "Poké Ball 1",
   "Poké Ball 2", from left to right and, in the same column, from top to
   bottom. The numbers are set when the player enters the map and stay while
   they are on it, wherever the player is and whatever they pick up.
5. A map item the player picks up is no longer heard, and the category's count
   goes down. If it was selected, nothing is left selected: the next J, K or L
   says the nearest entry.
6. A map item is never a person: it isn't heard in "Personas" nor counted there.
7. J, K and L select map items as ST-19 says of places, and everything ST-26 says
   of the keys holds with them: each press interrupts what is being spoken,
   holding a key counts as one press, T never says a map item, the keys work
   during a conversation and with the start menu open, and elsewhere say "Ahora
   no" ("Not now") and keep what is selected.
8. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, on Route 201 or Route 202, the player chooses
   "Objetos", L finds a Poké Ball, and the player walks to it and picks it up
   with A; then "Objetos" has one less.

**Supersedes:** criterion 1 of [ST-35](st-35-people.md), on "Personas" being the
last category and on what "Todos" has

## Scenario delta

- + tests/features/map-items.feature: A Poké Ball is heard with the steps to it
- + tests/features/map-items.feature: Objects come right after the people, and everything counts them
- + tests/features/map-items.feature: Everything has the Poké Balls among the rest
- + tests/features/map-items.feature: A map with no Poké Balls
- + tests/features/map-items.feature: Poké Balls out of the screen are heard
- + tests/features/map-items.feature: A hidden item isn't heard
- + tests/features/map-items.feature: Poké Balls are numbered and keep their number
- + tests/features/map-items.feature: A Poké Ball picked up is no longer heard
- + tests/features/map-items.feature: A selected Poké Ball picked up leaves none selected
- + tests/features/map-items.feature: A Poké Ball isn't a person
- + tests/features/map-items.feature: Outside the overworld the Poké Balls aren't heard

No scenario counts on how many categories there are or on which is the last
one: more will be added.

## Out of scope

- Hidden items, and any hint of where they are.
- Saying what is inside a Poké Ball before picking it up.
- Signs, obstacles and things to examine: [proposals](../proposals/index.md).
- Being guided along the path to a Poké Ball.

## Retro

- Corrections: the product owner recommended the name "Objeto"; the user wants
  "Poké Ball", what is seen. The product owner put "Objetos" after "Lugares";
  the user put it after "Personas", from ST-35, which was being written in
  another session. The user wants no scenario to count on a fixed number of
  categories, which led to refining ST-35's scenarios again.
- Repeated questions: none.
- Escaped: the numbering, the count going down when picked up and a Poké Ball
  never being a person were the product owner's, accepted by the user in the
  summary. That the numbers stay after one is picked up was set while writing
  the scenarios, after the summary.
- Gates: `scripts/sanchin check`.
- Friction: ST-35 was uncommitted in the same checkout when this one started,
  and shares the category files with it.

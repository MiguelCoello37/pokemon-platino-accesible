---
id: ST-43
state: implemented
date: 2026-12-10
scenarios: tests/features/ways.feature
plan: docs/plans/core/st-43-way-to-selected.md
---
# ST-43 — Hear with G the way to what J and L have selected

[Docs](../index.md) · [Stories](index.md)

As a player, I want G to tell me, turn by turn, the walking way to what J and L
have selected, so that I reach a door, a person or a Poké Ball round the walls
and buildings in between, without bumping along them to find a gap.

Depends on ST-19, ST-25, ST-26, ST-35 and ST-36.

**Plans:** [core](../plans/core/st-43-way-to-selected.md) ·
[tool](../plans/tool/st-43-way-to-selected.md)

J and L say the steps in a straight line, which a wall or a building can block.
A [way](../glossary/way.md) is the walking path G says instead. The vision names
guiding to a door or a person as a navigation aid (principle 2).

## Gherkin

- [tests/features/ways.feature](../../tests/features/ways.feature)

## Acceptance criteria

1. G says the whole shortest walking way from the player to what J and L have
   selected, as its stretches in order, each one a direction and its steps:
   "5 abajo, 2 a la derecha, 1 arriba" ("5 down, 2 right, 1 up"). It says only
   the way, never the name of what is selected.
2. The way goes round walls, water, and everything the game shows standing on a
   tile: people, Poké Balls, trees and rocks. It never steps on a door or a
   connection other than the one it goes to. Tall grass is walked like any
   floor, never avoided.
3. Of the ways with the fewest steps, G says the one with the fewest stretches;
   of those, the one that goes sideways first, as J and L say the steps.
4. The way ends where J and L count the steps to: on the door of a place, on the
   tile of a connection; on a connection several tiles wide, on the one it walks
   to first, which may not be the one J and L count to. To what can't be stepped on, such as a person or a Poké
   Ball, its last step is the press towards it, which leaves the player next to
   it and facing it: a Poké Ball 3 tiles up, with nothing in between, is
   "3 arriba". To a person behind a counter, such as the Pokémon Center's nurse
   or a Poké Mart's clerk, the way ends in front of the counter, and its last
   step is the press towards it, which leaves the player facing the person
   across it: a nurse 3 tiles up, with the counter in between, is "2 arriba".
5. Where the player already is at its end, G says "Aquí" ("Here").
6. With no walking way, G says "No hay camino" ("No way there").
7. With nothing selected, G selects the nearest entry of the category, as K
   does, and says the way to it; with nothing in the category, it says what K
   says ("No hay lugares").
8. The way starts where the player is when G is pressed, and goes round people
   where they are then; each press works it out again from there, and keeps what
   is selected.
9. G interrupts what is being spoken, holding it counts as one press, it works
   during a conversation and with the start menu open, and elsewhere says "Ahora
   no" ("Not now") and keeps what is selected, as J, K and L do (ST-26).
10. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
    the player's Spanish Platinum, in Jubilife City, the player selects the
    Pokémon Center from behind a building, presses G, and walks the way to its
    door.

## Scenario delta

- + tests/features/ways.feature: The way goes round a wall, turn by turn
- + tests/features/ways.feature: The way is said only as directions and steps
- + tests/features/ways.feature: The way goes round people and Poké Balls
- + tests/features/ways.feature: The way goes round water
- + tests/features/ways.feature: The way never steps on another door
- + tests/features/ways.feature: Tall grass is walked like any floor
- + tests/features/ways.feature: Of the shortest ways, the one with fewest turns
- + tests/features/ways.feature: Of those, the one that goes sideways first
- + tests/features/ways.feature: The way to a person ends facing them
- + tests/features/ways.feature: The way to a person behind a counter ends in front of it
- + tests/features/ways.feature: The way to a connection ends on its tile
- + tests/features/ways.feature: Where the way ends, G says here
- + tests/features/ways.feature: With no way, G says so
- + tests/features/ways.feature: With nothing selected, G goes to the nearest
- + tests/features/ways.feature: With nothing in the category, G says what K says
- + tests/features/ways.feature: Each press works the way out again from where the player is
- + tests/features/ways.feature: G interrupts what is being spoken
- + tests/features/ways.feature: Outside the overworld G says not now

## Out of scope

- Jumping down ledges on the way: [ST-44](st-44-way-down-ledges.md). Until it,
  the way never goes down a ledge.
- Cutting trees and breaking rocks on the way: [ST-45](st-45-way-through-obstacles.md).
- Pushing rocks, surfing, the bike, and ways that cross to another map:
  [proposals](../proposals/index.md).
- Warning while the player walks, or saying how much of the way is left.

## Retro

- Corrections: the product owner recommended avoiding tall grass and saying the
  name before the way; the user chose the shortest way through grass, and the
  way alone.
- Repeated questions: none.
- Escaped: the fewest stretches and sideways first among equal ways, never
  stepping on another door, and the way ending where J and L count the steps
  were the product owner's, accepted by the user in the summary.
- Gates: `scripts/sanchin check`; a legend line starting with "@" in the
  feature's description broke the Gherkin parse.
- Friction: one request from the user became three stories to fit the
  increment; written with ST-44 and ST-45 in one grill, from the proposal left
  by ST-19.
- Corrections: while planning, the key moved from P, BizHawk's "Quick Load", to
  G, the user's choice.
- Escaped: people behind a counter, found while planning; back to pending for it.
  Closed in a second round: the way ends in front of the counter, facing them.

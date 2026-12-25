---
id: ST-77
state: pending
scenarios: tests/features/region-map.feature
---
# ST-77 — Hear the descriptions of the region map

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear what the game tells of the place under the cursor of the
region map, so that I know what is there, as a player who opens its magnifier does.

Depends on [ST-75](st-75-region-map-cursor.md) and
[ST-76](st-76-region-map-places.md).

In Fly's map and in the Map of the Bag, touching the magnifier of the
[touch screen](../glossary/touch-screen.md) opens the guide map, which writes the
description of the cursor's square once the cursor stops. It has up to two
paragraphs: one about the place, the same in all its squares, and one about what is
in that square. Until the player has been there, a city's description is empty. The
map on the wall has no magnifier and no descriptions.

## Gherkin

- [tests/features/region-map.feature](../../tests/features/region-map.feature)

## Acceptance criteria

1. In Fly's map and in the Map of the Bag, when the cursor stops on a square, the
   player hears after its name the description the game has for it, the paragraph of
   the place and then the one of the square. The magnifier doesn't have to be open.
2. It is heard also when the map opens, after "estás aquí", and when Shift+G gets to
   the place, after "Has llegado". It is heard once, and never interrupts the name.
3. A square the cursor goes through with an arrow held says no description.
4. When the cursor stops on another square of the same place, whose name isn't heard
   again, the player hears only the paragraphs that are not in the last description
   heard, without the name. With none, nothing is heard and nothing is interrupted.
5. When the name is heard again, after a square with no name or after another place,
   the whole description is heard again too.
6. Moving the cursor to a square with no name, or to one with something to say, stops
   the description being spoken.
7. A description the game leaves empty, as a city not visited yet has, is not heard:
   "Ciudad Marina, sin visitar" and nothing more.
8. In the map on the wall no description is heard.
9. T says the square of the cursor with its whole description. J, K, L and G say no
   description.
10. (no scenario: checked by ear, the game's text can't enter the repository) With the
    player's Spanish Platinum, from the save state in BizHawk's slot 1 on 2026-12-26
    (Fly's map open in Veilstone City), the description of the city is heard with its
    two paragraphs, without touching the magnifier; one square to the right nothing
    more is heard, and Sunyshore City has no description.

## Scenario delta

- + tests/features/region-map.feature: The description is heard after the name
- + tests/features/region-map.feature: The description is heard when the map opens
- + tests/features/region-map.feature: The description is heard when Shift+G gets there
- + tests/features/region-map.feature: Going through a square says no description
- + tests/features/region-map.feature: Another square of the same place says only what is new
- + tests/features/region-map.feature: Another square with nothing new says nothing
- + tests/features/region-map.feature: After a gap the whole description is heard again
- + tests/features/region-map.feature: Moving to a square with no name stops the description
- + tests/features/region-map.feature: A city not visited yet has no description
- + tests/features/region-map.feature: The map on the wall has no descriptions
- + tests/features/region-map.feature: T says the square with its whole description

## Out of scope

- Opening the magnifier with a key: what it shows is heard without it.
- Turning the descriptions off.

## Retro

- Corrections: the user chose the descriptions always after the name, not on a key.
- Repeated questions: none.
- Escaped: none yet.
- Gates: `scripts/sanchin check`.
- Friction: the trace showed what the story would have got wrong: a city not visited
  has no description, and two squares of one city have different ones.

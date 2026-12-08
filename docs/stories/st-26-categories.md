---
id: ST-26
state: implemented
date: 2026-12-08
plan: docs/plans/core/st-26-categories.md, docs/plans/tool/st-26-categories.md
scenarios: tests/features/categories.feature
---
# ST-26 — Choose what J and L go through, by category

[Docs](../index.md) · [Stories](index.md)

As a player, I want to choose whether J, K and L go through everything, only the
connections or only the places, so that I reach what I am looking for without
hearing the rest.

Depends on ST-19 and ST-25.

**Plans:** [core](../plans/core/st-26-categories.md), [tool](../plans/tool/st-26-categories.md)

A [category](../glossary/category.md) is the part of the map's list that the keys
go through. People and objects will be categories too, each added by the story
that makes them heard.

Shift+J, Shift+K and Shift+L are free in BizHawk 2.11.1's default hotkeys.

## Gherkin

- [tests/features/categories.feature](../../tests/features/categories.feature)

## Acceptance criteria

1. The categories are, in this order, "Todos", "Conexiones" and "Lugares" ("All",
   "Connections", "Places"). Shift+L goes to the next one and Shift+J to the one
   before. They go round.
2. Shift+K says the current category and changes nothing.
3. The three keys say the category's name and how many entries it has on the map:
   "Conexiones, 4" ("Connections, 4"). Each entry J and L stop at counts as one, so
   two accesses to one route are two.
4. J, K and L go only through the entries of the current category, as ST-19 and
   ST-25 say. "Todos" has the places and the connections in one list, as before.
   "Lugares" has every [place](../glossary/place.md): buildings, caves and,
   indoors, the exit and the stairs. Names and numbers are the same in every
   category.
5. A category with nothing on the map isn't skipped: it is heard as "Conexiones,
   0". In it J, K and L say "No hay conexiones" ("No connections"); in "Lugares"
   and in "Todos", "No hay lugares" ("No places").
6. Changing category leaves nothing selected: the next J, K or L says the nearest
   entry. Shift+K keeps what is selected.
7. Only Shift+J and Shift+L change the category: it stays the same on another map.
   When the tool starts, it is "Todos".
8. Each press interrupts what is being spoken, and holding the keys counts as one
   press. T never says a category.
9. The keys do the same during a conversation and with the start menu open. In a
   battle, or on any screen other than the overworld, they say "Ahora no" ("Not
   now") and keep the category and what is selected.
10. If the game's memory can't be read, the keys say so, as C does. With a ROM
    version that isn't supported, they say nothing.
11. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
    player's Spanish Platinum, from the save state in BizHawk's slot 3, Shift+L says
    "Conexiones, 1" and L then finds "Ruta 201", with no letter heard from NVDA.
    With Ctrl or Alt added, or in another program, the keys do nothing of this.

**Supersedes:** criterion 15 of [ST-19](st-19-places.md), on J, K and L with Shift

**Supersedes:** criterion 1 of [ST-25](st-25-connections.md), on the list being always one

## Scenario delta

- + tests/features/categories.feature: Shift+L and Shift+J go through the categories and go round
- + tests/features/categories.feature: Shift+K says the current category without changing it
- + tests/features/categories.feature: Each access counts as one connection
- + tests/features/categories.feature: J, K and L stay in the category
- + tests/features/categories.feature: Indoors, the places have the exit and the stairs
- + tests/features/categories.feature: An empty category is heard, and its keys say there is nothing
- + tests/features/categories.feature: A map with connections and no places
- + tests/features/categories.feature: Changing category starts again from the nearest
- + tests/features/categories.feature: Shift+K keeps what is selected
- + tests/features/categories.feature: Changing map keeps the category
- + tests/features/categories.feature: The tool starts with everything
- + tests/features/categories.feature: A category interrupts what is being spoken
- + tests/features/categories.feature: Holding Shift+L moves one category
- + tests/features/categories.feature: The categories are heard with the start menu open, and T doesn't say them
- + tests/features/categories.feature: Outside the overworld the category doesn't change
- + tests/features/categories.feature: The category keys say the memory can't be read
- + tests/features/categories.feature: The category keys say nothing with a ROM version that isn't supported

## Out of scope

- Hearing people, objects, signs, obstacles and things to examine, and their
  categories: [proposals](../proposals/index.md).
- Remembering the category after closing the game.
- Configuring the keys: a later story, as in ST-08.

## Retro

- Corrections: the idea was finding people and objects; the user cut it to the
  categories first. The product owner recommended one key to change the filter; the
  user wants Shift with J, K and L. The product owner recommended the name
  "Edificios" and hearing only the name; the user chose "Lugares" and the count. The
  product owner put the places before the connections; the user wants "Conexiones"
  first, from more to less important.
- Repeated questions: the keys were asked again, because the first answer gave
  Shift+K two uses.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: the vision limited people and objects to what is on screen; the user
  widened it to the whole map, because walking blind to find out whether there is
  something is hell.

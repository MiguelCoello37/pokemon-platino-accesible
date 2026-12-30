---
id: ST-76
state: ready
holder: st-76-planning
scenarios: tests/features/region-map.feature
plan: docs/plans/core/st-76-region-map-places.md
---
# ST-76 — Find a place of the region map with J and L, and take the cursor to it

[Docs](../index.md) · [Stories](index.md)

As a player, I want to go through the places of the region map by category and have
the cursor taken to the one I choose, so that I fly to a city without looking for it
square by square.

Depends on [ST-75](st-75-region-map-cursor.md), and on ST-26, ST-43 and ST-63, whose
keys it brings to the [region map](../glossary/region-map.md).

**Plans:** [core](../plans/core/st-76-region-map-places.md)

## Gherkin

- [tests/features/region-map.feature](../../tests/features/region-map.feature)

## Acceptance criteria

1. In the region map, J, K and L say a place with the squares from the cursor to
   it, sideways first: "Ciudad Corazón, 7 a la izquierda, 3 abajo" ("Hearthome
   City, 7 left, 3 down"); with the cursor on it, "Ciudad Rocavelo, aquí"
   ("Veilstone City, here"). One not visited yet says so: "Ciudad Marina, sin
   visitar, 5 a la derecha, 5 abajo".
2. J, K and L select as in the overworld: with nothing selected, the nearest; L the
   next one further away, J the one before, going round; K the same one again, from
   where the cursor is now. Moving the cursor doesn't change what is selected.
3. A place of several squares is one entry, heard at the one nearest to the cursor.
   A place the game hasn't put on the map yet is not among them.
4. The categories are, in this order, "Destinos de vuelo", "Ciudades y pueblos",
   "Rutas", "Otros lugares" and "Todos" ("Fly destinations", "Cities and towns",
   "Routes", "Other places", "All"). "Destinos de vuelo" is only in Fly's map.
   "Ciudades y pueblos" has the Pokémon League and the areas of the Battle Zone
   that can be flown to; "Otros lugares" has every other named place that is not a
   route.
5. Shift+L, Shift+J and Shift+K change and say the category as in the overworld,
   with how many entries it has: "Destinos de vuelo, 7". Changing it leaves nothing
   selected.
6. "Destinos de vuelo" has only the squares the player can fly to now, Route 221's
   among them. When both squares of the Pokémon League can be flown to they are two
   entries, "Liga Pokémon 1" and "Liga Pokémon 2", from top to bottom.
7. Each time the region map opens nothing is selected, and the category is
   "Destinos de vuelo" with Fly and "Ciudades y pueblos" with the others. The
   category and the selection of the overworld are as they were when the player is
   back on the same map.
8. G says only the squares to what is selected, "7 a la izquierda, 3 abajo", and
   "Aquí" with the cursor on it.
9. Shift+G says "Caminando hasta Ciudad Corazón" ("Walking to Hearthome City") and
   takes the cursor to the square J, K and L count to. The squares it goes through
   are not heard. When it gets there the player hears "Has llegado" ("You're
   there"); with the cursor already there, only "Aquí". It never presses A.
10. An arrow or Shift+G again stops the cursor where it is, and the player hears
    "Parado" ("Stopped"). When the region map closes on the way, nothing is said.
11. With nothing selected, G and Shift+G select the nearest one first, as K does.
12. Each key interrupts what is being spoken, and holding it counts as one press. T
    never says a category or what is selected: it says the square of the cursor.
13. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
    player's Spanish Platinum, from the save state in BizHawk's slot 1 on
    2026-12-26 (Fly's map open in Veilstone City), the player finds Hearthome City
    with L, takes the cursor there with Shift+G and flies with A.

**Supersedes:** criterion 9 of [ST-26](st-26-categories.md), on "Ahora no" in the region map

**Supersedes:** criterion 9 of [ST-43](st-43-way-to-selected.md), on "Ahora no" in the region map

**Supersedes:** criterion 9 of [ST-63](st-63-walk-to-selected.md), on "Ahora no" in the region map

## Scenario delta

- + tests/features/region-map.feature: J, K and L say the places from the cursor
- + tests/features/region-map.feature: A place not visited yet says so in the list
- + tests/features/region-map.feature: Moving the cursor keeps what is selected
- + tests/features/region-map.feature: A place of several squares is one entry
- + tests/features/region-map.feature: A place not on the map yet is not in the list
- + tests/features/region-map.feature: The categories of the region map go round
- + tests/features/region-map.feature: Fly destinations are only in Fly's map
- + tests/features/region-map.feature: Fly destinations have only where the player can fly now
- + tests/features/region-map.feature: The two squares of the Pokémon League are two fly destinations
- + tests/features/region-map.feature: Each category has its own places
- + tests/features/region-map.feature: The region map always opens in its most useful category
- + tests/features/region-map.feature: The region map leaves the overworld's category as it was
- + tests/features/region-map.feature: G says the squares to what is selected
- + tests/features/region-map.feature: Shift+G takes the cursor to what is selected
- + tests/features/region-map.feature: With nothing selected, Shift+G goes to the nearest
- + tests/features/region-map.feature: An arrow or Shift+G again stops the cursor
- + tests/features/region-map.feature: Closing the region map ends the cursor's way
- + tests/features/region-map.feature: T says the square, not what is selected

## Out of scope

- Pressing A for the player: the flight is always their choice.
- The descriptions of the places: [ST-77](st-77-region-map-descriptions.md).

## Retro

- Corrections: the user asked for categories, as in the overworld, instead of one
  list; and for Shift+G to say what it says when walking.
- Repeated questions: none.
- Escaped: none yet.
- Gates: `scripts/sanchin check`.
- Friction: none.

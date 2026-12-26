---
id: ST-75
state: implemented
date: 2026-12-26
scenarios: tests/features/region-map.feature
plan: docs/plans/core/st-75-region-map-cursor.md
---
# ST-75 — Hear the region map under its cursor, and fly to a city

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear what is under the cursor of the region map, so that I
know where I am in Sinnoh and fly to the city I choose.

Depends on ST-53, which opens Fly from the team screen, and ST-27, which finds
the Map in the Bag.

**Plans:** [core](../plans/core/st-75-region-map-cursor.md)

The [region map](../glossary/region-map.md) is one screen the game opens in three
ways: with Fly, with the Map of the Bag and with the map on the wall of a Pokémon
Center. It is a grid whose cursor the arrows move one square at a time, and it
starts where the player is. The game writes the name of the cursor's square, or
nothing where there is only sea or mountain. The cities and towns the player has
been to are drawn in colour and the others in grey, in the three maps; only the
coloured ones can be flown to.

## Gherkin

- [tests/features/region-map.feature](../../tests/features/region-map.feature)

## Acceptance criteria

1. When the region map appears, the player hears the square of the cursor, with
   the name the game writes: "Ciudad Rocavelo, estás aquí" ("Veilstone City, you
   are here"). With Fly, the game's question goes before it: "¿Adónde quieres ir?
   Ciudad Rocavelo, estás aquí". It is heard once while nothing moves.
2. The square the player is in ends with "estás aquí", also when the cursor comes
   back to it. Where it has no name it is only "Estás aquí".
3. A city, a town or the Pokémon League that can't be flown to yet is heard as
   "Ciudad Marina, sin visitar" ("Sunyshore City, not visited"), in the three
   maps. One that can is heard by its name alone. Any other square is heard by its
   name alone too, except the one of Route 221 the player can fly to once they
   have been to Pal Park: with Fly it is "Ruta 221, puedes volar" ("Route 221,
   you can fly").
4. When the cursor moves to a square, the player hears it, interrupting what was
   being spoken, only when it is not heard as the square before was: along the
   squares of Route 215, "Ruta 215" is heard once.
5. When the cursor moves to a square with no name, what was being spoken stops and
   nothing is heard. The next square with a name is heard, also when it is the
   same as before the gap. A place the game hasn't put on the map yet is a square
   with no name.
6. A press that doesn't move the cursor, at the edge of the map, says nothing and
   doesn't interrupt.
7. With an arrow held, the squares the cursor goes through are heard as in
   criteria 4 and 5, each one interrupting the one before.
8. T says the square of the cursor again, without the question, interrupting what
   was being spoken. On a square with no name it says nothing.
9. With Fly, A on a square that can't be flown to does nothing in the game, and
   the player hears nothing.
10. When the region map closes, by flying or by going back, what is being spoken of
    it stops, and T says nothing of it.
11. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
    player's Spanish Platinum, from the save state in BizHawk's slot 1 on
    2026-12-26 (Fly's map open in Veilstone City), the player goes with the arrows
    to Sunyshore City, hears it isn't visited, goes to Hearthome City and flies
    there with A. In its Pokémon Center the map on the wall is heard, and so is the
    Map of the Bag.

## Scenario delta

- + tests/features/region-map.feature: The region map says where the player is when it appears
- + tests/features/region-map.feature: Where the player is has no name
- + tests/features/region-map.feature: A city not visited yet is heard so in the three maps
- + tests/features/region-map.feature: The square of Route 221 that can be flown to says so
- + tests/features/region-map.feature: Moving the cursor says the new square
- + tests/features/region-map.feature: The squares of one place are heard once
- + tests/features/region-map.feature: Coming back to where the player is says so
- + tests/features/region-map.feature: A square with no name stops what was being spoken
- + tests/features/region-map.feature: After a gap the same place is heard again
- + tests/features/region-map.feature: A place not on the map yet has no name
- + tests/features/region-map.feature: A press at the edge of the region map says nothing
- + tests/features/region-map.feature: T says the square of the cursor again
- + tests/features/region-map.feature: A on a square that can't be flown to says nothing
- + tests/features/region-map.feature: Closing the region map stops it being spoken

## Out of scope

- Finding a place with J, K and L, and taking the cursor to it:
  [ST-76](st-76-region-map-places.md).
- The descriptions of the places: [ST-77](st-77-region-map-descriptions.md).
- The menu of the Map in the Bag, "Usar" among its options: a
  [proposal](../proposals/index.md).
- The trail that blinks over the last squares the player walked through.

## Retro

- Corrections: the user chose silence over "Vacío" on a square with no name, one
  mention for the squares of a place, and silence for A where the player can't fly.
- Repeated questions: none.
- Escaped: none yet.
- Gates: `scripts/sanchin check`.
- Friction: the trace kit showed the three maps, a city not visited and a whole
  flight before the story was written. A search through the network path to WSL ran
  past two minutes; inside WSL it took seconds.

---
id: ST-19
state: implemented
date: 2026-12-08
scenarios: tests/features/places.feature
plan: docs/plans/core/st-19-places.md, docs/plans/tool/st-19-places.md
---
# ST-19 — Go through the places of the map with J and L

[Docs](../index.md) · [Stories](index.md)

As a player, I want to go through the places of the map I am on with J and L,
so that I know what there is to enter and which way to walk.

Depends on ST-08, ST-10 and ST-17.

A [place](../glossary/place.md) is something the player can enter or leave by
walking into it: a building, a cave, a gate between a city and a route and,
indoors, the exit and the stairs. The game has no name for each building: the
interior of the player's house is called like the town. So the names are the
project's own (`res/field/maps` in `pret/pokeplatinum`).

J, K and L are free in BizHawk's default hotkeys and DS controls.

## Gherkin

- [tests/features/places.feature](../../tests/features/places.feature)

## Acceptance criteria

1. J, K and L say a place's name and the steps to its door from where the
   player stands, sideways first: "Centro Pokémon, 5 a la izquierda, 3 arriba"
   ("Pokémon Center, 5 left, 3 up"). A direction with no steps isn't said; on
   the door itself it is "Salida, aquí" ("Exit, here"). The steps are in a
   straight line: they don't count obstacles. Each press interrupts what is
   being spoken, and holding the key counts as one press.
2. The places are all those of the map the player is on (a town, a route, a
   floor of a building), also the ones out of the screen. With none, the three
   keys say "No hay lugares" ("No places").
3. With no place selected, any of the three keys selects the nearest one,
   counting the steps sideways plus the steps up or down.
4. With a place selected, L selects the next one further away and J the one
   before, by their distance at the moment of the press. They go round: after
   the furthest comes the nearest, and the other way about.
5. Walking never changes the selected place, even next to another one: each
   step only changes the distances, and with them the order of the others
   around it. K says the selected place again, with the steps from where the
   player is now. No place is left selected only when the map changes or the
   selected place is no longer one of its places.
6. T never says a place: it says what is on screen, as before.
7. The name says what a sighted player can tell from outside: "Centro Pokémon",
   "Tienda Pokémon", "Tu casa", and "Casa de" with the name on the mailbox: the
   one the player gave their rival and, in Sandgem Town, the assistant's, Maya
   or León (Dawn or Lucas). Any other house is "Casa".
8. Places of one map with the same name are numbered: "Casa 1", "Casa 2". Each
   keeps its number wherever the player is. A name that isn't repeated has no
   number.
9. Several doors of one map are one place, heard with the steps to the nearest of
   them, when they are on the same spot or lead to the same map and either:
   - they are side by side;
   - they are, seen from outside, doors of one building; or
   - they are exits of one building that come out on the same side of it, as the
     two of the Pokétch Company: one "Salida".

   Any others are separate places, numbered as in criterion 8: the three stairs up
   of Victory Road, the exits on opposite sides of a gate, or two entrances to one
   cave or meadow when both are on the same map. A door the player can never
   reach isn't a place.
10. Inside any house or building of the game, also beyond Jubilife City, the
    places are "Salida", "Escaleras de subida", "Escaleras de bajada" and
    "Ascensor" ("Exit", "Stairs up", "Stairs down", "Lift"). The way out of a
    lift is "Salida" too. Doors between rooms are in criterion 16.
11. The keys do the same during a conversation and with the start menu open. In
    a battle, or on any screen other than the overworld, they say "Ahora no"
    ("Not now") and keep the selected place.
12. If the game's memory can't be read, the keys say so, as C does. With a ROM
    version that isn't supported, they say nothing.
13. (no scenario: checked by ear, the signs' wording is the game's text) From
    Twinleaf Town to Jubilife City, routes and interiors included, every place
    has its reviewed name. A building or an area with a sign or a name of its
    own, such as Rowan's laboratory, the TV station or Lake Verity, is heard
    with the name the player's game gives it; the school, whose sign says "Dojo
    PKMN", is "Dojo Pokémon", so that no voice spells it. Oreburgh Gate and
    Ravaged Path are included, and have their names from both ends.
14. Beyond Jubilife City, Pokémon Centers and Poké Marts have their names too.
    So do the forests, lakes, meadows and springs entered through a door, such
    as Eterna Forest: they have the name the game shows on entering. Seen from
    outside, the others are "Edificio" or "Cueva" ("Building", "Cave"), numbered
    as in criterion 8.
15. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
    the player's Spanish Platinum, the keys work alone in the game's window,
    with no letter heard from NVDA. With Shift, Ctrl or Alt, or in another
    program, they do nothing of this. From the save state in BizHawk's slot 3,
    which starts outside in Twinleaf Town, the player finds "Tu casa" with them,
    goes in, finds the exit, and then their rival's door.
16. A door to another room on the same floor of a building has the room's name:
    "Galería" ("Gallery") and the two ranking rooms in the TV station, and "Sala
    Unión" ("Union Room") in every Pokémon Center of the game. From inside, the
    way back says where it leads: "Salida a Jubileo TV", "Salida al Centro
    Pokémon" ("Exit to Jubilife TV", "Exit to the Pokémon Center"). Any other
    such door beyond Jubilife City is "Puerta" ("Door") both ways, numbered as in
    criterion 8.
17. Inside any cave, forest, lake, meadow or spring entered through a door, the
    way outside is "Salida", the way to another floor "Escaleras de subida" or
    "Escaleras de bajada", and the way to another area on the same floor "Paso"
    ("Passage"). In Oreburgh Gate and Ravaged Path the exits say where they lead:
    "Salida a la ruta 203", "Salida a Ciudad Pirita", "Salida a la ruta 204
    norte", "Salida a la ruta 204 sur" ("Exit to Route 203", "Exit to Oreburgh
    City", "Exit to Route 204 north", "Exit to Route 204 south").
18. The gate between Jubilife City and Route 218 is "Caseta a la ruta 218" from
    the city and "Caseta a Ciudad Jubileo" from the route ("Gate to Route 218",
    "Gate to Jubilife City"). Inside, its exits are "Salida a la ruta 218" and
    "Salida a Ciudad Jubileo" ("Exit to Route 218", "Exit to Jubilife City").

## Scenario delta

- + tests/features/places.feature: A place is heard with the steps to its door
- + tests/features/places.feature: A place interrupts what is being spoken
- + tests/features/places.feature: Holding L moves one place
- + tests/features/places.feature: A map with no places
- + tests/features/places.feature: With no place selected, any key says the nearest one
- + tests/features/places.feature: L goes further away, J comes back, and both go round
- + tests/features/places.feature: The order follows the player
- + tests/features/places.feature: The steps are counted along the way, not across
- + tests/features/places.feature: Walking next to another place keeps the selected one
- + tests/features/places.feature: K says the selected place from where the player is now
- + tests/features/places.feature: Changing map leaves no place selected
- + tests/features/places.feature: Coming back to a map leaves no place selected
- + tests/features/places.feature: A selected place that stops being one leaves none selected
- + tests/features/places.feature: T says what is on screen, not the place
- + tests/features/places.feature: T says nothing of a place with nothing on screen
- + tests/features/places.feature: The buildings of Twinleaf Town have their names
- + tests/features/places.feature: A house keeps its number wherever the player is
- + tests/features/places.feature: A name that isn't repeated has no number
- + tests/features/places.feature: Two doors to the same place are one place
- + tests/features/places.feature: Separate ways are numbered, and exits that come out together are one
- + tests/features/places.feature: Each separate staircase is a place
- + tests/features/places.feature: A door the player can never reach isn't a place
- + tests/features/places.feature: Indoors, the exit, the stairs and the lift are places
- + tests/features/places.feature: The places are heard with the start menu open
- + tests/features/places.feature: Outside the overworld the keys say it isn't the moment
- + tests/features/places.feature: The keys say the memory can't be read
- + tests/features/places.feature: The keys say nothing with a ROM version that isn't supported
- + tests/features/places.feature: Beyond Jubilife City the names are generic
- + tests/features/places.feature: The assistant's house has the name on its mailbox
- + tests/features/places.feature: A forest beyond Jubilife City has its name
- + tests/features/places.feature: A room on the same floor is a place, and so is the way back
- + tests/features/places.feature: Inside caves and forests, the ways out and on are places
- + tests/features/places.feature: The gate to Route 218 says where it leads

## Plans

[core](../plans/core/st-19-places.md), [tool](../plans/tool/st-19-places.md).

## Out of scope

- The reviewed names of the rest of Sinnoh, the ways out on foot to a route
  and being guided along the path: [proposals](../proposals/index.md).
- People, objects and signs: later stories.
- Saying the places without a key, for example on entering a town.
- Configuring the keys: a later story, as in ST-08.

## Retro

- Corrections: the product owner recommended plain "Casa" for every anonymous
  house; the user wants them numbered. The product owner recommended "Ahora
  no" in conversations and in the start menu; the user wants the places there
  too.
- Repeated questions: none.
- Escaped: the order by distance, going round and the split of the names were
  the product owner's recommendations, asked in a round the user answered only
  about K; the user accepted them in the final summary.
- Gates: `scripts/sanchin check`.
- Second refinement, 2026-12-08: the product owner recommended "Puerta" for the
  rooms, plain "Salida" for the way back and numbered exits in caves; the user
  wants names and destinations as far as Jubilife City. Naming Oreburgh Gate from
  both ends is the product owner's: one cave with two names would confuse.
- Third refinement, 2026-12-08: the product owner recommended "Salida 1" and
  "Salida 2" for the Pokétch Company; the user wants one "Salida" when the exits lead
  to the same spot, and numbers only when they don't. "The same side of the
  building" is the product owner's wording of that, checked against every exit of the game.
- Friction: the vision limited navigation aids to what is on screen; the user
  widened it to the places of the current map.

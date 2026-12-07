---
id: ST-19
state: pending
holder: po-st-19
scenarios: tests/features/places.feature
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
   "Tienda Pokémon", "Tu casa", and "Casa de" with the name the player gave
   their rival, which is on its mailbox. Any other house is "Casa".
8. Places of one map with the same name are numbered: "Casa 1", "Casa 2". Each
   keeps its number wherever the player is. A name that isn't repeated has no
   number.
9. Doors of one map that lead to the same place, or that are on the same spot,
   are one place, heard with the steps to the nearest of them. A door the
   player can never reach isn't a place.
10. Inside any house or building of the game, also beyond Jubilife City, the
    places are "Salida", "Escaleras de subida", "Escaleras de bajada" and
    "Ascensor" ("Exit", "Stairs up", "Stairs down", "Lift").
11. The keys do the same during a conversation and with the start menu open. In
    a battle, or on any screen other than the overworld, they say "Ahora no"
    ("Not now") and keep the selected place.
12. If the game's memory can't be read, the keys say so, as C does. With a ROM
    version that isn't supported, they say nothing.
13. (no scenario: checked by ear, the signs' wording is the game's text) From
    Twinleaf Town to Jubilife City, routes and interiors included, every place
    has its reviewed name. A building or an area with a sign or a name of its
    own, such as Rowan's laboratory, the TV station or Lake Verity, is heard
    with the name the player's game gives it.
14. Beyond Jubilife City, Pokémon Centers and Poké Marts have their names too;
    seen from outside, the others are "Edificio" or "Cueva" ("Building", "Cave"), numbered as in
    criterion 8.
15. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
    the player's Spanish Platinum, the keys work alone in the game's window,
    with no letter heard from NVDA. With Shift, Ctrl or Alt, or in another
    program, they do nothing of this. From the save state in BizHawk's slot 3,
    the player finds the exit of their house with them, and then their rival's
    door.

## Scenario delta

- + tests/features/places.feature: A place is heard with the steps to its door
- + tests/features/places.feature: A place interrupts what is being spoken
- + tests/features/places.feature: Holding L moves one place
- + tests/features/places.feature: A map with no places
- + tests/features/places.feature: With no place selected, any key says the nearest one
- + tests/features/places.feature: L goes further away, J comes back, and both go round
- + tests/features/places.feature: The order follows the player
- + tests/features/places.feature: Walking next to another place keeps the selected one
- + tests/features/places.feature: K says the selected place from where the player is now
- + tests/features/places.feature: Changing map leaves no place selected
- + tests/features/places.feature: T says what is on screen, not the place
- + tests/features/places.feature: T says nothing of a place with nothing on screen
- + tests/features/places.feature: The buildings of Twinleaf Town have their names
- + tests/features/places.feature: A house keeps its number wherever the player is
- + tests/features/places.feature: A name that isn't repeated has no number
- + tests/features/places.feature: Two doors to the same place are one place
- + tests/features/places.feature: A door the player can never reach isn't a place
- + tests/features/places.feature: Indoors, the exit, the stairs and the lift are places
- + tests/features/places.feature: The places are heard with the start menu open
- + tests/features/places.feature: Outside the overworld the keys say it isn't the moment
- + tests/features/places.feature: The keys say the memory can't be read
- + tests/features/places.feature: The keys say nothing with a ROM version that isn't supported
- + tests/features/places.feature: Beyond Jubilife City the names are generic

## Plans

Drafts, from the planning that found the doubts below:
[core](../plans/core/st-19-places.md), [tool](../plans/tool/st-19-places.md).

## Doubts

Found by the tech lead on 2026-12-08, listing every door of the game.

[DOUBT: criterion 10 has no name for a door to another room on the same floor.
Between Twinleaf Town and Jubilife City: the gallery and the two ranking rooms of
the TV station, and the Union Room upstairs in every Pokémon Center. Beyond:
gyms, the Galactic base, the Old Chateau. What is heard, and what for the way
back?]

[DOUBT: criterion 10 covers houses and buildings, not caves. What is heard inside
a cave or at Lake Verity, for the way out and for the way to another cave room?]

[DOUBT: beyond Jubilife City criterion 14 would call "Cueva" what the game treats
as a cave but is a forest, a lake or a meadow: Eterna Forest, Lake Valor, Lake
Acuity, Floaroma Meadow, Sendoff Spring, Fullmoon Island's forest. What are they
called?]

[DOUBT: criteria 7 and 13 disagree on the assistant's house in Sandgem Town. Its
mailbox says "Casa de" and their name, Maya or León; criterion 7 makes it "Casa".]

[DOUBT: the gate between Jubilife City and Route 218 has no name of its own. What
is it called from each side?]

[DOUBT: the school's sign says "Dojo PKMN" and a voice would spell "PKMN". Is it
heard as "Dojo Pokémon"?]

[DOUBT: criterion 15 starts in the player's house, but since 2026-12-08 the save
state in slot 3 starts outside, in Twinleaf Town. Enter the house first, or
another save state?]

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
- Friction: the vision limited navigation aids to what is on screen; the user
  widened it to the places of the current map.

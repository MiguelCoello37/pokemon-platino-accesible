---
id: ST-35
state: implemented
date: 2026-12-09
scenarios: tests/features/people.feature, tests/features/categories.feature
plan: docs/plans/core/st-35-people.md
---
# ST-35 — Find the people of the map with J and L

[Docs](../index.md) · [Stories](index.md)

**Plan:** [core](../plans/core/st-35-people.md)

As a player, I want J and L to go through the people of the map too, so that I
find who to talk to, and which way they look, without walking blind to find out
whether there is anyone.

Depends on ST-19, ST-25 and ST-26.

A [person](../glossary/person.md) is anyone the game shows standing or walking
on the map, and any Pokémon it shows walking on it out of a battle. The vision
allows pointing at the people of the whole map, also out of the screen
(principle 2).

## Gherkin

- [tests/features/people.feature](../../tests/features/people.feature)
- [tests/features/categories.feature](../../tests/features/categories.feature)

## Acceptance criteria

1. The categories are, in this order, "Todos", "Conexiones", "Lugares" and
   "Personas" ("All", "Connections", "Places", "People"), and Shift+J and Shift+L
   go round them as ST-26 says. "Todos" has the people too, in one list with the
   places and the connections, ordered by distance.
2. "Personas" has every person the game has put on the map the player is on,
   also out of the screen. One the game hasn't put there yet, or that it doesn't
   show, isn't heard. The category keys say how many there are: "Personas, 3".
   With none, "Personas, 0", and J, K and L say "No hay personas" ("No people").
3. A person is heard with their name, the steps to the tile they stand on,
   sideways first, and the way they are looking: "Chica, 3 a la izquierda, 2
   arriba, mirando a la derecha" ("Girl, 3 left, 2 up, looking right"). Next to
   them it is "Chica, 1 arriba, mirando abajo". The way is "mirando arriba",
   "mirando abajo", "mirando a la izquierda" or "mirando a la derecha". The steps
   are in a straight line, as for a place.
4. J, K and L select people as ST-19 says of places: with nothing selected, the
   nearest; L the next one further away and J the one before, by their distance
   at the moment of the press, going round. A selected person stays selected
   while they or the player walk, and K says them again from where both are now.
   Nothing is left selected when the map changes, or when the selected person
   leaves the map or the game stops showing them.
5. From Twinleaf Town to Jubilife City, routes and interiors included, a person
   is heard by their looks, with a name the project reviews: "Chica",
   "Científico", "Montañero" ("Girl", "Scientist", "Hiker"). Beyond Jubilife City
   they are "Persona" ("Person").
6. Anywhere in the game, the known characters are heard by their name: the rival
   with the name the player gave them, "Mamá" ("Mom"), "Profesor Serbal"
   ("Professor Rowan") and the assistant, "Maya" or "León" (Dawn or Lucas).
7. A Pokémon is heard with the name of its species in the ROM's language:
   "Psyduck, 4 arriba, mirando abajo".
8. People of one map with the same name are numbered: "Chica 1", "Chica 2", from
   left to right and, in the same column, from top to bottom, by where the game
   puts them when the player enters the map. Each keeps its number wherever the
   player is and wherever they walk. A name that isn't repeated has no number.
9. Everything ST-26 says of J, K, L and the category keys holds with people: each
   press interrupts what is being spoken, holding a key counts as one press, T
   never says a person, the keys work during a conversation and with the start
   menu open, and elsewhere say "Ahora no" ("Not now") and keep what is selected.
10. (no scenario: checked by ear, the looks are reviewed against the game's
    sprites) From Twinleaf Town to Jubilife City, every person has their reviewed
    name.
11. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
    player's Spanish Platinum, from the save state in BizHawk's slot 3, Shift+J
    says "Personas" with how many there are, L finds someone in Twinleaf Town, and
    the player walks there, faces them and talks with A.

**Supersedes:** criterion 1 of [ST-26](st-26-categories.md), on the three categories

**Supersedes:** criterion 4 of [ST-26](st-26-categories.md), on what "Todos" has

## Scenario delta

- + tests/features/people.feature: A person is heard with the steps to them and the way they look
- + tests/features/people.feature: People come right after the places, and everything counts them
- + tests/features/people.feature: Everything has the people among the places and the connections
- + tests/features/people.feature: A map with no people
- + tests/features/people.feature: L goes further away, J comes back, and both go round
- + tests/features/people.feature: A person who walks stays selected
- + tests/features/people.feature: A selected person who leaves the map leaves none selected
- + tests/features/people.feature: A selected person the game stops showing and shows again isn't the selected
- + tests/features/people.feature: A person the game doesn't show isn't heard
- + tests/features/people.feature: People out of the screen are heard
- + tests/features/people.feature: People with the same looks are numbered and keep their number
- + tests/features/people.feature: A numbered person who walks keeps their number
- + tests/features/people.feature: The known characters are heard by their name
- + tests/features/people.feature: Beyond Jubilife City a person is heard as a person
- + tests/features/people.feature: A Pokémon is heard by its species
- + tests/features/people.feature: Outside the overworld the people aren't heard
- ~ tests/features/categories.feature: Shift+L and Shift+J go through the categories and go round
- ~ tests/features/categories.feature: J, K and L stay in the category
- ~ tests/features/categories.feature: Indoors, the places have the exit and the stairs
- ~ tests/features/categories.feature: A map with connections and no places
- ~ tests/features/categories.feature: Changing category starts again from the nearest
- ~ tests/features/categories.feature: A category interrupts what is being spoken
- ~ tests/features/categories.feature: The categories are heard with the start menu open, and T doesn't say them
- ~ tests/features/categories.feature: The category keys say the memory can't be read

Categories will keep being added, so no scenario counts on how many there are
or on which is the last one: a scenario that needs a category chooses it, and
one about the order checks only its neighbours. The changed scenarios reach
a category by choosing it, or by going forward from "Todos" to one before
"Personas"; going round is checked by going one back and one forward from
"Todos", both ways.

## Out of scope

- Reviewed looks beyond Jubilife City: [proposals](../proposals/index.md).
- Whether a trainer has already battled the player.
- Objects, signs, obstacles and things to examine: [proposals](../proposals/index.md).
- Being guided along the path to a person, or told when they move.

## Retro

- Corrections: the product owner recommended saying only the name and the
  steps; the user wants the way the person is looking, said as "mirando".
- Repeated questions: none.
- Escaped: who counts, how a walking person is kept, the numbering and the
  empty category were the product owner's, accepted by the user in the summary.
  The order of the numbers, as ST-25's accesses, was set while writing the
  scenarios, after the summary.
  Refined again while writing ST-36 (objects): the user doesn't want scenarios
  that count on a fixed number of categories, because more will be added. The
  people scenarios reached "Personas" with Shift+J, and seven of ST-26's reached
  "Lugares" the same way, though only one was in the delta.
- Gates: `scripts/sanchin check`.
- Friction: none; the proposal left by ST-26 gave the names and the category.

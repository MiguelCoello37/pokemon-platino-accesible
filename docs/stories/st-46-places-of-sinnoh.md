---
id: ST-46
state: implemented
date: 2026-12-11
scenarios: tests/features/places.feature
plan: docs/plans/core/st-46-places-of-sinnoh.md
---
# ST-46 — Hear the places of the whole game by their names

[Docs](../index.md) · [Stories](index.md)

As a player, I want the places of all Sinnoh to have their names, as they do up
to Jubilife City, so that I know what I am walking to for the rest of the game.

Depends on ST-19.

## Gherkin

- [tests/features/places.feature](../../tests/features/places.feature)

## Acceptance criteria

1. Everywhere in the game, a building or an area with a sign or a name of its
   own is heard with the name the player's game gives it, seen from outside:
   "Gimnasio Pokémon", "Museo Minero", "Mina Pirita" ("Pokémon Gym", "Oreburgh
   Mining Museum", "Oreburgh Mine").
2. A house with no name of its own is "Casa", numbered as ST-19 says. Only a
   building or a cave the game gives no name at all stays "Edificio" or
   "Cueva".
3. Everywhere in the game, a door to a room on the same floor has the room's
   name, and the way back from it says where it leads. A room the game gives no
   name stays "Puerta".
4. Every gate of the game says where it leads, from both sides: "Caseta a la
   ruta 208" from the city and "Caseta a Ciudad Corazón" from the route ("Gate
   to Route 208", "Gate to Hearthome City"). Inside, its exits are "Salida a la
   ruta 208" and "Salida a Ciudad Corazón".
5. In every cave or area of the game whose ways outside come out at different
   places, each says where it leads: "Salida a la ruta 207", "Salida a la ruta
   208". The stairs and passages inside stay as in ST-19.
6. (no scenario: the names are reviewed against the game's data, as the player
   can't walk all of Sinnoh before the story closes) Every place of the game
   has its reviewed name. One heard wrong later is a bug.
7. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
   the player's Spanish Platinum, in Oreburgh City, L finds the gym, the museum
   and the houses with these names, and the player walks into the gym.

**Supersedes:** criterion 14 of [ST-19](st-19-places.md)

**Supersedes:** criterion 16 of [ST-19](st-19-places.md), on the doors beyond Jubilife City

**Supersedes:** criterion 17 of [ST-19](st-19-places.md), on which exits say where they lead

## Scenario delta

- − tests/features/places.feature: Beyond Jubilife City the names are generic
- ~ tests/features/places.feature: Separate ways are numbered, and exits that come out together are one
- ~ tests/features/places.feature: Inside caves and forests, the ways out and on are places
- + tests/features/places.feature: Beyond Jubilife City a place has the name the game gives it
- + tests/features/places.feature: Gates all over the game say where they lead
- + tests/features/places.feature: Ways out that come out at different places say where they lead

## Plans

[core](../plans/core/st-46-places-of-sinnoh.md).

## Out of scope

- The connections between the areas of the Great Marsh: [proposals](../proposals/index.md).
- The people: [ST-47](st-47-people-of-sinnoh.md).

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: houses, unnamed buildings and rooms follow the rules the user had
  already given for ST-19; the product owner applied them without asking again.
- Gates: `scripts/sanchin check`.
- Friction: closing by ear is impossible for a whole-game list; the user accepts
  a review against the game's data.

---
id: ST-82
state: implemented
date: 2026-12-26
scenarios: tests/features/things-to-interact-with.feature, tests/features/furnishings.feature
plan: docs/plans/core/st-82-things-to-examine.md
---
# ST-82 — Find everything else the player examines with A with J and L, and go to it with G and Shift+G

[Docs](../index.md) · [Stories](index.md)

**Plan:** [core](../plans/core/st-82-things-to-examine.md)

As a player, I want J and L to find the things of the map that are examined
with A and aren't heard yet, such as the cave painting of Celestic Town, and G
and Shift+G to take me in front of them, so that I can examine them and go on
with the story without searching the walls pressing A.

The user missed the painting on 2026-12-26 and chose to cover everything of the
kind, not only it. Depends on ST-26, ST-40, ST-43, ST-61 and ST-63. It is built
before [ST-38](st-38-signs.md), which adds the signs to the same category, and
[ST-39](st-39-berry-patches.md).

The vision allows pointing at the visible objects of the whole map, also out of
the screen, but not at what the screen never shows (principle 2). What a thing
says or stands for is heard by examining it, as a sighted player does
(principle 1).

## Gherkin

- [tests/features/things-to-interact-with.feature](../../tests/features/things-to-interact-with.feature)
- [tests/features/furnishings.feature](../../tests/features/furnishings.feature)

## Acceptance criteria

1. The category "Aparatos y muebles" is called "Para interactuar" ("To interact
   with") from now on. It stays right after "Obstáculos", and Shift+J and
   Shift+L go round the categories as ST-26 says. It has the furnishings of
   ST-40, heard as they were, and the things of criterion 3. "Todos" has those
   things too, in one list with everything else, ordered by distance.
2. "Para interactuar" has every one of its things the game shows on the map the
   player is on, also out of the screen. The category keys say how many there
   are: "Para interactuar, 3". With none, "Para interactuar, 0", and J, K and L
   say "No hay nada para interactuar" ("Nothing to interact with").
3. Each thing of the table "The names" is heard by its name there, with the
   steps to its tile, sideways first, in a straight line, as for a place:
   "Pintura rupestre, 2 arriba". The name says only what the thing is: neither
   what it stands for, such as which Pokémon a statue is of, nor what it says.
4. Things of one map with the same name are numbered as ST-40 numbers
   furnishings: "Estatua 1", "Estatua 2", from left to right and, in the same
   column, from top to bottom, set when the player enters the map and kept while
   they are on it. A name that isn't repeated has no number.
5. A thing several tiles wide is one thing, heard at its nearest tile. Two
   things side by side, such as two slot machines, are two.
6. What the game doesn't show isn't heard: a hidden item, or a thing the game has
   not put on the map yet or has taken away, such as a door of the Galactic HQ
   once it is opened. If it was selected, nothing is left selected.
7. The three buildings with a locked door of [ST-61](st-61-locked-doors.md) are
   places only: their doors aren't heard in "Para interactuar" too.
8. J, K and L select these things as ST-19 says of places, and everything ST-26
   says of the keys holds with them: each press interrupts what is being spoken,
   holding a key counts as one press, T never says one, the keys work during a
   conversation and with the start menu open, and elsewhere say "Ahora no" ("Not
   now") and keep what is selected.
9. G says the way to the selected thing as ST-40 says of a furnishing: it ends
   next to it, on a tile from which the game lets the player examine it with A,
   and its last step is the press towards it, which leaves the player facing it.
   For a thing several tiles wide, every tile of it counts. When none of those
   tiles can be reached, G says "No hay camino" ("No way there").
10. Shift+G walks to the selected thing as ST-63 says: it says "Caminando hasta
    Pintura rupestre" ("Walking to Cave painting") with the name J and L say,
    numbered when it is, ends where the way of G ends, facing it, says "Has
    llegado", and never presses A.
11. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
    the player's Spanish Platinum, in the cave of Celestic Town (Pueblo
    Caelestis; the user's save state in slot 1 on 2026-12-26), the player chooses
    "Para interactuar", L finds "Pintura rupestre", Shift+G walks the player in
    front of it, and A examines it.

## The names

| Heard | In English | What it is |
|---|---|---|
| Pintura rupestre | Cave painting | The paintings of Celestic Town's cave and of Mt. Coronet. |
| Restos de pintura | Painting remains | The shards of Mt. Coronet's painting. |
| Grabado | Etching | The two etchings on the wall in Celestic Town. |
| Pergamino | Scroll | The one in Celestic Town's north house. |
| Inscripción | Inscription | Those of the Solaceon Ruins and Turnback Cave. |
| Pilar | Pillar | The pillars of Turnback Cave. |
| Losa | Stone tablet | The one on Route 224. |
| Estatua | Statue | Those of the gyms, Eterna City, the Old Chateau, the Pokémon Mansion's office, the Iron, Iceberg and Rock Peak Ruins, Snowpoint Temple, the Pokémon League and the Battle Frontier. |
| Talla | Carving | The one in Pastoria City's shop. |
| Torre de piedra | Stone tower | The Hallowed Tower of Route 209. |
| Meteorito | Meteorite | The four of Veilstone City. |
| Máquina | Machine | Those of the Galactic HQ's laboratory and control room, the Global Terminal, Jubilife TV's ranking rooms and the Battle Tower. |
| Botón | Button | The one of the Galactic HQ's control room. |
| Tragaperras | Slot machine | Those of the Game Corner. |
| Máquina expendedora | Vending machine | Those of the Veilstone store. |
| Prismáticos | Binoculars | Those of Pastoria City's observatory and Sunyshore City's lighthouse. |
| Consola | Games console | The Wii of the player's and the rival's bedrooms. |
| Hueco para aparato | Appliance spot | The five of Rotom's room. |
| Libro | Book | Books, notebooks, diaries, manuals and catalogues, on a table or a shelf: the third floor of Canalave Library, the houses, the Cycle Shop, the Trainers' School, the Old Chateau, the Pokémon Mansion, Rotom's room and the Galactic HQ. |
| Papeles | Papers | The report on the Galactic HQ's fourth floor and the order forms of the Villa. |
| Marco | Frame | The frames of Jubilife TV's gallery and the Contest Hall. |
| Panel | Panel | The records of the Contest Hall and of the Battle Frontier's facilities, how coal is made in the Mining Museum, the shard price lists and the directories of the Veilstone store. |
| Pizarra | Blackboard | The one of the Trainers' School. |
| Maqueta | Scale model | The one of the Battle Frontier. |
| Cama | Bed | The ones the game lets the player examine: the Galactic HQ, the Pokémon Mansion and the house of Route 216. |
| Encimera | Kitchen counter | The one of the player's house. |
| Portal | Portal | Those of the Distortion World and Turnback Cave. |
| Grieta | Rift | Those of Spear Pillar. |
| Puerta | Door | The locked doors inside the Galactic HQ and its warehouse. |
| Parada de tranvía | Tram stop | The six of the Great Marsh. |
| Roca con musgo | Mossy rock | The one of Eterna Forest. |
| Roca con hielo | Icy rock | The one of Route 217. |
| Respiradero | Air vent | The vents of the Underground, in towns and routes. |
| Maletín | Briefcase | The one of Route 201. |

The shelves of Canalave Library that ST-40 left out are "Estantería", like the
others.

**Supersedes:** criterion 1 of [ST-40](st-40-furnishings.md), on the category's name

**Supersedes:** criterion 2 of [ST-40](st-40-furnishings.md), on the category's name and what is heard with nothing in it

**Supersedes:** criterion 6 of [ST-40](st-40-furnishings.md), on the category's name

## Scenario delta

- + tests/features/things-to-interact-with.feature: A thing to interact with is heard by what it is and the steps to it
- + tests/features/things-to-interact-with.feature: The furnishings and the other things are counted in one category
- + tests/features/things-to-interact-with.feature: Everything has the things to interact with among the rest
- + tests/features/things-to-interact-with.feature: Nothing to interact with
- + tests/features/things-to-interact-with.feature: Things out of the screen are heard
- + tests/features/things-to-interact-with.feature: Things with the same name are numbered
- + tests/features/things-to-interact-with.feature: A wide thing is one, heard at its nearest tile
- + tests/features/things-to-interact-with.feature: Two things side by side are two
- + tests/features/things-to-interact-with.feature: A hidden item isn't given away
- + tests/features/things-to-interact-with.feature: A door that is opened is no longer heard
- + tests/features/things-to-interact-with.feature: A building with a locked door is only a place
- + tests/features/things-to-interact-with.feature: Outside the overworld the things aren't heard
- + tests/features/things-to-interact-with.feature: The way to a wide thing ends in front of its nearest tile, facing it
- + tests/features/things-to-interact-with.feature: The way goes to the side the thing is examined from
- + tests/features/things-to-interact-with.feature: With the front of a thing closed, G says there is no way
- + tests/features/things-to-interact-with.feature: Shift+G walks in front of a thing, without pressing A
- ~ tests/features/furnishings.feature: Appliances and furniture come right after the obstacles, and everything counts them
- ~ tests/features/furnishings.feature: A map with no furnishings
- ~ tests/features/furnishings.feature: A wide bookshelf is one furnishing
- ~ tests/features/furnishings.feature: A trash can doesn't say what it hides
- ~ tests/features/furnishings.feature: A poster is a furnishing, a sign isn't

The changes are the category's name, also in the feature's background and
description, and the words heard with nothing in it. No scenario counts on how
many categories there are or on which is the last one.

## Out of scope

- Signs and mailboxes, which join this category with [ST-38](st-38-signs.md);
  the berry patches, which have their own with [ST-39](st-39-berry-patches.md).
- Examining the thing on arrival: the player presses A.
- What is heard after pressing A on a machine, a frame or a tram stop.
- What the game shows but never answers to A, such as bollards, the snowballs of
  Snowpoint Gym and the doors of the Elite Four's rooms; and lifts, which work on
  their own when the player walks in.
- Honey trees and the furniture the player buys for the Villa, which are also
  examined with A: a story of their own (user, 2026-12-26, planning).
- Rotom's appliances once it is in them: they are heard as Rotom already.

## Retro

- Corrections: the product owner recommended two categories, then keeping the
  name "Aparatos y muebles", then splitting the story in three; the user chose
  one category called "Para interactuar", with the signs too, and one story. The
  product owner gave the Survival Area's door as an example of a new thing; ST-61
  already had it as a place.
- Repeated questions: whether the berries join the category, asked again because
  the user's answer could be read both ways: they keep their own.
- Escaped: the names were the product owner's, accepted by the user in the
  summary.
- Gates: `scripts/sanchin check`.
- Friction: the story is large for the project's increment, by the user's choice;
  the tech-lead checks with the code in view whether it fits and, if it doesn't,
  sends it back to be split.

---
id: ST-40
state: implemented
date: 2026-12-20
scenarios: tests/features/furnishings.feature
plan: docs/plans/core/st-40-furnishings.md
---
# ST-40 — Find the PC, the TV and the furniture of the map with J and L, and go to them with G and Shift+G

[Docs](../index.md) · [Stories](index.md)

**Plan:** [core](../plans/core/st-40-furnishings.md)

As a player, I want J and L to go through the PCs, TVs, bookshelves,
trash cans, fridges, sinks, posters and maps on the walls of the map, so that I find the PC of a Pokémon Center, and what there
is to examine in a house, without walking along every wall pressing A; and I
want G to say the way to the one selected and Shift+G to walk me there, so that
I end up in front of it, ready to examine it.

Depends on ST-19, ST-26, ST-37, ST-43 and ST-63.

A [furnishing](../glossary/furnishing.md) is a PC, a TV, a bookshelf,
a trash can, a fridge, a sink, a poster or a map on a wall that the game shows
on the map, and the player examines with A.
The vision allows pointing at the visible objects of the whole map, also out of
the screen (principle 2), but not what a sighted player doesn't see, such as
which trash can hides an item (principle 1).

## Gherkin

- [tests/features/furnishings.feature](../../tests/features/furnishings.feature)

## Acceptance criteria

1. "Aparatos y muebles" ("Appliances and furniture") is the category right after
   "Obstáculos", and Shift+J and Shift+L go round the categories as ST-26 says.
   "Todos" has the furnishings too, in one list with everything else, ordered by
   distance.
2. "Aparatos y muebles" has every furnishing the game shows on the map the
   player is on, also out of the screen. The category keys say how many there
   are: "Aparatos y muebles, 3". With none, "Aparatos y muebles, 0", and J, K
   and L say "No hay aparatos ni muebles" ("No appliances or furniture").
3. A furnishing is heard by what it is, "PC", "Televisión",
   "Estantería", "Papelera", "Nevera", "Fregadero", "Póster" or "Mapa" ("PC",
   "TV", "Bookshelf", "Trash can", "Fridge", "Sink", "Poster", "Map"), with the steps
   to its tile, sideways first, in a straight line, as for a place: "PC, 2 a la
   derecha, 1 arriba". A display cabinet is a "Estantería" too.
4. Whether a trash can, or anything else, hides an item isn't said, nor is it
   heard in "Objetos".
5. Furnishings of one map with the same name are numbered: "Estantería 1",
   "Estantería 2", from left to right and, in the same column, from top to
   bottom. The numbers are set when the player enters the map and stay while
   they are on it. A name that isn't repeated has no number. A bookshelf that
   spans several tiles is one furnishing, heard at its nearest tile.
6. A poster or a map on a wall is a furnishing: it is heard in "Aparatos y
   muebles". A sign isn't a furnishing; that a poster isn't a sign either is
   [ST-38](st-38-signs.md)'s.
7. J, K and L select furnishings as ST-19 says of places, and everything ST-26
   says of the keys holds with them: each press interrupts what is being spoken,
   holding a key counts as one press, T never says a furnishing, the keys work
   during a conversation and with the start menu open, and elsewhere say "Ahora
   no" ("Not now") and keep what is selected.
8. G says the way to the selected furnishing as ST-43 says of places. The way
   ends next to the furnishing, on a tile from which the game lets the player
   examine it with A, and its last step is the press towards it, which leaves
   the player facing it: a PC 3 tiles up, examined from below, with nothing in
   between, is "3 arriba". Of the tiles it can be examined from, the way goes to
   the one with the shortest way, chosen as ST-43 chooses among ways; for a
   bookshelf that spans several tiles, every tile of it counts. When none of
   those tiles can be reached, G says "No hay camino" ("No way there").
9. Shift+G walks to the selected furnishing as ST-63 says: it says "Caminando
   hasta PC" ("Walking to PC") with the name J and L say, numbered when it is,
   ends where the way of G ends, facing the furnishing, says "Has llegado", and
   never presses A.
10. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
    player's Spanish Platinum, in the Pokémon Center of Solaceon Town (Pueblo
    Sosiego; the user's save state in slot 2 on 2026-12-19), the player chooses "Aparatos y muebles", L finds the PC, Shift+G walks the player in
    front of it, and A turns it on.

**Supersedes:** criterion 1 of [ST-37](st-37-obstacles.md), on "Obstáculos"
being the last category and on what "Todos" has

## Scenario delta

- + tests/features/furnishings.feature: A furnishing is heard by what it is and the steps to it
- + tests/features/furnishings.feature: Appliances and furniture come right after the obstacles, and everything counts them
- + tests/features/furnishings.feature: Everything has the furnishings among the rest
- + tests/features/furnishings.feature: A map with no furnishings
- + tests/features/furnishings.feature: Furnishings out of the screen are heard
- + tests/features/furnishings.feature: Furnishings with the same name are numbered
- + tests/features/furnishings.feature: A wide bookshelf is one furnishing
- + tests/features/furnishings.feature: A trash can doesn't say what it hides
- + tests/features/furnishings.feature: A poster is a furnishing, a sign isn't
- + tests/features/furnishings.feature: Outside the overworld the furnishings aren't heard
- + tests/features/furnishings.feature: The way to a furnishing ends in front of it, facing it
- + tests/features/furnishings.feature: The way goes to the side the furnishing is examined from
- + tests/features/furnishings.feature: A furnishing examined from any side is reached by the nearest
- + tests/features/furnishings.feature: The way to a wide bookshelf ends in front of its nearest tile
- + tests/features/furnishings.feature: With the front of a furnishing closed, G says there is no way
- + tests/features/furnishings.feature: Shift+G walks in front of a furnishing, without pressing A

No scenario counts on how many categories there are or on which is the last
one: more will be added.

## Out of scope

- Any hint of which trash can hides an item.
- Examining the furnishing on arrival: the player presses A.

## Retro

- Corrections: the product owner recommended the name "Examinar", then
  "Muebles"; the user chose "Aparatos y muebles". The product owner left
  fridges, sinks, posters and maps on walls for a proposal; the user wants them
  in this story.
- Repeated questions: none.
- Escaped: a display cabinet counting as a bookshelf and a wide bookshelf
  being one furnishing were the product owner's, accepted by the user in the summary.
- Gates: `scripts/sanchin check`.
- Friction: none; written with ST-37, ST-38 and ST-39 in one grill.
- Revisited (2026-12-19): the user asked for G and Shift+G to reach
  furnishings too. The product owner recommended ending in front of the side
  the game lets the player examine from, and not pressing A; the user agreed,
  and asked to keep J, K, L and the categories as they were. Signs (ST-38) and
  berry patches (ST-39) get the same rule next.
- Revisited in planning (2026-12-20): no radio is examined anywhere in
  Platinum, so the tech-lead took "Radio" out of criterion 3, its scenario row
  and the glossary, with the user's approval and without the product owner.
- Revisited again (2026-12-20): the user wants ST-40 built before ST-38 and
  ST-39, and chose the order Obstáculos, Aparatos y muebles, Carteles, Bayas, so
  that no later story has to undo an earlier one's scenarios. Its scenarios no
  longer name "Bayas" or "Carteles"; the tech lead adjusts the plan.

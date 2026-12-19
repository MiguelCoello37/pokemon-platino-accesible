---
id: ST-40
state: ready
holder: product-owner
scenarios: tests/features/furnishings.feature
---
# ST-40 — Find the PC, the TV and the furniture of the map with J and L

[Docs](../index.md) · [Stories](index.md)

As a player, I want J and L to go through the PCs, TVs, radios, bookshelves,
trash cans, fridges, sinks, posters and maps on the walls of the map, so that I find the PC of a Pokémon Center, and what there
is to examine in a house, without walking along every wall pressing A.

Depends on ST-19, ST-26 and ST-39.

A [furnishing](../glossary/furnishing.md) is a PC, a TV, a radio, a bookshelf,
a trash can, a fridge, a sink, a poster or a map on a wall that the game shows
on the map, and the player examines with A.
The vision allows pointing at the visible objects of the whole map, also out of
the screen (principle 2), but not what a sighted player doesn't see, such as
which trash can hides an item (principle 1).

## Gherkin

- [tests/features/furnishings.feature](../../tests/features/furnishings.feature)

## Acceptance criteria

1. "Aparatos y muebles" ("Appliances and furniture") is the category right after
   "Bayas", and Shift+J and Shift+L go round the categories as ST-26 says.
   "Todos" has the furnishings too, in one list with everything else, ordered by
   distance.
2. "Aparatos y muebles" has every furnishing the game shows on the map the
   player is on, also out of the screen. The category keys say how many there
   are: "Aparatos y muebles, 3". With none, "Aparatos y muebles, 0", and J, K
   and L say "No hay aparatos ni muebles" ("No appliances or furniture").
3. A furnishing is heard by what it is, "PC", "Televisión", "Radio",
   "Estantería", "Papelera", "Nevera", "Fregadero", "Póster" or "Mapa" ("PC",
   "TV", "Radio", "Bookshelf", "Trash can", "Fridge", "Sink", "Poster", "Map"), with the steps
   to its tile, sideways first, in a straight line, as for a place: "PC, 2 a la
   derecha, 1 arriba". A display cabinet is a "Estantería" too.
4. Whether a trash can, or anything else, hides an item isn't said, nor is it
   heard in "Objetos".
5. Furnishings of one map with the same name are numbered: "Estantería 1",
   "Estantería 2", from left to right and, in the same column, from top to
   bottom. The numbers are set when the player enters the map and stay while
   they are on it. A name that isn't repeated has no number. A bookshelf that
   spans several tiles is one furnishing, heard at its nearest tile.
6. A poster or a map on a wall is a furnishing, not a sign: it is heard in
   "Aparatos y muebles" and not in "Carteles".
7. J, K and L select furnishings as ST-19 says of places, and everything ST-26
   says of the keys holds with them: each press interrupts what is being spoken,
   holding a key counts as one press, T never says a furnishing, the keys work
   during a conversation and with the start menu open, and elsewhere say "Ahora
   no" ("Not now") and keep what is selected.
8. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, in the Pokémon Center of Jubilife City, the player
   chooses "Aparatos y muebles", L finds the PC, and the player walks to it and
   turns it on with A.

**Supersedes:** criterion 1 of [ST-39](st-39-berry-patches.md), on "Bayas"
being the last category and on what "Todos" has

## Scenario delta

- + tests/features/furnishings.feature: A furnishing is heard by what it is and the steps to it
- + tests/features/furnishings.feature: Appliances and furniture come right after the berries, and everything counts them
- + tests/features/furnishings.feature: Everything has the furnishings among the rest
- + tests/features/furnishings.feature: A map with no furnishings
- + tests/features/furnishings.feature: Furnishings out of the screen are heard
- + tests/features/furnishings.feature: Furnishings with the same name are numbered
- + tests/features/furnishings.feature: A wide bookshelf is one furnishing
- + tests/features/furnishings.feature: A trash can doesn't say what it hides
- + tests/features/furnishings.feature: A poster is a furnishing, not a sign
- + tests/features/furnishings.feature: Outside the overworld the furnishings aren't heard

No scenario counts on how many categories there are or on which is the last
one: more will be added.

## Out of scope

- Any hint of which trash can hides an item.
- Being guided along the path to a furnishing.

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

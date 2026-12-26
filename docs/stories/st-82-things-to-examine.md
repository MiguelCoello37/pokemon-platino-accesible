---
id: ST-82
state: pending
holder: product-owner
---
# ST-82 — Find everything else the player examines with A with J and L, and go to it with G and Shift+G

[Docs](../index.md) · [Stories](index.md)

As a player, I want J and L to find the things of the map that are examined
with A and aren't heard yet, such as the cave painting of Celestic Town, and G
and Shift+G to take me in front of them, so that I can examine them and go on
with the story without searching the walls pressing A.

The user missed the painting on 2026-12-26 and chose to cover everything of the
kind, not only it. Depends on ST-40.

## Acceptance criteria

1. J and L find each of these things that the game shows on the map, by its
   name and with the steps to it. [DOUBT: the name of each kind; "Pintura
   rupestre" for the painting?]
2. They are in a category, and in "Todos". [DOUBT: which one? "Aparatos y
   muebles" has the posters, but a painting on rock or a statue is neither an
   appliance nor furniture.]
3. A thing several tiles wide is heard once.
4. G and Shift+G end in front of the thing, facing it.
5. A thing that hides something, or isn't seen, isn't given away.

[DOUBT: does it fit one increment, or is it split, with the painting first?]

## Why they aren't heard today

A bg event of the game holds a script number, not what it shows, so
`FurnishingEvents` lists by hand those that are heard, with only the kinds
[ST-40](st-40-furnishings.md) names in its criterion 3; `FurnishingsOfMap`
leaves out any other.

Traced in the user's slot 1 on 2026-12-26, in front of the painting: map 449,
the player on (9, 3). Its two bg events, both of script 1 and type 0 (facing),
are on (9, 2) and (10, 2), examined facing north. They are in memory; only
their name is missing.

## What the game has

The facing bg events (type 0) of `res/field/maps/*/events.json` in
pret/pokeplatinum whose script isn't named as a sign and that
`FurnishingEvents` leaves out. Grouped by their scripts' names only: what each
shows, and when, isn't seen in the game yet. Things that are map objects
weren't looked for.

- **Paintings, etchings, inscriptions:** the painting of Celestic Town's cave,
  the etchings of Dialga and Palkia in the town, the scroll in its north house;
  the inscriptions of the Solaceon Ruins and Turnback Cave, and the pillars of
  the latter; the tablet of Route 224.
- **Statues and monuments:** those of the gyms, Eterna City, the Old Chateau,
  the Pokémon Mansion's office, the Iron, Iceberg and Rock Peak Ruins,
  Snowpoint Temple, the Pokémon League and the Battle Frontier; the Hallowed
  Tower of Route 209; the meteorites of Veilstone City; the Croagunk carving of
  Pastoria City's shop.
- **Machines:** those of the Galactic HQ's laboratory and control room, with
  its button; the slot machines; those of the Global Terminal, Jubilife TV and
  the Battle Tower; the vending machines; the binoculars; the Wii of the
  bedrooms; the places for appliances in Rotom's room.
- **Books and papers:** the shelves of Canalave Library that ST-40 left out and
  the books of its third floor; the books, diaries, notebooks, reports, manuals and order
  forms of houses, the Cycle Shop, the Old Chateau, the Galactic HQ and the Villa.
- **On walls and stands:** the frames of Jubilife TV and the Contest Hall, and
  the hall's records; the blackboard of the Trainers' School; how coal is made
  in the Mining Museum; the shard price lists; the directories of the
  Veilstone store; the scale models of the Battle Frontier.
- **Furniture:** the beds of the Galactic HQ, the Pokémon Mansion and the house
  of Route 216; the kitchen counter of the player's house.
- **To judge one by one:** the locked doors of Canalave City, the Survival Area
  and Valley Windworks; the rifts of Spear Pillar and the portals of the Distortion World
  and Turnback Cave; the tram stops of the Great Marsh; the entrances of the
  Battle Frontier's facilities; the events of lifts and of Oreburgh City,
  whose scripts' names don't say what they show.

## Out of scope

- Signs and mailboxes: [ST-38](st-38-signs.md). [DOUBT: some of the above, such
  as the store's directories, may be signs.]

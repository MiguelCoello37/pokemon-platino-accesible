---
id: ST-31
state: pending
holder: product-owner
kind: technical
---
# ST-31 — The acceptance suite's fake game has one owner per structure

[Docs](../index.md) · [Stories](index.md)

Implements [decision 0004](../architecture/decisions/0004-solid.md), point 3:
the single-responsibility and open/closed principles of the
[solid](../architecture/standards/solid.md) standard, in the suite's fakes.

## Acceptance criteria

1. Every fake gets the memory it writes from one place, so two fakes never
   use the same address for different structures, and the screen pointer
   and the filling of memory are written once.
2. The battle is written by one fake: a scenario can set up both the
   Pokémon in battle and the battle's menus on one consistent battle.
3. ROM text files are built by adding to what is there: a fake that
   writes its texts doesn't erase another fake's.
4. The pad's buttons are defined once, and every fake and step uses them.
5. A screen that needs the save data (the player's name, gender, rival)
   gets it without going through the places' fake.
6. Every scenario passes unchanged.

## Out of scope

- The steps and the way a scenario starts the game: [ST-32](st-32-one-way-to-start-a-scenario.md).

# 0005 — The ROM's walls and water, to help the player move

[Docs](../../index.md) · [Architecture](../index.md) · [Decisions](index.md)

**Status:** accepted · **Date:** 2026-12-10 · **Revises:** [0003](0003-read-the-rom.md), points 2 and 3

## Context

[ST-43](../../stories/st-43-way-to-selected.md) says the whole walking way to
what the player has selected, anywhere on the map. Its
[plan](../../plans/core/st-43-way-to-selected.md) found that in the ordinary
overworld RAM holds walls and water only for the 4 cells of 32 by 32 tiles
around the player, so a door or a connection can be outside them. The
cartridge holds them for every cell.

[Decision 0003](0003-read-the-rom.md), point 2, lets the ROM only turn into
words what the game is showing, and says the maps for exploration need their
own decision.

The [vision](../../vision.md#design-principles) sets the limit: aids that
guide or warn *"are part of the product, as long as they only point at what is
on screen"* (principle 2), where the player *"hears what a sighted player
sees, and nothing more"* (principle 1).

## Decision

1. **The tool may read the ROM's terrain**: for each tile of a cell, whether it
   stops the player and what its behaviour is (water, ledge, tall grass…).
2. **For any aid to moving around that keeps principles 1 and 2.** The ways of
   ST-43, ST-44 and ST-45 are the first; a later aid needs no new decision,
   only a story. Nothing the screen never shows is said.
3. **RAM says where, the ROM says what is there.** Which cell of land each part
   of the map uses is read from the map matrix in RAM, so the paths the game
   hides or opens stay right. A cell's walls and water are read from the ROM,
   the ones RAM also holds included.
4. The rest of 0003 stands: read only, nothing from the ROM in the repository,
   the tests or CI; through the core's `IRom`; the archive's file number in each
   ROM version's table, named and cited; a ROM that can't be read is an
   expected failure that ends in a message.

## Alternatives considered

- **Only what RAM holds.** Keeps 0003 as it is, but P couldn't guide to what is
  far, which changes criteria 1 and 6 of ST-43.
- **RAM for the near cells, the ROM for the rest.** Follows 0003's "RAM first"
  to the letter, but reads the same table two ways, and a way would be built
  from two sources.
- **Only for the walking ways.** Narrower; each later aid would ask for a
  decision about the same data under the same limits.
- **A table of walls in the repository.** Puts the game's maps in the
  repository, against vision principle 3.

## Consequences

- No technical stories: ST-43 builds the reading of the terrain and proves it,
  and ST-44 and ST-45 use it.
- The core's tests use a synthetic ROM with invented maps.
- Each further ROM version needs the land data archive's file number.
- **Risk:** what the game changes on top of the ROM's terrain while it runs
  (gym mechanisms, bridges walked under and over) isn't in what this reads.
  Not verified which maps do it; ST-43's plan traces the real game and says
  where the way can be wrong.

## Retro

- Corrections: the architect recommended allowing the terrain for walking ways
  only; the user chose any aid to moving that keeps the vision's principles.
- Repeated questions: none; where walls and water come from was already chosen
  during ST-43's planning.
- Escaped: decision 0003 left the maps out when no story needed them.
- Gates: `scripts/sanchin check`.
- Friction: none; the plan brought the facts, so one question was enough.

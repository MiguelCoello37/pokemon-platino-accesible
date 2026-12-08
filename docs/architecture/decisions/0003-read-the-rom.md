# 0003 — The loaded ROM is a second source, for what the game is showing

[Docs](../../index.md) · [Architecture](../index.md) · [Decisions](index.md)

**Status:** accepted · **Date:** 2026-12-08 · **Revises:** [0001](0001-stack.md), point 2

## Context

[Decision 0001](0001-stack.md), point 2, made the game's RAM the only source
of information. [ST-20](../../stories/st-20-battle-moves.md) has to say the
selected move with the game's own words for its name and its type. Its
[plan](../../plans/core/st-20-battle-moves.md) found that RAM holds only the
move's number: the game reads the name from the cartridge, draws it and frees
it, and the type is a picture. The words are in the ROM the player loaded, which
BizHawk gives in its `ROM` memory domain.

The [vision](../../vision.md#design-principles) sets the limits: *"The original
ROM stays intact. The project never modifies or distributes the game"*
(principle 3), *"The player hears what a sighted player sees, and nothing
more"* (principle 1), and *"The player hears the text in the language of the
ROM they load"* (principle 5).

## Decision

1. **The tool may read the ROM the player loaded**, besides the game's RAM.
   Read only: nothing is written to it, and nothing read from it enters the
   repository, the tests or CI.
2. **Only to say what the game is showing.** RAM says what is on screen; the
   ROM only turns it into words: a move's name, its type, a button's text, an
   item's or a Pokémon's name. Any other use, the maps for exploration
   included, needs its own decision.
3. **RAM first.** What the game keeps in RAM is read there, as until now.
4. **Through an interface of the core**, separate from `IMemory`: offsets in
   the ROM aren't addresses on the ARM9 bus. The tool fills it from BizHawk's
   `ROM` domain, not from the file on disk, and only passes bytes; finding and
   decoding the texts is the core's.
5. **File, bank and entry numbers go in each ROM version's table**, named and
   cited, as the addresses do. A ROM that can't be read is an expected
   failure, not an exception.

## Alternatives considered

- **A table of names in the repository.** Simple and needs no new source, but
  it puts the game's text in the repository, against principle 3, and needs one
  table per language.
- **Looking for the freed text in RAM.** Keeps 0001 as it was, but the text may
  already be overwritten, and the type is never there as text.
- **Reading the maps in the ROM too, for exploration.** More room for step 2 of the
  vision, but no story needs it yet, and the ROM holds much that the screen
  doesn't show.
- **Reading the file from disk.** The tool would have to find it, and open it
  when it is compressed; BizHawk already has it loaded.

## Consequences

- ST-20 can be planned as its story asks. It builds the reading of the ROM;
  ST-21 and later stories use it. If ST-21 is built first, it builds it.
- No technical stories: the first story that needs it is the one that proves it.
- The core's tests use a synthetic ROM with invented words, as they do with memory.
- Each further ROM version needs its file, bank and entry numbers, besides its
  addresses.
- **Risk:** the `ROM` domain was read from Lua, not from the tool. ST-20's
  tool plan checks it first; if it fails, this record gets a dated revision.

## Retro

- Corrections: none; the user accepted the recommendation.
- Repeated questions: none.
- Escaped: decision 0001 took for granted that every text on screen is in RAM.
- Gates: `scripts/sanchin check`.
- Friction: none; the plan brought the facts, so one question was enough.

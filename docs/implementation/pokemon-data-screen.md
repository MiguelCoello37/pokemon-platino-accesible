# The Pokémon data screen in memory

[Docs](../index.md) · [Implementation notes](index.md)

The pages "Datos" opens (`applications/pokemon_summary_screen` in pret/pokeplatinum, commit 79f40c4).
Offsets traced in the Spanish Platinum on 2026-12-13, on a hidden BizHawk 2.11.1, from a copy of the save
state in slot 1.

## Finding it

It is an application run over the overworld, as the team screen is ([team screen](party-screen.md)): its
manager's data is the screen (`PokemonSummaryScreen`) and its arguments a `PokemonSummary`. The screen points
back to its arguments at **+0x24C**, which tells it apart. The next application can get the same data address,
so the address alone doesn't.

## `PokemonSummary`, the arguments

| Offset | What |
|---|---|
| 0x11 | Data type: 1 a team Pokémon. |
| 0x12 | Mode: 0 normal; 2 choosing a move to forget, outside a battle. |
| 0x13, 0x14 | How many Pokémon, and which one is shown. |
| 0x15 | A bit per page that can be shown (0x8F without contests). |
| 0x1C | 0 while the Pokédex number is Sinnoh's; else national (4 bytes). |

## `PokemonSummaryScreen`

| Offset | What |
|---|---|
| 0x24C | The arguments. |
| 0x250, 0x254, 0x258 | Species name, nickname and original trainer's name (`String` pointers). |
| 0x25C, 0x25E | Species, held item (0 for none). |
| 0x260, 0x261 | Types; the same twice for one type. |
| 0x262 | Level (bits 0 to 6); gender hidden (bit 7). |
| 0x263 | Gender (bits 0 and 1: male, female, none); ball, as its item number (bits 2 to 7). |
| 0x264 | Original trainer's ID; the screen shows its low 2 bytes, 5 digits. |
| 0x268, 0x26C, 0x270 | Experience: now, of this level, of the next (4 bytes each). |
| 0x274 to 0x282 | HP, maximum HP, Attack, Defense, Sp. Atk, Sp. Def, Speed (2 bytes each); 0x282 the ability. |
| 0x284 | Four moves (2 bytes each); 0x28C their PP, 0x290 maximum PP. |
| 0x29C | Markings: a bit each for circle, triangle, square, heart, star, diamond. |
| 0x2A0 | Bits 0 to 27 the status icon (as the team screen's; 0 is Pokérus), 28 egg, 29 shiny, 30 and 31 Pokérus (1 infected, 2 cured). |
| 0x6A4 | The page (a byte): 0 information, 1 trainer's notes, 2 stats, 3 moves, 4 condition, 5 contest moves, 6 ribbons, 7 leaving. |

The fields up to 0x282 and the moves matched what the screen showed for two Pokémon. Markings, shiny, Pokérus
and egg weren't set in the trace: from the decompilation's layout.

## States (`procState`)

1 fading in, 2 choosing; 18 and 19 fading out; other numbers are the move, ribbon and touch screen steps
(`main.c`).

## What the trace showed

- Opening: the data are being filled while `execState` is 1; at 2 they are complete.
- Changing page is one write of the page.
- Changing Pokémon takes **two frames**: the first has the new index and species with the old level and
  experience.
- Closing: state 18, then 19 about two frames later; the application ends about fifteen frames after that, and
  the team screen appears some twenty frames later.

## Words in the ROM

- Message bank 455 (`TEXT_BANK_POKEMON_SUMMARY_SCREEN`): page titles 7 information, 23 notes, 109 stats, 126
  condition, 128 moves, 157 contest moves, 179 ribbons; 162 the leaving page's word; 6 no item; 22 the unknown
  Pokédex number. The labels in Spanish are abbreviated ("EO", "Ptos. Exp.", "Nv. siguien.").
- Item names: bank 392, by item. Type names: bank 624, by type.
- Sinnoh's Pokédex numbers: file 387 (`poketool/pl_pokezukan.narc`), member 0, 2 bytes per species; 0 for none.

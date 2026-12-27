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
| 0x283 | Nature, 0 to 24 (the personality mod 25). |
| 0x284 | Four moves (2 bytes each); 0x28C their PP, 0x290 maximum PP. |
| 0x29B | Favourite flavour: 0 spicy, 1 dry, 2 sweet, 3 bitter, 4 sour, 5 none (traced: a nature 7 gave 4). |
| 0x29C | Markings: a bit each for circle, triangle, square, heart, star, diamond. |
| 0x2A0 | Bits 0 to 27 the status icon (as the team screen's; 0 is Pokérus), 28 egg, 29 shiny, 30 and 31 Pokérus (1 infected, 2 cured). |
| 0x6A4 | The page (a byte): 0 information, 1 trainer's notes, 2 stats, 3 moves, 4 condition, 5 contest moves, 6 ribbons, 7 leaving. |

The fields up to 0x282 and the moves matched what the screen showed for two Pokémon. Markings, shiny, Pokérus
and egg weren't set in the trace: from the decompilation's layout.

## The Pokémon's own data (ST-55)

Traced on 2026-12-15, in the Spanish Platinum, from the copy of the save state in slot 1 on the trainer's notes page.

- The arguments' first field (+0x00) points to the `Party`: two 4-byte numbers (6 and the count, 5 in the trace)
  and then the Pokémon, **0xEC bytes each** (`Party` + 8 + 0xEC × slot). The screen's Pokémon is the one the
  arguments name at +0x14.
- The first 8 + 128 bytes of each Pokémon (`BoxPokemon`) are **encrypted in memory**: personality (4), flags
  (2), checksum (2) at +6, and four blocks of 32 bytes. Decrypting: each 16-bit word of the 128 bytes is xored
  with the high half of the next value of `seed × 0x41C64E6D + 0x6073` (32 bits), starting from the checksum as
  seed; the blocks come shuffled, in the order number `((personality >> 13) & 31) mod 24` of the usual table
  (ABCD, ABDC, ACBD, ACDB, ADBC, ADCB, BACD, … DCBA). The sum of the 64 decrypted 16-bit words equals the
  checksum: it held for the five Pokémon of the trace and tells a wrong read.
- Block B, at 0x10: the six IVs, 5 bits each from bit 0 (HP, Attack, Defense, Speed, Special Attack, Special
  Defense), then bit 30 egg and 31 nickname. At 0x18 bit 0: fateful encounter. At 0x1C and 0x1E: egg place and
  met place (Platinum).
- The trace's first Pokémon (Grotle, personality 0x277A5AE2, IVs 7, 29, 10, 4, 14, 17) gives the nature 7 and the
  flavour 4 the screen showed, and, by the game's rule, the characteristic of Attack, remainder 4. Its 136 bytes
  are the test vector of `PartyPokemonBlocksTests`.
- The text of each sentence is in bank 455: nature `24 + nature`; flavour `0x41` + flavour, `0x46` for none;
  characteristic `0x47 + 5 × stat + IV mod 5`.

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

## When and where it was met (ST-67)

Read on 2026-12-18 from the 4 MiB of Main RAM of the copy of slot 1 taken on 2026-12-15 (the trainer's notes page, a
Grotle caught by the player), with the cartridge's texts read by `RomText`. The hatched and traded origins weren't
in that save: their data are built by the tests from the decompilation's layout.

- **The arguments (`PokemonSummary`)**: +0x08 the player's name (a pointer to raw characters ended by `0xFFFF`, no
  `String` around it, 8 characters at most), +0x0C the player's trainer ID (4 bytes), +0x10 their gender. In the
  trace they equalled the Pokémon's own block A (+0x04), block D's name and the gender bit of block D +0x1C, and
  the game's `DoesMonOTMatchPlayer` is those three.
- **Block A**: +0x04 the trainer's ID (4 bytes). **Block C**: +0x17 the game it came from (Sapphire 1, Ruby 2,
  Emerald 3, FireRed 4, LeafGreen 5, HeartGold 7, SoulSilver 8, Diamond 10, Pearl 11, Platinum 12, GameCube 15).
- **Block D**: +0x00 the trainer's name (16 bytes), +0x10 the egg's date and +0x13 the date it was met (year since
  2000, month, day; one byte each), +0x16 the egg's place and +0x18 the met place (2 bytes each), +0x1C the level it
  was met at (bits 0 to 6) and the trainer's gender (bit 7). In the trace: year 26, month 12, day 7, place 16, level
  5, game 12, no egg.
- **Places**: when block D holds 3002 (the marker of an event), the game reads the place from block B, +0x1C the egg's
  and +0x1E the met place (`pokemon.c:1159-1175`).
- **The sixteen sentences**: entries 49 to 64 of bank 455, the entry `49 + n` for the status n of
  `DeterminePokemonStatus` (`unk_02092494.c`); the 16th is the one of a Pokémon that came from another game. The
  statuses 16 to 20, an egg's, are entries 101 to 104 and not read (ST-66).
- **A format code** is `0xFFFE`, a type, the number of parameters and the parameters. Every code of a value has the
  type `0x01nn` and its first parameter is the number of the value: `0x0133` a number, `0x014A` a month's name,
  `0x0104` a place's name (`0x0134` is the level, a number too). Colour codes are type `0xFF00` with one
  parameter. The line break is `0xE000`, the full stop `0x01AE` and the slash `0x01B1`.
- **The values**, as `InitializePokemonMetInfoString` sets them: 0 the year (two digits, zeros), 1 the month's name, 2
  the day (no padding), 3 the level, 4 the place; 5 to 8 the same for the egg. The message writes the "20" before
  the year. Spanish, as the trace read it: `day/month/20year`, a line break, the place, a line break, and the origin
  ("Encontrado Nv. 5."): there is no comma where the game breaks the line, speech adds it (D1 of the plan).
- **Names**: the months are bank 414 (12 entries, January is 0, "may."), the places' names bank 433 from the place's
  number (0 is the mystery zone, taken from bank 435, entry 12), the special places 435 from 2000 and the events
  434 from 3000; a number the bank has no entry for takes bank 434's entry 2 (`StringTemplate_SetMetLocationName`,
  `string_template.c`). The banks are the lines of `generated/text_banks.txt` minus one.
- **Another game's place** (status 15): the special place `2000 + n` with n 3 for FireRed and LeafGreen, 4 for HeartGold
  and SoulSilver, 5 for Sapphire, Ruby and Emerald, 8 for the GameCube and 7 for the rest.

## The moves page: selection and marking (ST-57)

Traced on 2026-12-19 in the Spanish Platinum, from a copy of slot 2 on the moves page (four moves with PP, none
empty), one frame at a time, pressing A, down, A, down, A, down, down, A, A and B.

- **The cursor** is the byte at +0x6A5, right after the page: the low nibble is `cursor` (0 to 3 a move, 4 the
  "cancel" entry) and the high nibble `cursorTmp`, the move marked (1 when the move at place 1 was marked).
  Pressing A on a move sets the high nibble to the cursor's place; it stays on after the exchange.
- **Steps**: A on the page goes 2 to 3, and to **7** (a move selected) twelve frames later; A there goes to **8**
  (marking) on the next frame. The exchange (A on another move) swaps the moves, PP and maximum PP in the fields
  while the step is still 8, and the step is 7 two frames later. A on the entry 4 and B go 7 to 4 and back to 2
  about ten frames later.
- **The cursor outside the selection is stale**: in step 2 the byte keeps the last value (the entry 4 after leaving
  from it) and in step 3 it is reset to 0 with the high nibble from before. It is only worth reading in steps 7 and 8.
- **The words**: "CANCEL" is entry 146 of bank 455, which in the Spanish ROM reads "SALIR" (the order is the
  decompiled JSON's, as the page titles'). "SWITCH" is 152, "POWER" 147, "ACCURACY" 148, "CATEGORY" 149.

## The stats page (ST-56)

Read on 2026-12-19 from the user's Spanish ROM (`RomText`-style read of the message banks) with the decompilation beside
(`DrawSkillsPageWindows`, `window.c`).

- **The numbers are the screen's own fields** (the table above, no decryption): the HP and maximum HP at +0x274 and
  +0x276, then Attack, Defense, Special Attack, Special Defense and Speed, two bytes each, and the ability at +0x282 as
  one byte (`PokemonSummary`'s `monData`: `u16 speed; u8 ability; u8 nature`). The screen prints them with no padding.
- **Labels**: entries 110 to 115 of bank 455 in the order HP, Attack, Defense, Special Attack, Special Defense, Speed,
  and 116 the ability's; in Spanish "PS", "Ataque", "Defensa", "At. Esp.", "Def. Esp.", "Veloc." and "Habilid.". The
  entry 117 is the slash the screen prints between the HP and its maximum; we say "de".
- **The ability**: the name is bank 610 and the description bank 612, both by the ability's number
  (`TEXT_BANK_ABILITY_NAMES` and `TEXT_BANK_ABILITY_DESCRIPTIONS`, the lines of `generated/text_banks.txt` minus one).
  Ability 65 is "Espesura": "Potencia los ataques de tipo Planta en un apuro.", with a line break after "de".

## Choosing a move to forget (ST-85)

Traced on 2026-12-27 in the Spanish Platinum, frame by frame, from copies of slot 1 (Floatzel choosing a move to forget
for Crunch, after an evolution) and slot 2 (the question of giving up); and, going on from slot 1 to the overworld, with
a TM (Toxic) taught to the fifth Pokémon of the team.

- **What tells the screen**: `gSystem.vblankCallback` (`0x021BF87C`, just before the running screen's data) is the
  function that draws the running screen: `0x0208C6A5` for the Pokémon data (`PokemonSummaryScreenVBlank`) and
  `0x0207C5C1` for an evolution (`Evolution_VBlankCallback`). It is 0 between screens. It is set when the screen's data are
  complete and cleared when it leaves, whoever opened it.
- **It isn't always the overworld's child**: after a battle's evolution the `FieldSystem`'s child is the battle, whose
  data are the `EvolutionData`, and the page's manager is at its +0x38. With a TM the page is the child.
- **Who opens it** (mode 2 in the decompilation): an evolution, a TM or a level gained in the start menu
  (`start_menu.c`), a tutor and the move deleter (`unk_0203D1B8.c`) and the move reminder (`move_reminder.c`, over its
  own application).
- **Arguments**: mode (+0x12) 2, the move to learn at +0x18 (2 bytes). After an evolution: data type 0, one Pokémon
  (+0x13 1, +0x14 0), the player's name and ID 0. With a TM: data type 1, +0x13 1 and **+0x14 the place in the team** (4),
  so the place can be past the count.
- **The cursor** (+0x6A5) is 0 to 3 for a move and 4 for the new one. The four moves, PP and maximum PP are the usual
  fields; the new move's PP aren't among them.
- **Without a move to learn** (+0x18 is 0, the move deleter; traced by writing that 0 while a TM's page opened): the
  fifth entry is "SALIR" (entry 146 of bank 455), with nothing beside, and an HM move is forgotten with no warning.
- **Steps** (`procState`): 0 and 1 fading in (17 frames, everything already readable), 9 choosing, 10 the HM warning, 18
  and 19 fading out. A on a move that can be forgotten, or B, goes to 18 on the next frame; the drawing function is
  cleared 18 frames after the press.
- **The HM warning** replaces the description until A or B; left and right do nothing meanwhile. On the battle moves
  page it empties the class, power and accuracy too. Its text is entry 156 of bank 455.
- **The last text the screen wrote** is the `String` at +0x694: the selected move's description, or the warning exactly
  while it is on, on both pages. After the cursor moves it takes one more frame, and after a page change about four,
  with other texts in between. On "SALIR" it keeps the text from before.
- **Pages** (+0x6A4): 3 battle moves, 5 contest moves with left or right, in one write; the cursor stays.
- **The evolution** (`EvolutionData`, `include/evolution.h`) is the running screen's data while the page isn't open:
  +0x00 its `BgConfig`, +0x38 the page's manager, +0x3C the page's arguments, +0x40 the Yes/No's `Menu`, +0x64 its
  state (a byte; 21 in the question of forgetting, 35 in the question of giving up).
- **Its Yes/No** is a `Menu` of 2 options with the cursor at +0x15, as the overworld's; its window's `BgConfig` is the
  evolution's while open. It opens some 5 frames after the question's text printer goes. On the answer the window's
  `BgConfig` is 0 in the next frame at most, and +0x40 keeps pointing at the freed `Menu`, which holds other values
  about two frames later.
- **From Yes to the page**: about 75 frames, 41 of them with no screen. From the page back to the evolution, 8 frames
  with no screen, and the next message some 35 later.
- **The messages** are written by text printer 0, which goes for some 60 frames between one and the next: `TextBoxSpeech`
  says each once (checked running the core over dumps).
- The question of giving up answered with No goes back to "wants to learn", then "can't learn more than four", then
  the question of forgetting one.

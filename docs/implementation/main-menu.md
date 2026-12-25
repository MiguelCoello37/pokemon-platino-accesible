# The title screen and the main menu in memory

[Docs](../index.md) · [Implementation notes](index.md)

How the Spanish Platinum keeps the title screen, the main menu and the warning of New Game, traced on 2026-12-25 for
ST-13 with [the kit](trace-kit.md), from a copy of the user's slot 3 (the main menu with "Continuar" selected). The
layout is the decompilation's (`src/main.c`, `include/overlay_manager.h`, `src/main_menu/main_menu.c`,
`src/applications/title_screen.c`, commit `79f40c4`) except where it says so.

## Which screen runs

`sApplication` (`src/main.c`) is at `0x02101F28`: the running application's overlay (4 bytes), then the pointer to its
`ApplicationManager` at `0x02101F2C`, 0 between two applications.

| `ApplicationManager` field | Offset |
|---|---|
| its main function | `0x04` |
| `execState`: 2 while it runs, 3 while it leaves | `0x10` |
| `procState`: the state of the screen | `0x14` |
| `data`: the screen's own structure | `0x1C` |

| Application | Overlay | Main function |
|---|---|---|
| Title screen | 77 | `0x021D103D` |
| Opening | 77 | `0x021D2F71` |
| Main menu | 97 | `0x0222C025` |

The opening shares the title screen's overlay, and other applications share the main menu's: only the overlay and the
function together tell one. `gSystem` + 0x04 isn't enough: in the main menu it points to its BgConfig.

## The title screen

| `procState` | What happens |
|---|---|
| 0 to 2 | loading; after the opening, its introduction (1) |
| 3 | "PULSA START" is asked for and blinks; the state doesn't change with the blinking |
| 4 | Start or A was pressed: Giratina's cry and the fade |
| 5 | nothing was pressed for 900 game frames (some 30 seconds): on to the opening |
| 6 | the fade out |

In its first 30 game frames in state 3 the game doesn't take Start yet. Leaving through Start, some 130 frames pass
before the main menu takes keys. The buttons to erase the saved game (Up, SELECT and B) go from 3 to 6 (decompilation).

## The main menu

`MainMenuAppData`, the application's data:

| Field | Offset | Found |
|---|---|---|
| `pokedex`, `trainerInfo`, `playTime` (pointers) | `0x08`, `0x0C`, `0x10` | the saved game's |
| `agbGameType`: 0 none, then 1 + Ruby 0, Sapphire 1, LeafGreen 2, FireRed 3, Emerald 4 | `0x24` | 0; the order is the decompilation's (`include/main_menu/ov97_02235D18.h`) |
| `pokedexObtained` (4 bytes) | `0x4C` | 1 |
| `badgeCount` (4 bytes) | `0x50` | 3, as on screen |
| `focusedOption` (4 bytes) | `0x54` | 0, 1, 6, 7 going down |
| `optionApps`, 8 of 4 bytes: 0 when the option isn't shown | `0xDC` | 1, 2, 0, 0, 0, 0, 7, 8 |
| `alertsState` (4 bytes) | `0x12C` | see below |
| `alertsPending` (4 bytes) | `0x130` | 0 in every dump |

The options by number: 0 Continue, 1 New Game, 2 Mystery Gift, 3 Pokémon Ranger, 4 the Game Boy Advance game, 5 connect
to Wii, 6 Nintendo WFC settings, 7 Wii message settings. The selection skips those not shown.

| `procState` | `alertsState` | On screen |
|---|---|---|
| 0 to 4 | 15 | loading. With no saved game it goes on to Rowan from here (decompilation) |
| 8 | 15 | the fade, in or out |
| 5 | 15 | the menu, taking keys |
| 6 | 15 to 17 | between the option and the warning, a few frames |
| 6 | 18 | the warning of New Game |
| 6 | 19, then 15 | between the warning and what follows: with B, 5 two frames later; with A, 8 |
| 7 | 15 | leaving |

- In state 5 with `alertsState` 16 to 19, a notice of a Mystery Gift or a Pokémon Ranger is up (decompilation).
- The menu runs one game frame every two emulated ones: a press of one emulated frame can be missed.
- The frame a key goes down, `pressedKeys` and `focusedOption` change together, and both last two emulated frames.

## The saved game's data

- `TrainerInfo`: the name first, 8 characters of 2 bytes ended by `0xFFFF`.
- `PlayTime`: hours (2 bytes), minutes (1 byte). The screen shows the minutes with two digits, the hours without zeros.
- `Pokedex`: the seen Pokémon are 64 bytes of bits at `0x44`, species 1 first. Its last bits are set for no species: only
  1 to 493 count. The flag of the national Pokédex is at `0x31B`, one byte after the one of having the Pokédex
  (`0x31A`): two bytes later than the decompilation's structure adds up to.
- The number on screen counts the seen species that have a number in Sinnoh's Pokédex (file 387,
  [the data screen](pokemon-data-screen.md)), or every one with the national Pokédex. 94 counted, 94 on screen; the
  case with the national Pokédex wasn't traced.

## The texts

In the ROM's texts (file 379): the options are bank 550, "PULSA START" is entry 0 of bank 609, and the warning is entry 5
of bank 14. The warning has color codes, line breaks and an empty line. No stop separates its last two lines, one for each
button, and its first `+` is the drawing of the D-pad; the other two join buttons.

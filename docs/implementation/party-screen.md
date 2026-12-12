# The team screen in memory

[Docs](../index.md) · [Implementation notes](index.md)

The screen the start menu's "Pokémon" opens (`applications/party_menu` in pret/pokeplatinum, commit 79f40c4). Every
offset below was found in the Spanish Platinum on 2026-12-12, with a hidden trace from two saves.

## Finding it

It is an application run over the overworld, as the Bag is:

- `FieldSystem` (`0x021C09DC`) → process manager (+0x00) → child `ApplicationManager` (+0x04).
- `ApplicationManager` (+0x10): `execState`, `procState`, arguments (a `PartyMenu`), data (a `PartyMenuApplication`).
- While it runs, the data is also the running screen's data (`0x021BF880`), and `execState` is 2.
- The application keeps its `PartyMenu` at **+0x5A4**.
- `PartyMenu`: the `FieldSystem` at +0x1C, `mode` at +0x20 (0 from the start menu).

## States (`procState`)

| State | What shows |
|---|---|
| 0 | Fading in; the members are already loaded. |
| 1 | Choosing. |
| 2 | The menu of a Pokémon is open. |
| 32, 33 | Fading out; then `execState` 3, and the child is gone. |

## The application

| Offset | What |
|---|---|
| 0x704 | Six members of 0x2C bytes. |
| 0xB29 | The cursor (a byte): 0 to 5 a Pokémon, 7 the button that leaves. |

## A member

| Offset | What |
|---|---|
| 0x00 | The name, a pointer to a `String`. A species with a gender symbol keeps it in the name. |
| 0x04, 0x06, 0x08, 0x0A | Species, HP, maximum HP, level (2 bytes each). |
| 0x0C | The held item; 0 for none. |
| 0x0E | 2 bytes: status icon (bits 0 to 11), gender hidden (bit 12), gender (bits 13 and 14: male, female, none). |
| 0x10 | Whether it is an egg. |
| 0x29 | Whether the slot holds a Pokémon. |

The status icon is `PokemonSummaryScreen_StatusIconAnimIdx`: 1 paralyzed, 2 frozen, 3 asleep, 4 poisoned, 5 burned,
6 fainted, 7 none.

The screen's messages ("Elige un Pokémon.") are printed at once (`TEXT_SPEED_NO_TRANSFER`), with no text printer.
The button's word is in the ROM's message bank 453 (`TEXT_BANK_PARTY_MENU`), entry 1 (from the decompilation; heard
right from the Spanish ROM on 2026-12-12).

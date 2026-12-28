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
| 15 | The menu of its item is open. |
| 17 | A message the screen wrote after an action is shown, until A or B. |
| 3, 23, 25 | Other messages the screen writes, such as after a field move is refused (3). |
| 28 | Choosing where to move a Pokémon. |
| 29 | The two Pokémon are sliding; their members are swapped half way. |
| 32, 33 | Fading out; then `execState` 3, and the child is gone. |

## The menus

Traced on 2026-12-12 from the team screen of the player's save, with a second trace of a Pokémon with a field move.

| Offset of the application | What |
|---|---|
| 0x6A4 | A `String` (pointer) with the question or message last written: over each menu, and when moving. |
| 0x6FC | The options of the open menu (`StringList`, pointer). |
| 0x700 | The open `Menu` (pointer). |

- The menu of a Pokémon is drawn in the window at application + 0x254; the item's, at + 0x234. Both are one column.
- A closed menu leaves its pointer in place, over freed memory: the window and the options tell it apart.
- The first frames of state 1 already hold the built menu; the frames between the two menus hold the first one with
  its options freed.
- Order: "Datos", then the field moves the Pokémon knows, then the change of order, the item (or the mail) and
  leaving. With four or more the cursor wraps.
- A field move's option carries format codes (its colour) around the name.
- Moving: the question is written one frame before the state becomes 28; B goes back to state 1 with the cursor where
  it was. Confirming goes through 29 to 1 with the cursor on the destination.
- The item's messages are written by a text printer (slot 0), as any text box; `procState` becomes 17 one frame after
  the text is loaded.
- With the menu open, choosing "Datos" fades out (32, 33) to the summary screen, and back.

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

## After giving an item (ST-86)

Traced frame by frame on 2026-12-27, from the Bag opened by "Dar" ("Give") to Luxray. Closing that Bag with nothing chosen
opens the screen in mode 0, as from the start menu. Choosing an item opens it in **mode 10**, with the cursor on the Pokémon:

| State | What shows |
|---|---|
| 0 | Fading in, about 30 frames. |
| 16 | The item is given or the question prepared, 3 frames. |
| 9 | The Pokémon already holds an item: what it holds and, on a second page, the question. |
| 10 | The Yes/No of the question, 2 frames after its text ends. |
| 11 | The last message, until A or B. |

- A text printer (slot 0) writes the texts of 9 and 11.
- The Yes/No is the `Menu` at + 0x700. Its window is outside the application, and its layers are the application's `BgConfig`
  (+ 0x00). The selected answer changes on the frame of the key.
- Answering empties that window while the state is still 10. After yes, state 11 and its text come one frame later. After no,
  mode 0 and state 1 come two frames later.
- Closing the last message sets mode 0 and state 1 on the same frame.

## Open for something else (ST-87)

Traced hidden on 2026-12-27 in the player's game. The move deleter, items, TMs and giving were opened as the player does.
The Day Care, a trade, a stone and a known move were reached by rewriting the mode, the item or the move of the `PartyMenu`
before the screen started.

`PartyMenu`: the `Party` (pointer) at + 0x00, the item at + 0x24 and the move to teach at + 0x26 (2 bytes each).

| Mode | Open for | Chooses in state |
|---|---|---|
| 3 | A person who asks for a Pokémon, with no menu | 1 |
| 5 | Using an item | 4 |
| 6 | Teaching a TM or an HM | 21 |
| 7, 8 | Coming back from choosing the move to forget: after a TM, after a Rare Candy | none |
| 9 | Giving an item from the Bag | 8 |
| 16 | An evolution stone | 4 |
| 18 | The Day Care | 1 |
| 19 | A trade | 1 |

- **What it asks** is in the `String` at + 0x6A4 from the first frame of state 0, with no text printer. In modes 7 and 8 a
  message follows and nothing is asked. The Sacred Ash (mode 5, state 7) asks nothing: its text is empty (from the
  decompilation).
- **The Day Care's menu** is state 2, with three options in the window of a Pokémon's menu.
- **The list of moves** of a PP item is state 6: a `Menu` in the window at + 0x244, always with four rows. The value of an
  empty row's `StringList` entry (+ 4) is 0xFFFFFFFD, and it can't be selected. The list wraps only with four moves. B goes
  back to state 4 with the question restored.
- **Messages**: 5 while an item is used, 24 while one is written, 25 until A or B, 11 the last one after giving. With an
  item that has no effect the cursor goes to 7.
- **The Yes/No** of teaching, forgetting and giving up is state 27: the `Menu` at + 0x700, with its window outside the
  application and the application's `BgConfig`. The options at + 0x6FC are 0. Answering empties the window on that frame.
- **Leaving** with B sets the cursor to 7 and state 32 on the same frame.
- Heard with the built tool on 2026-12-28, hidden and writing its speech to a file, in every mode of the table but 8. The
  words of the Spanish ROM are "APTO", "NO APTO" and "APRENDIDO"; 179, a stone that doesn't work, reads "NO APTO" too.
  Between the question of a Yes/No and its options there are 3 frames of state 26; state 22 is teaching the move.

### The word instead of the HP

In modes 6 and 16 each panel shows a word, drawn and not kept as text. The rule below matched the screen for the player's
six Pokémon with TM06, TM15, TM26 and TM55. A stone was seen only on Pokémon it doesn't work on, and an egg not at all.

- Words, in bank 453: 175 able, 176 unable, 177 already learned, 178 the stone works, 179 it doesn't.
- An egg is always unable. A Pokémon that knows the move has learned it.
- **TMs**: ROM file 396 (`poketool/personal/pl_personal.narc`), one member of 44 bytes per species; at + 28, 128 bits, one
  per TM and HM, from item 328 (TM01) to 427 (HM08). A form other than 0 has its own member: Deoxys 495 + form, Wormadam
  498 + form, Giratina 500 + form, Shaymin 501 + form, Rotom 502 + form.
- **Stones**: ROM file 392 (`poketool/personal/evo.narc`), one member per species with seven entries of method, parameter
  and species (2 bytes each). The methods of a stone are 7, 16 (only male) and 17 (only female), with the item as
  parameter.
- A member of the screen has its form at + 0x11 (1 byte).

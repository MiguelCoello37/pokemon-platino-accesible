# The PC's box screen in memory

[Docs](../index.md) · [Implementation notes](index.md)

The application the PC opens (`applications/pc_boxes` in pret/pokeplatinum, commit 79f40c4). Every offset below was
found in the Spanish Platinum on 2026-12-19, with a hidden trace from the save in slot 1 (the PC in its first mode,
deposit, with the team window open and the cursor on the first Pokémon), walking the cursor over the six Pokémon and the
button. What only comes from the decompilation says so.

## Finding it

It is an application run over the overworld, as the Bag and the team screen are, with one difference:

- `FieldSystem` (`0x021C09DC`) → process manager (+0x00) → child `ApplicationManager` (+0x04), as in
  [party-screen.md](party-screen.md). `execState` is 2 while it runs and `procState` stays 0.
- **The running screen's data (`0x021BF880`) reads 0 while the PC runs**, so `OverworldApplication.Find` can't be used:
  the manager's data is read directly.
- The manager's data is a `BoxApplicationManager`, whose first field is the `BoxApplication`.
- What tells it from another application (decompilation order, checked in the trace): the arguments are a
  `PokemonStorageSession`; the manager keeps them at **+0x118**, its `PCBoxes` at **+0x120** and its `Party` at **+0x124**,
  and the `BoxApplication` at +0x00 and +0x04 holds the same `PCBoxes` and `Party`.
- The session: the `SaveData` at +0x00, the mode at +0x04 (4 bytes: 0 deposit, 1 withdraw, 2 move Pokémon, 3 move items,
  4 compare). The `BoxApplication` keeps the mode as a byte at +0x48.

- The `Party` (traced, six Pokémon): its room at +0x00 (6) and how many it holds at +0x04.

## The cursor

| Offset of the `BoxApplication` | What |
|---|---|
| 0x0C | `cursorLocation` (byte): 0 in the box, **1 in the team window**, 2 on the box's name, 3 on the team button, 4 on the close button. |
| 0x10 | `posInParty` (signed byte): 0 to 5 a Pokémon, **6 the button that leaves the window**. |
| 0x12 | `isMonUnderCursor`: 0 on the button. |

- The places are filled from the left column: 0 and 1 the first row, 2 and 3 the second, 4 and 5 the third. Right moves
  from an even place to the next; down goes 1 → 3 → 5 → 6 → 0 (the button wraps to the first Pokémon).
- Empty places are never the cursor: the game doesn't move there.

## The selected Pokémon

The screen shows beside the window what it keeps in the `PCMonPreview` at **+0x4C** of the `BoxApplication`, filled for
the Pokémon under the cursor (traced on each of the six):

| Offset | What |
|---|---|
| +0x04 | Species (2 bytes). |
| +0x06 | The held item (2 bytes); 0 for none (traced: 217 on the second Pokémon). |
| +0x0A | Level (byte). |
| +0x0E | Gender (byte): 0 male, 1 female, 2 none (traced). |
| +0x0F | Whether it is an egg (byte). From the decompilation; no egg was in the trace's team. |
| +0x14 | The nickname, a pointer to a `String`; it reads with `GameString.Read`. |

- **The preview is filled in two steps after the cursor moves** (traced frame by frame on 2026-12-19, moving right and down
  from the first Pokémon): the first frame holds the new `posInParty`, the new Pokémon's pointer, species and item, with
  the old level, gender and nickname; from the second frame on, everything is the new one's. Read at the first frame it gives
  a mix, so the core says an entry once its sentence is the same in two frames.
- On the button the preview keeps the last Pokémon: the button is told by `posInParty` 6, not by the preview.

## Leaving the window

- In deposit mode (traced) the window is the screen's start: A on the button, or B, or right from the right column,
  asks "¿Continuar operaciones?" (a yes/no over the window) and doesn't close it; the PC ends when the player confirms.
- In the other modes (decompilation, `BoxAppMan_CursorInPartyInputHandler`) the same keys slide the window out
  (`FUNC_BoxGraphics_ClosePartyPopup`) and the cursor goes back to the box (`cursorLocation` 0).
- The button is a picture of the window (`BoxPartyGraphics_DrawPanel`): its word, "SALIR" in the Spanish game, is not
  in a message bank.

## The menu of a Pokémon (traced 2026-12-19, ST-70 planning)

A on a Pokémon of the team window opens a menu under a message; every offset is of the manager's data (the
`BoxApplicationManager`, whose `BoxApplication` is at +0x00), frame by frame from the key in the Spanish Platinum with the
save in deposit mode, plus a withdraw-mode run from the field's PC menu ("Sacar Pokémon"). The game's own code is
`BoxAppMan_MonCursorMenuAction` and the menu `BoxMenu_*` of pret/pokeplatinum.

| Offset | What |
|---|---|
| +0x74 | The menu's items: 8 entries of 4 bytes, each a `BoxMenuItem`; its label is entry `24 + item` of the text bank 18 (`pokemon_storage_system`) of the ROM. Deposit mode, traced: 39 (store, "Dejar"), 37 (summary, "Datos"), 41 (mark, "Marcar"), 42 (release, "Liberar"), 43 (cancel, "Salir"). |
| +0x94 | The selected item's index (byte): changes on the same frame the game reads the key; the picture follows a frame or two later. Up from the first and down from the last wrap, only when the menu has three or more. |
| +0x95 | How many items the menu has (byte): 5 here; 8 for marks; 2 for yes/no. |
| +0x96 | The marks that are set, a bit for each (byte): bit 0 circle … bit 5 diamond. Toggled on the frame of A (traced: triangle 0 → 0x02 → 0). |
| +0x97 | The kind of menu (byte): 1 the Pokémon's, 4 marks, 0 yes/no. It stays after the menu closes. |
| +0x10c | The message on screen (`boxMessageID`, entry of the text bank 19, `box_messages`): 0 "{nickname} está seleccionado" (the question of the menu), 1 "Marca tu Pokémon", 2 "¿Liberas a este Pokémon?", 3 "{nickname} fue liberado", 19 "¿Dejar en qué caja?", 12 "¿Continuar operaciones?". Stays after it closes. |
| +0x1ac | The action running: a function pointer, 0 when none. Menu of the Pokémon `0x021D22A5`, marks `0x021D2C5D`, release `0x021D37F9`, store `0x021D3495`, "¿Continuar operaciones?" `0x021D215D`. |
| +0x1b4 | The action's state. Menu of the Pokémon: 0 fills it, 1 opens (a frame or two), **2 navigating**, 3 an item chosen, 4 closing; marks: 1 navigating until the pointer clears. |

Timeline of the menu of the Pokémon (frames from the one where the key is set): +2 the action is registered, +4 the items are
filled (the state is 1), +6 the state is 2 and the menu is on screen. B ends with the state 4 and the pointer cleared 2 frames
later; the window's cursor (`0x0C`, `0x10`) never moves during it, so a cursor-only reader keeps "seeing" the window.

- **Marks** (action 0x021D2C5D): 8 items: six marks (items 0x38 to 0x3d, drawn as pictures: no word in the ROM for them),
  "Vale" (confirm, 0x2c: entry 68) and "Salir" (0x2d: entry 69). A on a mark toggles it in +0x96 and keeps the menu; Vale
  or B ends it (the pointer clears about 2 frames after).
- **Release**: the menu closes into a yes/no (action 0x021D37F9, items 54 and 55 = "Sí", "No" of the same bank; index starts
  at 1, "No"; kind 0; message 2). No (or B) ends the action and the window is back with no message. Yes shows message 3
  "{nickname} fue liberado" and waits for A or B, then message 4 "¡Adiós, {nickname}!" (the nickname comes from the
  message's template: the formatted text, with it, is `BoxMenuGraphics.formattedString`, decompilation only, see
  [plan st-70](../plans/core/st-70-pc-pokemon-menu.md)). Traced with Yes on 2026-12-19: when message 3 is set (action
  state 5) the Pokémon has already left the `Party` (6 → 5) and the preview holds **the next one**, not the released one;
  message 4 comes with state 6, and the action clears after A on it (state 9). `boxMessageID` keeps 4 after that.
- **Store** ("Dejar"): no menu and no message of "deposited" exist. The action (0x021D3495) opens a **box selector** under
  message 19 "¿Dejar en qué caja?"; A on the box ends the action and the Pokémon leaves with no text; the window then
  shows the next Pokémon in the same place (traced five times in a row on 2026-12-19: the `Party` drops by one and the
  preview holds the next Pokémon; an egg is stored as any other). When the place under the cursor is left empty, the
  cursor stays on it and the preview keeps the stored Pokémon until the cursor moves.
- **Messages that stop an action** come as `boxMessageID`, with the action's state 8 (release) or 3 (store) while on
  screen, and stay in `boxMessageID` after A closes them. In deposit mode (`BoxAppMan_StoreMonAction`,
  `BoxAppMan_CheckReleaseMonValid`, `BoxAppMan_ReleaseMonAction`):

  | Message | When | Seen in the game |
  |---|---|---|
  | 6 "last Pokémon" | storing or releasing the last Pokémon of the team that isn't an egg | yes, both (2026-12-19) |
  | 31 "can't release an egg" | releasing an egg | yes (2026-12-19) |
  | 30 "remove the mail" | storing or releasing a Pokémon holding mail | no: no Pokémon of slot 1 holds mail |
  | 29 "detach the Ball Capsule" | storing or releasing a Pokémon with a Ball Capsule | no: not met in the trace |
  | 13 "the box is full" | choosing a full box in the selector; A or B goes back to the selector | no: no full box |
  | 32 "{nickname} came back!", then 33 "was it worried about you?" | releasing the last Pokémon that knows Surf, Rock Climb or Waterfall: it isn't released | no: not met in the trace |

  Message 5 "party full" belongs to withdraw mode only.
- **Withdraw mode has no team window to choose from** (traced: A on the "Equipo" button shows "¿Cuál eliges?" and nothing opens;
  decompilation `BoxAppMan_CursorOnPartyButtonInputHandler`): the party popup only opens by itself while a withdrawn Pokémon is
  put in the team. The "Sacar" menu belongs to a Pokémon of a box.

## What is on screen: the menu graphics (traced 2026-12-19, ST-70 delivery)

The flags that say what the screen is showing live in the `BoxMenuGraphics`, which is **embedded in the `BoxGraphics`**
(`BoxApplicationManager` +0x114 holds the `BoxGraphics` pointer) at **+0x65F4** of it. Found by diffing dumps for a flag
pair going 0 to 1 when the menu opens; other structures of the `BoxGraphics` also hold the manager and the graphics
pointers (the first one found, at +0x19C, is not it). Offsets of the `BoxMenuGraphics`:

| Offset | What |
|---|---|
| +0x1C | `isMessageBoxOpen` (2 bytes): 1 while a message is drawn. |
| +0x1E | `isMenuOpen` (2 bytes): 1 while a menu is drawn (the Pokémon's, the marks, the Yes/No). |
| +0x34 | `formattedString`, a pointer to a `String`: the message already formatted with its names (`GameString.Read`). Holds the last message after the box closes. |

Frame by frame, with the keys of the Spanish game, the three agree except where said:

- **Menu opens** (A on a Pokémon): the index, count and kind (+0x94, +0x95, +0x97) and the items are set first; the two flags
  go to 1 together, on the frame the action's state becomes 2, with message 0 and its text ("{nickname} está seleccionado")
  already in `formattedString`. The flags stay 1 while the menu changes kind: moving to the marks, to the Yes/No, the kind,
  the count, the message id and the text change **on the same frame**, with no frame of flags at 0 between.
- **Menu closes** (B, or choosing "Dejar"): both flags go to 0 on the same frame; the index, kind and message keep their last
  values. Choosing "Marcar" and leaving the marks closes the Pokémon's menu too: the window is back, not the menu.
- **Marks**: the kind is 4, 8 items, message 1; A on a mark flips its bit in +0x96 the same frame the key is read; the
  selected item moves with +0x94.
- **Release**: A on "Liberar" changes the menu to the Yes/No (kind 0, message 2, 2 items, index 1) on one frame. A
  on "No" (index 1) or B closes the menu and the action. "Sí": both flags go to 0 with the action's state 3; about 105
  frames later (the Pokémon's animation) message 3 appears with `isMessageBoxOpen` 1, `isMenuOpen` 0 and its text in
  `formattedString` ("{nickname} fue liberado"); A on it changes message and text to 4 ("¡Adiós, {nickname}!") on one frame with
  the flag staying 1; A on that sets the flag to 0, and the action clears about 8 frames later.
- **Store**: A on "Dejar" closes the menu (flags 0) and the box selector opens under message 19: **the id and the text change
  one frame before `isMessageBoxOpen` goes to 1**, so the flag decides. The selector is not the menu (`isMenuOpen` stays 0,
  the kind and count keep the Pokémon's menu's values).
- **A message that stops an action** comes straight, with no menu: A on "Dejar" with the last Pokémon of the team shows
  message 6 with `isMessageBoxOpen` 1, `isMenuOpen` 0 and its text on one frame; A on it closes it (flag 0), the action clears.
  Releasing an egg shows message 31 the same way, in place of the release's question.
- **Empty place**: storing the last Pokémon of the window leaves the cursor where it was: section 1, `posInParty` equal to
  the team's count (not the button, 6), `isMonUnderCursor` 0, and the preview keeps the Pokémon that left. Up from it goes to
  the last Pokémon.
- Keys are read one or two frames after they are pressed; moving the menu's index changes +0x94 on that frame, the
  picture a frame or two later.
- Not seen in the saves (decompilation only): messages 30 (mail), 29 (Ball Capsule), 13 (box full), 32 and 33 (it came back).

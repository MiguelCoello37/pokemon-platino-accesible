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

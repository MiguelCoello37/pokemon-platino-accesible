# Starting to surf

[Docs](../index.md) · [Implementation notes](index.md)

Facts found planning [ST-84](../stories/st-84-surf-from-land.md), from pret/pokeplatinum (commit 79f40c4) and hidden
traces of the player's Spanish Platinum (Route 218, map 388, from the side of the landing stage, 2026-12-26). What the
water itself is, and going ashore, are in [surfing](surfing.md).

## What lets the player surf

A facing a surfable tile runs the script of the question only with all of the first three
(`Field_TileBehaviorToScript`, `src/overlay005/field_control.c`); the fourth is asked by the script itself. All are in
the saved game (`SaveData`), whose pages are found as `SavedGame` does: the body at `+0x14`, the page's place in the
table at `+0x20024`.

| What | Where | Traced |
|---|---|---|
| The Fen Badge | Page 1 (`PlayerSave`), byte `0x1E` (`TrainerInfo.badgeMask`), bit 3 | `0x1F`, five badges. With bit 3 cleared, A does nothing. |
| A Pokémon that knows Surf, and isn't an egg (`Party_HasMonWithMove`, `src/unk_02054884.c`) | Page 2 (`Party`): how many at `+4`, the Pokémon from `+8`, each `0xEC` long. Block B: four moves of 2 bytes from 0; the egg is bit 30 of the 4 bytes at `0x10`. Surf is move 57 | Six Pokémon, the fifth with 57. A fainted one counts: the game doesn't look at HP. |
| Not up on a bridge (`PlayerAvatar_CanUseSurf`, `src/overlay005/ov5_021DFB54.c`) | The tile under the player is `0x70` to `0x7D` and their map object is up on it | Not traced. |
| Nobody travelling with the player (`FLAG_HAS_PARTNER`, flag `0x961`) | Page 4 (`VarsFlags`): `0x120` variables of 2 bytes, then the flags; so byte `0x36C`, bit 1 | Set by hand: A says "No puedes usar Surf cuando vas con alguien." and there is no question. |

- The game looks only at the next tile's behaviour, not at whether it is blocked: facing a rock in the sea (`0x8015`)
  it would ask too. A way must go only into water that can be stepped on.
- An object in front takes A first, then a bg event, then the tile (`src/unk_0203C954.c`).

## From A to the water

Frames from the one A goes down in, pressing A four frames and leaving it four:

| Frame | What happens |
|---|---|
| 1 | The overworld is busy with a script: the task's data is a `ScriptManager` (magic `0x3643F`) whose `scriptID` (2 bytes at `+0x0A`) is **10004**, the question of Surf and no other. |
| 3 to 51 | The question is written. |
| 55 | The Yes/No opens, on Yes. |
| 59 | A closes it; "… ha usado Surf" is written. |
| 81 | The message waits for A (text printer state 2); A closes it at 89. |
| 92 to 217 | Surf's own task over the script's (its data isn't a `ScriptManager`): the picture of the Pokémon. |
| 217 | The avatar's state is 2, the player still on land. |
| 219 | The player's map object takes the water's tile; the location follows one frame later. |
| 235 | The script again, 10004, ending. |
| 238 | Nothing runs: the character is the player's, and a direction held moves it at once. |

- A works as soon as the character stands still facing the water, also when it has just been pushed against it running.
- **B answers No**: with B pressed at the question it closes, and the character is the player's again two frames later.
  The walk holds B to run, so it must let it go before.
- A pressed while the question is being written answers nothing.

## Not traced

- Starting under a bridge over water, and up on a bridge beside it.
- The first map or save state with a partner: the flag was set by hand.

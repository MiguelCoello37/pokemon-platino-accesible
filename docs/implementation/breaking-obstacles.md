# Breaking obstacles

[Docs](../index.md) · [Implementation notes](index.md)

Facts found refining [ST-45](../stories/st-45-way-through-obstacles.md), from pret/pokeplatinum (commit 79f40c4,
`res/field/scripts/field_moves.s`) and hidden traces of the player's Spanish Platinum (their slot 1, 2026-12-30). Where
the saved game keeps the badges and the team is in [starting to surf](starting-to-surf.md).

| | Tree to cut | Rock to break |
|---|---|---|
| Script A runs (`FieldMoves_…`) | `CutTree`, **10000**, traced | `Rock`, **10001**, traced |
| Badge | Forest (`BADGE_ID_FOREST`) | Coal (`BADGE_ID_COAL`) |
| Move | Cut, 15 | Rock Smash, 249 |

- The script asks only for the move and the badge. Unlike Surf's, it doesn't look at who travels with the player.
- Without either, A runs the same script and says only that it looks as if it could be cut or broken, with no question
  (traced without each badge).
- An egg that knows the move doesn't count (`ScrCmd_FindPartySlotWithMove`, `src/scrcmd_party.c`).
- A reaches the object only when it and the player are in the same 8 units of height (`sub_0203CA40`,
  `src/unk_0203C954.c`).
- Every tree and rock to break of `res/field/maps/*/events.json` has its script but one: a rock in `stark_mountain_room_3`
  with the same looks and none, which A doesn't break.
- With both, on a rock: "Esta roca parece que se puede partir. ¿Quieres usar Golpe Roca?", the Yes/No on Yes, "… va a
  usar Golpe Roca.", which waits for A, and the rock leaves the map objects: J and L no longer say it.
- In that slot the player has six badges and a Bibarel with Cut, Rock Smash and Strength; the map has 16 obstacles and
  four Poké Balls, and G said "No hay camino" to all four.

## From A to the character being the player's

Hidden traces of slot 1 (map 219, the rock at 7,45, the player at 7,44 looking down), 2026-12-30, pressing A four frames
and leaving it four, only where the game asks. The tree is that same rock with its script (map object + `0x20`) set to
10000 and its looks to 86: no slot has a real tree near. Frames from the last one before A:

| Rock | Tree | What happens |
|---|---|---|
| 3 | 3 | The overworld is busy with the script, whose number stays until the end. The object is paused (`status` bit 6). |
| 7 to 69 | 7 to 59 | The question is written. |
| 73 | 63 | The Yes/No opens, on Yes; A closes it one frame later. |
| 76 | 67 | "… va a usar …" is written. |
| 105 | 91 | The message waits for A (text printer state 2). |
| 110 | 96 | The text box is closed; the Pokémon's picture and the animation follow, in the same script. |
| 256 | 236 | The object's record is free (`status` 0). |
| 328 | 316 | Nothing runs: the character is the player's. A direction held takes the freed tile 3 frames later. |

- A works at once after running into the obstacle.
- **On the bike** it takes the same 328 frames, and the player is still on it.
- **From the water**, looking at a rock put on the shore, A did nothing in 500 frames. The rock was moved there by hand and
  kept its own height, so a real one on a shore isn't traced; land is higher than the water beside it (surfing.md).
- **B answers No**: the character is the player's two frames later and the object stands.

## The tool on the player's game

With the tool traced (`-Tool`, slot 1, 2026-12-30, delivering ST-45): G said the ways through rocks; Shift+G started
surfing, went ashore, broke three rocks on the way to a Poké Ball and said "Has llegado"; on the bike it broke a rock and
stayed on it. With the Coal Badge's bit cleared (bit 0 of the badges, player page + 0x1E) G and Shift+G said "No hay
camino, hace falta la medalla Lignito".

- The walk ended, silent, at each thing the game interrupts it with: the Repel wearing off and a wild Pokémon.
- In that slot the Bicycle is registered: Y mounts it.

A real tree, in Eterna City (`eterna-city-cut-tree`, 2027-01-01): A asks "Parece que puedes cortar este árbol. ¿Deseas
cortarlo?", the Yes/No is on Yes, and after "BIBAREL va a usar Corte." the character walks over its tile. G said "1 arriba, corta
el árbol, 2 arriba…" to what is behind it, and Shift+G cut it, went on and said "Has llegado".

## Not traced

- A real rock seen from the water.
- A with the badge and without the move: the script goes to the same text.

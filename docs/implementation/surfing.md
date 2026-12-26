# Surfing

[Docs](../index.md) · [Implementation notes](index.md)

Facts found refining [ST-83](../stories/st-83-surf-to-selected.md) and
[ST-84](../stories/st-84-surf-from-land.md), from pret/pokeplatinum (commit 79f40c4) and hidden traces of the
player's Spanish Platinum (slot 1, Route 218, map 388, 2026-12-26).

## On the water

- `PlayerAvatar + 0x1C` is 2 while surfing, 0 on foot (traced).
- A step takes 8 frames, as running does. The map object takes the next tile as the step starts, and the location
  follows two frames later or less (traced).
- The sea of Route 218 is behaviour `0x15`; its rocks are blocked tiles (traced).
- A wild battle: a task starts at the end of a step and the player's tile and state stay (traced).
- The sea crosses from one map to the next in places no access lists. In maps 392, 399, 467 and 472 two waters of the same
  map join only through the next one (read in the ROM).

## Going ashore

- Nothing is pressed or asked: holding the direction towards a tile with no collision that isn't water is enough
  (`ov5_021E032C`, `src/overlay005/ov5_021DFB54.c`).
- **It runs a field task** (`ov5_021E03C8`) with a jump of one tile, so the overworld is busy for a moment, which
  today ends a walk. Traced: 17 frames from taking the tile to the next step, against 8 of a step on the water.
- Frame by frame (traced): the task starts with the player's map object still on the water's tile; on the next frame the
  object and the location take the shore's; 15 frames after the task started it is over and the avatar's state is 0, on
  the same frame. A direction held all along goes on walking 3 frames later.
- Route 218's landing stage is behaviour `0x71`, the same as a raised bridge's, but only 8 above the water: the player
  goes ashore onto it from its side (traced, from (102,747) to (103,747)). What tells the two apart is the height, which
  makes a collision (`MAP_OBJ_COLLISION_HEIGHT_CHANGE`). A raised bridge beside water isn't traced.
- In the ROM (every matrix, read 2026-12-26): Route 218's water is at height 8 and its landing stage at 16; the game stops
  a change of 20 or more. Every raised bridge beside water is 24 or more above it, and every open shore tile has a height
  of its own. Some water of matrices 256 and 274 has none, which the game takes as 0. Shallow water (`0x17`) is walked on.

## Starting to surf

- A, facing a surfable tile, asks "¿Quieres hacer Surf?" with Yes/No and the cursor on Yes; then one message that
  waits for A; then the character is one tile into the water, state 2 (traced from the side of the landing stage).
- The question comes only with the badge (`TrainerInfo_HasBadge(info, 3)`) and a Pokémon that knows Surf
  (`Field_TileBehaviorToScript`, `src/overlay005/field_control.c`). Without them A does nothing.
- With someone travelling with the player, a message says they can't surf, and there is no question
  (`res/field/scripts/field_moves.s`).
- Never from a bridge or its end while up on it (`PlayerAvatar_CanUseSurf`).

## Not traced

- Waterfalls: going down one is a task of its own that starts on being pushed down it (`ov5_021E04A8`).
- A trainer on the water.

# The Veilstone Gym's punching bags and tyres

[Docs](../index.md) · [Implementation notes](index.md)

Facts found refining [ST-73](../stories/st-73-veilstone-gym-bags.md), from pret/pokeplatinum (commit 79f40c4)
and hidden traces of the player's Spanish Platinum (slot 1, 2026-12-25). The gym is map 133, one land of 32×32 tiles.

## In the map objects

- Bags and tyres are [map objects](map-objects.md) with `localID` 253 (all of them), `graphicsID` 8192
  (`OBJ_EVENT_GFX_INVISIBLE`) and `status` `0x104221`: **the hidden flag (`0x200`) is set**, although the game draws
  them with a renderer of its own. What skips hidden objects skips them, so today the way of G goes through them.
- The `s32` at `0x38` of the record is 1 for a bag and 0 for tyres (seen in all twenty).
- On coming in, bags at (3,10) (4,22) (8,7) (8,20) (15,26) (16,10) (20,17) (21,24) (23,11); tyres at (3,21) (8,10)
  (8,12) (8,14) (12,7) (12,10) (19,10) (20,11) (20,26) (22,7) (23,28). The tables in `gym_features.c:2952-2976` have
  z + 2; the game takes 2 away.
- A bag's current tile changes once, when it stops, not tile by tile; its initial tile stays. Tyres knocked down
  free their record, a few frames after the bag stops.

## The rails

`sVeilstoneTileBehaviors` (`gym_features.c:2985`), in the game's code and not in the land's terrain, says by tile
where a bag can be (1: it can't) and where it stops; `VeilstoneGym_GetTileFlags` and
`VeilstoneGym_CalculateDistanceBagWillTravel` (`:3198-3254`) say how far a hit sends it. A bag stops before a tile it
can't be on, before tyres, which it knocks down, or on a stop tile (4). With the tyres already next to it, it doesn't
move and they stay.

## Hitting

- Walking against a bag hits it, in the direction the player faces. A does nothing; a tap that only turns the
  player towards the bag doesn't hit it. The player stays where they are.
- Traced: (15,26) hit to the right went to (19,26) and the tyres at (20,26) were gone; (8,20) hit up went to (8,17),
  knocking nothing down; (15,26) hit down stayed.
- Leaving to Veilstone City and coming back put the bag and the tyres where they started.
- With these rules and the ROM's terrain (land 235), a search opens the way to Maylene in 12 hits at least.

## A hit, frame by frame

Traced on 2026-12-25 from slot 1, planning ST-73. Frames count from the one the direction is first held.

- The running task (`FieldSystem + 0x10`) is set on frame 8: the character faces the bag on frame 2 and the hit comes 6
  frames later. The task's data are at the pointer in task `+ 0x0C`, a `VeilstoneGym_BagAnimation`: state `0x00`,
  direction `0x08` (as `facingDir`), the bag's tile at the start `0x0C` and `0x10`, the tiles it will travel `0x1C`
  (from the decompilation, not looked at). The direction and the tile are right from the first frame of the task, also
  for a bag that doesn't move.
- (15,26) hit to the right: its current tile became (19,26) on frame 131, the tyres' record was free on 229 and the
  task was over on 237. (23,11) hit down went 16 tiles, to (23,27): 323, 421 and later than 458.
- A hit that sends a bag far (over 4 tiles, 3 upwards) adds an object for the camera, invisible and hidden, with
  `localID` 0, which moves while the task runs.
- A bag that doesn't move (hit down): the task lasts 107 frames. With the direction still held, the next hit starts 3
  frames later.
- Opening a screen from the start menu and coming back left the bags and tyres as they were, the moved bag with its
  initial tile.

## Getting next to a bag without hitting it

- Turning to the bag **in motion** hits it: walking up to (14,26) and holding right, the character faces the bag at the
  end of the step and the hit comes in the next frame, with the direction already let go. The same running.
- With nothing held between the two for 16 frames walking, or 8 running, the turn doesn't hit it; with 14 and 6 it does.
- Arriving already facing the bag (up to (15,27)) and letting go as the last step starts doesn't hit it, walking or
  running.
- Writing the character's tile in memory before walking (the kit's `put`) breaks collisions: the character walked into
  the bag's tile. Walk there from the slot's own place, (14,26).

## The puzzle as a search

A throwaway search on 2026-12-25, planning ST-74, over the rails, the ROM's terrain (land 235) and who stands in the gym.
A state is where the bags are, which tyres are left and which part of the floor the player can walk.

- From coming in: 12 hits, found after 7,326 states. 23,377 states can be reached, the furthest 13 hits from the open
  way, and all of them have a way: no order of hits shuts it.
- The first hit is the bag at (15,26) to the right, the only best one; later on, 5 of the 12 have more than one.
- The trainers walk up to the player and stay there: (15,23) up to 2 tiles right or up, (16,14) 1 any way, (2,9) 1 down
  or left, (11,13) up to 3 down. None of those moves alone, nor 135 of the 300 combinations, leaves a state without a way.
- The walkable floor has only two behaviours: 0 and the exit mat's (`0x65`).

## Following the hints (ST-74)

Traced on 2026-12-25 from slot 1, half cleared. `put` behind the bag, hold the direction 30 frames and wait 600: with
260, a bag that travels 5 tiles is still in the game's task and V rightly says "Ahora no".

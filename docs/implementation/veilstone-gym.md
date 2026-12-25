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
  knocking nothing down; (15,26) hit down stayed. Not traced: the swing of a bag that doesn't move, frame by frame.
- Leaving to Veilstone City and coming back put the bag and the tyres where they started.
- With these rules and the ROM's terrain (land 235), a search opens the way to Maylene in 12 hits at least.

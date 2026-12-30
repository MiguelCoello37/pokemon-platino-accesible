# The Snowpoint Gym's ice and snowballs

[Docs](../index.md) · [Implementation notes](index.md)

Facts found refining [ST-97](../stories/st-97-snowpoint-gym-ice.md), from pret/pokeplatinum (commit 79f40c4)
and hidden traces of the player's Spanish Platinum (slot 1, 2026-12-31). The gym is map 167, one land (234) of 32×32
tiles. The player comes in by (11,28), and slot 1 was at (11,25).

## The floor

- Ice is behaviour `0x20` (`TILE_BEHAVIOR_ICE`): 485 tiles that can be walked. The rest of the floor, `0x00`, is snow, where
  a slide stops. The stairs are `0x49`, which can't be crossed up or down, and `0x4A`, left or right; they aren't ice either.
- The heights are the land's BDHC ([pastoria-gym.md](pastoria-gym.md)), in units of 16 a tile: 48 round the edge, 32, 16
  and 0 towards the middle, 64 by the Leader. Between two of them there is a slope one tile wide, at 40, 24, 8 and 56 at its
  centre.

## A slide

`PlayerAvatar_TileMove_Ice` (`src/player_move.c`) runs on each ice tile. From rest, a push is a normal step, with speed 0;
if it ends on ice, on each tile:

1. With speed 1 or more, a snowball on the next tile is deleted (`ov5_021E06A8`, `src/overlay005/ov5_021DFB54.c`: map objects
   with looks `0x76`), and the slide goes on through it.
2. The slope of the tile under the character, 4 units ahead of its centre, says if it goes up or down.
3. If the next tile is shut (a wall, a one-way tile, a person, a snowball): the character stops. On a slope going up, they
   go back one tile and stop there.
4. Otherwise the speed takes 1 going up and gains 1 going down, up to 3. Below 0, the character goes back one tile and stops
   there.

The speed is `PlayerAvatar + 0x24`. It goes back to 0 on stopping and on any tile that isn't ice. Running (B) changes only
the first step: ten slides were the same with it.

A slide going up from rest at the foot of a slope therefore ends where it started. A character at rest on a slope who is
pushed down gets no speed from it.

## The snowballs

19 map objects with looks 118 and local ids 8 to 26: (9,4) (9,8) (10,8) (10,15) (10,21) (11,8) (11,11) (11,14) (11,16) (12,8)
(12,18) (12,21) (13,4) (13,8) (17,17) (17,18) (17,19) (17,20) (20,23). A broken one leaves the map objects; coming in again
puts it back.

From (11,25) with all of them standing, there is no way to stop next to eight of them while they stand: (10,8) (10,21)
(12,8) (12,21) (17,18) (17,19) (17,20) and (20,23). No slide breaks the last one, nor (9,4) and (13,4).

## The puzzle

- A throwaway simulation with these rules went through every state from coming in: 34,222, a place at rest and the snowballs
  left. The Leader, at (11,3), can be reached from all of them, in 41 pushes at most.
- From (11,25) the Leader takes 33 pushes. The one over the fewest tiles, 197, breaks 10 snowballs and passes the trainer at
  (3,6), who stops the character at (4,6). Another of 33 pushes, starting left, breaks 8 and meets nobody: it was slid
  whole in the real game, and each push ended on the tile the simulation said.
- Trainers see one tile ahead. Those at (3,6), (17,3), (21,9), (18,15), (5,16) and (2,13) are 6, and the guide is at (12,27).

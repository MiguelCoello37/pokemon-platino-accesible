# Breaking obstacles

[Docs](../index.md) · [Implementation notes](index.md)

Facts found refining [ST-45](../stories/st-45-way-through-obstacles.md), from pret/pokeplatinum (commit 79f40c4,
`res/field/scripts/field_moves.s`) and hidden traces of the player's Spanish Platinum (their slot 1, 2026-12-30). Where
the saved game keeps the badges and the team is in [starting to surf](starting-to-surf.md).

| | Tree to cut | Rock to break |
|---|---|---|
| Script A runs (`FieldMoves_…`) | `CutTree`, 10000 by its order; not traced | `Rock`, **10001**, traced |
| Badge | Forest (`BADGE_ID_FOREST`) | Coal (`BADGE_ID_COAL`) |
| Move | Cut, 15 | Rock Smash, 249 |

- The script asks only for the move and the badge. Unlike Surf's, it doesn't look at who travels with the player.
- Without either, A says only that it looks as if it could be cut or broken, with no question.
- With both, on a rock: "Esta roca parece que se puede partir. ¿Quieres usar Golpe Roca?", the Yes/No on Yes, "… va a
  usar Golpe Roca.", which waits for A, and the rock leaves the map objects: J and L no longer say it.
- In that slot the player has six badges and a Bibarel with Cut, Rock Smash and Strength; the map has 16 obstacles and
  four Poké Balls, and G said "No hay camino" to all four.

## Not traced

- Cutting a tree, and each frame from A to the character being the player's again.
- A without the move or the badge.

---
id: ST-94
state: pending
---
# ST-94 — The way G says and the walk of Shift+G push rocks

[Docs](../index.md) · [Stories](index.md)

As a player, I want the way of G and the walk of Shift+G to push the rocks that
can be pushed when they shut the way, so that I get through where a sighted
player would move them.

Depends on ST-45.

Asked for by the user on 2026-12-30. The game lets a rock be pushed once Strength
is in use, which it forgets on changing map (pret/pokeplatinum, commit `79f40c4`,
`src/field_map_change_flags.c`). A pushed rock stays on the map, so a wrong push
can shut the way.

## Acceptance criteria

1. When the player can use Strength, the way can push a rock, and says where and
   which way. [DOUBT: in which words?]
2. Without Strength or its badge, G says what is missing, as ST-45 does.
3. Shift+G pushes the rocks where the way says and goes on.

[DOUBT: does it solve rooms where several rocks must be pushed in order, or only a
rock pushed straight out of the way?]

[DOUBT: what does G say once a rock has been pushed where it shuts the way for
good?]

[DOUBT: are the way and the walk one story, or two?]

## Out of scope

- Cutting trees and breaking rocks: [ST-45](st-45-way-through-obstacles.md).

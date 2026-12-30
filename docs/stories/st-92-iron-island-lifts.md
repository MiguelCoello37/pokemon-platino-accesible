---
id: ST-92
state: pending
---
# ST-92 — In Iron Island's cave, Shift+G and G take the lifts that lead to what is selected

[Docs](../index.md) · [Stories](index.md)

As a player, I want Shift+G to ride the lifts of Iron Island's cave on its way to
what I have selected, and G to say that same way, so that I can cross the cave
without having to see where each lift goes.

Depends on ST-43, ST-63 and ST-91.

Three rooms of the cave have one lift each, between two heights of the same room:
B1F's right room, B2F's left room and B3F. Stepping on it takes the player to the
other height, up or down, and it stays there. They aren't the Canalave Gym's
lifts: the game moves them with other code (pret/pokeplatinum, commit `79f40c4`,
`src/platform_lift.c`), and keeps which height the lift is at in the saved game's
map features. Asked for by the user on 2026-12-30, from the save state in slot 1.

## Acceptance criteria

1. In those rooms, Shift+G walks to what is selected at either height, riding the
   lift when its way needs it, and ends as any walk does (ST-63).
2. When the lift starts moving during the walk, the player hears "Ascensor sube" or
   "Ascensor baja" ("Lift goes up", "Lift goes down"), as in ST-91.
3. G says the same way, the ride after the steps that lead onto the lift, in the
   same words.
4. The way counts on the lift where it is now, at the height where the player left
   it.

[DOUBT: can the player be at one height with the lift at the other? If so, what
does G say of what only the lift reaches?]

[DOUBT: does a companion, such as Riley, change the ride or the walk after it?]

[DOUBT: ST-91's other rules, such as a direction during a ride stopping the walk,
probably hold here too; confirm when refining.]

## Out of scope

- The Pokémon League's lifts: [ST-93](st-93-pokemon-league-lifts.md).
- The lift among what J, K and L go through.
- Saying a ride the player takes on their own, without Shift+G.

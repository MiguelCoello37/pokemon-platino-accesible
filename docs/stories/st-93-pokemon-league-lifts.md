---
id: ST-93
state: pending
---
# ST-93 — In the Pokémon League, Shift+G and G take the lift that leads to the next room

[Docs](../index.md) · [Stories](index.md)

As a player, I want Shift+G to ride the lifts between the rooms of the Pokémon
League on its way to the next door, and G to say that same way, so that I get from
one battle to the next without having to see the lift.

Depends on ST-92.

Five small maps of the League have a lift each: those that lead to Aaron's,
Bertha's, Flint's, Lucian's and the Champion's rooms. The game moves them with the
same code as Iron Island's (pret/pokeplatinum, commit `79f40c4`,
`src/platform_lift.c`), but they only go up, and only once each time the player
comes in. Asked for by the user on 2026-12-30.

## Acceptance criteria

1. In those maps, Shift+G walks to the door selected at the other height, riding
   the lift, and ends as any walk to a door does (ST-63).
2. When the lift starts moving during the walk, the player hears "Ascensor sube"
   ("Lift goes up"), as in ST-91.
3. G says the same way, the ride after the steps that lead onto the lift, in the
   same words.

[DOUBT: what do G and Shift+G do there today? Not traced: there is no save state in
the League yet.]

[DOUBT: once the lift is up, what does G say of the door the player came in by,
which the lift no longer goes back to?]

## Out of scope

- The lift in the Champion's room: the game walks the character onto it and rides
  it by itself, after the battle.
- Iron Island's lifts: [ST-92](st-92-iron-island-lifts.md).
- Saying a ride the player takes on their own, without Shift+G.

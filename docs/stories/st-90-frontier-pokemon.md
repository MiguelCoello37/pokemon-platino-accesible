---
id: ST-90
state: pending
---
# ST-90 — Hear the team screen when choosing the Pokémon for the Battle Frontier

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear which Pokémon I have chosen for the Battle Frontier
and in which order, so that I enter with the ones I want.

Depends on ST-87.

The [team screen](../glossary/team-screen.md) asks for several Pokémon in order,
shows for each its place, that it isn't chosen or that it can't enter, and has a
second button to confirm (`applications/party_menu` in `pret/pokeplatinum`).

## Acceptance criteria

1. When the screen appears and when the selection moves, the player hears the
   Pokémon with the word that says its place, that it isn't chosen or that it can't
   enter.
2. The menu of the chosen Pokémon is heard with its question, as in
   [ST-87](st-87-choose-a-pokemon.md).
3. The buttons to confirm and to leave are heard by their words.
4. When the team can't be confirmed, what the game says is heard, and T says it
   again.

[DOUBT: what is heard right after choosing or taking out a Pokémon.]

[DOUBT: not seen in the player's game yet: it needs a save state at the Battle
Frontier.]

## Out of scope

- The battles and the other screens of the Battle Frontier.
- The Union Room, which uses the same screen.

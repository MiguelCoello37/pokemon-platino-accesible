---
id: ST-89
state: pending
---
# ST-89 — Hear the team screen when choosing a Pokémon for a contest

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear which of my Pokémon can enter a contest as I go
through them, so that I enter with the one I want.

Depends on ST-87.

The [team screen](../glossary/team-screen.md) shows, in the place of the HP,
whether each Pokémon can enter, and a menu for the chosen one: to enter, its data
and leaving; without the first when it can't (`applications/party_menu` in
`pret/pokeplatinum`).

## Acceptance criteria

1. When the screen appears and when the selection moves, the player hears the
   Pokémon with the word that says whether it can enter, as the TMs' word in
   [ST-87](st-87-choose-a-pokemon.md).
2. The menu of the chosen Pokémon is heard with its question, as in ST-87.

[DOUBT: not seen in the player's game yet: it needs a save state at a contest's
reception.]

## Out of scope

- The contest itself.

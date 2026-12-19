---
id: ST-68
state: implemented
date: 2026-12-19
scenarios: tests/features/pc-party.feature
plan: docs/plans/core/st-68-pc-party.md
---
# ST-68 — Hear the team in the PC

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear each Pokémon of my team as I move through it in the PC, so that I know whom I carry and what they hold before I leave them in a box.

Depends on ST-52.

**Plans:** [core](../plans/core/st-68-pc-party.md)

The PC's box screen opens a window with the team (up to six Pokémon in two
columns) and a button to leave it, while the selected Pokémon's data shows
beside it: the name, the Pokédex number, the level, the gender and the item it
holds, or "Ningún objeto" (`applications/pc_boxes` in `pret/pokeplatinum`).
In the deposit mode the window is open from the start, and the button or B asks
"¿Continuar operaciones?" without closing it; in the other modes it opens when
the player asks for it from the box screen and closes with the button or with B.
The team window is heard in every mode (user, 2026-12-19).

## Gherkin

- [tests/features/pc-party.feature](../../tests/features/pc-party.feature)

## Acceptance criteria

1. When the team window opens, the player hears the selected Pokémon:
   "Starly, nivel 20, hembra, sin objeto, 1 de 6" ("Starly, level 20, female, no
   item, 1 of 6"). The name and the gender are said as in
   [ST-52](st-52-party-screen.md). It is heard once while nothing moves.
2. A Pokémon that holds an item says its name: "Starly, nivel 20, hembra, lleva
   Baya Aranja, 1 de 6" ("..., holds Oran Berry, ...").
3. An egg is heard as "Huevo" with its position, and nothing else.
4. When the selection moves, the player hears only the new entry, interrupting
   what was being spoken. Empty places of the window are never selected.
5. The button that leaves the window is heard as "Volver" ("Back"), a word of
   ours because the button is a picture the game shows as "SALIR", with no
   position.
6. T says the selected entry again, interrupting what was being spoken.
7. When the window closes (the cursor goes back to the box, or the PC ends), what
   is being spoken of it stops and T says nothing of it.
8. (no scenario: checked by ear, the game's text can't enter the repository) With the player's Spanish Platinum, the team window is heard from one Pokémon to the button that leaves, with an item and with an egg, and T.

## Scenario delta

- + tests/features/pc-party.feature: The team window says the selected Pokémon with its data and position
- + tests/features/pc-party.feature: A Pokémon of the team window that holds an item says which
- + tests/features/pc-party.feature: An egg of the team window is heard as an egg
- + tests/features/pc-party.feature: Moving in the team window says only the new Pokémon
- + tests/features/pc-party.feature: The button that leaves the team window is heard by its word
- + tests/features/pc-party.feature: T says the selected Pokémon of the team window again
- + tests/features/pc-party.feature: Closing the team window stops it being spoken

## Out of scope

- The boxes: their places, their names and changing box, and the Pokémon in them.
- The menu of a Pokémon (move, summary, release…), picking one up and leaving it in a box.
- The Pokédex number, which the screen shows beside the Pokémon.
- The buttons of the box screen behind the window, such as closing the PC.
- Withdrawing from, and the PC's other modes, beyond the team window that every mode shows: [proposals](../proposals/index.md).

## Retro

- Corrections: the user chose to start with the team window only, and to hear everything it shows (name, level, gender, item); in delivery, to read it in every mode, to say an entry only when the cursor moves, and to rewrite the story's text.
- Repeated questions: none.
- Escaped: the preview of the selected Pokémon lags the cursor by a frame, so the first by-ear check heard one Pokémon's name with another's item. The generic review had flagged it and it was left for the ear.
- Gates: `scripts/sanchin check`, `scripts/check --no-pending`, `scripts\windows-checks.ps1`.
- Friction: the story and plan assumed the window closes with B; in deposit mode it doesn't. The user, by ear, asked for the menu of a Pokémon (A on it), which the story leaves out.

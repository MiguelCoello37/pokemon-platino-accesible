---
id: ST-13
state: implemented
date: 2026-12-26
scenarios: tests/features/main-menu.feature
plan: docs/plans/core/st-13-main-menu.md
---
# ST-13 — Hear the title screen and the main menu

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the title screen and the main menu, so that I
know when the game is ready and choose between continuing my game and
starting another.

Depends on ST-09.

**Plans:** [core](../plans/core/st-13-main-menu.md)

The title screen writes only "PULSA START", which blinks; Start or A leave it.
If nothing is pressed for a while the game shows the opening again and comes
back. With no saved game there is no [main menu](../glossary/main-menu.md): the
title screen leads straight to Professor Rowan. With one, the menu always has
CONTINUAR, selected when it appears, PARTIDA NUEVA, CONFIG. DE LA CWF DE NINTENDO
and CONFIGURACIÓN DE MENSAJES DE Wii. Others appear between them only when
available: REGALO MISTERIOSO, CONECTAR CON RANGER, TRANSFERIR DESDE the Game Boy
Advance game inserted, and CONECTAR CON Wii. The selection doesn't go round.
CONTINUAR shows the player's name, the time played, the badges and, once the
player has the Pokédex, how many Pokémon they have seen. Choosing PARTIDA NUEVA
opens a full-screen warning: the new game can't be saved, how to erase the one
saved, A to begin and B to go back (`src/main_menu/main_menu.c` and
`src/applications/title_screen.c` in `pret/pokeplatinum`; the Spanish names, from
the player's ROM).

## Gherkin

- [tests/features/main-menu.feature](../../tests/features/main-menu.feature)

## Acceptance criteria

1. When the title screen asks for Start, the player hears "Pulsa Start", once
   although the text blinks, and again when the title screen appears again: back
   from the opening or from the main menu. T says it again, interrupting what was
   being spoken.
2. When the main menu appears, the player hears the selected option and its
   position among the options shown, interrupting what was being spoken. It is
   heard once while nothing moves, and again when the menu appears again.
3. "Continuar" is heard with its data in the order of the screen and the position
   at the end: "Continuar. Jugador AA, tiempo de juego 11:17, medallas 3, Pokédex 94.
   1 de 4". Without the Pokédex, that part isn't said. It is heard whole each time
   the option is selected.
4. The other options are heard by the game's name and the position: "Partida nueva,
   2 de 4". "CONFIG. DE LA CWF DE NINTENDO" is heard with its words whole:
   "Configuración de la Conexión Wi-Fi de Nintendo, 3 de 4".
5. When the selection moves, the player hears the new option, interrupting what
   was being spoken. Pressing past either end says the same option again,
   interrupting what was being spoken, as in the lists of ST-09.
6. T says the selected option again, whole, interrupting what was being spoken.
   Once the menu has closed, T no longer says it.
7. When the player chooses "Partida nueva" and the game's warning appears, the
   player hears it whole, once, with what A and B do, interrupting what was being
   spoken. While it is on screen, T says the whole warning again, and not the option.
8. When the player goes back from the warning with B, the player hears the selected
   option again: "Partida nueva, 2 de 4", interrupting what was being spoken.
9. When the player leaves the title screen, chooses an option, goes back to the title
   screen, or begins the adventure from the warning, what was being spoken of that
   screen stops, and T no longer says it.
10. (no scenario: checked by ear, the game's text can't enter the repository) With
    the player's Spanish Platinum, from the save state in BizHawk's slot 3 (the main
    menu with "Continuar" selected), the four options are heard going down and up and
    past both ends, with T; then the warning of "Partida nueva", with T, and the way
    back with B; then B to the title screen, "Pulsa Start" once, and Start to the
    menu again.

## Scenario delta

- + tests/features/main-menu.feature: The title screen's text is heard once although it blinks
- + tests/features/main-menu.feature: The title screen is heard again when it appears again
- + tests/features/main-menu.feature: T says again what the title screen asks for
- + tests/features/main-menu.feature: Leaving the title screen stops its text being spoken
- + tests/features/main-menu.feature: The main menu says Continue with the saved game's data
- + tests/features/main-menu.feature: Without the Pokédex, Continue doesn't say it
- + tests/features/main-menu.feature: The main menu is heard again when it appears again
- + tests/features/main-menu.feature: Moving in the main menu says the new option
- + tests/features/main-menu.feature: The position counts the options shown
- + tests/features/main-menu.feature: Moving in the main menu interrupts the option being spoken
- + tests/features/main-menu.feature: Pressing past the end of the main menu says the same option again
- + tests/features/main-menu.feature: T says the selected option of the main menu again
- + tests/features/main-menu.feature: Choosing New Game says the whole warning
- + tests/features/main-menu.feature: T says the warning again and not the option
- + tests/features/main-menu.feature: Going back from the warning says the option again
- + tests/features/main-menu.feature: Beginning the adventure stops the warning being spoken
- + tests/features/main-menu.feature: Leaving the main menu stops the option being spoken
- + tests/features/main-menu.feature: T doesn't say an option once the main menu has closed

## Out of scope

- The opening sequence, and the title screen's buttons to erase the saved game (up,
  SELECT and B) with the screen they open.
- The screens behind the other options of the main menu.
- The game's notices over the main menu that a Mystery Gift or a Pokémon Ranger
  has been found, or that the Nintendo WFC user information was erased, and an
  option that appears while the menu is open: they need another console or
  accessory near. The options themselves are heard (criterion 4).
- T when the game's memory can't be read:
  [ISSUE-02](../issues/issue-02-lists-unreadable-memory.md).

## Retro

- Corrections: the user wants the position in this menu, unlike in the start menu (ST-17),
  where they chose not to hear it; and after the data of
  "Continuar", not before.
- Repeated questions: the position has now been asked for each menu.
- Escaped: the draft forgot the warning of "Partida nueva"; the decompilation showed it.
- Gates: `scripts/sanchin check`.
- Friction: none; the save state, the decompilation and the ROM's texts answered both
  doubts of the draft before asking.

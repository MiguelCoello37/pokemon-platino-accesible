---
id: ST-17
state: ready
holder: tech-lead-st-17
scenarios: tests/features/menus.feature
plan: docs/plans/core/st-17-start-menu.md, docs/plans/tool/st-17-start-menu.md
---
# ST-17 — Hear the start menu

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the selected option of the menu that X opens, so
that I open the Pokédex, my Pokémon or the Bag without guessing.

Depends on ST-08 and ST-09.

**Plans:** [core](../plans/core/st-17-start-menu.md), [tool](../plans/tool/st-17-start-menu.md)

The game opens the [start menu](../glossary/start-menu.md) on the last option
used, shows only the options available at that moment, and goes round: up on
the first option selects the last. It always has at least four options, the
number from which it goes round, so no press leaves the selection still
(`start_menu.c` in `pret/pokeplatinum`).

## Gherkin

- [tests/features/menus.feature](../../tests/features/menus.feature)

## Acceptance criteria

1. When the start menu appears, the player hears the name of the selected
   option ("Bolsa"), interrupting what was being spoken. It is heard once
   while nothing moves, and again when the menu appears again: opened with X,
   or on the way back from a screen such as the Bag.
2. When the selection moves, the player hears the new option, interrupting
   what was being spoken; also when it goes round from one end to the other.
3. The option's position is never said in the start menu. The lists of
   Rowan's questions still say it (ST-09).
4. The option that opens the trainer card, where the game writes only the
   player's name next to a picture of the card, is heard as the name and what
   the picture shows: "Lucas, ficha de entrenador" ("Lucas, trainer card").
5. With the start menu on screen, T says the selected option again,
   interrupting what was being spoken. Once the menu has closed, T no longer
   says it.
6. When the player closes the menu (X, B or its exit option) or chooses an
   option, the option being spoken stops, and the project says nothing about
   the menu closing.
7. (no scenario: checked by ear, the game's text can't enter the repository)
   With the player's Spanish Platinum, from the save state in BizHawk's slot 3
   (the player's house), this is heard opening the menu, going round it in
   both directions, coming back from an option's screen and closing it.

## Scenario delta

- + tests/features/menus.feature: The start menu says its selected option without its position
- + tests/features/menus.feature: Opening the start menu interrupts what is being spoken
- + tests/features/menus.feature: A start menu option is heard once while nothing moves
- + tests/features/menus.feature: The start menu is heard again on the way back from another screen
- + tests/features/menus.feature: Moving around the start menu says the new option at once
- + tests/features/menus.feature: The trainer card is heard with the player's name
- + tests/features/menus.feature: T repeats the selected option of the start menu
- + tests/features/menus.feature: T says only the start menu's option
- + tests/features/menus.feature: T doesn't say a start menu option once the menu has closed
- + tests/features/menus.feature: Closing the start menu stops the option being spoken
- + tests/features/menus.feature: Choosing in the start menu stops the option being spoken

## Out of scope

- The screens each option opens: the Pokédex, the party, the Bag, the trainer
  card and the options each need their own stories.
- The Yes/No when saving ([ST-18](st-18-overworld-yes-no.md)). Until then the
  player doesn't hear which answer is selected.
- The number of Balls left, which the menu also shows in the Safari Zone and
  in Pal Park.

## Retro

- Corrections: the product owner recommended "Menú cerrado" on closing; the
  user chose silence. The product owner carried the position over from ST-09
  without asking; the user doesn't want it in this menu, only in Rowan's lists
  and in dialogues.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: the installed plugin's `scripts/sanchin` has Windows line endings
  and doesn't run in WSL; the one in the sanchin repository does.

---
id: ST-70
state: pending
holder: product-owner
scenarios: tests/features/pc-menu.feature
---
# ST-70 — Hear the menu of a Pokémon of the team in the PC

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the menu that opens when I choose a Pokémon of my team in the PC, so that I deposit, mark or release it knowing what I am choosing.

Depends on ST-68.

**Mode covered (user, 2026-12-19): deposit only**, and only for a Pokémon of the
team window. The game's withdraw mode has no team window to choose from (its
"Sacar" menu belongs to a Pokémon that lies in a box), and the PC's other modes
(move Pokémon, move items, compare) are silent as before.

Choosing a Pokémon (A on it) in the team window opens a menu under the game's
message "{name} está seleccionado". It offers store ("Dejar"), summary
("Datos"), marks ("Marcar"), release ("Liberar") and cancel ("Salir")
(`BoxMenu_FillTopLevelMenuItems` in `pret/pokeplatinum`). Marks open a menu of
their own, and releasing asks a Yes/No. Choosing "Dejar" doesn't write a
"deposited" message: it opens a selector of boxes under the question "¿Dejar en
qué caja?" ([the PC in memory](../implementation/pc-boxes.md)).

## Gherkin

- [tests/features/pc-menu.feature](../../tests/features/pc-menu.feature)

## Acceptance criteria

1. When the menu of a Pokémon appears, the player hears the selected option
   with its position, interrupting what was being spoken: "Depositar, 1 de 5"
   ("Store, 1 of 5"). The game's message under the menu, "{name} está
   seleccionado", is a statement, not a question: it is not spoken (user,
   2026-12-19).
2. When the selection moves, the player hears only the new option, interrupting
   what was being spoken. T says the selected option again.
3. The menu of the marks is heard with the game's message under it ("Marca tu
   Pokémon"), and each mark says whether it is set: "Círculo, marcado, 1 de 8" ("Circle, set, 1 of 8"). The pictures have
   no words in the game: the marks' names are ours; "Vale" and "Salir" are the
   game's. When a mark is toggled, the player hears the mark again with its new
   state.
4. When the player chooses to release, they hear the game's question and the
   Yes/No with the selected answer and its position, as any other Yes/No of the
   PC.
5. When the player chooses to store, they hear the game's question "¿Dejar en
   qué caja?" and nothing else of the box selector: the boxes' names and moving
   between boxes are not covered. When the Pokémon has been left, the player
   hears the one now selected (AC 7).
6. What the game writes after releasing ("{name} fue liberado", then "¡Adiós,
   {name}!") and what it writes to stop an action (the team is full, it is the
   last Pokémon, the box is full, an egg can't be released) is heard, and T says
   it again while it is on screen.
7. When the menu closes and the team window is back, the player hears the
   selected Pokémon again, as in [ST-68](st-68-pc-party.md); when a Pokémon has
   left the team, the one now selected.
8. When the menu closes, what is being spoken of it stops and T says nothing of
   it.
9. (no scenario: checked by ear, the game's text can't enter the repository) With the player's Spanish Platinum, the menu, the marks, releasing (cancelled) and storing up to the box question are heard.

## Scenario delta

- + tests/features/pc-menu.feature: The menu of a Pokémon of the PC is heard without its statement
- + tests/features/pc-menu.feature: Moving in the menu of the PC says the new option
- + tests/features/pc-menu.feature: The marks of a Pokémon are heard with their state
- + tests/features/pc-menu.feature: Releasing a Pokémon asks and is heard
- + tests/features/pc-menu.feature: Storing a Pokémon says the question of the boxes
- + tests/features/pc-menu.feature: What the PC writes after releasing is heard
- + tests/features/pc-menu.feature: Closing the menu of the PC says the Pokémon again
- + tests/features/pc-menu.feature: Closing the menu of the PC stops it being spoken

## Out of scope

- The PC's withdraw mode and the menu of a Pokémon that lies in a box: for the boxes' story. [Proposals](../proposals/index.md).
- The PC's other modes (move Pokémon, move items, compare): each has its own menu, with the Pokémon in the hand, and the one that moves items has an item menu.
- The box selector's contents: the boxes' names and moving between them.
- What "Datos" opens, the summary screen, and the way back from it.
- The menu of the box's header (jump, wallpaper, name).

## Notes for planning

The trace of the menu is done ([the PC in memory](../implementation/pc-boxes.md)):
when it is open, the selected option, the message, the marks' state, the
Yes/No and what happens to the window. The plan checks the rest, if it needs it,
with the same hidden traces: the messages that stop an action, which the trace
took from the decompilation only. "¡Adiós, {name}!" takes its name from the
message's template, not from memory the core can find; the plan decides where
the name comes from.

If the story doesn't fit one increment, the marks and the release confirmation
are what splits off first.

## Retro

- Corrections: the user chose to cover deposit only (withdraw has no team window), to hear only the box question after "Dejar", to hear the release messages, the messages that stop an action and the marks, and not to hear "{name} está seleccionado".
- Repeated questions: none.
- Escaped: none yet.
- Gates: `scripts/sanchin check`.
- Friction: the `sanchin` plugin wasn't installed in the desktop app, so the product-owner skill was read from its plugin cache.

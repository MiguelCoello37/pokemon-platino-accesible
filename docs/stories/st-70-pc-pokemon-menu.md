---
id: ST-70
state: implemented
date: 2026-12-19
scenarios: tests/features/pc-menu.feature
plan: docs/plans/core/st-70-pc-pokemon-menu.md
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

**Plans:** [core](../plans/core/st-70-pc-pokemon-menu.md)

## Gherkin

- [tests/features/pc-menu.feature](../../tests/features/pc-menu.feature)

## Acceptance criteria

1. When the menu of a Pokémon appears, the player hears the selected option,
   with the game's own label, and its position, interrupting what was being
   spoken: "Dejar, 1 de 5" ("Store, 1 of 5") in the Spanish game. The scenarios
   use invented labels ("Depositar"), as every text of the game in them. The game's message under the menu, "{name} está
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
   qué caja?" and nothing else of the box selector but the message of a full
   box (AC 6): the boxes' names and moving between boxes are not covered. When the Pokémon has been left, the player
   hears the one now selected (AC 7).
6. Every message the PC writes while storing or releasing is heard, and T says
   it again while it is on screen (user, 2026-12-19): after releasing,
   "{name} fue liberado" and then "¡Adiós, {name}!"; when the released Pokémon
   comes back instead (it is the last one that knows Surf, Rock Climb or
   Waterfall), the game's "came back" message and its question after it; and
   the messages that stop an action: it is the last Pokémon (storing or
   releasing), an egg can't be released, the mail must be removed, the Ball
   Capsule must be detached, and the box chosen in the selector is full.
7. When the menu closes and the team window is back, the player hears the
   selected Pokémon again, as in [ST-68](st-68-pc-party.md); when a Pokémon has
   left the team, the one now selected. When the one that left was the last of
   the window, the game's cursor stays on its empty place: the player hears
   "Vacío" ("Empty"), our word, with no position (user, 2026-12-19).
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
- + tests/features/pc-menu.feature: A released Pokémon that comes back is heard
- + tests/features/pc-menu.feature: What the PC writes to stop an action is heard
- + tests/features/pc-menu.feature: Closing the menu of the PC says the Pokémon again
- + tests/features/pc-menu.feature: Storing a Pokémon says the one now selected
- + tests/features/pc-menu.feature: Storing the last Pokémon of the team window says the empty place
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
Yes/No, releasing with Yes, storing in a box, and what happens to the window.
Of the messages that stop an action, the game showed "last Pokémon" (storing and
releasing) and "an egg can't be released"; the mail, the Ball Capsule, the full
box and the Pokémon that comes back weren't met in the player's saves and come
from the decompilation only (the note's table). "¡Adiós, {name}!" and
"fue liberado" take the name from the message's template: when they are on
screen the Pokémon has already left the team and the preview holds the next one,
so the plan decides where the name comes from.

If the story doesn't fit one increment, the marks and the release confirmation
are what splits off first.

## Retro

- Corrections: the user chose to cover deposit only (withdraw has no team window), to hear only the box question after "Dejar", to hear the release messages, the messages that stop an action and the marks, and not to hear "{name} está seleccionado".
- Corrections (second pass, user, 2026-12-19): every message the PC writes while storing or releasing is heard. The first list of messages that stop an action came from a guess at the decompilation and was wrong: "party full" is withdraw mode's, and the mail, the Ball Capsule and the Pokémon that comes back were missing.
- Repeated questions: the rewrite was refined twice at once. The planning session was cleared and asked to refine ST-70 while a product-owner session already did; both put their questions to the user and each committed part of the other's edits. They agreed, so nothing was lost.
- Escaped: ST-70 went ready with states no one had seen in the game (releasing with Yes, storing in a box, the messages that stop an action), before the template's rule to see every state existed; a second pass traced them, and the ones the player's saves can't show are marked as from the decompilation.
- Gates: `scripts/sanchin check`.
- Friction: the `sanchin` plugin wasn't installed in the desktop app, so the product-owner skill was read from its plugin cache. The rewrite's `ready` commits stayed local for an hour while `origin/main` said pending and held.

---
id: ST-70
state: pending
holder: product-owner
scenarios: tests/features/pc-menu.feature
---
# ST-70 — Hear the menu of a Pokémon of the team in the PC

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the menu that opens when I choose a Pokémon of my team in the PC, so that I deposit, withdraw, mark or release it knowing what I am choosing.

Depends on ST-68.

[DOUBT: planning's hidden trace (2026-12-19, [pc-boxes.md](../implementation/pc-boxes.md)) found the story promises what the game doesn't do. Decided by the user, to be written into the story by the product owner: (1) withdraw mode has no team window to pick from, so the story covers deposit only and AC 1's "Sacar", the withdraw scenario and its mention in the first lines go (the menu of a box Pokémon stays for the boxes' story); (2) the game writes no "deposited" message: choosing "Dejar" opens a box selector under "¿Dejar en qué caja?", and the user chose to hear only that question (the boxes' names and moving between boxes are for the boxes' story), so AC 5 and the "What the PC writes after depositing" scenario must say that, and what the game does write is the release's "fue liberado" and "¡Adiós!" and the messages that stop an action; (3) the game's question under the menu is "{name} está seleccionado", not a question; criterion 1 says "if it asks one" and can stay. The marks' words (the pictures have none) are ours.]
**Modes covered (user, 2026-12-19): deposit and withdraw only**, and only for a
Pokémon of the team window. The PC's other modes (move Pokémon, move items,
compare) and the menu of a Pokémon that lies in a box are not covered; they are
silent as before.

Choosing a Pokémon (A on it) in the team window opens a menu under the game's
question. In deposit mode it offers store, summary, marks, release and cancel; in
withdraw mode, withdraw instead of store (`BoxMenu_FillTopLevelMenuItems` in
`pret/pokeplatinum`). Marks open a menu of their own, and releasing asks a
Yes/No.

## Gherkin

- [tests/features/pc-menu.feature](../../tests/features/pc-menu.feature)

## Acceptance criteria

1. When the menu of a Pokémon appears, the player hears the game's question, if
   it asks one, and the selected option with its position, interrupting what was
   being spoken: "Depositar, 1 de 5" ("Store, 1 of 5"). In withdraw mode the first
   option is "Sacar" ("Withdraw").
2. When the selection moves, the player hears only the new option, interrupting
   what was being spoken. T says the selected option again.
3. The menu of the marks is heard in the same way, and each mark says whether it
   is set: "Círculo, marcado, 1 de 8" ("Circle, set, 1 of 8"). When a mark is
   toggled, the player hears the mark again with its new state.
4. When the player chooses to release, they hear the game's question and the
   Yes/No with the selected answer and its position, as any other Yes/No of the
   PC.
5. What the game writes after an action, such as a Pokémon deposited or released,
   is heard, and T says it again while it is on screen.
6. When the menu closes and the team window is back, the player hears the
   selected Pokémon again, as in [ST-68](st-68-pc-party.md); when a Pokémon has
   left the team, the one now selected.
7. When the menu closes, what is being spoken of it stops and T says nothing of
   it.
8. (no scenario: checked by ear, the game's text can't enter the repository) With the player's Spanish Platinum, the menu in deposit and in withdraw mode, the marks, releasing (cancelled) and depositing are heard.

## Scenario delta

- + tests/features/pc-menu.feature: The menu of a Pokémon of the PC is heard with its question
- + tests/features/pc-menu.feature: The menu of the PC in withdraw mode starts with its own option
- + tests/features/pc-menu.feature: Moving in the menu of the PC says the new option
- + tests/features/pc-menu.feature: The marks of a Pokémon are heard with their state
- + tests/features/pc-menu.feature: Releasing a Pokémon asks and is heard
- + tests/features/pc-menu.feature: What the PC writes after depositing is heard
- + tests/features/pc-menu.feature: Closing the menu of the PC says the Pokémon again
- + tests/features/pc-menu.feature: Closing the menu of the PC stops it being spoken

## Out of scope

- The PC's other modes (move Pokémon, move items, compare): each has its own menu, with the Pokémon in the hand, and the one that moves items has an item menu. [Proposals](../proposals/index.md).
- The menu of a Pokémon that lies in a box, and the boxes themselves ([ST-68](st-68-pc-party.md) left them out too).
- What "Datos" opens, the summary screen, and the way back from it.
- The menu of the box's header (jump, wallpaper, name).

## Notes for planning

The plan's first step is a frame-by-frame hidden trace of the menu in deposit and
in withdraw mode, with the save in slot 1 for deposit
([reading the game](../stack/reading-the-game.md), [the PC in
memory](../implementation/pc-boxes.md)): when the menu is open, which option is
selected, whether the game asks a question, the marks' state, the Yes/No, and
what happens to the window when a Pokémon is deposited. Its note goes to
`docs/implementation/` with the plan. The decompilation says the menu has fewer
options and doesn't wrap when it has fewer than three; the trace confirms it.

If the trace shows the story doesn't fit one increment, the marks and the
release confirmation are what splits off first.

## Retro

- Corrections: the user chose to cover deposit and withdraw only, to hear the release confirmation, the message after depositing and the marks, and to leave the menu of box Pokémon for the boxes' story.
- Repeated questions: none.
- Escaped: none yet.
- Gates: `scripts/sanchin check`.
- Friction: the `sanchin` plugin wasn't installed in the desktop app, so the product-owner skill was read from its plugin cache.

---
id: ST-09
state: implemented
date: 2026-12-07
scenarios: tests/features/menus.feature
plan: docs/plans/core/st-09-list-options.md
---
# ST-09 — Hear the options of a list

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the selected option when the game gives me a
list to choose from, so that I choose what I mean to.

Depends on ST-07 and ST-08.

## Gherkin

- [tests/features/menus.feature](../../tests/features/menus.feature)

## Acceptance criteria

1. When a list appears, the player hears the selected option and its
   position ("Sí, 1 de 2") after the question, without cutting it. It is
   heard once while nothing moves, and again if the list appears again.
2. When the selection moves, the player hears the new option and its
   position, interrupting what was being spoken, the question included.
3. When the player presses up on the first option or down on the last, where
   the game doesn't move, they hear the same option and its position again,
   interrupting what was being spoken. Each press says it once; holding the
   key doesn't repeat it.
4. With a question and a list on screen, T repeats the question's page and
   then the selected option with its position. Once the list has closed, T
   no longer says the option.
5. When the player chooses with A, or answers with B where the game allows
   it, the next page interrupts the option being spoken.
6. (no scenario: checked by ear, the game's text can't enter the repository)
   With the player's Spanish Platinum, this is heard in Rowan's first list,
   in the Yes/No questions about boy or girl, the player's name and the
   rival's name, and in the rival's list of names. The game asks for a touch
   on the Poké Ball after the first list: until ST-10, the agent does it and
   leaves the player just after it.

## Scenario delta

- + tests/features/menus.feature: The selected option is heard after the question
- + tests/features/menus.feature: An option is heard once while nothing moves
- + tests/features/menus.feature: The same list is heard again when it appears again
- + tests/features/menus.feature: Moving the selection says the new option at once
- + tests/features/menus.feature: Moving the selection interrupts the question
- + tests/features/menus.feature: Pressing past the end of the list says the same option again
- + tests/features/menus.feature: Holding the key at the end of the list doesn't repeat the option
- + tests/features/menus.feature: T repeats the question and then the selected option
- + tests/features/menus.feature: T doesn't say an option once its list has closed
- + tests/features/menus.feature: Choosing interrupts the option being spoken
- + tests/features/menus.feature: Another screen isn't heard as a list
- + tests/features/menus.feature: Holding the key says the option the game moves to
- + tests/features/menus.feature: An option that can't be spoken shows that speech is unavailable

## Out of scope

- The main menu (ST-13), the start menu and battle menus.
- The Yes/No after the control information: it answers only to the touch
  screen, so it belongs to ST-10. Until then, a player who chooses the
  control information can't go on without a touch.
- Lists longer than the screen: the new game has none. The first story that
  meets one decides what its position counts.
- T with a list and no text box on screen: the new game has no such list
  before ST-13's.
- The boy or girl choice itself, which is made with pictures (ST-11).

## Retro

- Corrections: the product owner recommended silence when the player presses
  past the end of a list; the user chose to hear the same option again.
- Repeated questions: none.
- Escaped: the draft asked to check by ear lists the player can't reach
  before ST-10, because the Poké Ball needs a touch.
- Gates: none.
- Friction: none.

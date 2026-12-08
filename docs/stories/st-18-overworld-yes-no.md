---
id: ST-18
state: ready
holder: tech-lead-st-18
scenarios: tests/features/menus.feature
plan: docs/plans/core/st-18-overworld-yes-no.md
---
# ST-18 — Hear the Yes/No of saving and of conversations

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear which answer is selected when the game asks me a
Yes/No in the overworld, so that I save and answer people knowing what I
choose.

Depends on ST-09 and ST-17.

Saving and conversations share one Yes/No: it starts on Yes, doesn't go round,
and B answers No. Saving over a saved game asks twice, first whether to save
and then whether to overwrite (`scrcmd.c`, `menu.c` and `common.s` in
`pret/pokeplatinum`).

**Plans:** [core](../plans/core/st-18-overworld-yes-no.md)

## Gherkin

- [tests/features/menus.feature](../../tests/features/menus.feature)

## Acceptance criteria

1. When the game asks a Yes/No, saving or in a conversation, the player hears
   the selected answer and its position ("Sí, 1 de 2") after the question,
   without cutting it. It is heard once while nothing moves.
2. When one question follows another, as in saving over a saved game, the
   player hears the selected answer of each, also when it is the same.
3. When the selection moves, the player hears the new answer and its
   position, interrupting what was being spoken, the question included.
4. When the player presses up on Yes or down on No, where the game doesn't
   move, they hear the same answer and its position again, interrupting what
   was being spoken.
5. With the question and its Yes/No on screen, T repeats the question's page
   and then the selected answer with its position. Once the Yes/No has
   closed, T no longer says the answer.
6. When the player answers with A or B, the answer being spoken stops, also
   when no more text follows. A page that follows isn't cut.
7. (no scenario: checked by ear, the game's text can't enter the repository)
   With the player's Spanish Platinum, from the save state in BizHawk's slot 3
   (the player's house), this is heard saving: once answering No and once
   answering Yes to the end; and with the nurse of a Pokémon Center, from any
   save state or saved game near one. Saving replaces the player's saved game,
   so the agent copies its file first and puts it back afterwards.

## Scenario delta

- + tests/features/menus.feature: The overworld's Yes/No is heard after the question
- + tests/features/menus.feature: The overworld's Yes/No is heard once while nothing moves
- + tests/features/menus.feature: A second question in a row says its answer too
- + tests/features/menus.feature: Moving in the overworld's Yes/No says the new answer at once
- + tests/features/menus.feature: Pressing past the end of the overworld's Yes/No says the same answer again
- + tests/features/menus.feature: T repeats the overworld's question and then the selected answer
- + tests/features/menus.feature: T doesn't say an answer once the overworld's Yes/No has closed
- + tests/features/menus.feature: Answering the overworld's Yes/No stops the answer being spoken
- + tests/features/menus.feature: The page after an answer is heard whole

## Out of scope

- The window with the details of the game (place, name, badges, Pokédex,
  time) that saving shows: a [proposal](../proposals/index.md).
- Conversations that offer other answers than Yes and No: a
  [proposal](../proposals/index.md).
- The questions of shops and of the PC.
- The touch-screen Yes/No of the new game ([ST-15](st-15-touch-yes-no.md)).

## Retro

- Corrections: the product owner recommended ST-22 as the next story; the user
  chose this one.
- Repeated questions: none.
- Escaped: the draft's check by ear didn't foresee that saving from a save
  state replaces the player's saved game.
- Gates: `scripts/sanchin check`.
- Friction: the states in the stories catalog are written by hand and lag
  behind the stories' own.

---
id: ST-22
state: implemented
date: 2026-12-09
scenarios: tests/features/battle.feature
plan: docs/plans/core/st-22-battle-text.md
---
# ST-22 — Hear what happens in a battle

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear every text at the bottom of the top screen in a
battle, the question "¿Qué debería hacer…?" included, and repeat it with T, so
that I follow the battle without losing any of it.

Depends on ST-08, ST-20 and ST-21.

**Plans:** [core](../plans/core/st-22-battle-text.md)

## Gherkin

- [tests/features/battle.feature](../../tests/features/battle.feature)

## Acceptance criteria

1. Each turn, when the game asks what the Pokémon should do, the player hears
   the question once what was being spoken ends, without interrupting it, and
   then the selected option of the [actions menu](../glossary/actions-menu.md).
   In a double battle, the question of each Pokémon is heard.
2. The question is heard once per turn for each Pokémon: going back to the
   actions menu, from the moves or from another screen, says only the option.
3. While the question is on screen, T says it, and not the text before it: also
   with the moves menu open, and after going back to the actions menu.
4. Moving the selection interrupts the question, as it does any text (ST-21).
5. In a battle, a text that appears while another is being spoken waits for it.
   It interrupts only when the player pressed A or B and the game was waiting
   for that press: to go on, or to choose in a menu. A press during an
   animation, or while a text goes on by itself, cuts nothing.
6. (no scenario: checked by ear, the game's text can't enter the repository)
   With the player's Spanish Platinum, in a battle, every text is heard, the
   question among them in each turn; T repeats it with either menu open; and
   pressing A during an attack's animation cuts no text. The double battle is
   checked when the player gets there; the story doesn't wait for it.

## Scenario delta

- + tests/features/battle.feature: The battle's question is heard after the turn's text and before the action
- + tests/features/battle.feature: T says the battle's question, not the text before it
- + tests/features/battle.feature: The battle's question is heard again in the next turn
- + tests/features/battle.feature: Going back to the actions menu doesn't say the question again
- + tests/features/battle.feature: Moving around the actions menu interrupts the question
- + tests/features/battle.feature: Choosing an action lets the next text interrupt the question
- + tests/features/battle.feature: In a battle, only a press the game waits for lets the next text interrupt

## Out of scope

- The health bars and the rest of what the top screen shows without text.
- What a press of A or B cuts outside battles.
- The options of other menus in a battle, such as whether to change Pokémon.

## Retro

- Corrections: none. The user chose to hear the question in every turn, and that
  a press the game wasn't waiting for cuts nothing.
- Repeated questions: none.
- Escaped: not saying the question again after going back (criterion 2) is the
  product owner's, from the answer "in every turn"; so is that choosing in a
  menu is a press the game waits for (criterion 5).
- Gates: `scripts/sanchin check`.
- Friction: the draft waited on a check in the game; the user did it while
  playing, and it found that the question isn't heard and T says the text before.

---
id: ST-42
state: implemented
date: 2026-12-10
scenarios: tests/features/conversation-lists.feature
plan: docs/plans/core/st-42-conversation-lists.md
---
# ST-42 — Hear the option lists of conversations, in columns or longer than the screen

[Docs](../index.md) · [Stories](index.md)

**Plan:** [core](../plans/core/st-42-conversation-lists.md)

As a player, I want to hear the selected option when a conversation in the
overworld offers me an option list other than Yes and No, so that I choose
what to read, buy or do knowing what I choose.

Depends on ST-09 and ST-18.

Some of these option lists put their options in columns, as the blackboard of
the Trainers' School does ("Envenenado" and "Quemado" side by side, "Salir"
last); others are longer than the screen and scroll. An option list in columns
says the row and the column of the option, counted from the top and from the
left; one in a single column says its position among all the options, also
those the screen doesn't show. The option is said as the game writes it, abbreviations included
("Congel.").

## Acceptance criteria

1. When a conversation shows an option list in columns, the player hears the selected
   option with its row and column ("Quemado, fila 1, columna 2") after the
   question, without cutting it. It is heard once while nothing moves.
2. When a conversation shows an option list in one column, the player hears the
   selected option with its position among all the options of the list ("Poción,
   3 de 12"), also when the screen shows only some of them. The headings the game shows among
   the options, which can't be selected, are not options: they aren't counted and the cursor skips them.
3. When the selection moves up, down, left or right, the player hears the new
   option with its position, interrupting what was being spoken, the question
   included. In a long option list this is so also when the list scrolls.
4. When the player presses towards an edge where the game doesn't move, they
   hear the same option with its position again, interrupting what was being
   spoken.
5. With the question and its option list on screen, T repeats the question's page and
   then the selected option with its position. Once the option list has closed, T no
   longer says the option.
6. When the player chooses with A, or leaves with B where the game allows it,
   the option being spoken stops, also when no more text follows. A page that
   follows isn't cut.
7. (no scenario: checked by ear, the game's text can't enter the repository)
   With the player's Spanish Platinum, from the save state in BizHawk's slot 7
   (the blackboard of the Trainers' School, its option list on screen), the player
   hears the six topics while moving through both columns, reads one and comes
   back to the list. A long option list of a conversation, which the agent finds in
   `pret/pokeplatinum` and reaches from a save state, is heard to its last
   option and back.

## Scenario delta

- + tests/features/conversation-lists.feature: An option list in columns is heard after the question with its row and column
- + tests/features/conversation-lists.feature: A conversation's option list is heard once while nothing moves
- + tests/features/conversation-lists.feature: A long option list says the position among all its options
- + tests/features/conversation-lists.feature: Moving in an option list in columns says the new option at once
- + tests/features/conversation-lists.feature: Scrolling a long option list says the new option at once
- + tests/features/conversation-lists.feature: The headings of an option list are not options
- + tests/features/conversation-lists.feature: The selection skips the headings of an option list
- + tests/features/conversation-lists.feature: Pressing towards an edge of a conversation's option list says the same option again
- + tests/features/conversation-lists.feature: T repeats the question and then the option of a conversation's option list
- + tests/features/conversation-lists.feature: T doesn't say an option once the conversation's option list has closed
- + tests/features/conversation-lists.feature: Leaving a conversation's option list stops the option being spoken
- + tests/features/conversation-lists.feature: The page after choosing in a conversation's option list is heard whole

## Out of scope

- Saying abbreviations of the game as whole words ("Congelado" for
  "Congel."): the user chose to hear them as written.
- The option lists of shops, of the PC and of the Bag, which have their own screens.
- The overworld's Yes/No ([ST-18](st-18-overworld-yes-no.md)), which keeps
  saying "1 de 2".

## Retro

- Corrections: the product owner recommended the position as "2 de 6" for the
  option list in columns and leaving long option lists for later; the user
  chose row and column, and long option lists in this story. The user renamed
  the glossary's "list" to "option list", which is less ambiguous.
- Repeated questions: none.
- Escaped: none yet.
- Gates: `scripts/sanchin check`.
- Friction: the whole of a long option list isn't on screen, so how the game holds the
  options off screen is for the plan to find.

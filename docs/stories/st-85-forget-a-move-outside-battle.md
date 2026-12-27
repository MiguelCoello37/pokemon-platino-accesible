---
id: ST-85
state: implemented
date: 2026-12-27
scenarios: tests/features/learn-move.feature
plan: docs/plans/core/st-85-forget-a-move-outside-battle.md
---
# ST-85 — Hear the moves when a Pokémon learns a new one outside a battle

[Docs](../index.md) · [Stories](index.md)

**Plans:** [core](../plans/core/st-85-forget-a-move-outside-battle.md)

As a player, I want to hear my Pokémon's moves and the one it wants to learn, and the answers to the game's questions about it, so that I choose which one it forgets when it learns outside a battle.

Depends on ST-18, ST-57 and ST-62.

When a Pokémon that knows four moves evolves and wants to learn another, the
game asks whether to forget one, with a Yes/No. Yes opens the moves page of the
[Pokémon data](../glossary/pokemon-data.md) to choose which: the four moves and
the new one below them, with all the data of the selected one beside. A forgets
the selected move, or gives up learning on the new one; B gives up too. Giving
up asks a second Yes/No, whether not to learn it, and No there starts again.
Left and right change to the contest moves page, with the same five moves. The
same page opens in the overworld, as when a TM teaches a move
(`src/evolution.c`, `src/start_menu.c` and
`src/applications/pokemon_summary_screen` in `pret/pokeplatinum`).

The move deleter of Canalave City opens it too, with no move to learn: the
fifth entry is then the game's word to leave, and HM moves can be forgotten
(`src/unk_0203D1B8.c`).

## Gherkin

- [tests/features/learn-move.feature](../../tests/features/learn-move.feature)

## Acceptance criteria

1. When the page to choose a move appears, the player hears all the data of the
   selected move, as a selected move in the Pokémon data (ST-57): "Rapidez, tipo
   normal, especial, potencia 60, sin precisión, 20 de 20 PP" and its
   description. It is heard once while nothing moves.
2. The move the Pokémon wants to learn is heard as new, with all its PP:
   "Nuevo: Triturar, tipo siniestro…" ("New: Crunch, Dark type…").
3. When the selection moves, the player hears the new move in the same way,
   interrupting what was being spoken.
4. L says the next piece of data of the selected move, J the one before and K
   the same one again, from the name, going round. T says the whole move again.
5. With a move to learn, when the selected one can't be forgotten (an HM move), A
   says the game's warning, and T repeats it. When the warning goes away, the selected move is
   heard again.
6. Changing to the contest moves page says its title and the selected move with
   its PP: "Mov. Concurso. Rapidez, 20 de 20 PP"; moving there says each move
   with its PP, and T repeats it. Going back says the title of the battle moves
   page and all the data of the selected move.
7. When the page closes, what is being spoken of it stops, and J, K and L say
   nothing of it.
8. The page is heard the same after an evolution and in the overworld.
9. When the evolution asks a Yes/No, the selected answer and its position ("Sí,
   1 de 2") are heard after the question, without cutting it, and once while
   nothing moves. Moving says the new answer, interrupting; T says the question
   and then the answer; answering stops the answer being spoken, and the page
   that follows is heard whole. It is as in the overworld (ST-18).
10. (no scenario: checked by ear, the game's text can't enter the repository)
    With the player's Spanish Platinum, from the save states of 2026-12-27 in
    BizHawk's slot 1 (Floatzel choosing which move to forget) and slot 2 (the
    question of giving up Triturar), the five moves, Surf's warning, both pages,
    J, K, L and T, and both questions with their answers are heard.
11. When the page opens with no move to learn, as at the move deleter, the fifth
    entry is heard as the game's word alone ("Salir"), on both pages, and J, K, L
    and T say it too. The Pokémon's moves are heard as in the other criteria.

## Scenario delta

- + tests/features/learn-move.feature: The selected move is heard with everything it does when the page appears
- + tests/features/learn-move.feature: The move to learn is heard as new outside a battle
- + tests/features/learn-move.feature: Moving through the moves says each one at once
- + tests/features/learn-move.feature: J, K, L and T go through the move to forget
- + tests/features/learn-move.feature: An HM move says the game's warning and then the move again
- + tests/features/learn-move.feature: The contest moves page says its title and the move with its PP
- + tests/features/learn-move.feature: Going back to the battle moves page says everything the move does
- + tests/features/learn-move.feature: Closing the page to choose a move stops it being spoken
- + tests/features/learn-move.feature: With no move to learn the last entry says the game's word to leave
- + tests/features/learn-move.feature: The evolution's Yes/No is heard after its question
- + tests/features/learn-move.feature: Moving in the evolution's Yes/No says the new answer at once
- + tests/features/learn-move.feature: T says the evolution's question and then the selected answer
- + tests/features/learn-move.feature: Answering the evolution's Yes/No stops it and the next page is heard whole

## Out of scope

- The contest data of each move: its contest type, appeal points and
  description. [ST-59](st-59-summary-contest-moves.md) brings them to the
  Pokémon data first.
- What the team screen asks before and after teaching a move with a TM or
  raising a level with a Rare Candy: a [proposal](../proposals/index.md).
- The move reminder's own list of moves.
- What is heard of the evolution itself: a [proposal](../proposals/index.md).

## Retro

- Corrections: the product owner recommended two stories, the page and the
  Yes/No; the user wanted both in one. While planning, the user added the move
  deleter's page.
- Repeated questions: none.
- Escaped: the move deleter, which opens the same page with no move to learn; the
  tech lead found it reading who opens the page.
- Gates: `scripts/sanchin check`.
- Friction: none. The player's two save states and the trace kit showed every
  state the criteria name after an evolution; the page in the overworld wasn't
  traced.

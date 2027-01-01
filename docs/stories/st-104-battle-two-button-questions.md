---
id: ST-104
state: pending
---
# ST-104 — Hear the two answers of a battle's questions

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the answers of the questions a battle asks with two big
buttons, and which one is selected, so that I choose knowing what I answer.

Depends on [ST-22](st-22-battle-text.md), which says the questions, and
[ST-62](st-62-forget-a-move.md), which left these answers out.

Found playing on 2027-01-01, and approved by the user as a story. The question is
heard; the two answers on the [touch screen](../glossary/touch-screen.md) aren't.

What is known:

- "¿Quieres que olvide otro movimiento?" has "Olvidar otro movimiento" and "Mantener
  movimientos antiguos". Down and Up said nothing, and T says only the question. The
  saved state `battle-level-up-stats` is two presses of A before it.
- "¿Quieres cambiar de Pokémon?", before the other trainer's next one, has "Cambiar
  Pokémon" and "Seguir luchando", and only the question was heard. The saved state
  `battle-switch-question` is, by its description, on it.
- Giving up the new move asks another: "¿Quieres que este Pokémon no aprenda el nuevo
  movimiento?". Its answers weren't looked at.

## Acceptance criteria

1. After the question, the player hears the selected answer and its position, and
   moving says only the new one. [DOUBT: in the words of the buttons, or "Sí" and "No"?]
2. T says the question and then the selected answer.
3. Choosing an answer stops it if it is being spoken. [DOUBT: and B, which is the
   second answer?]

[DOUBT: which other questions of a battle have these buttons?]

## Out of scope

- The touch-screen Yes/No of the new game: [ST-15](st-15-touch-yes-no.md).

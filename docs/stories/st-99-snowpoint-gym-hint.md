---
id: ST-99
state: pending
scenarios: tests/features/snowpoint-gym.feature
---
# ST-99 — Ask for a hint in the Snowpoint Gym

[Docs](../index.md) · [Stories](index.md)

As a player, I want to ask which way to push next in the Snowpoint Gym, so that I
can cross the ice to its Leader by myself, one move at a time.

Depends on [ST-97](st-97-snowpoint-gym-ice.md) and
[ST-74](st-74-veilstone-gym-hint.md).

A sighted player sees where each slide would end. The Leader can always be reached
from where the player is: [the Snowpoint Gym](../implementation/snowpoint-gym.md).

## Gherkin

- [tests/features/snowpoint-gym.feature](../../tests/features/snowpoint-gym.feature)

## Acceptance criteria

1. In the Snowpoint Gym, V says the next move towards the Leader, in the words G
   uses there: "Pista: desliza arriba" or "Pista: 1 a la derecha" ("Hint: slide
   up", "Hint: 1 right"). It is one push, also where several in a row go the same way.
2. The move is the first of the way G would say to the Leader (ST-97) from where the
   player is and the snowballs as they are: from coming in, following each hint
   leads to her in 33 moves.
3. The hint can be asked for as often as wanted; after a move, V says the next one.
   Nothing is said unless V is pressed.
4. Next to the Leader, V says "El camino a la líder está abierto" ("The way to the
   Leader is open").
5. While the character slides, V says "Ahora no" ("Not now").
6. V doesn't change what is selected, nor where K, G and Shift+G lead.
7. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, in the gym, the player asks for hints, pushes as they
   say and breaks the first snowballs of the way.

**Supersedes:** criterion 5 of [ST-74](st-74-veilstone-gym-hint.md), on the
Snowpoint Gym

## Scenario delta

- + tests/features/snowpoint-gym.feature: A hint says the next move to the Leader
- + tests/features/snowpoint-gym.feature: Following every hint from coming in leads to the Leader
- + tests/features/snowpoint-gym.feature: The next move is heard only when asked
- + tests/features/snowpoint-gym.feature: No hint while sliding
- + tests/features/snowpoint-gym.feature: A hint on the ice leaves the selection as it was

## Out of scope

- Saying how many moves are left.
- A hint towards the trainers or the exit: G says those ways.

## Retro

- Corrections: none; the user asked for the hint besides the whole way.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

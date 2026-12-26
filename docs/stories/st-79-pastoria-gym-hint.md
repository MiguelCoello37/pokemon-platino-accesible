---
id: ST-79
state: ready
holder: tech-lead-st79
scenarios: tests/features/pastoria-gym.feature
plan: docs/plans/core/st-79-pastoria-gym-hint.md
---
# ST-79 — Ask for a hint in the Pastoria Gym

[Docs](../index.md) · [Stories](index.md)

As a player, I want to ask which button of the Pastoria Gym to step on next, so
that I can reach its Leader when I am stuck.

Depends on [ST-78](st-78-pastoria-gym-buttons.md) and
[ST-74](st-74-veilstone-gym-hint.md).

**Plans:** [core](../plans/core/st-79-pastoria-gym-hint.md)

A sighted player sees which walkways each level of the water opens. The Leader can
always be reached from where the player is: no order of buttons shuts them in.

## Gherkin

- [tests/features/pastoria-gym.feature](../../tests/features/pastoria-gym.feature)

## Acceptance criteria

1. In the Pastoria Gym, V says which button to step on next: "Pista: Botón verde
   2" ("Hint: Green button 2"), with the name and number the places give it.
2. The button is the first of a shortest way, counted in buttons, from where the
   player is and the water as it is to the Leader: from coming in, following each
   hint opens the way in 6 buttons. G has a way to the button of the hint.
3. The hint can be asked for as often as wanted; after a button, V says the next
   one. Nothing is said unless V is pressed.
4. When the Leader can already be reached, V says "El camino al líder está
   abierto" ("The way to the Leader is open").
5. While the water is moving, V says "Ahora no" ("Not now").
6. V doesn't change what is selected, nor where K, G and Shift+G lead.
7. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, in the gym, the player asks for hints, goes to each
   button with J, L and Shift+G, and reaches the Leader.

**Supersedes:** criterion 5 of [ST-74](st-74-veilstone-gym-hint.md), on the
Pastoria Gym

## Scenario delta

- + tests/features/pastoria-gym.feature: A hint names the button to step on
- + tests/features/pastoria-gym.feature: Following every hint from coming in opens the way
- + tests/features/pastoria-gym.feature: The next hint is heard only when asked
- + tests/features/pastoria-gym.feature: With the Leader in reach there is no hint
- + tests/features/pastoria-gym.feature: No hint while the water is moving
- + tests/features/pastoria-gym.feature: A hint leaves the selection as it was

## Out of scope

- Selecting the button of the hint, or walking to it: J, L and Shift+G do.
- Saying how many buttons are left.
- The other gyms' puzzles.

## Retro

- Corrections: none; the user asked for the hint from the start, as in Veilstone.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

---
id: ST-91
state: implemented
date: 2026-12-28
scenarios: tests/features/canalave-gym.feature
plan: docs/plans/core/st-91-canalave-gym-lifts.md
---
# ST-91 — In the Canalave Gym, Shift+G and G take the lifts that lead to what is selected

[Docs](../index.md) · [Stories](index.md)

As a player, I want Shift+G to ride the lifts of the Canalave Gym on its way to
what I have selected, and G to say that same way, so that I reach its trainers and
its Leader without having to see where each lift goes.

Depends on ST-43 and ST-63.

**Plans:** [core](../plans/core/st-91-canalave-gym-lifts.md)

The Canalave Gym has four floors, one over another, joined by 24
[gym lifts](../glossary/gym-lift.md): some go up and down, others slide across a
gap on the same floor. Stepping on one takes the player to its other end, and it
stays there until someone rides it back. A sighted player sees the floor they are
on, its walls and its lifts. What the game does was read in its code and traced
in the player's game: [the Canalave Gym](../implementation/canalave-gym.md).

## Gherkin

- [tests/features/canalave-gym.feature](../../tests/features/canalave-gym.feature)

## Acceptance criteria

1. In the gym, Shift+G walks to what is selected on any floor, riding every lift
   its way needs, and ends as any walk does (ST-63): next to a person and facing
   them, or out through the exit.
2. When each lift of the walk starts moving, the player hears which way it goes:
   "Ascensor sube" and "Ascensor baja" for those that change floor, "Plataforma a
   la izquierda", "Plataforma a la derecha", "Plataforma arriba" and "Plataforma
   abajo" for those that slide ("Lift goes up", "Lift goes down", "Platform left",
   "Platform right", "Platform up", "Platform down").
3. G says the same way, each ride after the steps that lead onto the lift, in the
   same words: "1 a la derecha, ascensor sube, 10 arriba, 3 a la derecha".
4. In the gym, the way goes round the walls of the floor the player is on, and
   round only those people who stand on that floor.
5. The way counts on each lift where it is now: it rides one the player has moved
   from the end where they left it.
6. The way is the shortest, by ST-43's rules; a ride adds no step to the one that
   leads onto the lift, and counts as a stretch. It doesn't avoid the trainers who
   challenge the player.
7. Being over or under what is selected, on another floor, isn't having arrived.
8. A trainer who stops the character ends the walk, as in ST-63; Shift+G again,
   once the player is free, goes on from there.
9. A direction of the D-pad during a ride stops the walk: the player hears
   "Parado", the lift ends its ride, and the character stays on it.
10. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
    player's Spanish Platinum, in the gym, the player selects the trainer on the
    second floor and Byron, presses Shift+G until there, and hears each ride.

**Supersedes:** criterion 6 of [ST-63](st-63-walk-to-selected.md), on the game
taking the character ending the walk, only for the rides of these lifts

## Scenario delta

- + tests/features/canalave-gym.feature: Shift+G rides a lift to a trainer on another floor
- + tests/features/canalave-gym.feature: Shift+G rides every lift up to the Leader
- + tests/features/canalave-gym.feature: Shift+G leaves the gym from another floor
- + tests/features/canalave-gym.feature: G says the way with its rides
- + tests/features/canalave-gym.feature: The way rides a lift from where the player left it
- + tests/features/canalave-gym.feature: The way goes round the walls of the floor
- + tests/features/canalave-gym.feature: Someone on another floor isn't in the way
- + tests/features/canalave-gym.feature: Under the Leader isn't having arrived
- + tests/features/canalave-gym.feature: After a trainer stops the walk, Shift+G goes on
- + tests/features/canalave-gym.feature: A direction during a ride stops the walk

## Out of scope

- The lifts among what J, K and L go through, and saying which floor someone is on.
- Saying a ride the player takes on their own, without Shift+G.
- A hint with V: Shift+G already leads to the Leader.
- The lift of other buildings, such as the Veilstone store's.
- The other gyms' puzzles.

## Retro

- Corrections: the user asked for Shift+G alone; told that G says ways through the
  walls there, they wanted G to say the way with its rides too. They wanted each
  ride announced, where the product owner proposed only the game's sound.
- Repeated questions: none.
- Escaped: "arriba" is a direction of the map, so a lift that goes up a floor and a
  platform that slides up needed different words; people on other floors, and being
  under what is selected, were the product owner's.
- Gates: `scripts/sanchin check`.
- Friction: none; a simulation of the game's rules gave the scenarios' ways, and
  the trace kit walked three of them in the player's game with no difference.

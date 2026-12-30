---
id: ST-92
state: implemented
date: 2026-12-30
scenarios: tests/features/iron-island.feature
plan: docs/plans/core/st-92-iron-island-lifts.md
---
# ST-92 — In Iron Island's cave, Shift+G and G take the lifts that lead to what is selected

[Docs](../index.md) · [Stories](index.md)

As a player, I want Shift+G to ride the lifts of Iron Island's cave on its way to
what I have selected, and G to say that same way, so that I can cross the cave
without having to see where each lift goes.

Depends on ST-43, ST-63 and ST-91.

**Plans:** [core](../plans/core/st-92-iron-island-lifts.md)

Three rooms of the cave have one lift each: B1F's right room, B2F's left room and
B3F. It is the only way between the room's high part and its low one. Stepping on
the middle of it takes the player to the other part, and it stays there. A sighted
player sees the cliff and the lift. Today G says a way straight through the cliff,
and Shift+G may stop at it with "No hay camino". What the game does was read in its
code and traced in the player's game:
[Iron Island's lifts](../implementation/iron-island-lifts.md). Asked for by the
user on 2026-12-30.

## Gherkin

- [tests/features/iron-island.feature](../../tests/features/iron-island.feature)

## Acceptance criteria

1. In those rooms, Shift+G walks to what is selected in either part, riding the
   lift when its way needs it, and ends as any walk does (ST-63).
2. When the lift starts moving during the walk, the player hears "Ascensor sube" or
   "Ascensor baja" ("Lift goes up", "Lift goes down"), as in ST-91.
3. G says the same way, the ride after the steps that lead onto the lift, in the
   same words: "1 a la izquierda, ascensor sube, 6 arriba, 7 a la izquierda". It
   never goes through the cliff.
4. From on top of the lift, once ridden, Shift+G rides it back: the character steps
   off and on again.
5. A direction of the D-pad during the ride stops the walk: the player hears
   "Parado", the lift ends its ride, and the character stays on it.
6. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, in B3F, the player selects the exit from the low part,
   presses Shift+G and leaves the cave, hearing the ride.

**Supersedes:** criterion 6 of [ST-63](st-63-walk-to-selected.md), on the game
taking the character ending the walk, only for the rides of these lifts

## Scenario delta

- + tests/features/iron-island.feature: Shift+G rides the cave's lift up
- + tests/features/iron-island.feature: Shift+G rides the cave's lift down
- + tests/features/iron-island.feature: G says the way with the ride of the cave's lift
- + tests/features/iron-island.feature: Shift+G rides the cave's lift back
- + tests/features/iron-island.feature: A direction during the ride of the cave's lift stops the walk

## Out of scope

- The Pokémon League's lifts: [ST-93](st-93-pokemon-league-lifts.md).
- The lift among what J, K and L go through, and saying which part someone or
  something is in.
- Saying a ride the player takes on their own, without Shift+G.

## Retro

- Corrections: none yet.
- Repeated questions: none.
- Escaped: the draft asked what to say with the lift in the other part, and whether
  Riley changes the ride. Neither can happen: the lift is always in the player's
  part, and the game takes Riley away before the lift.
- Gates: `scripts/sanchin check`.
- Friction: a ride takes some 270 frames, and the first trace of the ride down
  pressed too early.

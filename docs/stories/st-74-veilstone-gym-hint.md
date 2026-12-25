---
id: ST-74
state: implemented
date: 2026-12-26
scenarios: tests/features/veilstone-gym.feature
plan: docs/plans/core/st-74-veilstone-gym-hint.md, docs/plans/tool/st-74-veilstone-gym-hint.md
---
# ST-74 — Ask for a hint in the Veilstone Gym

[Docs](../index.md) · [Stories](index.md)

As a player, I want to ask which punching bag to hit next and which way, so that
I can clear the Veilstone Gym and reach its Leader when I am stuck.

Depends on [ST-73](st-73-veilstone-gym-bags.md).

**Plans:** [core](../plans/core/st-74-veilstone-gym-hint.md), [tool](../plans/tool/st-74-veilstone-gym-hint.md)

A sighted player sees the rails and the tyres and works the puzzle out by looking.
A player who hears them one by one can get lost in it. The gym can always be
cleared from where it is: no order of hits shuts the way for good.

## Gherkin

- [tests/features/veilstone-gym.feature](../../tests/features/veilstone-gym.feature)

## Acceptance criteria

1. In the Veilstone Gym, V says which bag to hit next and which way: "Pista: Saco
   de boxeo 8, golpéalo hacia arriba" ("Hint: Punching bag 8, hit it up"). The
   ways are "hacia arriba", "hacia abajo", "hacia la izquierda" and "hacia la
   derecha" ("up", "down", "left", "right"), and the bag has the name and number the obstacles give it.
2. The hit is the first of a shortest way, counted in hits, from the gym as it is
   now to the Leader: from coming in, following each hint opens the way in 12
   hits.
3. The hint can be asked for as often as wanted; after a hit, V says the next
   one. Nothing is said unless V is pressed.
4. When the Leader can already be reached, V says "El camino a la líder está
   abierto" ("The way to the Leader is open").
5. Outside the gym, and while a bag is moving, V says "Ahora no" ("Not now"), as
   any key with nothing to say.
6. V doesn't change what is selected, nor where K, G and Shift+G lead.
7. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, in the gym, the player asks for hints, finds each
   bag with J and L, hits it as said and reaches the Leader.

## Scenario delta

- + tests/features/veilstone-gym.feature: A hint names the bag to hit and the way
- + tests/features/veilstone-gym.feature: A hint is worked out from the gym as it is
- + tests/features/veilstone-gym.feature: Following every hint from coming in opens the way
- + tests/features/veilstone-gym.feature: The next hint is heard only when asked
- + tests/features/veilstone-gym.feature: With the Leader in reach there is no hint
- + tests/features/veilstone-gym.feature: No hint outside the gym
- + tests/features/veilstone-gym.feature: No hint while a bag is moving
- + tests/features/veilstone-gym.feature: A hint leaves the selection as it was

## Out of scope

- Walking to the side the bag is hit from, or hitting it for the player: the way
  to a bag ends next to it on its nearest side, as before.
- Saying how many hits are left.
- The other gyms' puzzles.

## Retro

- Corrections: the user chose a key of its own over a "Pista" entry in the list,
  only the bag and the way over the steps to it, and the way to a bag as it is
  over one ending on the side to hit from.
- Repeated questions: none.
- Escaped: ST-73 left the solution out and the player couldn't clear the gym with
  what it says.
- Gates: `scripts/sanchin check`.
- Friction: none.

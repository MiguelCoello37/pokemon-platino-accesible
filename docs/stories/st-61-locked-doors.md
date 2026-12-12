---
id: ST-61
state: implemented
date: 2026-12-12
scenarios: tests/features/places.feature, tests/features/ways.feature
plan: docs/plans/core/st-61-locked-doors.md
---
# ST-61 — Find the buildings whose doors are still locked

[Docs](../index.md) · [Stories](index.md)

As a player, I want the buildings whose doors are still locked to be places too,
so that I can walk to them and open them.

Depends on ST-19, ST-43 and ST-46.

Three buildings keep their door locked until later in the game, and are on screen
all the same: the one at the Valley Windworks, the inn of Canalave City and the
battleground of the Survival Area.

## Gherkin

- [tests/features/places.feature](../../tests/features/places.feature)
- [tests/features/ways.feature](../../tests/features/ways.feature)

## Acceptance criteria

1. While its door is locked, each of the three buildings is a place of its map,
   heard with J, K and L as any other (ST-19, criteria 1, 3 and 4): its name and
   the steps to its door, "Valle Eólico, 1 arriba" ("Valley Windworks, 1 up").
   The others are "Taberna Bahía" ("Harbor Inn") and "Café Revancha"
   ("Battleground"). Nothing says the door is locked, and each building is heard
   once.
2. With such a building selected, G says the way to its door as to any other
   place (ST-43).
3. Opening the door changes nothing of this: the building is the same place, with
   the same name and steps, and stays selected.
4. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
   the player's Spanish Platinum, in front of the Valley Windworks with its door
   still locked, L finds "Valle Eólico"; the player opens it with the key and goes
   in.

## Scenario delta

- + tests/features/places.feature: A building with a locked door is a place
- + tests/features/places.feature: A door that is opened stays the same place
- + tests/features/ways.feature: G says the way to a locked door

## Out of scope

- The other doors the game moves aside, such as those of the lakes at high or low
  water: another door of the same place is open instead.
- Saying that a door is locked: the game says it on pressing A.

## Retro

- Corrections: the product owner read only the first page of the locked door's
  message and said the player had no key; the player had it.
- Repeated questions: none.
- Escaped: ST-19's plan treated a door still locked as one not in use; its story
  only left out the doors that can never be reached.
- Gates: `scripts/sanchin check`.
- Friction: none.

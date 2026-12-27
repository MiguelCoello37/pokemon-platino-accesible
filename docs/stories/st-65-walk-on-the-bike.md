---
id: ST-65
state: implemented
date: 2026-12-27
scenarios: tests/features/walk.feature
plan: docs/plans/core/st-65-walk-on-the-bike.md
---
# ST-65 — Shift+G walks to what is selected while on the bike

[Docs](../index.md) · [Stories](index.md)

**Plans:** [core](../plans/core/st-65-walk-on-the-bike.md) ·
[tool](../plans/tool/st-65-walk-on-the-bike.md)

As a player, I want Shift+G to ride to what J and L have selected when I am on
the bike, so that I don't have to get off to be taken there.

Depends on ST-63.

## Gherkin

- [tests/features/walk.feature](../../tests/features/walk.feature)

## Acceptance criteria

1. On the bike, Shift+G rides the way to what is selected, without getting off,
   and everything else is as in ST-63: what is said, where it ends and what
   stops it.
2. The ride never goes past a turn or past its end. It keeps the gear the player
   is in. In the fast one, when the player stops it, the bike rolls on up to two
   tiles after "Parado", as it does when they let go; and on Cycling Road the game
   takes it down the slope after "Has llegado" (the user, 2026-12-27).
3. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
   the player's Spanish Platinum, on Route 206 or in Eterna City, the player
   selects a place, presses Shift+G on the bike and gets there.

**Supersedes:** criterion 9 of [ST-63](st-63-walk-to-selected.md), on saying
"Ahora no" on the bike

## Scenario delta

- + tests/features/walk.feature: On the bike, the walk rides there
- + tests/features/walk.feature: The ride turns and ends where the way says
- ~ tests/features/walk.feature: Shift+G says not now

## Out of scope

- Taking out the bike, ledges jumped with it and bike slopes.

## Retro

- Corrections: the product owner recommended "Ahora no" on the bike; the user
  wanted it to ride.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none; split from ST-63 to fit the increment.

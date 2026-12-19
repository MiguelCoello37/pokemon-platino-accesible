---
id: ST-56
state: implemented
date: 2026-12-19
scenarios: tests/features/summary.feature
plan: docs/plans/core/st-56-summary-skills.md
---
# ST-56 — Hear the stats and the ability of a Pokémon

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the stats and the ability of a Pokémon, so that I decide whom to use.

Depends on ST-54.

**Plans:** [core](../plans/core/st-56-summary-skills.md)

The third page of the data shows the HP left and maximum, Attack, Defense,
Special Attack, Special Defense, Speed, and the ability with its description.

## Gherkin

- [tests/features/summary.feature](../../tests/features/summary.feature)

## Acceptance criteria

1. The page is heard with its title, the data beside it, the HP as "PS 17 de
   23", each stat with the game's label and its number, and the ability with its
   description.
2. J, K and L go through it: the HP, each stat and the ability with its
   description are one datum each. T says the whole page.
3. (no scenario: checked by ear, the game's text can't enter the repository) With the player's Spanish Platinum, the page is heard.

## Scenario delta

- + tests/features/summary.feature: The stats page is heard with the ability and its description
- + tests/features/summary.feature: J, K and L go through the stats one by one

## Out of scope

- Which stats the nature raises or lowers, beyond what the screen shows.

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`, `scripts/check --no-pending`, `scripts\windows-checks.ps1`.
- Friction: another story's session overwrote the DLLs of the user's install before the by-ear check.

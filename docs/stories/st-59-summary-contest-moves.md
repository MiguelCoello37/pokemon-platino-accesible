---
id: ST-59
state: pending
scenarios: tests/features/contest-data.feature
---
# ST-59 — Hear the contest moves of a Pokémon

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear a Pokémon's moves as contests see them, so that I choose moves for a contest.

Depends on ST-57 and ST-58.

This page lists the same moves with their contest type and PP. With A, a
selected move shows its appeal points, drawn as hearts, and its description.

## Gherkin

- [tests/features/contest-data.feature](../../tests/features/contest-data.feature)

## Acceptance criteria

1. The page is heard with its title, the data beside it and each move with its
   contest type and PP.
2. With A, the selected move is heard with its type, PP, the number of appeal
   hearts and its description; moving, T, J, K, L and changing places work as in
   [ST-57](st-57-summary-moves.md).
3. (no scenario: checked by ear, the game's text can't enter the repository) With the player's Spanish Platinum, the list and a move's detail are heard.

## Scenario delta

- + tests/features/contest-data.feature: The contest moves page is heard with each move's contest type
- + tests/features/contest-data.feature: A selected contest move is heard with its hearts and description

## Out of scope

- Contests themselves.

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

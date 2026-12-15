---
id: ST-66
state: ready
scenarios: tests/features/summary.feature
---
# ST-66 — Hear how an egg is doing

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear what an egg says, so that I know where I got it and how close it seems to hatching.

Depends on ST-55 and ST-67.

An egg only has one page besides the one that leaves: it writes when and where it
was got and how close it seems to hatching.

## Gherkin

- [tests/features/summary.feature](../../tests/features/summary.feature)

## Acceptance criteria

1. An egg is heard as "Huevo" with the sentences of its page. The data beside
   it that the screen doesn't show, such as level and gender, aren't said.
2. (no scenario: checked by ear, the game's text can't enter the repository) With the player's Spanish Platinum, the notes of an egg, if the player has one, are heard.

## Scenario delta

- + tests/features/summary.feature: An egg is heard with its notes and no level

## Out of scope

- How many steps are left to hatch: the game never shows them.

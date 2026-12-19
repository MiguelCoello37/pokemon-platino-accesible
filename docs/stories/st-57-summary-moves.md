---
id: ST-57
state: implemented
date: 2026-12-19
scenarios: tests/features/summary.feature
plan: docs/plans/core/st-57-summary-moves.md
---
# ST-57 — Hear the moves of a Pokémon in its data

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the moves of a Pokémon with what each does, and order them, so that I know what it can do in a battle.

Depends on ST-54 and ST-20.

**Plans:** [core](../plans/core/st-57-summary-moves.md)

The page of battle moves lists up to four with their type and PP. With A the
player selects one and the screen adds its class, power, accuracy and
description; A again marks it to change places with another.

## Gherkin

- [tests/features/summary.feature](../../tests/features/summary.feature)

## Acceptance criteria

1. The page is heard with its title, the data beside it and each move with its
   type and PP: "Placaje, tipo normal, 30 de 35 PP". Empty places aren't said.
2. J, K and L go through it move by move; T says the whole page.
3. With A, the selected move is heard with its type, class, power, accuracy, PP
   and description. A power or accuracy shown as dashes is "sin potencia" or "sin
   precisión" ("no power", "no accuracy").
4. With a move selected, moving up or down says the new move the same way, T
   says it again, and J, K and L go through its data one by one. The entry that
   leaves is heard with its word, the screen's own ("Cancelar" in the scenarios' fake game; the Spanish
   Platinum's entry reads "Salir").
5. Marking a move to change its place says "Moviendo Placaje" (user, 2026-12-19).
   Each move passed over is then heard, and after the exchange the move in its new
   place. Leaving the selection says the page again.
6. (no scenario: checked by ear, the game's text can't enter the repository) With the player's Spanish Platinum, the list, a move's detail, changing two moves and leaving are heard.

## Scenario delta

- + tests/features/summary.feature: The moves page is heard with each move's type and PP
- + tests/features/summary.feature: A selected move is heard with what it does
- + tests/features/summary.feature: Moving through the selected moves says each one
- + tests/features/summary.feature: Marking a move says it is being moved
- + tests/features/summary.feature: Two moves that change places are heard in their new order

## Out of scope

- Forgetting a move to learn another, which also uses this screen: a [proposal](../proposals/index.md).

## Retro

- Corrections: changing the moves' order is the product owner's, shown to the user as part of the page.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

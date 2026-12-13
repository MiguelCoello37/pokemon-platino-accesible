---
id: ST-54
state: implemented
date: 2026-12-13
scenarios: tests/features/summary.feature
plan: docs/plans/core/st-54-summary-info.md
---
# ST-54 — Hear the information page of a Pokémon's data

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the first page of a Pokémon's data, whole or one datum at a time, so that I know what a Pokémon of mine is.

Depends on ST-53.

**Plans:** [core](../plans/core/st-54-summary-info.md)

"Datos" opens the data of a Pokémon in pages, changed with left and right; up
and down change Pokémon. Every page shows beside it the name, the level, the
gender, the ball, the item held and the Pokémon's marks. The first page adds the
Pokédex number, the species, the types, the original trainer, the ID number, the
experience and what is left to the next level
(`applications/pokemon_summary_screen`).

## Gherkin

- [tests/features/summary.feature](../../tests/features/summary.feature)

## Acceptance criteria

1. When the data appear, the player hears the page's title and all its data in
   one go, the ones beside the page first: name, level, gender, status condition,
   ball, item held; then the page's, each with its label: "Info. Turtwig, nivel 5,
   macho, Poké Ball, objeto: Baya Aranja. N.º 387, especie: Turtwig, tipo: planta,
   entrenador original: Lucas, número ID 01234, puntos de experiencia 135, para el
   siguiente nivel 44". The title, the types and the item are the game's words; the
   labels are said in full, not as the screen abbreviates them.
2. The marks the screen shows are heard after the item: "variocolor", the
   Pokérus, cured or not, and the player's own markings.
3. T says the whole page again, interrupting what was being spoken.
4. L says the next datum of the page and J the one before, going round; K says
   the current one again. After a page appears, the first L or K says the first
   datum and the first J the last. Each press interrupts, and holding the key
   counts as one press.
5. Left and right change page: the new page is heard with its title, and J, K
   and L go through its data. A page no story covers yet is heard by its title
   alone.
6. Up and down change Pokémon: the same page is heard, with the new Pokémon's
   data.
7. The page that leaves is heard with its word. When the data close, what is
   being spoken of them stops, the team screen's selected Pokémon is heard, and T,
   J, K and L say nothing of the data.
8. (no scenario: checked by ear, the game's text can't enter the repository) With the player's Spanish Platinum, the information page, T, J, K, L, another page, another Pokémon and leaving are heard.

## Scenario delta

- + tests/features/summary.feature: The information page is heard whole when the data appear
- + tests/features/summary.feature: The marks of a Pokémon are heard
- + tests/features/summary.feature: T says the whole page of data again
- + tests/features/summary.feature: J, K and L go through the data of the page
- + tests/features/summary.feature: J from the start of a page says its last datum
- + tests/features/summary.feature: Changing page says the new page's title
- + tests/features/summary.feature: Changing Pokémon says the same page of the new one
- + tests/features/summary.feature: Closing the data goes back to the team screen

## Out of scope

- The other pages: [ST-55](st-55-summary-memo.md) to [ST-60](st-60-summary-ribbons.md).
- An egg's data: [ST-55](st-55-summary-memo.md), its only page.
- The data opened from a battle or from the PC: a [proposal](../proposals/index.md).

## Retro

- Corrections: the user added that J, K and L read the data one by one, besides the whole page on opening and with T.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

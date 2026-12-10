---
id: ST-41
state: implemented
date: 2026-12-10
scenarios: tests/features/party-gauge.feature
plan: docs/plans/core/st-41-party-gauge.md
---
# ST-41 — Hear how many Pokémon the trainer has, and how many are still standing

[Docs](../index.md) · [Stories](index.md)

**Plan:** [core](../plans/core/st-41-party-gauge.md)

As a player, I want to hear the rows of Poké Balls the game shows in a battle
against a trainer, so that I know how many Pokémon the trainer has left and how
mine are before I choose what to do.

Depends on ST-22, whose rule for texts that come one after another it follows.

The [party gauge](../glossary/party-gauge.md) is the row of six Poké Balls the
game shows for each side in a battle against a trainer: at the start, both
rows; in the middle of the battle, when the trainer is about to send out the
next Pokémon, the trainer's row again. Each ball is an empty slot, a Pokémon
standing, a Pokémon with a [status condition](../glossary/status-condition.md)
or a fainted Pokémon (`include/battle/party_gauge.h` in `pret/pokeplatinum`).

## Gherkin

- [tests/features/party-gauge.feature](../../tests/features/party-gauge.feature)

## Acceptance criteria

1. Each time the game shows the trainer's party gauge, the player hears it
   without pressing a key: "Rival: 3 Pokémon, 2 en pie, 1 con estado" ("Rival:
   3 Pokémon, 2 standing, 1 with a status condition").
2. Each time the game shows the player's party gauge, the player hears it the
   same way, after the trainer's when both appear together: "Tu equipo: 6
   Pokémon, 6 en pie" ("Your team: 6 Pokémon, 6 standing").
3. The number of Pokémon is the balls that aren't an empty slot. "En pie" are
   the ones that haven't fainted, the ones with a status condition among them.
   "Con estado" are the ones with a status condition; with none, that part isn't
   said.
4. The data are the ones the balls show at that moment, also when the gauge
   appears again in the middle of the battle.
5. The gauge waits for what is being spoken to end, and doesn't interrupt it, as
   a battle text does (ST-22). A text that appears while it is being spoken
   waits for it in the same way.
6. (no scenario: a scenario of it would pass before the story, since nothing is
   heard today either) In a battle against wild Pokémon the game shows no party
   gauge, and nothing of this is heard.
7. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
   the player's Spanish Platinum, at the start of the first battle against
   Barry, the player hears "Rival: 1 Pokémon, 1 en pie" and then "Tu equipo: 1
   Pokémon, 1 en pie", and no battle text is cut.

## Scenario delta

- + tests/features/party-gauge.feature: The trainer's party gauge is heard when it appears
- + tests/features/party-gauge.feature: The player's party gauge is heard after the trainer's
- + tests/features/party-gauge.feature: Empty slots aren't counted
- + tests/features/party-gauge.feature: Pokémon with a status condition are standing
- + tests/features/party-gauge.feature: The trainer's party gauge is heard again in the middle of the battle
- + tests/features/party-gauge.feature: The party gauge waits for the text being spoken
- + tests/features/party-gauge.feature: A text that appears waits for the party gauge

## Out of scope

- A key to hear the party gauge again, and T repeating it.
- Which Pokémon has fainted or has a status condition: the gauge doesn't say it.
- The names of the trainer's Pokémon not yet in battle.

## Retro

- Corrections: the product owner recommended hearing it also with a key and
  only the trainer's gauge; the user chose only when the game shows it, and both
  rows, after learning the player's row is on screen too.
- Repeated questions: none.
- Escaped: when the gauge appears and the four kinds of ball came from the
  game's source, not from the user; whether the game shows the gauge again in
  the middle of the battle is written as "each time the game shows it", so the
  story holds either way.
- Gates: `scripts/sanchin check`.
- Friction: none.

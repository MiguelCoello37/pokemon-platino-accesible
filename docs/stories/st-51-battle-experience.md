---
id: ST-51
state: implemented
date: 2026-12-12
plan: docs/plans/core/st-51-battle-experience.md, docs/plans/tool/st-51-battle-experience.md
scenarios: tests/features/battle-experience.feature
---
# ST-51 — Hear how much experience my Pokémon has toward its next level

[Docs](../index.md) · [Stories](index.md)

As a player, I want a key that says how full my Pokémon's experience bar is in
a battle, so that I know how close it is to the next level.

Depends on ST-23.

In a single battle the game shows a bar of experience under the player's
Pokémon's HP, with no numbers, and none for the opposing Pokémon. It is made of
12 cells of 8 pixels, so it has 96 steps. In a double battle the bar isn't shown
at all, and at level 100 it is shown empty (`src/battle/healthbox.c` in
`pret/pokeplatinum`). Saying the bar and nothing more gives the player what the
screen shows, as H does with the opposing Pokémon's HP bar.

## Gherkin

- [tests/features/battle-experience.feature](../../tests/features/battle-experience.feature)

## Acceptance criteria

1. In a single battle, Shift+E says how full the experience bar of the player's
   Pokémon is, interrupting what was being spoken. Holding the keys says it
   once.
2. It is heard as the name and the percentage of the bar, in the same way as the
   opposing Pokémon's HP in H: "Turtwig, experiencia 67 por ciento"
   ("Turtwig, experience 67 percent"). The percentage is the one of the bar's 96
   steps, rounded to the nearest whole number, so an empty bar is 0 and a full
   one 100. The name is the one the game shows: the nickname, if it has one.
3. The bar is the one the game shows at that moment: experience gained in the
   battle isn't heard before the game shows it, and after it the new bar is
   heard.
4. A Pokémon at level 100, whose bar the game shows empty, is heard as its name
   and "nivel máximo" ("maximum level"), not as 0 percent.
5. In a double battle Shift+E says "Ahora no" ("Not now"), as the game shows no
   bar there.
6. Shift+E does the same with the Bag or the screen to change Pokémon open from
   the battle.
7. Outside a battle, or with no Pokémon of the player's in it, Shift+E says
   "Ahora no" ("Not now").
8. If the game's memory can't be read, Shift+E says so, as C does. With a ROM
   version that isn't supported, it says nothing.
9. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
   the player's Spanish Platinum, in a single battle, Shift+E says the
   Pokémon's name and a percentage that matches the bar on screen, and the new
   one after winning experience, with no letter heard from NVDA. E alone, with
   Ctrl or Alt, or Shift+E in another program, does nothing of this.

## Scenario delta

- + tests/features/battle-experience.feature: The experience bar is heard as a percentage
- + tests/features/battle-experience.feature: The percentage is the bar's, rounded to the nearest whole number
- + tests/features/battle-experience.feature: A nickname is heard instead of the species
- + tests/features/battle-experience.feature: The experience heard is the one on screen, not the one a battle will give
- + tests/features/battle-experience.feature: The experience is heard as it is after the game shows it
- + tests/features/battle-experience.feature: The full bar is heard while a level up is shown
- + tests/features/battle-experience.feature: A Pokémon at level 100 is heard as maximum level
- + tests/features/battle-experience.feature: Shift+E says "Not now" in a double battle
- + tests/features/battle-experience.feature: The experience is heard on the screens opened from the battle
- + tests/features/battle-experience.feature: Shift+E says "Not now" with no Pokémon of the player's in battle
- + tests/features/battle-experience.feature: Shift+E interrupts what is being spoken
- + tests/features/battle-experience.feature: Holding Shift+E says the experience once
- + tests/features/battle-experience.feature: Shift+E says the memory can't be read
- + tests/features/battle-experience.feature: Shift+E says nothing with a ROM version that isn't supported

## Out of scope

- Exact points, or how many are missing for the next level: the game shows them
  only in the Pokémon's summary, not in the battle.
- The experience gained after a battle, and the level up: they are the battle's
  texts ([ST-22](st-22-battle-text.md)).
- Saying the experience without a key when it changes.
- The experience of the opposing Pokémon, which has none, and of the Pokémon of
  the party that aren't in battle.

## Retro

- Corrections: the user asked for how much is left to level up; the game shows
  the bar only, so the story gives the bar as a percentage, which the user
  chose over exact points, "casillas de 12" and the combination of both.
- Repeated questions: none.
- Escaped: "nivel máximo" at level 100 (criterion 4) and the rounding of the
  percentage (criterion 2) are the product owner's, from the game's source; the
  user wasn't asked about them. That Shift+E is free in BizHawk's default
  hotkeys is for the tech-lead to check.
- Gates: `scripts/sanchin check`.
- Friction: the bar shows no numbers, so the request needed a parity decision.

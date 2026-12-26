---
id: ST-81
state: pending
scenarios: tests/features/battle-pokemon.feature
---
# ST-81 — Hear how a Pokémon is when it comes out in a battle

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the data of each Pokémon when it comes out in a
battle, the opposing ones and mine, so that I know what I face and with what
without pressing a key.

Depends on ST-22 and ST-80, whose way of saying whose a Pokémon is it follows.

When a Pokémon comes out, the game shows its box on the top screen, with its
name, level, gender, HP and status condition. A sighted player sees it at once;
today the player hears only the text that names the Pokémon.

## Gherkin

- [tests/features/battle-pokemon.feature](../../tests/features/battle-pokemon.feature)

## Acceptance criteria

1. When a Pokémon comes out in a battle and the game shows its box, the player
   hears it without pressing a key, once, as J, K and L say it (ST-80): "Rival:
   Chimchar, nivel 5, macho, 100 por ciento", "Tuyo: Turtwig, nivel 5, macho, 17
   de 23 PS", or "Aliado: …" for a partner's.
2. It is heard each time one comes out: at the start of a battle, against wild
   Pokémon and in the Safari Zone too, and when a Pokémon is changed or another
   takes the place of a fainted one. A Pokémon that left and comes out again is
   heard again.
3. When several come out at once, they are heard one after the other in the order
   of J and L: the opposing ones from left to right, and then the player's side.
4. It waits for what is being spoken to end, without interrupting it, and a text
   or a question that appears after it waits for it, as battle texts do (ST-22).
5. Moving in a menu cuts it, and so does the next text after a press the game
   was waiting for, as with battle texts (ST-22). What is cut isn't said again.
6. A box that goes away and comes back with the same Pokémon still in battle
   isn't heard: nor is it after the Bag or the screen to change Pokémon closes
   with no change.
7. It selects nothing: J, K and L go on from the Pokémon that was selected. T
   still says the text or the question.
8. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
   the player's Spanish Platinum, at the start of a wild battle and of one
   against a trainer, and after changing Pokémon, the player hears the data of
   each one that comes out after the text that names it, and no battle text is
   cut.

## Scenario delta

- + tests/features/battle-pokemon.feature: A Pokémon is heard when it comes out
- + tests/features/battle-pokemon.feature: A wild Pokémon is heard when it comes out in the Safari Zone
- + tests/features/battle-pokemon.feature: The Pokémon that takes the place of another is heard
- + tests/features/battle-pokemon.feature: A Pokémon that comes out again is heard again
- + tests/features/battle-pokemon.feature: Two Pokémon that come out at once are heard from left to right
- + tests/features/battle-pokemon.feature: A Pokémon that comes out waits for the text being spoken
- + tests/features/battle-pokemon.feature: The battle's question waits for the Pokémon that came out
- + tests/features/battle-pokemon.feature: Moving in the actions menu cuts the Pokémon that came out
- + tests/features/battle-pokemon.feature: A box that comes back with the same Pokémon isn't heard again
- + tests/features/battle-pokemon.feature: A Pokémon that comes out doesn't change the selected one

## Out of scope

- Saying the HP or the status condition without a key when they change.
- Turning this off or shortening it: a setting for how much is heard is another
  story.
- What is heard on loading a save state in the middle of a battle.
- The experience bar, which Shift+E says (ST-51).

## Retro

- Corrections: none; the user took every recommendation.
- Repeated questions: none.
- Escaped: the box that comes back (criterion 6), the order of several at once
  (criterion 3) and selecting nothing (criterion 7) are the product owner's.
- Gates: `scripts/sanchin check`.
- Friction: when each box appears, and when it goes away without its Pokémon
  leaving, wasn't traced in the player's game; the tech-lead needs that trace
  before planning.

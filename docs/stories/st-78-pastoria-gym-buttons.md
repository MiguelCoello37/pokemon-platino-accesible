---
id: ST-78
state: ready
holder: tech-lead-st78
scenarios: tests/features/pastoria-gym.feature
plan: docs/plans/core/st-78-pastoria-gym-buttons.md
---
# ST-78 — Find the buttons of the Pastoria Gym and hear the ways its water leaves open

[Docs](../index.md) · [Stories](index.md)

As a player, I want to find the buttons on the floor of the Pastoria Gym, hear
what the water does when I step on one, and be told only ways I can walk with the
water as it is, so that I can reach the Gym Leader.

Depends on ST-19, ST-43 and ST-63.

**Plans:** [core](../plans/core/st-78-pastoria-gym-buttons.md)

The Pastoria Gym is a pool with ten buttons on its floor: four orange, four green
and two blue. Stepping on one moves the water: orange takes it down, green to the
middle, blue up. Each level opens some walkways and shuts others. Coming in from
the city, the water is always at the middle. A sighted player sees the buttons,
the water and the walkways, a short walk away.

## Gherkin

- [tests/features/pastoria-gym.feature](../../tests/features/pastoria-gym.feature)

## Acceptance criteria

1. Every button is a place of the gym, in "Lugares" and in "Todos", heard with J,
   K and L from anywhere in it as any other (ST-19): "Botón naranja 1, 1 abajo".
   They are "Botón naranja", "Botón verde" and "Botón azul" ("Orange button",
   "Green button", "Blue button").
2. The buttons of one colour are numbered from left to right and, in the same
   column, from top to bottom; each keeps its number whatever the water does.
3. When a button the player steps on moves the water, once the water stops the
   player hears the button and the level, without pressing anything: "Botón
   naranja, agua baja", "Botón verde, agua media", "Botón azul, agua alta"
   ("Orange button, low water", "Green button, middle water", "Blue button, high
   water"). After a walk to the button, "Has llegado" is heard first.
4. Stepping on a button of the colour already pressed moves nothing, and nothing
   is said of the water.
5. In the gym, the way of G is one the player can walk with the water as it is
   now, to a button, a person or the exit; "No hay camino" is heard when the water
   leaves none.
6. That way never steps, before its end, on a button that would move the water.
7. Shift+G walks the same way, onto the button.
8. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, by the first orange button, L finds it, the player
   steps on it, hears the water go down, and Shift+G takes them to a green button
   that had no way before.

## Scenario delta

- + tests/features/pastoria-gym.feature: The buttons are places of the gym
- + tests/features/pastoria-gym.feature: The buttons of one colour are numbered
- + tests/features/pastoria-gym.feature: A button keeps its number when the water moves
- + tests/features/pastoria-gym.feature: A button that moves the water says its colour and the level
- + tests/features/pastoria-gym.feature: After a walk to a button, the end of the walk is heard first
- + tests/features/pastoria-gym.feature: A button already pressed says nothing
- + tests/features/pastoria-gym.feature: The way is one the water leaves open
- + tests/features/pastoria-gym.feature: The water can leave no way to the Leader
- + tests/features/pastoria-gym.feature: The way changes with the water
- + tests/features/pastoria-gym.feature: The way doesn't step on another button that would move the water
- + tests/features/pastoria-gym.feature: Shift+G walks onto a button

## Out of scope

- Saying, going through the buttons with J and L, which ones have a way: G says it.
- Saying the water's level on coming in, or asking for it with a key.
- Hints of which button to step on next: [ST-79](st-79-pastoria-gym-hint.md).
- Ways that step on buttons to get further.
- The other gyms' puzzles.

## Retro

- Corrections: the user chose the button's colour together with the level over the
  level alone, and the way only with G over "No hay camino" in the list.
- Repeated questions: none.
- Escaped: the numbering order, silence on a button already pressed, and a way
  that avoids the other buttons were the product owner's.
- Gates: `scripts/sanchin check`.
- Friction: the ground's heights decide what can be walked, not only its tiles; a
  simulation of the game's rules gave the scenarios' ways, and the trace kit
  walked two of them in the player's game.

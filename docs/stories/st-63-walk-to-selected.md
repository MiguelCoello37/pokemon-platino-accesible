---
id: ST-63
state: implemented
date: 2026-12-14
scenarios: tests/features/walk.feature
plan: docs/plans/core/st-63-walk-to-selected.md
---
# ST-63 — Walk to what J and L have selected with Shift+G

[Docs](../index.md) · [Stories](index.md)

As a player, I want Shift+G to walk my character to what J and L have selected,
by the way G says, so that I get to a door, a person or a Poké Ball without
keying in every stretch myself.

Depends on ST-43.

**Plans:** [core](../plans/core/st-63-walk-to-selected.md) ·
[tool](../plans/tool/st-63-walk-to-selected.md)

The [walk](../glossary/walk.md) is an aid that acts for the player, which the
vision allows only when the player asks for it (principle 2).

## Gherkin

- [tests/features/walk.feature](../../tests/features/walk.feature)

## Acceptance criteria

1. Shift+G says "Caminando hasta <name>" ("Walking to <name>"), with the name J,
   K and L say for what is selected, and walks the character there by the way G
   says (ST-43).
2. The character runs when the player has the running shoes and the game lets
   them run, and walks otherwise. It never takes out the bike.
3. When the walk reaches its end, the player hears "Has llegado" ("You're
   there"). To a door or a connection, the character goes through it, as the way
   does.
4. To what can't be stepped on, such as a person or a Poké Ball, the walk leaves
   the character next to it and facing it, across the counter when there is one,
   and never presses A.
5. A direction of the D-pad or Shift+G again stops the walk where the character
   is, and the player hears "Parado" ("Stopped"). From then on the directions
   move the character as always.
6. A battle, a conversation, a menu or anything else of the game that takes the
   character from the player ends the walk. Nothing is said for it, and the
   character doesn't move again until the player asks.
7. When someone gets in the way, or what is selected moves, the walk works the
   way out again and goes on, saying nothing. With no way left, it stops and the
   player hears "No hay camino" ("No way there").
8. With nothing selected, Shift+G selects the nearest entry of the category and
   walks to it. Where the player is already at the end of the way, it says
   "Aquí" ("Here"); with no way, "No hay camino"; with nothing in the category,
   what K says. In none of the three does the character move.
9. Shift+G interrupts what is being spoken and holding it counts as one press.
   During a conversation, with a menu open, on the bike and outside the
   overworld it says "Ahora no" ("Not now"), moves nothing and keeps what is
   selected.
10. The other shortcuts don't stop the walk, and choosing something else with J
    or L doesn't change where it goes.
11. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
    the player's Spanish Platinum, in Jubilife City, the player selects the
    Pokémon Center from behind a building, presses Shift+G and ends up inside it.

## Scenario delta

- + tests/features/walk.feature: Shift+G says where it walks and takes the way of G
- + tests/features/walk.feature: The character runs with the running shoes
- + tests/features/walk.feature: Without the running shoes the character walks
- + tests/features/walk.feature: A walk to a door goes through it
- + tests/features/walk.feature: A walk to a person ends facing them, without pressing A
- + tests/features/walk.feature: A direction stops the walk
- + tests/features/walk.feature: Shift+G again stops the walk
- + tests/features/walk.feature: The game taking the character ends the walk
- + tests/features/walk.feature: Someone in the way is walked round
- + tests/features/walk.feature: A way closed during the walk stops it
- + tests/features/walk.feature: With nothing selected, the walk goes to the nearest
- + tests/features/walk.feature: Shift+G with nowhere to walk
- + tests/features/walk.feature: Shift+G says not now
- + tests/features/walk.feature: Other shortcuts don't change the walk

## Out of scope

- Jumping ledges, cutting trees and breaking rocks: [ST-64](st-64-walk-through-obstacles.md).
- Walking while on the bike: [ST-65](st-65-walk-on-the-bike.md).
- Pushing rocks, surfing and walking to another map: [proposals](../proposals/index.md).

## Retro

- Corrections: the product owner recommended any key to stop, silence until the
  end and "Aquí" on arrival; the user chose directions or Shift+G, "Caminando
  hasta {destino}", and "Has llegado".
- Repeated questions: none.
- Escaped: a destination that moves being followed, the other shortcuts not
  stopping the walk, a menu ending it and "Ahora no" with a menu open were the
  product owner's.
- Gates: `scripts/sanchin check`.
- Friction: one request became three stories to fit the increment.

---
id: ST-69
state: ready
holder: tech-lead
scenarios: tests/features/battle-switch.feature
---
# ST-69 — Hear the team in a battle and change Pokémon

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the Pokémon of my team when I choose whom to send out in a battle, and what I can do with each, so that I change Pokémon knowing who is fit to fight.

Depends on ST-21, ST-23 and ST-52.

The Pokémon option of the [actions menu](../glossary/actions-menu.md) opens the
[switch screen](../glossary/switch-screen.md) on the
[touch screen](../glossary/touch-screen.md), with the question "Elige un
Pokémon." in the box at the bottom of that screen. It shows up to six Pokémon, two by two, and a button
with an arrow to go back. A Pokémon is shown with its name, level, gender, HP in
numbers and, when it has one, its [status condition](../glossary/status-condition.md);
a fainted one shows so. Choosing one opens the switch menu, which has no question: it shows the
Pokémon's name and gender, its picture, a big button to switch to it, two small ones
for its data and its moves, and the arrow to go back; the cursor starts on the big
button, and on an egg the data and moves buttons show no word. When the switch
can't be made the game writes why and returns to that menu
(`src/battle_sub_menus/battle_party.c` in `pret/pokeplatinum`).

## Gherkin

- [tests/features/battle-switch.feature](../../tests/features/battle-switch.feature)

## Acceptance criteria

1. When the switch screen appears, the player hears the question "Elige un
   Pokémon.", which the game prints at once and says by no voice, and after it,
   without cutting it, the selected Pokémon: "Staravia, nivel 20, hembra, 13 de 56 PS, 1 de
   6" ("Staravia, level 20, female, 13 of 56 HP, 1 of 6"). The name, the gender
   and the HP are said as in [ST-52](st-52-party-screen.md). It is heard once
   while nothing moves. [DOUBT: the scenario's Given "the player is still hearing
   the page 'Elige un Pokémon.'" makes the question a text printer's page, which the
   tool says by itself, so the scenario passes without the tool saying the question
   and "nothing interrupted" it checks nothing new. Rewrite it so the game prints the
   question at once and nothing says it but the tool.]
2. A status condition is heard after the HP, and a Pokémon that is fighting
   now says so after that: "Staravia, nivel 20, hembra, 13 de 56 PS, envenenado,
   en combate, 1 de 6" ("..., poisoned, in battle, ..."). A fainted one is
   "debilitado" ("fainted").
3. An egg is heard as "Huevo" ("Egg") with its position, and nothing else.
4. When the selection moves, the player hears only the new entry, interrupting
   what was being spoken. The button to go back, which shows only an arrow, is
   heard as "Volver" ("Back") with no position. A press that doesn't move the
   selection says nothing and doesn't interrupt.
5. T says the selected entry again, interrupting what was being spoken.
6. When the player chooses a Pokémon, the player hears the selected button of the
   switch menu, with the game's own word and no position, interrupting what was
   being spoken. It is "Cambiar" ("Switch"), where the cursor starts. The
   Pokémon's name and gender are not said again.
7. When the selection moves in the switch menu, the player hears only the new
   button, interrupting what was being spoken. A press that doesn't move the
   selection says nothing and doesn't interrupt. T says the selected button
   again. On an egg, the buttons for its data and its moves are heard as "Datos"
   and "Movimientos", though the game prints no word on them.
8. When the switch can't be made, the player hears what the game writes. When
   the menu is back, the player hears its selected button again.
9. When the player goes back from the switch menu, the player hears the Pokémon
   they had chosen again, as in criterion 1 without the question.
10. When the switch is made, or the player goes back to the actions menu, what is
    being spoken of the screen stops, and T says nothing of it.
11. (no scenario: checked by ear, the game's text can't enter the repository)
    With the player's Spanish Platinum, from the save state in BizHawk's slot 3
    (Staravia fighting, Shinx fainted, four more Pokémon), the six Pokémon and
    the button to go back are heard, then the switch menu of Shinx and of one
    that can fight, with the message of the switch that can't be made, and T.

## Scenario delta

- + tests/features/battle-switch.feature: The switch screen says the selected Pokémon after the question
- + tests/features/battle-switch.feature: A status condition and the Pokémon that is fighting are heard after the HP
- + tests/features/battle-switch.feature: A fainted Pokémon of the switch screen is heard as fainted
- + tests/features/battle-switch.feature: An egg of the switch screen is heard as an egg
- + tests/features/battle-switch.feature: Moving in the switch screen says only the new entry
- + tests/features/battle-switch.feature: A press at the edge of the switch screen says nothing
- + tests/features/battle-switch.feature: T says the selected Pokémon of the switch screen again
- + tests/features/battle-switch.feature: Choosing a Pokémon says the button of the switch menu
- + tests/features/battle-switch.feature: The buttons of an egg are heard with words
- + tests/features/battle-switch.feature: Moving in the switch menu says only the new button
- + tests/features/battle-switch.feature: A press at the edge of the switch menu says nothing
- + tests/features/battle-switch.feature: T says the selected button of the switch menu again
- + tests/features/battle-switch.feature: A switch that can't be made says why
- + tests/features/battle-switch.feature: Going back from the switch menu says the Pokémon again
- + tests/features/battle-switch.feature: Closing the switch screen stops it being spoken

## Out of scope

- The data page and the moves page of a Pokémon, with the sheet of each move, and the
  way back from them: a [proposal](../proposals/index.md). Their buttons are heard
  in the switch menu, but what they open isn't heard until then.
- Choosing the Pokémon to send out when one faints, and the team screen when using an
  item from the Bag in a battle: the first is the same screen with another question,
  checked when the player gets there; the second is a
  [proposal](../proposals/index.md).
- The question "Elige un Pokémon." in other places ([ST-22](st-22-battle-text.md)).
- Which item a Pokémon holds: the screen doesn't show it.

## Retro

- Corrections: the user wanted the list and what opens on choosing in one story; the
  product owner split the data and moves pages into another, which the user accepted.
  The user chose to hear the question first and "en combate" for the Pokémon that
  fights.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none. The save state's picture showed the screen without opening BizHawk.

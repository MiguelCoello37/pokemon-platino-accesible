---
id: ST-21
state: ready
holder: tech-lead-st-21
scenarios: tests/features/battle.feature
plan: docs/plans/core/st-21-battle-actions.md, docs/plans/tool/st-21-battle-actions.md
---
# ST-21 — Hear Fight, Bag, Pokémon and Run in a battle

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the selected option of the battle's first menu, so
that I fight, open the Bag, change Pokémon or run without guessing.

Depends on ST-20.

**Plans:** [core](../plans/core/st-21-battle-actions.md), [tool](../plans/tool/st-21-battle-actions.md)

The [actions menu](../glossary/actions-menu.md) is on the touch screen: Fight
on top, and under it Bag, Run and Pokémon, from left to right. It appears right
after the question "¿Qué debería hacer…?" on the top screen. The game shows it
in four ways (`src/battle/battle_subscreen.c` in `pret/pokeplatinum`):

- The first battle of the game has only Fight.
- In a double battle, the second Pokémon's menu may have a button to go back to
  the first one's where Run was.
- The Safari Zone has Ball, Bait and Mud where Fight, Bag and Pokémon were.
- The first time the player battles after starting the game, or after they
  touched the screen, nothing is selected until a button is pressed. That press
  only shows the selection: it doesn't choose or move.

## Gherkin

- [tests/features/battle.feature](../../tests/features/battle.feature)

## Acceptance criteria

1. When the actions menu appears, the player hears the selected option once
   what was being spoken ends, without interrupting it; at once if nothing was
   being spoken. It is heard once while nothing moves, and again when the menu
   appears again: in the next turn, or after going back.
2. An option is heard with the game's own word and nothing else: "Luchar". Its
   position isn't said. In a double battle and in the Safari Zone it is the word
   the menu shows there.
3. When the selection moves, the player hears the new option, interrupting what
   was being spoken. If the option before it was still waiting to be heard, it
   is never heard.
4. A press that doesn't move the selection, at an edge of the menu, says nothing
   and doesn't interrupt what is being spoken.
5. When the player chooses an option, the one being spoken stops, and one still
   waiting is never heard. The project says nothing about the menu closing.
6. While the game shows nothing selected, no option is heard. When a button
   makes the game show the selection, the selected option is heard,
   interrupting what was being spoken.
7. T never says the actions menu's option: it says the page of the text box, if
   there is one (ST-08). If the option was still waiting to be heard, it is
   heard after the page.
8. (no scenario: checked by ear, the game's text can't enter the repository)
   With the player's Spanish Platinum, in a battle after the first one, the four
   options are heard moving around the menu, and the selected one again after
   going back from the moves menu and in the next turn. In the first battle,
   only Fight is heard. The double battle and the Safari Zone are checked when
   the player gets there; the story doesn't wait for them.

## Scenario delta

- + tests/features/battle.feature: The selected action waits for what is being spoken
- + tests/features/battle.feature: The selected action is heard at once in silence, and only once
- + tests/features/battle.feature: The action is heard again when the actions menu appears again
- + tests/features/battle.feature: An action is heard with the word the menu shows
- + tests/features/battle.feature: Moving around the actions menu says the new option at once
- + tests/features/battle.feature: Moving before the first action is heard says only the new one
- + tests/features/battle.feature: A press at the edge of the actions menu says nothing
- + tests/features/battle.feature: Choosing an action stops it being spoken
- + tests/features/battle.feature: An action chosen before it is heard is never heard
- + tests/features/battle.feature: An action is heard once a button makes the game show it selected
- + tests/features/battle.feature: T says the text box, not the action
- + tests/features/battle.feature: T keeps the action waiting until the page ends

## Out of scope

- The screens the Bag and Pokémon options open.
- Which texts of the battle are heard, the question "¿Qué debería hacer…?"
  among them ([ST-22](st-22-battle-text.md)).
- The rest of what the touch screen shows: the Pokémon's picture and the balls
  of each team.
- Pal Park's menu.
- The battle where the game shows how to catch a Pokémon: it plays by itself,
  with nothing selected.

## Retro

- Corrections: none. The user chose that this menu waits for the text, unlike
  the moves menu (ST-20), so as not to lose the end of the turn.
- Repeated questions: the silence with nothing selected was already decided in
  ST-20 for the moves menu; asked again because here it happens without touching
  the screen.
- Escaped: the interruption in criterion 6 and the option that keeps waiting in
  criterion 7 are the product owner's, from the answer that a press cuts the
  text.
- Gates: `scripts/sanchin check`.
- Friction: the save state in slot 5 is the first battle, whose menu has only
  Fight, so criterion 8 needs a later battle.

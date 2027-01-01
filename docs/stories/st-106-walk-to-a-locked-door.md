---
id: ST-106
state: pending
---
# ST-106 — Hear that the door Shift+G walked to is locked

[Docs](../index.md) · [Stories](index.md)

As a player, I want the walk of Shift+G to a building whose door is locked to end
saying so, so that I don't think there was no way to it.

Depends on [ST-61](st-61-locked-doors.md) and [ST-63](st-63-walk-to-selected.md).

Found playing on 2027-01-01, and approved by the user as a story.

What is known:

- In Canalave City, with "Taberna Bahía" selected, Shift+G took the character to the
  tile below its door and then said "No hay camino" ("No way there"). From there, G
  says "1 arriba" ("1 up").
- A on that door reads "La puerta está completamente cerrada. No parece que pueda
  abrirse."
- The saved state `canalave-city-locked-inn` is four steps below the door.

## Acceptance criteria

1. When the walk reaches a locked door, the character ends facing it and the player
   hears that they are there, and not "No hay camino". [DOUBT: "Has llegado" alone, or
   also that the door is locked?]
2. G and Shift+G with the character already in front of the locked door agree.
   [DOUBT: what do they say there?]

[DOUBT: the Valley Windworks and the Survival Area have a locked door too until the story
opens them. Do their walks end the same? Not traced: no save state is there.]

## Out of scope

- Opening the door: the player does it with A.

---
id: ST-102
state: pending
---
# ST-102 — Hear the team when choosing whom to use an item on in a battle

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear my team when a battle's Bag asks whom to use an item on,
so that I give it to the right Pokémon.

Depends on [ST-69](st-69-battle-switch.md) and [ST-72](st-72-battle-bag.md), which
both left this screen out.

Asked for by the user on 2027-01-01. In a battle, the player chooses an item for a
Pokémon in the Bag and presses "USAR"; the team appears and nothing is said. What
the battle writes afterwards is heard ("PP restaurados.", "No tendría ningún
efecto.").

What is known:

- Traced that day, hidden, from the saved states `battle-ninja-boy-torterra` (an
  Éter: silence for some 290 frames, until B) and `battle-ninja-boy-golbat`. The
  cursor wasn't moved and T wasn't pressed. It was silent before
  [ISSUE-11](../issues/issue-11-battle-bag-silent-when-first-opened.md)'s fix too.
- The game opens the [switch screen](../glossary/switch-screen.md)'s own task in
  another mode, 2, using an item
  ([note](../implementation/battle-switch-screen.md), from the decompilation). In the
  code, the tool asks for the modes that choose whom to send out and the one that
  learns a move, and for that one never. The mode hasn't been read in a trace.
- The saved state `battle-wake-item-target` is, by its description, on this screen.

## Acceptance criteria

1. When the screen appears, the player hears what it asks and the selected Pokémon,
   as in [ST-69](st-69-battle-switch.md), and moving says only the new entry. T says
   the selected entry again. [DOUBT: what does the screen ask, and is the
   item's name on it?]
2. When the item is for one move, as an Éter, the player hears the moves to choose
   from, with their PP. [DOUBT: what does that screen show?]
3. What the screen writes when the item can't be used is heard. [DOUBT: in this
   screen, or back in the battle's text, which is already heard?]
4. When the screen closes, what is being spoken of it stops, and going back says the
   Bag again, as in [ST-72](st-72-battle-bag.md).

## Out of scope

- The data and moves pages of a Pokémon: a [proposal](../proposals/index.md).
- The team screen outside a battle: [ST-87](st-87-choose-a-pokemon.md).

---
id: ST-105
state: pending
---
# ST-105 — Hear what a Pokémon gains when it levels up in a battle

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear how much each stat of my Pokémon goes up when it levels
up in a battle, so that I know how it is growing.

Depends on [ST-22](st-22-battle-text.md).

Found playing on 2027-01-01, and approved by the user as a story. "¡TORTERRA subió al
nivel 45!" is heard; then the game shows two boxes, one after the other, and neither
is said.

What is known:

- The first box has what each stat gains ("PS Máx. + 4, Ataque + 3…") and the second,
  after A, what each one is now ("PS Máx. 149, Ataque 121…"): the six stats in both.
- The saved state `battle-before-learning-fifth-move` is one attack before the level
  up, and `battle-level-up-stats` is on the second box.

## Acceptance criteria

1. When each box appears, the player hears its six stats, after the text being spoken.
   [DOUBT: both boxes whole, or each stat once with its gain and its new value?]
2. T says the box on screen again.
3. Going on to the next text stops the box if it is being spoken.

[DOUBT: does a level up outside a battle, as with a Rare Candy, show the same boxes?
Not traced.]

## Out of scope

- The experience and the move to learn, which are heard already
  ([ST-51](st-51-battle-experience.md), [ST-62](st-62-forget-a-move.md)).

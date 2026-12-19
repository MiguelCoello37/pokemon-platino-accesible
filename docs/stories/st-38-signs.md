---
id: ST-38
state: ready
holder: product-owner
scenarios: tests/features/signs.feature
---
# ST-38 — Find the signs and mailboxes of the map with J and L

[Docs](../index.md) · [Stories](index.md)

As a player, I want J and L to go through the signs and mailboxes of the map, so
that I find what there is to read without walking along every wall pressing A.

Depends on ST-19, ST-26 and ST-37.

A [sign](../glossary/sign.md) is a board the game shows on the map, with a text
the player reads with A; a [mailbox](../glossary/mailbox.md) is the sign by a
house's door. The vision allows pointing at the visible objects of the whole
map, also out of the screen (principle 2), but reading a sign stays something
the player walks to, as a sighted player does (principle 1).

## Gherkin

- [tests/features/signs.feature](../../tests/features/signs.feature)

## Acceptance criteria

1. "Carteles" ("Signs") is the category right after "Obstáculos", and Shift+J
   and Shift+L go round the categories as ST-26 says. "Todos" has the signs and
   mailboxes too, in one list with everything else, ordered by distance.
2. "Carteles" has every sign and mailbox the game shows on the map the player is
   on, also out of the screen. The category keys say how many there are:
   "Carteles, 3". With none, "Carteles, 0", and J, K and L say "No hay
   carteles" ("No signs").
3. A sign is heard as "Cartel" and a mailbox as "Buzón" ("Sign", "Mailbox"), with
   the steps to its tile, sideways first, in a straight line, as for a place:
   "Cartel, 3 a la derecha, 1 abajo". What it says isn't heard until the player
   reads it with A.
4. Signs, and mailboxes, of one map are numbered when there is more than one of
   them: "Cartel 1", "Cartel 2", "Buzón 1", from left to right and, in the same
   column, from top to bottom. The numbers are set when the player enters the
   map and stay while they are on it. A name that isn't repeated has no number.
5. Something the player reads with A that the game doesn't show as a sign or a
   mailbox, such as a poster or a map on a wall, isn't heard in "Carteles":
   those are [ST-40](st-40-furnishings.md)'s.
6. J, K and L select signs as ST-19 says of places, and everything ST-26 says of
   the keys holds with them: each press interrupts what is being spoken, holding
   a key counts as one press, T never says a sign, the keys work during a
   conversation and with the start menu open, and elsewhere say "Ahora no" ("Not
   now") and keep what is selected.
7. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, in Twinleaf Town, the player chooses "Carteles", L
   finds a sign, and the player walks to it and reads it with A.

**Supersedes:** criterion 1 of [ST-37](st-37-obstacles.md), on "Obstáculos"
being the last category and on what "Todos" has

## Scenario delta

- + tests/features/signs.feature: A sign or a mailbox is heard with the steps to it
- + tests/features/signs.feature: Signs come right after the obstacles, and everything counts them
- + tests/features/signs.feature: Everything has the signs among the rest
- + tests/features/signs.feature: A map with no signs
- + tests/features/signs.feature: Signs out of the screen are heard
- + tests/features/signs.feature: Signs are numbered apart from mailboxes
- + tests/features/signs.feature: What the player reads on a wall isn't a sign
- + tests/features/signs.feature: Outside the overworld the signs aren't heard

No scenario counts on how many categories there are or on which is the last
one: more will be added.

## Out of scope

- Reading what a sign says from afar: the player walks to it, as a sighted
  player does.
- Posters and maps on walls: [ST-40](st-40-furnishings.md).
- Being guided along the path to a sign.

## Retro

- Corrections: none; the user chose to hear only what a sign is and where, not
  what it says.
- Repeated questions: none.
- Escaped: numbering signs apart from mailboxes, and leaving posters out, were
  the product owner's, accepted by the user in the summary.
- Gates: `scripts/sanchin check`.
- Friction: none; written with ST-37, ST-39 and ST-40 in one grill.

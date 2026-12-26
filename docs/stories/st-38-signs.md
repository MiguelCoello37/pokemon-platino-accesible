---
id: ST-38
state: pending
holder: product-owner
scenarios: tests/features/signs.feature
---
# ST-38 — Find the signs and mailboxes of the map with J and L, and go to them with G and Shift+G

[Docs](../index.md) · [Stories](index.md)

As a player, I want J and L to go through the signs and mailboxes of the map, so
that I find what there is to read without walking along every wall pressing A;
and I want G to say the way to the one selected and Shift+G to walk me there, so
that I end up in front of it, ready to read it.

Depends on ST-19, ST-26, ST-40, ST-43, ST-63 and ST-82, which is built first.

A [sign](../glossary/sign.md) is a board the game shows on the map, with a text
the player reads with A; a [mailbox](../glossary/mailbox.md) is the sign by a
house's door. The vision allows pointing at the visible objects of the whole
map, also out of the screen (principle 2), but reading a sign stays something
the player walks to, as a sighted player does (principle 1).

## Gherkin

- [tests/features/signs.feature](../../tests/features/signs.feature)

## Acceptance criteria

1. The signs and mailboxes are in the category "Para interactuar" of
   [ST-82](st-82-things-to-examine.md), with the furnishings and the other things
   the player examines. "Todos" has them too, in one list with everything else,
   ordered by distance.
2. "Para interactuar" has every sign and mailbox the game shows on the map the
   player is on, also out of the screen, and the category keys count them with
   the rest: "Para interactuar, 3".
3. A sign is heard as "Cartel" and a mailbox as "Buzón" ("Sign", "Mailbox"), with
   the steps to its tile, sideways first, in a straight line, as for a place:
   "Cartel, 3 a la derecha, 1 abajo". What it says isn't heard until the player
   reads it with A.
4. Signs, and mailboxes, of one map are numbered when there is more than one of
   them: "Cartel 1", "Cartel 2", "Buzón 1", from left to right and, in the same
   column, from top to bottom. The numbers are set when the player enters the
   map and stay while they are on it. A name that isn't repeated has no number.
5. Something the player reads with A that the game doesn't show as a sign or a
   mailbox, such as a poster, a map on a wall or a panel, isn't heard as
   "Cartel": it keeps its name of [ST-40](st-40-furnishings.md) or ST-82.
6. J, K and L select signs as ST-19 says of places, and everything ST-26 says of
   the keys holds with them: each press interrupts what is being spoken, holding
   a key counts as one press, T never says a sign, the keys work during a
   conversation and with the start menu open, and elsewhere say "Ahora no" ("Not
   now") and keep what is selected.
7. G says the way to the selected sign or mailbox as ST-43 says of places. The
   way ends next to it, on a tile from which the game lets the player read it
   with A, and its last step is the press towards it, which leaves the player
   facing it: a sign 3 tiles up, read from below, with nothing in between, is
   "3 arriba". Of the tiles it can be read from, the way goes to the one with
   the shortest way, chosen as ST-43 chooses among ways. When none of those
   tiles can be reached, G says "No hay camino" ("No way there").
8. Shift+G walks to the selected sign or mailbox as ST-63 says: it says
   "Caminando hasta Cartel 2" ("Walking to Sign 2") with the name J and L say,
   ends where the way of G ends, facing it, says "Has llegado", and never
   presses A.
9. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With the
   player's Spanish Platinum, in Jubilife City (the user's save state in slot 9
   on 2026-12-19), the player chooses "Para interactuar", L finds a sign, Shift+G
   walks the player in front of it, and A reads it.

**Supersedes:** criterion 6 of [ST-40](st-40-furnishings.md), on signs not being in its category

## Scenario delta

- + tests/features/signs.feature: A sign or a mailbox is heard with the steps to it
- + tests/features/signs.feature: Signs are counted with the other things to interact with
- + tests/features/signs.feature: Everything has the signs among the rest
- + tests/features/signs.feature: Signs out of the screen are heard
- + tests/features/signs.feature: Signs are numbered apart from mailboxes
- + tests/features/signs.feature: What the player reads on a wall isn't called a sign
- + tests/features/signs.feature: Outside the overworld the signs aren't heard
- + tests/features/signs.feature: The way to a sign ends in front of it, facing it
- + tests/features/signs.feature: The way goes to the side the sign is read from
- + tests/features/signs.feature: With the front of a sign closed, G says there is no way
- + tests/features/signs.feature: Shift+G walks in front of a sign, without pressing A
- ~ tests/features/furnishings.feature: A poster is a furnishing, a sign isn't

The changed scenario counts the sign with the poster, each by its own name.

No scenario counts on how many categories there are or on which is the last
one: more will be added.

## Out of scope

- Reading what a sign says from afar: the player walks to it, as a sighted
  player does.
- Posters and maps on walls: [ST-40](st-40-furnishings.md); panels and
  blackboards: [ST-82](st-82-things-to-examine.md).
- Reading the sign on arrival: the player presses A.

## Retro

- Corrections: none; the user chose to hear only what a sign is and where, not
  what it says.
- Repeated questions: none.
- Escaped: numbering signs apart from mailboxes, and leaving posters out, were
  the product owner's, accepted by the user in the summary.
- Gates: `scripts/sanchin check`.
- Friction: none; written with ST-37, ST-39 and ST-40 in one grill.
- Revisited (2026-12-19): G and Shift+G reach signs with the rule the user
  chose for ST-40: in front of the side the game lets the player read from, and
  without pressing A. The user moved the check by ear to Jubilife City, slot 9.
- Revisited again (2026-12-20): ST-40 is built first; "Carteles" comes right
  after "Aparatos y muebles", in the order the user chose: Obstáculos, Aparatos y
  muebles, Carteles, Bayas.
- Revisited with ST-82 (2026-12-26): the user wants the signs in one category with
  everything else that is examined, "Para interactuar", so "Carteles" is no
  longer a category, and wants this story built right after ST-82.

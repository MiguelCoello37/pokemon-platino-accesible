---
id: ST-80
state: pending
scenarios: tests/features/battle-pokemon.feature, tests/features/forget-move.feature
---
# ST-80 — Go through the Pokémon in battle one by one with J and L

[Docs](../index.md) · [Stories](index.md)

As a player, I want to go through the Pokémon in battle one by one with J and L,
so that in a double battle I hear the one I care about without the other.

Depends on ST-23 and ST-24.

H and Shift+H say both Pokémon of a side one after the other in a double battle.
They stay as they are, as the quick way to hear a side.

## Gherkin

- [tests/features/battle-pokemon.feature](../../tests/features/battle-pokemon.feature)
- [tests/features/forget-move.feature](../../tests/features/forget-move.feature)

## Acceptance criteria

1. In a battle, single or double, L says the next Pokémon, J the one before and
   K the selected one again, one Pokémon per press. Each press interrupts what
   was being spoken, and holding the key counts as one press.
2. The order is the opposing Pokémon from left to right, as H says them, and then
   the ones of the player's side, as Shift+H says them. They go round: after the
   last comes the first, and the other way about.
3. With none selected, L and K say the first Pokémon and J the last. Each battle
   starts with none selected.
4. A Pokémon is heard with whose it is first, and then the same as with H or
   Shift+H: "Rival: Chimchar, nivel 5, macho, 83 por ciento", "Tuyo: Turtwig,
   nivel 5, macho, 17 de 23 PS" ("Opponent: …", "Yours: …"). A wild Pokémon is
   "Rival" too. The partner's Pokémon is "Aliado" ("Partner").
5. The data are the ones the game shows at the moment of the press: K after a
   hit says the new HP.
6. A Pokémon that has fainted and left isn't heard. If it was the selected one,
   the keys do as with none selected, until another comes out in its place:
   then that one is the selected one.
7. The keys do the same with the Bag or the screen to change Pokémon open from
   the battle, and in the Safari Zone, where only the opposing Pokémon is heard.
8. On the sheet of a move to forget, J, K and L go through its data, as before;
   back in the battle, they go through its Pokémon again.
9. With no Pokémon in battle yet, the keys say "Ahora no" ("Not now"). The place
   selected on the map is kept for after the battle.
10. If the game's memory can't be read, the keys say so, as H does.
11. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
    the player's Spanish Platinum, in a double battle, J, K and L say each of the
    Pokémon on screen by itself, with whose it is and its data, and H and Shift+H
    say both of a side as before.

**Supersedes:** criterion 11 of [ST-19](st-19-places.md), on "Ahora no" in a
battle with Pokémon in it

## Scenario delta

- + tests/features/battle-pokemon.feature: J, K and L go through the Pokémon of a double battle
- + tests/features/battle-pokemon.feature: The first press says the first Pokémon or the last
- + tests/features/battle-pokemon.feature: The partner's Pokémon is heard as the partner's
- + tests/features/battle-pokemon.feature: K says the selected Pokémon as it is after a hit
- + tests/features/battle-pokemon.feature: J and L skip a Pokémon that has fainted and left
- + tests/features/battle-pokemon.feature: The Pokémon that comes out in the place of the selected one is selected
- + tests/features/battle-pokemon.feature: A new battle starts with no Pokémon selected
- + tests/features/battle-pokemon.feature: J, K and L go through the Pokémon on the screens opened from the battle
- + tests/features/battle-pokemon.feature: In the Safari Zone only the opposing Pokémon is gone through
- + tests/features/battle-pokemon.feature: J, K and L leave "Not now" behind when the first Pokémon comes out
- + tests/features/battle-pokemon.feature: The place selected on the map is kept after going through the Pokémon
- + tests/features/battle-pokemon.feature: L interrupts what is being spoken
- + tests/features/battle-pokemon.feature: Holding L goes on by one Pokémon
- + tests/features/battle-pokemon.feature: L says the memory can't be read in a battle
- + tests/features/forget-move.feature: Back from a sheet, L goes through the Pokémon in battle

## Out of scope

- Changing what H, Shift+H and Shift+E say.
- Going through one Pokémon's data one at a time.
- What the box doesn't show, such as the type, the moves or the opposing
  Pokémon's HP in numbers, and the Pokémon not in battle.
- Choosing which Pokémon a move is aimed at in a double battle.
- Categories: Shift+J, Shift+K and Shift+L say "Ahora no" in a battle, as before.

## Retro

- Corrections: none; the user took every recommendation.
- Repeated questions: none. What ST-23 and ST-24 had settled was carried over.
- Escaped: "Rival" for a wild Pokémon (criterion 4), what happens when the
  selected one leaves (criterion 6) and starting each battle with none selected
  (criterion 3) are the product owner's.
- Gates: `scripts/sanchin check`.
- Friction: no double battle was traced in the player's game for this story; the
  tech-lead needs a save state of one, also with a partner.

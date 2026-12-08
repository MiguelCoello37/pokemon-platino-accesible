---
id: ST-23
state: ready
holder: tech-lead-st-23
plan: docs/plans/core/st-23-battle-pokemon.md, docs/plans/tool/st-23-battle-pokemon.md
scenarios: tests/features/battle-pokemon.feature
---
# ST-23 — Hear how my Pokémon is in a battle

[Docs](../index.md) · [Stories](index.md)

As a player, I want a key that says the name, the level, the gender and the HP
of my Pokémon in battle, so that I decide whether to attack, heal or change it.

Depends on ST-20.

**Plans:** [core](../plans/core/st-23-battle-pokemon.md), [tool](../plans/tool/st-23-battle-pokemon.md)

The game shows these data in a box next to each Pokémon on the top screen. In a
double battle the box shows a bar or the HP in numbers, and the player can
switch between them, so saying the numbers gives nothing a sighted player can't
see (`src/battle/healthbox.c` in `pret/pokeplatinum`).

I alone is BizHawk's "Quick Save", so it can't be the key. Shift+H is free in
BizHawk's default hotkeys and DS controls.

## Gherkin

- [tests/features/battle-pokemon.feature](../../tests/features/battle-pokemon.feature)

## Acceptance criteria

1. In a battle, Shift+H says the player's Pokémon, interrupting what was being
   spoken. Holding the keys says it once.
2. It is heard as the name, the level, the gender and the HP, left and maximum:
   "Turtwig, nivel 5, macho, 17 de 23 PS" ("Turtwig, level 5, male, 17 of 23
   HP"). The name is the one the game shows: the nickname, if it has one.
3. The gender is "macho" or "hembra" ("male", "female"). For a Pokémon without
   gender nothing is said in its place. When the game shows the gender as a
   symbol in the name, as with a Nidoran without a nickname, the symbol is heard
   as the gender, in the gender's place, and only once.
4. A status condition is heard at the end: "envenenado", "dormido",
   "paralizado", "quemado" or "congelado" ("poisoned", "asleep", "paralyzed",
   "burned", "frozen"), the same for males and females. With none, nothing is
   added. Badly poisoned is "envenenado": the game shows both alike.
5. The data are the ones the game shows at that moment: a hit isn't heard in the
   HP before the game shows it.
6. In a double battle both Pokémon of the player's side are heard, one after the
   other: the player's two from left to right, or the player's own and then the
   partner's.
7. A Pokémon that has fainted and left the battle isn't heard.
8. Shift+H does the same with the Bag or the screen to change Pokémon open from
   the battle.
9. Outside a battle, or with no Pokémon of the player's side in it, Shift+H says
   "Ahora no" ("Not now"): before the first one comes out, after the only one
   has fainted and left, or in the Safari Zone.
10. If the game's memory can't be read, Shift+H says so, as C does. With a ROM
    version that isn't supported, it says nothing.
11. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
    the player's Spanish Platinum, from the save state in BizHawk's slot 5 (the
    first battle, against Chimchar), Shift+H says Turtwig with the data on
    screen, and its new HP after a hit, with no letter heard from NVDA. H alone,
    with Ctrl or Alt, or Shift+H in another program, does nothing of this.

## Scenario delta

- + tests/features/battle-pokemon.feature: The player's Pokémon is heard with its level, its gender and its HP
- + tests/features/battle-pokemon.feature: A gender symbol in the name is heard as the gender
- + tests/features/battle-pokemon.feature: A status condition is heard at the end
- + tests/features/battle-pokemon.feature: The HP heard are the ones on screen, not the ones a hit will leave
- + tests/features/battle-pokemon.feature: The HP are heard as they are after a hit
- + tests/features/battle-pokemon.feature: In a double battle both Pokémon of the side are heard
- + tests/features/battle-pokemon.feature: The player's own Pokémon is heard before the partner's, whichever side of the screen it is on
- + tests/features/battle-pokemon.feature: A Pokémon that has fainted and left isn't heard
- + tests/features/battle-pokemon.feature: The Pokémon is heard on the screens opened from the battle
- + tests/features/battle-pokemon.feature: Shift+H says "Not now" with no Pokémon of the side in battle
- + tests/features/battle-pokemon.feature: Shift+H interrupts what is being spoken
- + tests/features/battle-pokemon.feature: Holding Shift+H says the Pokémon once
- + tests/features/battle-pokemon.feature: Shift+H says the memory can't be read
- + tests/features/battle-pokemon.feature: Shift+H says nothing with a ROM version that isn't supported

## Out of scope

- The opposing Pokémon: [ST-24](st-24-opposing-pokemon.md), with H.
- Saying the HP without a key when they change.
- The experience bar, and conditions the box doesn't show, such as confusion.
- The Pokémon of the party that aren't in battle.

## Retro

- Corrections: the user asked for I if it was free; it is BizHawk's "Quick
  Save". The product owner recommended U; the user chose Shift+H, the first
  shortcut with a modifier.
- Repeated questions: none.
- Escaped: the gender symbol in a Nidoran's name (criterion 3) and the Safari
  Zone (criterion 9) are the product owner's, from the game's source; the user
  wasn't asked about them.
- Gates: `scripts/sanchin check`.
- Friction: none.

---
id: ST-24
state: ready
holder: tech-lead-st-24
plan: docs/plans/core/st-24-opposing-pokemon.md, docs/plans/tool/st-24-opposing-pokemon.md
scenarios: tests/features/battle-pokemon.feature
---
# ST-24 — Hear how the opposing Pokémon is in a battle

[Docs](../index.md) · [Stories](index.md)

As a player, I want a key that says what the game shows of the opposing Pokémon
in battle, so that I decide whether to keep attacking, throw a Poké Ball or run.

Depends on ST-20. It is built before ST-23, which does the same for the player's
side with Shift+H.

**Plans:** [core](../plans/core/st-24-opposing-pokemon.md), [tool](../plans/tool/st-24-opposing-pokemon.md)

The game shows these data in a box next to each Pokémon on the top screen. For an
opposing Pokémon the box never shows the HP in numbers, only a bar 48 pixels
long. A small Poké Ball marks a species the player has already caught, except
against a trainer (`src/battle/healthbox.c` in `pret/pokeplatinum`).

H is free in BizHawk 2.11.1's default hotkeys and DS controls.

## Gherkin

- [tests/features/battle-pokemon.feature](../../tests/features/battle-pokemon.feature)

## Acceptance criteria

1. In a battle, H says the opposing Pokémon, interrupting what was being spoken.
   Holding the key says it once.
2. It is heard as the name, the level, the gender and how full the HP bar is:
   "Chimchar, nivel 5, macho, 83 por ciento" ("Chimchar, level 5, male, 83
   percent"). The name is the one the game shows.
3. The percentage is the part of the bar's 48 pixels that is filled, rounded to
   the nearest whole number. It comes from the bar, never from the HP in numbers,
   which the game doesn't show.
4. The gender is "macho" or "hembra" ("male", "female"). For a Pokémon without
   gender nothing is said in its place. When the game shows the gender as a
   symbol in the name, as with a Nidoran without a nickname, the symbol is heard
   as the gender, in the gender's place, and only once.
5. A status condition is heard after the percentage: "envenenado", "dormido",
   "paralizado", "quemado" or "congelado" ("poisoned", "asleep", "paralyzed",
   "burned", "frozen"), the same for males and females. With none, nothing is
   added. Badly poisoned is "envenenado": the game shows both alike.
6. "Capturado" ("caught") is heard last when the game shows the small Poké Ball
   of a species already caught, the same for males and females. Against a trainer
   the game doesn't show it, and it isn't heard.
7. The data are the ones the game shows at that moment: a hit isn't heard in the
   percentage before the bar shows it.
8. With two opposing Pokémon both are heard, one after the other, from left to
   right as they are on the top screen.
9. A Pokémon that has fainted and left the battle isn't heard.
10. H does the same with the Bag or the screen to change Pokémon open from the
    battle, and in the Safari Zone.
11. Outside a battle, or with no opposing Pokémon in it, H says "Ahora no" ("Not
    now"): before the first one comes out, or after the only one has fainted and
    left.
12. If the game's memory can't be read, H says so, as C does. With a ROM version
    that isn't supported, it says nothing.
13. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA) With
    the player's Spanish Platinum, from the save state in BizHawk's slot 5 (the
    first battle, against Chimchar), H says Chimchar with the data on screen, and
    a lower percentage after a hit, with no letter heard from NVDA. H with Shift,
    Ctrl or Alt, or H in another program, does nothing of this.

## Scenario delta

- + tests/features/battle-pokemon.feature: The opposing Pokémon is heard with its level, its gender and its HP bar
- + tests/features/battle-pokemon.feature: The percentage is the bar's, not the one of the hidden HP
- + tests/features/battle-pokemon.feature: A gender symbol in an opposing Pokémon's name is heard as the gender
- + tests/features/battle-pokemon.feature: An opposing Pokémon's status condition is heard after the percentage
- + tests/features/battle-pokemon.feature: A wild Pokémon of a species already caught is heard as caught, at the end
- + tests/features/battle-pokemon.feature: A trainer's Pokémon is never heard as caught
- + tests/features/battle-pokemon.feature: The percentage heard is the one on screen, not the one a hit will leave
- + tests/features/battle-pokemon.feature: The percentage is heard as it is after a hit
- + tests/features/battle-pokemon.feature: Two opposing Pokémon are heard from left to right
- + tests/features/battle-pokemon.feature: An opposing Pokémon that has fainted and left isn't heard
- + tests/features/battle-pokemon.feature: The opposing Pokémon is heard on the screens opened from the battle
- + tests/features/battle-pokemon.feature: The opposing Pokémon is heard in the Safari Zone
- + tests/features/battle-pokemon.feature: H says "Not now" with no opposing Pokémon in battle
- + tests/features/battle-pokemon.feature: H interrupts what is being spoken
- + tests/features/battle-pokemon.feature: Holding H says the opposing Pokémon once
- + tests/features/battle-pokemon.feature: H says the memory can't be read
- + tests/features/battle-pokemon.feature: H says nothing with a ROM version that isn't supported

## Out of scope

- The player's side: [ST-23](st-23-battle-pokemon.md).
- The colour of the HP bar: the percentage already tells it.
- Saying the percentage without a key when it changes.
- What the box doesn't show: the type, the ability, the moves, the HP in numbers,
  conditions such as confusion, and the trainer's Pokémon not yet in battle.
- The Safari Balls left.

## Retro

- Corrections: the product owner recommended building it after ST-23; the user
  put it first, so it depends only on ST-20.
- Repeated questions: none. What ST-23 had settled (interrupting, holding the
  key, fainted Pokémon, "Not now") was carried over and confirmed as a whole.
- Escaped: rounding the percentage from the bar's 48 pixels (criterion 3) is the
  product owner's, from the game's source and the parity principle.
- Gates: `scripts/sanchin check`.
- Friction: 0.1.12's `scripts/sanchin` has Windows line endings as installed, so
  it doesn't start from WSL by itself.

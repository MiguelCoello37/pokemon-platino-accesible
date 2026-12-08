# Plan — The core says the player's Pokémon in battle (ST-23)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-23 — Hear how my Pokémon is in a battle](../../stories/st-23-battle-pokemon.md) · **Other plans:** [tool](../tool/st-23-battle-pokemon.md)

## 1. Current state

**It starts once ST-24 is merged.** ST-24, in progress when this was planned, builds what this story reuses. Its code
is cited from its branch, `st-24-opposing-pokemon` (commit `86007b3`). If its review changes it, the names here
follow.

- `BattlePokemon.TryReadOpposing` reads the four battlers of the `BattleSystem` and their boxes. It keeps the boxes of
  types 1, 5 and 3 that point back and are in battle, and it orders them by type
  (`BattlePokemon.cs`, lines 63 and 51 on that branch). It doesn't read `battleType` bit 3.
- `BattlePokemonView` has the name, level, gender, filled pixels, condition and the caught mark
  (`BattlePokemonView.cs`). It has no HP in numbers.
- `BattlePokemonSentence.Of` says one view: the gender symbol of D2 in ST-24, the level, then the percentage, the
  condition and "capturado" (`BattlePokemonSentence.cs`, line 25).
- `OpposingPokemonSpeech.Press` gives "can't read", "Not now" or the sentences joined with `Sentences`, always
  interrupting (`OpposingPokemonSpeech.cs`, line 21). `GameSpeech.OpposingPokemon` passes H on
  (`GameSpeech.cs`, line 78), and `GameSession.Press` maps `Shortcut.OpposingPokemon` to it (`GameSession.cs`, line 66).
- `HpBar.FilledPixels` takes the bar as moving when `state` is 1 and `damage` isn't 0 (`HpBar.cs`, line 309). That serves
  the opposing box, not the player's (§1 below).

### The player's boxes in the game

Read in `pret/pokeplatinum` (commit `79f40c4`: `include/battle/healthbox.h`, `include/constants/battle.h`,
`src/battle/healthbox.c`, `battle_display.c`, `battle_system.c`). The layout is ST-24's
([core/st-24 §1](st-24-opposing-pokemon.md#how-the-game-keeps-the-boxes)); **no new address or offset in the box**.

| What | Where |
|---|---|
| Box types of the player's side: 0, the only one (`PLAYER_SOLO`); 2 and 4, a double battle (`PLAYER_SLOT_1`, `_2`). 6 is the Safari Zone's box, 7 Pal Park's: no Pokémon of the side. | `healthbox.h:36`, `HealthBox_Type` (`healthbox.c:1636`) |
| Type 2 stands on the left and type 4 on the right: the sprite of slot 1 goes 24 pixels left of the platform's centre, slot 2's 16 to the right. | `battle_display.c:1808` |
| `battleType` bit 3 (`BATTLE_TYPE_2vs2`): each battler has its own party, as with a partner. Battler 0 is the player's (`BATTLER_PLAYER_1`), and the partner's is battler 2. | `battle.h:29`, `:95`; `BattleSystem_GetParty` (`battle_system.c:124`) |
| The HP number drawn: at rest, `curHP`. While the bar moves, the value `UpdateGauge` returns from `hpTemp`: `hpTemp` itself with a maximum of 48 or more; under 48, `hpTemp` is in 256ths, and the number is rounded up while going down and down while going up. | `Healthbox_DrawHPBar` (`healthbox.c:887`), `UpdateGauge` (`:1482`) |
| When the bar reaches its target, `hpTemp` is set to 0 and `curHP` to the new HP in the same call. | `healthbox.c:1395`, `:892` |
| A Potion from the Bag draws the bar by another task: `state` is cleared to 0 and stays 0 while the bar moves; `hpTemp` is `S32_MIN` (−2147483648) for one frame before the first draw. | `battle_display.c:4148` to `:4178` |
| In double battles the box may show the bar or the numbers (`numberMode`); `hpTemp` moves the same either way. | `healthbox.c:641`, `:1391` |

### In the user's ROM

Traced on 2026-12-08 on a hidden BizHawk 2.11.1, from a copy of slot 5 (Turtwig against the rival's Chimchar), with
A pressed until the battle ended. Every offset agreed with ST-24's.

- Turtwig's box: type 0, "TURTWIG", level 5, gender 0, 20 of 20 HP, the same as its `BattleMon`.
- **Byte `0x4B` is 1 on the player's box**: the caught mark doesn't apply to this side.
- At level 6, `state` went 1 and then 100 while the experience bar moved, with `damage` and `hpTemp` untouched. For
  one frame `BattleMon` had 23 of 23 HP and the box still 20 of 20; then the box had 23 of 23 at level 6.
- Chimchar didn't hit Turtwig, so neither a hit on the player's side nor a Potion was traced. The Potion's path is the
  source's above.

## 2. Design

### The contract with the tool

`Shortcut.PlayerPokemon` (new): say the player's Pokémon in battle. `GameSession.Press` takes it like the others.

### Reading

- `BattleSide` (new enum): `Player`, `Opposing`.
- `BattlePokemon.TryRead(IMemory, AddressTable, BattleSide, out IReadOnlyList<BattlePokemonView>)` replaces
  `TryReadOpposing`. Each side has its own box types, all with the same checks (pointer in main RAM, box points back,
  in battle, maximum over 0):
  - Opposing: 1, 5, 3, in that order, as in ST-24.
  - Player: 0, 2, 4. With `battleType` bit 3, they are ordered by battler, so the player's own (battler 0) comes
    first. Otherwise they are ordered by type, 2 then 4, from left to right (D1).
- `BattlePokemonView` gains `Side`, `Hp` (the number drawn) and `MaximumHp`. `Caught` is false on the player's side,
  whatever byte `0x4B` says.
- `HpNumber` (new, static, public like `HpBar`): `Shown(int hp, int maximum, int damage, int hpDrawn)`. The bar is
  moving when `damage` isn't 0 and `hpDrawn` is neither 0 nor `int.MinValue` (D2). Then:
  - with a maximum of 48 or more, the number is `hpDrawn`;
  - under 48, it is `hpDrawn / 256`, plus 1 if there is a remainder and `damage` is over 0.

  At rest the number is `hp`. The result is kept between 0 and the maximum. `HpBar` doesn't change: the opposing box
  never takes the Bag's path, nor an experience bar.

### What is said

- `BattlePokemonSentence.Of` says the HP by side: the percentage for the opposing side, as in ST-24, and
  `MessageId.HpOf` for the player's side. Then the condition. "Capturado" only comes when `Caught` is true.
- `OpposingPokemonSpeech` becomes `BattlePokemonSpeech(…, BattleSide side)`, the same `Press()`: one for H and one for
  Shift+H. `GameSpeech.PlayerPokemon()` passes Shift+H on.

| New `MessageId` | es | en |
|---|---|---|
| `HpOf` | {0} de {1} PS | {0} of {1} HP |

## 3. Constitution checklist

- atdd: ok — the story's fourteen scenarios; `HpNumberTests` are pure logic with many cases
- core-puro: ok — only `IMemory`
- adaptadores-finos: n/a — in the tool's plan
- lenguaje-del-dominio: ok — "player", "opposing Pokémon" and "shortcut" are in the glossary; the layout keeps the
  game's names
- fallos-esperados-sin-excepciones: ok — memory that can't be read is `MemoryUnreadable`, as in ST-24
- god-module: ok — `BattlePokemon` keeps one reason to change (where the boxes are); the number has its own module
- magic-address: ok — the new types and bit are named and cited; no new address
- literal-speech-text: ok — one new message id; the name is the game's text

## 4. Risks

- **Not traced:** a hit on the player's Pokémon, a Potion, a double battle and a partner. They come from the source,
  whose offsets were all right twice. The by-ear checks of the [tool's plan](../tool/st-23-battle-pokemon.md#5-tests)
  cover a hit, and a Potion if the player has one.
- **Link battles** with four players order the boxes by network position (`battle_display.c:6100`). They are out of
  reach in the emulator, and they are left as D1 says.
- **ST-24's review** may rename what this plan cites. The developer follows the code merged on `main`.

## 5. Tests

`tests/features/battle-pokemon.feature`, ST-23's fourteen scenarios. ST-24's `BattlePokemonGame` and
`BattlePokemonSteps` are extended. Plain numbers, as in ST-24's fake:

- The player's side: boxes of type 0, or 2 and 4. Byte `0x4B` is 1 on every box of the side, as on the user's ROM, so
  "capturado" can't sneak in.
- "a double battle where the second Pokémon of the side is the partner's": `battleType` with bit 3, and the player's
  own is battler 0.
- "is shown to the left of": the partner's is type 2 and the player's own type 4, so ordering by type fails it.
- "has worked out a hit": `damage` set, `hpTemp` still the whole HP (in 256ths under 48), and `BattleMon`'s HP
  already lower. The box's `curHP` stays.
- "a battle in the Safari Zone": the player's box of type 6, with the data filled in, so only its type makes it
  "Ahora no".
- The steps for Shift+H, pressed and held. "the player is in the overworld, with no battle" is ST-24's.

NUnit:

- `HpNumberTests`: at rest; a hit under 48 rounded up (maximum 20, `hpDrawn` 4353: 18); healing under 48 rounded
  down; 48 or more; `hpDrawn` 0 and `int.MinValue` at rest; stale `damage` with `hpDrawn` 0 (the experience bar).
- `BattlePokemonTests`: byte `0x4B` 1 on the player's box isn't heard; a box of type 6 is "Ahora no".
- `MessagesTests`: `HpOf` in English.

By ear: criterion 11, in the [tool's plan](../tool/st-23-battle-pokemon.md#5-tests).

## 6. Steps

- [ ] 0 — ST-24 is merged; the branch starts from `main`.
- [ ] 1 — `Shortcut.PlayerPokemon`, `HpOf`, the fake's player side and the steps. The fourteen scenarios are red
  because Shift+H says nothing.
- [ ] 2 — `HpNumber` with `HpNumberTests`.
- [ ] 3 — `BattleSide`, `BattlePokemon.TryRead`, the view's HP and the sentence by side; `BattlePokemonSpeech` for
  both keys. The scenarios are green, and ST-24's still are.
- [ ] 4 — The [tool's steps](../tool/st-23-battle-pokemon.md#6-steps).

They fit the 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — The player's own Pokémon is known by its battler only when each battler has its own party (bit 3): that
  is the only time the game itself tells them apart (`BattleSystem_GetParty`). Otherwise both are the player's, and
  the screen's order is the criterion.
- **D2** — The number counts as moving by `hpTemp` and `damage`, not by `state`. `state` is 0 while a Potion moves the
  bar, and it is 1 while the experience bar moves with a stale `damage`. The cost is one or two frames at the end of
  a hit that leaves 0 HP: `hpTemp` is already 0 and `curHP` still the old HP, so the old HP is heard there.
- **D3** — One speech class for both keys, by side: the "can't read", "Not now" and joining rules are the same, and
  two copies would drift.

## 9. Implementation

## 10. Review

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none. The criteria left no question for the player.
- Escaped: the player's box has the caught byte set and shares `state` with the experience bar. ST-24's bar rule
  would have read both wrongly on this side. The trace found the first two, and the source the Potion's path.
- Gates: `scripts/sanchin check`.
- Friction: ST-24 wasn't merged, so this plan cites its branch. The rival's Chimchar never hit Turtwig in the trace.

### Delivery

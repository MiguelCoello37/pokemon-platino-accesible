# Plan — The core says the opposing Pokémon (ST-24)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-24 — Hear how the opposing Pokémon is in a battle](../../stories/st-24-opposing-pokemon.md) · **Other plans:** [tool](../tool/st-24-opposing-pokemon.md)

## 1. Current state

- `GameSession.Press` sends each `Shortcut` to `GameSpeech` and ignores a held key and an unsupported version
  (`src/AccessiblePlatinum.Core/GameSession.cs:54`): holding H and criterion 12's silence need nothing new.
- `PlaceSpeech.Press` is the shape to follow: can't read, not the moment, or the sentence, always interrupting
  (`src/AccessiblePlatinum.Core/PlaceSpeech.cs:41`).
- `MovesMenu` finds the battle through its touch screen (`src/AccessiblePlatinum.Core/BattleSubscreen.cs:57`). That doesn't
  serve here: with the Bag or the Pokémon screen open the game has freed it.

### How the game keeps the boxes

Read in `pret/pokeplatinum` (commit `79f40c4`: `include/struct_defs/battle_system.h`, `battler_data.h`,
`include/battle/healthbox.h`, `battle_mon.h`, `src/battle/healthbox.c`, `battle_display.c`, `battle_controller.c`).
`AddressTable.ScreenData` leads to the `BattleSystem`: **no new address is needed**.

| Structure | Field | Offset |
|---|---|---|
| `BattleSystem` | `battleType` (4 bytes): bit 0 is a battle against a trainer | `0x2C` |
| | `battleCtx` (pointer) | `0x30` |
| | `battlers`: 4 pointers to `BattlerData`, 0 when unused | `0x34` |
| `BattlerData` | `healthbox`, the box itself, `0x50` bytes read | `0x28` |
| box | `state` (1 byte): 1 while the bar moves | `0x00` |
| | `battleSys` (pointer): back to the `BattleSystem`, once the box is made | `0x0C` |
| | `type` (1 byte): 1 is the only opposing Pokémon; 3 and 5, the two of a double battle | `0x25` |
| | `curHP`, `maxHP`, `damage`, `hpTemp` (4 bytes each, signed) | `0x28`, `0x2C`, `0x30`, `0x34` |
| | `level`; `gender` (0 male, 1 female, 2 none) | `0x48`, `0x49` |
| | `status`: 0 none, 1 asleep, 2 poisoned, 3 burned, 4 frozen, 5 paralyzed (`generated/battle_sub_animations.txt`) | `0x4A` |
| | `caughtSpecies`: 1 when caught, against a trainer too | `0x4B` |
| | bit 0, sliding out (`scrollDirection`); bit 1, done sliding (`doneScrolling`) | `0x4F` |
| `BattleContext` | `battleMons`, `0xC0` bytes each, in the order of `battlers` | `0x2D40` |
| `BattleMon` | `nickname`: up to 11 characters of 2 bytes, ended by `0xFFFF` | `0x36` |

- The box's gender is already "none" for a Nidoran without a nickname; "badly poisoned" is already "poisoned".
- The box draws the name from the party, which is encrypted. `BattleMon` holds the same name in the clear.
- Type 5 stands on the left and type 3 on the right (`Task_SetEncounter` puts 3 to the right of the platform's centre
  and 5 to its left; `ENEMY_IN_SLOT_RIGHT` and `_LEFT` say the same).
- The bar's filled pixels (`UpdateGauge`, `FillCells`): `hp * 48 / maxHP`, rounded down, but 1 when that gives 0 and
  the HP the bar is going to isn't 0. While the bar moves, the HP drawn is `hpTemp`; with a maximum under 48,
  `hpTemp` is in 256ths.

### In the user's ROM

Traced on 2026-12-08 on a hidden BizHawk 2.11.1, from copies of the save states in slots 5 (Chimchar, the rival's)
and 6 (a wild Bidoof). Every offset is the decompilation's. Screenshots agreed with the name, level and gender.

- A new battle: the back pointer 6 frames after the battle's data, then the name, then the box's data, and both bits
  0 until the box has slid in; then 2. Nothing moves it from 2 during the battle, nor with the Bag or the Pokémon
  screen open.
- A hit: the box keeps the old HP until the bar starts. Then `state` is 1, `curHP` is still the old one, `damage` the
  hit, and `hpTemp` goes down. At the end `state` is 2, `curHP` the new HP and `hpTemp` 0. `damage` stays.
- The last hit ends with two frames of `hpTemp` 0 with `curHP` still 4: `hpTemp` 0 alone doesn't mean "not moving".
- Fainted: `curHP` is 0 and the bits 2 for some two seconds, with the box on screen; then 1, and 3 to the end.
- After the battle the running screen's data is 0, then the overworld's, where nothing points back.

## 2. Design

### The contract with the tool

`Shortcut.OpposingPokemon` (new): say the opposing Pokémon. `GameSession.Press` takes it as the others.

### Reading

- `BattlePokemon` (new, static) — the layout of §1. `TryReadOpposing(IMemory, AddressTable, out
  IReadOnlyList<BattlePokemonView>)`: false when the memory can't be read. Empty when no box is there: no battle, or
  none of type 1, 3 or 5 whose two bits are 2. A battler counts only if its pointer is in main RAM and its box points
  back. In the order 1, 5, 3. A maximum HP of 0 or less is no box.
- `BattlePokemonView` (new) — name (the game's characters), level, gender, filled pixels, condition, and whether the
  caught mark shows (byte `0x4B` is 1 and it isn't a trainer's battle).
- `HpBar` (new, static) — `FilledPixels` from the box's state, HP, maximum, damage and `hpTemp`, as §1 says. The bar
  moves when `state` is 1 and `damage` isn't 0; `state` is 1 too in the last frame of sliding in, with `damage` 0.
  The product is worked out in 64 bits and the result kept from 0 to 48.

### What is said

- `BattlePokemonSentence` (new) — one view as a sentence, the parts joined with `MessageId.Joined`. The percentage is
  `(pixels * 100 + 24) / 48`. With the box's gender "none" and a name ending in ♂ or ♀, the symbol goes and is the
  gender (D2). Null when the name decodes to nothing.
- `OpposingPokemonSpeech` (new) — `Press()`: `MemoryUnreadable`, also for a null sentence (D3); `NotNow` with an
  empty list; or the sentences, two joined with `Sentences`. Always interrupting. It keeps nothing between presses
  and does nothing after a frame.
- `GameSpeech.OpposingPokemon()` passes the press on. T doesn't change.

| New `MessageId` | es | en |
|---|---|---|
| `Level` | nivel {0} | level {0} |
| `Male`, `Female` | macho, hembra | male, female |
| `Percent` | {0} por ciento | {0} percent |
| `Asleep`, `Poisoned`, `Burned`, `Frozen`, `Paralyzed` | dormido, envenenado, quemado, congelado, paralizado | asleep, poisoned, burned, frozen, paralyzed |
| `Caught` | capturado | caught |
| `Sentences` | {0}. {1} | {0}. {1} |

## 3. Constitution checklist

- atdd: ok — the story's seventeen scenarios; `HpBarTests` are pure logic with many cases
- core-puro: ok — only `IMemory`
- adaptadores-finos: n/a — in the tool's plan
- lenguaje-del-dominio: ok — "opposing Pokémon" is in the glossary; the layout module keeps the game's names
- fallos-esperados-sin-excepciones: ok — memory that can't be read is `MemoryUnreadable`
- god-module: ok — where the boxes are, the bar, the sentence and the key are separate modules
- magic-address: ok — offsets named and cited
- literal-speech-text: ok — message ids; the name is the game's text

## 4. Risks

- **Not traced:** a double battle, the Safari Zone, a status condition and the caught mark. They come from the
  decompilation, whose offsets were all right here. The player will meet the first condition soon.
- **A caught Pokémon** may be heard until the battle closes: the capture script has no slide-out of its box.
- **ST-23** can reuse the view, the sentence and the messages, but must trace the player's box with an item used from
  the Bag, which writes it by another path.

## 5. Tests

`tests/features/battle-pokemon.feature`, ST-24's seventeen scenarios, with new files; plain numbers, as in the other fakes:

- `BattlePokemonGame` — the battle, the boxes and the Pokémon. What isn't given is filler, not 0. A box says 48 as
  its maximum HP, so pixels are HP, unless the scenario gives the HP. So the scenarios can't pass by another way:
  - "hasn't come out yet": the name and the box's data are written, and the two bits are 0.
  - "has worked out a hit": `state` 1, `damage` set, `hpTemp` still whole, and `BattleMon`'s HP already lower.
  - "has fainted and left": HP 0 and the bits 3.
  - the Bag and the Pokémon screen: the battle's touch screen no longer points back.
  - a trainer's Pokémon of a caught species: byte `0x4B` is 1.
  - left to right: the first row is type 5, and the second, type 3, comes first in `battlers`.
- `BattlePokemonSteps` — also H pressed and held, and "the player is in the overworld, with no battle", with
  `PlacesGame`.

NUnit:

- `HpBarTests` (`HpBar` public, as `GamePage`): at rest; under 48 with the trace's numbers (maximum 17, `hpTemp` 3542:
  39 pixels); 48 or more; 1 pixel at the least; the last hit's frame (HP 4, `damage` 4, `hpTemp` 0: 0 pixels); healing.
- `BattlePokemonTests`, through the session: fainted but still on screen is "0 por ciento"; a box that doesn't point
  back is "Ahora no"; half a percentage goes up (6 pixels, 13).
- `MessagesTests`: one whole sentence's messages in English.

By ear: criterion 13, in the [tool's plan](../tool/st-24-opposing-pokemon.md#5-tests).

## 6. Steps

- [x] 1 — The shortcut, the messages, the fake and the steps; the seventeen scenarios red because H says nothing.
- [x] 2 — `HpBar` with `HpBarTests`.
- [x] 3 — `BattlePokemon`, `BattlePokemonView`, `BattlePokemonSentence` and `OpposingPokemonSpeech` in `GameSpeech`:
  the scenarios green, and the other NUnit tests.
- [x] 4 — The [tool's steps](../tool/st-24-opposing-pokemon.md#6-steps).

They fit the 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — A Pokémon is in battle from when its box has slid in until it starts to slide out, not while the box is
  drawn: the game hides the boxes during many moves, and H must still answer (criteria 9 to 11). So a fainted
  Pokémon is "0 por ciento" until its box leaves.
- **D2** — A symbol in the name counts as the gender only when the box shows none; otherwise it would be said twice.
- **D3** — A name that decodes to nothing is said as memory that can't be read, as the user chose in ST-20 (R9).
- **D4** — While the bar moves, the percentage is the one drawn at that moment (criterion 7).

## 9. Implementation

- **Red.** Step 1 wired H to a `GameSpeech.OpposingPokemon` that said nothing: the seventeen scenarios (29 cases),
  run with `scenarios.run_pending`, all failed on what was heard, after the fake learnt to write ♂ and ♀ (two failed
  first on a missing character code).
- **`BoxGender` and `BoxCondition`** are enums in `BattlePokemonView.cs`, numbered as the box keeps them; a byte the
  decompilation doesn't name is none.
- **`CharCodes`** gained the ♂ and ♀ codes, for D2, and `End`, which ends the name in `BattleMon`.
- **`TextBoxGame`** encodes ♂ and ♀ for the fakes.
- **`BattlePokemon.TryReadOpposing`** reads the `BattleSystem` once, up to the battlers; a structure that doesn't fit
  in main RAM is no battle or no box (R1).
- **The fake** puts a box on the player's side in every battle, in the battlers' order of the game, so the order and
  the filter by type can't pass empty. A box at rest keeps a `damage` and an `hpTemp` that aren't 0.
- **`BattlePokemonTests`** got a fourth test, for R1.
- **By ear** (criterion 13), the user heard everything as the tool plan's §5 says. The wild Bidoof of slot 6 was
  heard male; the save state is taken before the encounter, so the Pokémon depends on the frame, and a screenshot
  showed the male symbol.

## 10. Review

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| R1 | generic-spec | judgement | `BattlePokemon.cs:79-95` | A battler pointer in the last bytes of main RAM makes the box's read fail, and H says the memory can't be read instead of "Ahora no". | fixed: a structure that doesn't fit in main RAM is no battle or no box; `ABattlerTooNearTheEndOfMainRamIsNoBox` |
| R2 | generic-standards | judgement | `MessagesTests.cs`, `AnOpposingPokemonInEnglish` | Joins the messages itself, not through `BattlePokemonSentence`: an order change in English would pass. | justified: §5 asks for the messages in English; the order is the scenarios', in Spanish |
| R3 | generic-spec | judgement | `BattlePokemon.cs:112,120` | An unknown gender or condition byte becomes none, untested. | justified: the decompilation gives no other values |
| R4 | generic-standards | judgement | `MessageId.cs`, `Sentences` | Its summary says "the two opposing Pokémon"; the join is pairwise. | fixed |
| R5 | spec | hard | `battle-pokemon.feature:188-385` | The ST-24 scenarios still carry `@pending`, so the gate skips them. | no change: the tag comes off in the close commit (delivery §3.2) |
| R6 | standards-core | judgement | `BattlePokemonView.cs:34,42` | "Box" and "status condition" aren't in the glossary (lenguaje-del-dominio). | fixed: `battle box` and `status condition` in the glossary |
| R7 | spec | judgement | the Bag, Pokémon screen and Safari scenarios | They go through the same code as the basic one. | justified: they guard against finding the battle through its touch screen, as `MovesMenu` does |
| R8 | spec | judgement | §6, §9 | Steps unticked and the deviations unrecorded. | fixed |

The user let the developer decide every finding: none changes what the player hears.

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none. The criteria left no question for the player; the user offered a second save state, with
  a wild Pokémon, which showed the Bag, a new battle and a female.
- Escaped: none known.
- Gates: `scripts/sanchin check`.
- Friction: from the main checkout `claim` needs `--as`. A touch from Lua didn't open the Bag; the buttons did.

### Delivery

- Corrections: none to the plan. The user asked whether the Bidoof heard male was right; the planning trace had seen
  a female, and a screenshot settled it.
- Repeated questions: none.
- Escaped: the generic review found a read that could fail near the end of main RAM (R1); fixed with a test. The
  project review counted the `@pending` tag as a finding before the close (R5).
- Gates: `dotnet format --verify-no-changes` and `dotnet test` in WSL, the pre-push hook, `scripts/sanchin check`;
  the tool and the launcher built and formatted on Windows; the end-to-end suite 21 of 21; the user checked by ear.
- Friction: a save state taken before an encounter gives another Pokémon on another frame, so a by-ear check of
  the gender needs a screenshot to compare with.

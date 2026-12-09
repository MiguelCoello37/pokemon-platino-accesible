# Plan — The suite's battle has one owner, and the save data its own (ST-33)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-33 — The acceptance suite's battle is written by one fake](../../stories/st-33-one-battle-fake.md)

Only `tests/AccessiblePlatinum.Core.Acceptance` changes; `src/` doesn't.
It goes after [ST-31](st-31-fake-memory-owner.md) (memory, screen pointer,
filler and `Fill` come from their owners) and [ST-32](st-32-one-way-to-start-a-scenario.md)
(`ToolSession`), both implemented.

## 1. Current state

**Two fakes write one battle at two addresses.** The core reads one
`BattleSystem` (the running screen's data), whose fields are written by
different fakes, each filling the whole structure first:

- `BattleSubscreenGame` keeps the battle at `0x02150000` (`BattleSubscreenGame.cs:13`),
  its context at `0x02158000` and the subscreen at `0x02160000`, and writes the
  battle's type (`:52`), the text window (`:82`), the question (`:87`), the
  seed (`:86`), the context pointer (`:84`) with the turn (`:85`), the subscreen
  pointer (`:53`) and the subscreen itself (`:132-143`).
- `BattlePokemonGame` keeps another battle at `0x02170000`
  (`BattlePokemonGame.cs:21`), its context at `0x02180000`, a subscreen at
  `0x02178000` and the battlers at `0x02171000`, and writes the type
  (`:229`), the context pointer (`:230`), the subscreen pointer and its
  back-pointer (`:231-232`), the battlers' pointers (`:235`), their boxes
  and the battlers' `BattleMon`s (`:247-282`). `Write` fills the battle and
  the whole context first (`:227-228`).
- `ActionsMenuGame` and `MovesMenuGame` write through `BattleSubscreenGame`;
  `MovesMenuGame` also writes the moves into the subscreen's address
  (`MovesMenuGame.cs:106-108`). They never touch the Pokémon.

So a scenario that has Pokémon in battle (`BattlePokemonGame`) and then opens
a menu (`BattleSubscreenGame.Start` fills `0x02150000`, `:50`, shows *that* battle)
puts a second battle on screen, with no Pokémon. A scenario can't set up
both on one battle. The battle type's bits are written twice as constants
(`BattlePokemonGame.cs:30-33`, `ActionsMenuGame.cs:13`).

**The save data belongs to the places' fake.** `PlacesGame` holds
`SaveDataAddress = 0x02200000` (`PlacesGame.cs:16`), writes the page table, the
rival's name and the player's gender (`:315-340`, `:104-106`), points the
FieldSystem and the "other screen" to it (`:207`, `:248`). The steps that set
them, `PlacesSteps.cs:190` and `:193`, go through `PlacesGame`. A screen
that needs the save data would have to take a `PlacesGame` and, with it, a
map and doors it doesn't use. The core reads only the rival's name and the
player's gender (`SavedGame.cs:42-57`); no code reads the player's name.

Both the battle fakes' and the save data's addresses are the ones ST-31 kept
by hand (`0x02150000`–`0x0218FFFF`, `0x02200000`–`0x0222FFFF`).

## 2. Design

**`BattleSystem`, the one owner of the battle's structure**, as `FieldSystem`
owns the field's. It allocates (`FakeMemory.Allocate`) the `BattleSystem`
(`0x1A0`), its `BattleContext` (`0x2D40` + four `BattleMon`s of `0xC0`), the
`BattleSubscreen` (`0x6E4`) and the four battlers (`0x100` each), once, and
exposes their addresses to the fakes. It holds the battle's type and
writes only what no other part owns: the type, the pointers to the context,
the subscreen and the battlers, the subscreen's back-pointer, and
`RunningScreen.Show`. It never fills a block it shares: the blocks start as
the filler from `Allocate`, and each part fills and writes its own range.
The type's bits (`Trainer`, `Double`, `Partner`, `Safari`) are its public
constants, once.

The parts are the fakes that exist, each writing its own range into the
owner's blocks and never the whole:

- `BattlePokemonGame` — the battlers, their boxes, and the context's
  `BattleMon`s (`+0x2D40`). It fills those ranges, not the battle or the
  context.
- `BattleSubscreenGame` — the subscreen, the text window pointer, the question,
  the seed and the turn. `Start(battleType, keepPage)` stops taking a type:
  it asks the owner to show the battle, and keeps what the Pokémon fake wrote.
- `ActionsMenuGame` sets the type to the Safari Zone's through the owner
  (`ShowInstead`), instead of passing it on each `Start`; `MovesMenuGame` writes
  the moves into the owner's subscreen address.

Both Pokémon and menus can now be set up in either order on the one
battle: `BattleSystem.Show()` is the only way a battle comes on screen, and it
is idempotent.

*Why an owner, not one merged class:* the four fakes are 730 lines with
different reasons to change (boxes, a touch screen, two menus); a merged
fake is the god module the story removes from the suite. *Why not keep two
battles and add a link:* the game has one `BattleSystem`; the fake's second
copy is what lets a scenario pass on a structure the game never has.

**`SaveData`, the save data's own owner.** A class like `FieldSystem`, built
from the memory: it allocates the save (`0x20100`, through the last page's
table entry, `0x200D4`), writes the page table, and offers
`SetRivalName(string)`, `SetPlayerGender(bool isGirl)` and `Address`, with the
defaults `PlacesGame` writes today ("Barry", a boy). `PlacesGame` takes it
in its constructor, as it takes `FieldSystem`, and only points to it;
`PlacesSteps` sets the rival and the gender on it. Another screen's fake
takes a `SaveData` and nothing else of the places'. The Reqnroll context
builds one per scenario, shared by whoever asks.

*Why the player's name isn't written:* no screen reads it today
(`SavedGame` has two reads); a fake that writes a field nobody reads
can't be checked by any scenario. The story names it among the examples of
what a screen may need; its first reader adds it, in one place (D3).

## 3. Constitution checklist

- atdd: ok — no behaviour of the player's changes; criterion 1 is checked by a new fixture of the fakes
  (section 5), criteria 2 and 3 by every existing scenario, run unchanged
- core-puro: n/a — the core doesn't change
- adaptadores-finos: n/a — no adapter changes
- lenguaje-del-dominio: ok — `BattleSystem` and `SaveData` are the game's own structure names, as
  `FieldSystem` is; no domain term changes
- fallos-esperados-sin-excepciones: n/a — no read of memory, text or ROM is added to the core
- god-module: ok — the owners hold the structures' addresses and the shared fields; each fake keeps
  its one reason to change (boxes, touch screen, menus, places)
- solid: ok — a new battle fake (a third menu, say) takes the owner and writes its range without
  editing another fake (open/closed); the fakes keep `IMemory`'s contract (decision 0004, point 3)
- magic-address: ok — the game's offsets stay named and cited in the fakes; the blocks' addresses are
  the fake's choice, from `Allocate`
- literal-speech-text: n/a — no speech text changes

## 4. Risks

- **A scenario that passed on a half battle.** The Pokémon fake's subscreen
  was unwritten (unreadable); now it is the one subscreen, with the filler
  where nobody wrote. A battle-Pokémon scenario may read a filler menu
  number or cursor. If a scenario turns red, the missing field is written
  by its owner (the battle is fuller, as the game's is); the old addresses
  and the half battle don't come back.
- **The menu fakes reset the battle's type.** `BattleSubscreenGame.Start`
  passed 0 or the Safari bit; now the type is set once by whoever knows it
  (the Pokémon fake at its start, the actions menu for the Safari Zone's
  words). Check the Safari scenarios of `battle.feature` and
  `battle-pokemon.feature`.
- **Save data size.** `Allocate` fills `0x20100` bytes with the filler (131k
  writes per `SaveData`, one per scenario). Measure the suite's time; if it
  grows by more than a few seconds, `SaveData` allocates only the table's
  and the pages' ranges. The region (`0x02300000`–`0x023F0000`) must hold
  the battle (about `0x4000`) and the save (`0x20100`) with the rest: raise
  `RegionEnd` only if `Allocate` throws.
- **Stray pointers.** `BattlePokemonGame.cs:213` writes `0x023FFFF0` (the end of main RAM,
  outside the allocator's region) and stays; `:216` and `BattleSubscreenGame.cs:147`
  (`PointElsewhere`) write `BattleAddress + 4`, which becomes the owner's
  `Address + 4`: still not a battle.

## 5. Tests

- Every scenario in `tests/features`, unchanged, and every NUnit test, green
  after each step.
- New `BattleSystemTests` (NUnit, on the tool's public surface, as
  `BattlePokemonTests`): with a Pokémon battle started, the actions menu
  appears and H still says the opposing Pokémon while the menu says its
  option; the other order (menu, then Pokémon) too; a Safari battle's type
  survives a menu opening. Criterion 1.
- `PlacesTests`, `CategoriesTests`, `HiddenPathsTests` and the places'
  scenarios run on `SaveData` (rival's name, gender): criterion 2. A fake
  that needs the save builds `SaveData` alone, with no `PlacesGame`
  (`SaveData` has no reference to it).

## 6. Steps

- [x] Step 1 — `BattleSystem` (addresses, type, `Show`), with `BattleSystemTests`
  for the Pokémon-then-menu order failing first.
- [x] Step 2 — `BattleSubscreenGame`, `ActionsMenuGame` and `MovesMenuGame`
  write into the owner's blocks; `Start` loses its type; their fixtures
  (`ActionsMenuTests`, `MovesMenuTests`, `BattlePressesTests`,
  `BattleQuestionTests`) take the owner.
- [x] Step 3 — `BattlePokemonGame` writes its ranges into the owner's blocks;
  its fixture takes it; the Pokémon-then-menu and menu-then-Pokémon tests go
  green; the type's constants are the owner's.
- [x] Step 4 — `SaveData`; `PlacesGame` and `PlacesSteps` use it
  (`CategoriesTests`, `HiddenPathsTests` build it).
- [x] Step 5 — no hand-picked battle or save address left:
  `grep "const uint .*Address"` finds only the game's own.

## 7. Open questions

## 8. Decisions

- **D1** — The battle has one owner, `BattleSystem`, that the Pokémon, the
  touch screen and the two menus share; not one merged fake, not two
  battles linked (technical; no player-facing choice).
- **D2** — A part writes and fills its own range only; the owner never
  fills a shared block after it is allocated.
- **D3** — `SaveData` writes the rival's name and the player's gender, what
  the core reads; the player's name is written by the story whose screen
  reads it.
- **D4** — The battle's type is set by whoever knows it (the Pokémon
  fake's start, the actions menu's Safari words), not passed on every menu
  opening.

## 9. Implementation

- Built as planned: `BattleSystem` (owner of the battle, its context, subscreen and four battlers; the type's
  bits are its constants) and `SaveData` (page table, rival's name, player's gender; defaults "Barry", a boy).
  The fakes of the Pokémon, the touch screen and the two menus write only their own ranges into the owner's
  blocks; `PlacesGame` and `PlacesSteps` go through `SaveData`.
- Deviations, all small: (a) the Pokémon fake writes the four battler pointers (`+0x34`), since only it knows
  how many battlers there are; the owner writes the type, the context and subscreen pointers, the back-pointer
  and the running screen. (b) `BattleSystem.Show()` is split from `LinkSubscreen()`, because the subscreen fake
  fills its whole block on every `Write` and must tie it back without putting the running screen again.
  (c) `ActionsMenuGame` and `MovesMenuGame` take the owner in their constructors (the Safari bit; the moves'
  address). (d) The subscreen fake allocates its own question block (`0x400`), the last hand-picked
  battle address.
- The type defaults to 0 in the owner: a filler type would read as trainer and Safari at once.
- No scenario turned red: the risk of a half battle read as filler did not happen. Suite time stays at 5 s with
  `SaveData` allocating the whole `0x20100` bytes.
- The first red of `BattleSystemTests` was a compile failure (the owner didn't exist), not a behavioural one.
- After the review: the Safari Zone's words are the owner's flag (`SafariZoneWords`), ORed into the type in
  `Show`, so they survive a Pokémon start (a fifth deviation from the plan's "type set by whoever knows it":
  the Pokémon fake knows the kind, the menu the words; neither overwrites the other). The battle block is
  `0x2450` long, so the seed's write at `+0x244C` is inside it. New tests: moves menu on a Pokémon battle,
  menu-then-Pokémon keeps the menu's number and back-pointer, Safari words survive a Pokémon start, and
  `SaveDataTests` (the saved game with no places fake).
- Step 5: `grep "const uint .*Address"` finds only the game's own (`BagGame`, `GameFrames`, `RunningScreen`,
  `TextBoxGame`).

## 10. Review

Two reviews over `main...st-33` (one commit), no hard finding. The user left the decisions to the developer (all internal to the suite): findings 1 to 5, 7 and the unnamed-offsets half of 10 fixed in a second commit (1097 tests green); 6, 8 and 9 justified below; `BattlerLength` stays public because `BattlePokemonGame` clears each battler with it.

| # | Source | Kind | Where | Finding | Proposed action |
|---|--------|------|-------|---------|-----------------|
| 1 | standards-core, spec | judgement | `BattlePokemonGame.cs` (`Start`, `StartWithThePlayersSide`), `ActionsMenuGame.ShowInstead` | `Type` has two writers: the Pokémon fake assigns it, the menu ORs the Safari bit. Safari words set before a Pokémon start lose the bit; only the Pokémon-first order is tested. Not in Implementation. | Fix: the owner holds the Safari words apart (`SafariZoneWords`) and ORs them in `Show`; test added |
| 2 | standards-core | judgement | `BattleSystem.cs` `Length = 0x1A0` | The subscreen fake writes the seed at `+0x244C`, past the block; it only lands in the context's block because `Allocate` rounds up. | Fix: `Length` covers the seed (`0x2450`) |
| 3 | spec | judgement | `BattleSystemTests.cs` | The menu-then-Pokémon test would pass on the old code (it only checks H); the Safari test reads the field `Show` just rewrote. | Fix: assert the menu is still on that battle (its option is heard after the Pokémon start) |
| 4 | spec | judgement | `BattleSystemTests.cs`, story criterion 1 | Only the actions menu is combined with Pokémon on one battle; the moves menu and the touch screen never are. | Fix: one test with the moves menu; or justify in the plan |
| 5 | spec | judgement | plan section 5, story criterion 2 | No check builds `SaveData` alone (plan: "a fake that needs the save builds `SaveData` alone"). | Fix: a small test of `SaveData` alone (rival's name, gender read through the tool) |
| 6 | spec | judgement | `BattlePokemonGame.OpenAScreen` | Fills 0x10 bytes of the subscreen, another part's range; not recorded. | Justified: it is the game letting the touch screen go (the Bag, the party screen), which the Pokémon fake already did before; the bytes are the back-pointer's and the first fields, not a field another part writes |
| 7 | standards-core | judgement | `PlacesGame.cs` header | Comment still says the places' fake holds the saved game. | Fix the comment |
| 8 | standards-core | judgement | `BattleSystemTests.cs` | NUnit, not Gherkin, asserting heard speech (atdd). | Justified: plan section 5 chose a fixture of the fakes; a scenario names what the player sees, not the order in which two fakes write one structure |
| 9 | standards-core, spec | judgement | `BattleSystem.Show` | Every Pokémon write now ties a filler subscreen, which Pokémon-only scenarios didn't have; harmless (plan section 4) but unasserted. | Justified: the game's battle always has its subscreen; all 1097 tests pass on it |
| 10 | standards-core | nit | `BattleSystem.cs` | `BattlerLength` public but internal; unnamed offsets `0x2C`, `0x30`, `0x19C` in `Show`. | Fix `BattlerLength`; offsets stay plain numbers by the suite's convention |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: no player-facing choice, so no question to the user; the design choices (one owner not a merged fake, the player's name left out) are decisions D1 to D4. The criterion lists the player's name, which no screen reads: noted in D3.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: the type had two writers (Pokémon assigns, menu ORs): found by the review, fixed with a flag.
- Gates: `dotnet format --verify-no-changes`, `dotnet test` (1097), `scripts/sanchin check`.
- Friction: the first red of `BattleSystemTests` could only be a compile failure, as the owner didn't exist; the review's weak-test findings (a check that passes on the old code) came from that.

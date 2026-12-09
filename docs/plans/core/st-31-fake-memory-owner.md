# Plan — The suite's fakes take their memory, screen, texts and buttons from one owner each (ST-31)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-31 — The acceptance suite's fake game has one owner per structure](../../stories/st-31-fake-memory-owner.md)

Only `tests/AccessiblePlatinum.Core.Acceptance` changes; `src/` doesn't.

## 1. Current state

**Memory.** Every fake picks its structures' addresses by hand, as
constants, and four addresses are used by two fakes for different
structures:

- `0x02130000`: the field system in `PlacesGame.cs:20`, the overworld in
  `StartMenuGame.cs:25`.
- `0x02150000`: the battle in `BattleSubscreenGame.cs:13`, the overworld in
  `OverworldYesNoGame.cs:20`.
- `0x02160000`: the battle subscreen in `BattleSubscreenGame.cs:14`, the
  Yes/No's first option text in `OverworldYesNoGame.cs:27`.
- `0x02200000`: the save data in `PlacesGame.cs:23`, the text box's first
  text in `TextBoxGame.cs:26`; the Bag's first entry text,
  `0x02210000` (`BagGame.cs:35`), falls inside the same save data.

The filler byte `0xA5` is a constant in nine files (`BagGame.cs:42`,
`ListGame.cs:34`, `PlacesGame.cs:43` …), and filling a block with it is
written three times (`BagGame.cs:335`, `BattlePokemonGame.cs:287`,
`OverworldYesNoGame.cs:179`) and inline twice more in `ListGame.cs`. `FakeOptions.Write` (`FakeOptions.cs:19`) takes the
place of its texts from the caller and spaces them `0x1000` apart.

**The screen pointer.** gSystem + 0x04, `0x021BF880`, is a constant in nine
files and written in sixteen places: `GameFrames.cs:35`, `BagGame.cs:225`
and `:279`, `BattlePokemonGame.cs:247`, `BattleSubscreenGame.cs:59`,
`ListGame.cs:82` and `:147`, `OverworldYesNoGame.cs:83`, `PlacesGame.cs:113`,
`:215`, `:222` and `:230`, `StartMenuGame.cs:93`, `:140`, `:144` and `:161`,
`TouchGame.cs`.

**ROM texts.** `FakeRom.SetFile` (`FakeRom.cs:27`) replaces a whole file.
Two fakes build the texts file, 379, whole: the Bag
(`BagGame.cs:241-263`, banks 7 and 391) and `FakeMoveWords.Write`
(`FakeMoveWords.cs:26-56`, banks 368, 624 and 647), called by the actions
menu (`ActionsMenuGame.cs:72`) and the moves menu (`MovesMenuGame.cs:123`).
Whichever writes last erases the other's banks; and the actions menu, which
has no moves, also rewrites the moves' data file, 420, with none.

**Buttons.** The pad's bits are in `ListGame.cs:15-20` (A, B, the four
directions), `StartMenuGame.cs:16` (X), `BagGame.cs:16` (Select) and again
in `TextBoxGame.cs:41-42` (A, B); `BagGame.cs:184` and
`BattlePressesTests.cs:82` write A as a bare `1`. `ListSteps.Button`
(`ListSteps.cs:93`) maps a key's name to them and is used by the steps of
four other features.

**Tests that reach a fake's address.** `BagTests.cs:44-73` tamper with
`BagGame.ContextAddress`, `ManagerAddress` and `ListAddress`;
`BattleSubscreenGame.cs:87-111` writes into `TextBoxGame.WindowAddress`;
`MovesMenuGame.cs:106-108` into `BattleSubscreenGame.SubscreenAddress`.

## 2. Design

Four owners, each written once; every fake asks them instead of choosing.

**`FakeMemory` hands out memory.** `Allocate(uint length)` returns the
start of a block nobody else holds, every byte the filler `0xA5`, taken in
order from a region of main RAM that no hand-picked address uses:
`0x02300000` up to `0x023F0000`, each block rounded up to `0x100` bytes.
It throws when the region runs out: a fake that allocates on every frame
is a bug to see, not to hide. `Fill(uint address, uint length)` refills a
block with the filler, for the fakes that rewrite a structure each frame.
The filler constant lives here only. The allocator is pure bookkeeping in
the fake, so it stays as dumb as the rest of `FakeMemory`; it knows nothing
of the game's structures.

Each fake allocates its structures once, when it is built or when its
screen starts, keeps the addresses in fields, and exposes as `internal`
properties only those another fake or a test reaches today (the Bag's
manager, context and list; the text box's window; the battle subscreen).
`FakeOptions.Write` allocates its own texts instead of taking `firstText`.

Moved to the allocator: the text box, the lists, the touch, the start
menu, the overworld Yes/No, the Bag, and the places' structures except the
save data. **Kept by hand until [ST-33](../../stories/st-33-one-battle-fake.md):**
the two battle fakes' structures and the places' save data
(`0x02150000`–`0x0218FFFF` and `0x02200000`–`0x0222FFFF`), which the
region above doesn't touch. The battle fakes still take the screen
pointer, the filler and `Fill` from their owners in this story.

**`RunningScreen` owns gSystem's screen pointer.** A static class, as
`FakeOptions` is, with `Show(FakeMemory, uint screenData)` and
`None(FakeMemory)`; `0x021BF880` is written there once, as a plain number
with its source, as the suite writes every game address. A static over the
memory, not a member of `GameFrames`, because `BattlePokemonGame` is built
without frames (`BattlePokemonTests.cs:19`).

**`FakeRom` adds texts.** `AddText(int file, int bank, int entry, string text)`
records one text; on reading, each text file is built as an archive of its
banks from 0 to the highest, entries with no text are empty, and a bank
with none is the one-entry `"Otro texto"` bank used today. `SetFile` stays
for files written whole (the moves' data, the tests of `RomTextTests`) and
a file is either whole or made of texts, never both: mixing them throws.
The Bag and `FakeMoveWords` add their entries instead of building file
379; `FakeMoveWords` writes file 420 only when it is given moves.

**`Pad` owns the buttons.** A static class with the bits the suite uses —
`A`, `B`, `Select`, `Right`, `Left`, `Up`, `Down`, `X` — as plain numbers
citing `include/system.h`, and `Pad.Button(string key)`, moved from
`ListSteps.Button`. Not the core's `Buttons` enum: the suite keeps its own
numbers so a wrong one in the core doesn't hide behind a shared constant,
as `GameFrames.cs:9-10` says, and the enum is `internal` with only the
buttons the core reads.

`FieldSystem` is the fifth owner: the one FieldSystem that the places' and the start menu's fakes keep, handed to both by the Reqnroll context (D6).

*Why one owner each, not a table of addresses:* a table is edited by every
new fake, which is the open/closed violation the story removes; an
allocator isn't. *Why not touch the battle's addresses:* ST-33 merges the
two battle fakes and would move them twice.

## 3. Constitution checklist

- atdd: ok — no behaviour of the player's changes; criteria 1 to 3 are checked by new tests of the fakes
  (section 5) and criterion 4 by every existing scenario, run unchanged
- core-puro: n/a — the core doesn't change
- adaptadores-finos: n/a — no adapter changes
- lenguaje-del-dominio: ok — the new names (`Allocate`, `RunningScreen`, `Pad`, `AddText`) say what the
  fake stands in for: memory, the running screen, the pad, the cartridge's texts; no domain term changes
- fallos-esperados-sin-excepciones: ok — the allocator throws only on a bug of the suite (region exhausted,
  a file both whole and texts), never on a failure the core expects; `TryReadBytes` keeps returning false
- god-module: ok — each owner holds one thing, `FieldSystem` too; the fakes lose the code they shared
- solid: ok — a new fake allocates and adds texts without editing another fake or a table (open/closed); the
  fakes keep `IMemory` and `IRom`'s contracts (decision 0004, point 3)
- magic-address: ok — the game addresses left (screen pointer, buttons) are written once, named and cited;
  the allocated ones are not the game's, they are the fake's choice
- literal-speech-text: n/a — no speech text changes

## 4. Risks

- **A scenario that passes because of where something is.** A fake could
  read a structure another fake left at the same address. Moving them may
  turn a scenario red; then the scenario was wrong, and the fix is to
  write the missing structure, not to pick the old address.
- **Stray pointers.** `BagTests.cs:54` and `:73` write `0x02199F00` as a
  pointer to "somewhere else", and `BattlePokemonGame.cs:218` writes
  `0x023FFFF0`; both stay outside the allocator's region, so they keep
  pointing at nothing.
- **Allocation on every frame.** Several fakes rewrite their structures
  in each frame (`BagGame.cs:266`); those must `Fill` the address they
  hold, not allocate again. The allocator's limit makes the mistake throw.
- **Order of writes to file 379.** Today the last writer wins and the
  scenarios pass; with `AddText` both writers' banks are there, which a
  scenario reading a wrong bank could notice. That is the point.

## 5. Tests

- Every scenario in `tests/features`, unchanged, and every NUnit test of
  the suite, green after each step.
- New `FakeMemoryTests`: two allocations never overlap; an allocated block
  reads as the filler; running out of the region throws.
- `RomTextTests` gains: two writers' texts in different banks of one file
  are both read; a text written into a file that was set whole throws.
- A test of `Pad.Button` is not needed: the steps that press keys use it.

## 6. Steps

- [x] Step 1 — `FakeMemory.Allocate` and `Fill`, with `FakeMemoryTests`; the
  nine filler constants and the three `Fill` helpers go to them.
- [x] Step 2 — `RunningScreen`; the sixteen writes of the screen pointer use it.
- [x] Step 3 — `Pad`; `ListSteps.Button` moves to it, and every fake, step
  and test uses its bits.
- [x] Step 4 — `FakeRom.AddText`, with its tests; the Bag and
  `FakeMoveWords` add their texts, and file 420 is written only with moves.
- [x] Step 5 — the text box, the touch and the lists, with `FakeOptions`,
  allocate their structures.
- [x] Step 6 — the start menu and the overworld Yes/No.
- [x] Step 7 — the Bag (its tests reach the addresses through its
  properties) and the places, except the save data.
- [x] Step 8 — no address constant left outside the battle fakes, the save
  data and the game's own (screen pointer, buttons, text printer slots,
  field system pointer): `grep "const uint .*Address"` in the suite.

## 7. Open questions

## 8. Decisions

- **D1** — The fake memory hands out blocks from `0x02300000`–`0x023F0000`,
  `0x100`-aligned, filled with `0xA5`, and throws when exhausted; no table
  of addresses (user, 2026-12-09: "Sí, escribe el plan").
- **D2** — The battle fakes' structures and the places' save data keep
  their hand-picked addresses until ST-33; the allocator's region avoids them.
- **D3** — The screen pointer is owned by a static `RunningScreen`, not by
  `GameFrames`, because the battle Pokémon fake has no frames.
- **D4** — ROM texts are added entry by entry (`AddText`); a file is
  either whole or texts.
- **D5** — The pad's bits are the suite's own `Pad`, not the core's
  `Buttons`, to keep the suite's numbers independent of the core's.
- **D6** — The FieldSystem the places and the start menu share has one owner, `FieldSystem` (found at step 7).

## 9. Implementation

All eight steps, one commit each; the suite went from 1082 to 1089 tests (4 `FakeMemoryTests`, 3 in `RomTextTests`), every scenario unchanged.

Deviations:

- **`FieldSystem`, a ninth owner not in the plan.** The start menu's overworld and the places' field system were one structure (`0x02130000`, "one FieldSystem holds both"), and two scenarios (the places heard with the start menu open) relied on it. Moving both to the allocator split them and the scenarios failed, so the structure has one owner, `FieldSystem`, which the Reqnroll context hands to both fakes. The plan counted that address as one of the four accidental collisions; it was a deliberate share.
- **`TextBoxGame` keeps its two text blocks' 4096 zero bytes** by allocating `0x2000` per text and starting the text at `+0x1000`; its first text no longer sits in the save data, and the second no longer sits at `0x02300000`, where the allocator starts.
- **`FakeMoveWords` writes the moves' data file only with moves**, as planned, and its types and names are texts of file 379, so the actions menu's fake no longer leaves empty banks for names it doesn't have.
- **Line citations moved.** `scripts/sanchin check` failed on four `file:line` citations that the change moved: two in this plan's Current state, one in ST-20's plan (review table) and one in ST-29's (`ListSteps.Button`, now `Pad.Button`); each lost its line number or points to the new place.
- **Tests first, for steps 1 and 4**: the new tests were written before the code, but not run red (they didn't compile without it), since the owners are test code.

## 10. Review

No hard findings. Both reviews ran as separate passes: `generic-*` is `/mattpocock-skills:code-review`, `standards-*` and `spec` are `sanchin:reviewer`. The user left the decisions to the developer (2026-12-09); none is about what the player hears.

| # | source | kind | where | finding | action / outcome |
|---|---|---|---|---|---|
| 1 | spec | judgement | `PlacesGame.cs` (page info, rival name) | The filler written as loose `0xA5A5A5A5` and `0xA5A5`, outside `FakeMemory.Filler`. | fix: both derive from `FakeMemory.Filler` (`FillerDoubleWord`, `FillerWord`) |
| 2 | standards-core | judgement | `BagGame`, `ListGame`, `OverworldYesNoGame`, `PlacesGame`, `StartMenuGame` | `Allocate(0x1000)` as a bare size for different structures. | fix: each size is a named `…Length` constant |
| 3 | spec | judgement | `MovesMenuGame` calling `FakeMoveWords.Write` | `AddText` only adds: names of a slot cleared between two openings stay in file 379. | justify: accepted limit; a stale name can only make a scenario pass on a text the menu never asks for, and the scenarios that matter read the slots they set |
| 4 | spec | judgement | plan sections 2, 3 and 9 | `FieldSystem` isn't in the design or the checklist. | fix: named in section 2 and in the checklist |
| 5 | generic-spec | judgement | `FakeMoveWords.Write` | With no moves or no battle texts, banks and file 420 aren't written. | justify: D4 and step 4 say so; absent banks read as the `"Otro texto"` bank, and no scenario reads them |
| 6 | generic-standards | judgement | `FieldSystem.cs` doc | Said "overworld, places and start menu" but two fakes use it. | fix: the comment says the places and the start menu |
| 7 | generic-standards | nit | `FakeMoveWords.cs` | `types.ToList().IndexOf` copied the list per move. | fix: a plain `IndexOf` over the list |
| 8 | generic-standards | nit | `FakeMemory.Allocate` | Fills block by block through a dictionary. | justify: the suite runs in four seconds; a fake that refills per frame uses `Fill` over a block it holds |
| 9 | generic-spec | judgement | `FakeMemory` region | Nothing stops a later hand-picked address inside the allocator's region. | justify: ST-33 moves the battle fakes to the allocator, which removes the last hand-picked addresses |

## 11. Retro

### Planning

- Corrections: none; the user approved the design as proposed.
- Repeated questions: none.
- Escaped: the decision counted three reused address pairs; the code has
  four, with the Bag's texts inside the places' save data as well.
- Gates: `scripts/check`.
- Friction: none of the decisions was the player's; one confirmation
  replaced the grill rounds.

### Delivery

- Corrections: the user left the review decisions to the developer; the adapter edit that clears a stale citation in a closed plan was done on the user's say ("DIY").
- Repeated questions: none.
- Escaped: none from the reviews; the start menu and places sharing the field system showed only when both moved to the allocator.
- Gates: `scripts/sanchin check` and `dotnet test`; the check failed on four `file:line` citations the change moved, one in a plan already implemented.
- Friction: editing a closed plan's citation needs the story in `stories.legacy`; `plans.legacy` doesn't silence the line check.

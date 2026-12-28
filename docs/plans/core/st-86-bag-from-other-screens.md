# Plan — The Bag is heard wherever it opens to choose an item, and the team screen after giving one (ST-86)

[Docs](../../index.md) · [Plans](index.md)

**Story:** [ST-86 — Hear the Bag wherever it opens to choose an item](../../stories/st-86-bag-from-other-screens.md)

Memory facts: the table of the story's "Notes for planning", and
[the team screen after giving an item](../../implementation/party-screen.md#after-giving-an-item-st-86).

## 1. Current state

- `BagScreen.Find` (`src/AccessiblePlatinum.Core/BagScreen.cs:47`) leaves the four Bags out twice: it only takes mode 0
  (line 54), and only shows a list in states 0 and 1 (line 72), while giving shows it in 14 and planting in 23.
- `OverworldApplication.Find` (`src/AccessiblePlatinum.Core/OverworldApplication.cs:43`) only finds the overworld's child.
  In the PC and when cooking, the child is their own application and the Bag's manager hangs from its data.
- `BagSpeech` and `BagSentence` already say everything of criteria 1, 3 and 5 once there is a view: the entry alone
  after a message (`src/AccessiblePlatinum.Core/BagSpeech.cs:61`), the pocket after changing it.
- N only asks the shop (`src/AccessiblePlatinum.Core/GameSpeech.cs:241`). `SavedGame`
  (`src/AccessiblePlatinum.Core/SavedGame.cs:131`) finds the saved game's pages, but doesn't read the Poffins'.
- `TeamScreen.Find` (`src/AccessiblePlatinum.Core/TeamScreen.cs:72`) only takes mode 0. After giving, the mode is 10 until
  the message closes, so what the screen writes is heard from the text boxes, but T and the closing don't belong to the
  team screen. `TeamSpeech` says the selected entry whenever the screen appears
  (`src/AccessiblePlatinum.Core/TeamSpeech.cs:63`): with mode 10 let in, it would go before the message.
- `_yesNo` (`src/AccessiblePlatinum.Core/GameSpeech.cs:93`) looks for the overworld's Yes/No and an evolution's, not the
  team screen's. With the team screen on, T asks only it (line 204), never the Yes/No.

Traced frame by frame on 2026-12-27 for this plan, from copies of slots 2 to 5, beyond the story's notes:

- **Same data in every mode.** The pocket's entries count the entry that closes the Bag, and the mode, pocket, list and
  item are where the start menu's Bag has them. The berries' pocket is the first of the context's, and the other seven
  slots are 0; the PC's has seven pockets, with the key items' in the seventh.
- **Changing pocket** frees the list one frame before the state becomes 2: a list state with no list is changing pocket,
  as in mode 0. With only the berries, left and right change nothing: neither the state nor the list.
- **Refusal** (state 15): the list's pointer stays, so only the state tells it. A text printer writes the message, from
  that same frame. A or B goes back to 14.
- **Choosing or closing**: state 24 on the frame after the press, in every mode; 14 frames later the manager stops
  running.
- **Select** does nothing when planting or cooking. A when cooking opens the berry's menu (state 4), with the count of
  Poffins still on screen.
- **Poffins**: page 16 of the saved game, which the `BagContext` points to at + 0x00: 100 slots of 8 bytes, whose first
  byte is the kind, **30 for an empty slot** (not 0). The player's game had none, and the screen showed "0/100".

## 2. Design

### Finding the Bag

- `OverworldApplication.FindInChild(IMemory, AddressTable, uint managerOffset)` (new) — the application the overworld's
  child runs from its own data, whose manager is a pointer at that offset; null unless it runs and its data is the
  running screen's. `Find`, `FindChild` and it share the reading of a manager.
- `BagScreen.Find` tries the child, then the PC's offset (`0x210`) and the Poffin application's (`0x1C`), and keeps the
  first whose data and arguments point to each other as today (D1). It accepts modes 0, 1, 3 and 4, and a list in
  states 0, 1, 14 and 23. Selling (mode 2, ST-50) and cooking with others (mode 5) stay out.
- `BagView` gets `ShowsPoffins` (mode 4) and `SavedGame`, the `SavedGame` of the context.

### What is said

- `BagSpeech` keeps the last view. `IsOpen` is new: a Bag on screen, with its list or not. `OnScreen` stays: with its list.
- `SavedGame.ReadPoffinCount()` (new): the slots of page 16 whose kind isn't 30; null when it can't be read.
- `BagSpeech.Poffins()` (new): in a Bag that shows them, the count, interrupting, or `MemoryUnreadable`; in any other,
  nothing. It is read on the press, not in every frame. It also answers with the berry's menu open, as the count is
  still on screen (D2).
- `BagSentence.Poffins(count)` with `MessageId.Poffins` ("Tienes {0} pokochos de {1}", "You have {0} Poffins of {1}") and
  `MessageId.OnePoffin` ("Tienes 1 pokocho de {0}", "You have 1 Poffin of {0}") (D3).

### The team screen after giving

- `TeamScreen.Find` accepts mode 10 too (`GivenItemMode`). In it, fading in is `TeamMode.Other`, not choosing. States 9,
  10, 11 and 16 are already `Other`.
- `TeamSpeech`: a screen that appears in `Other` says nothing. When the message closes, or after No, the mode is 0 and the
  state 1, which is `Choosing` after `Other`: the entry is said by the rule there is today.
- `TeamYesNo` (new, static) — `Find(IMemory, AddressTable)`: with the team screen in state 10, the `Menu` at + 0x700 read
  with `YesNoMenus` and the layers at + 0x00 of the application. The checks that tell the team screen go to a
  `TeamScreen.FindApplication` that both use. ST-87 adds its own state there.
- Answering empties the window one frame before the "yes" message starts and two before the mode goes back to 0, so
  stopping the answer never cuts what follows and the order of `GameSpeech.AfterFrame` doesn't change.

### `GameSpeech`

- `_yesNo` looks for the team screen's third. It is said after the text boxes, as the others (criterion 7).
- `Repeat`: over the team screen, `_team.Repeat()` and then `_yesNo.Repeat()`; the PC's team window is asked only when no
  Bag is open over it, or T would say its Pokémon over the refusal (D4).
- `Money()`: the shop's, and the Bag's Poffins. They are never on screen together, and each says nothing without its own.
  The shortcut keeps its name; its comments say both (D5).

The tool and the launcher don't change.

## 3. Constitution checklist

- atdd: ok — the story's scenarios; unit tests only for what no scenario tells
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "Poffin" goes into the glossary
- fallos-esperados-sin-excepciones: ok — no Bag or no Yes/No is null; an unreadable count ends in a message
- solid: ok — `TeamYesNo` is a new module; `GameSpeech` only composes and routes
- god-module: ok — where a Bag hangs from is `OverworldApplication`'s, its layout `BagScreen`'s, the saved game's page
  `SavedGame`'s
- magic-address: ok — offsets, modes, states and the empty kind are named and cite the trace; no new fixed address
- literal-speech-text: ok — two new message ids; the rest is the game's own words

## 4. Risks

- `TeamScreen`, `BagScreen` and `OverworldApplication` are shared with ST-87, claimed by another session: it depends on this
  story and must start from its merge.
- The start menu's Bag and team screen must sound the same: their scenarios and unit tests stay green with no change but
  `NoBagWithAnotherMode`, which writes mode 1, the one to give, and now takes modes 2 and 5.
- A `PartyMenu` in mode 10 whose Pokémon holds mail, a Griseous Orb refused or a full Bag ends in state 11, read only in the
  decompilation: a message as the others. Giving a mail goes to write it, out of scope.
- [ISSUE-02](../../issues/issue-02-lists-unreadable-memory.md): with the memory unreadable the team screen's Yes/No counts as
  closed, as every other. Not fixed here; add it to the issue.
- Not traced: a refusal opened from the PC's team window (only when moving Pokémon), and a count of Poffins other than 0.

## 5. Tests

- The fourteen scenarios traced `# ST-86`, all red today: each starts in a Bag that isn't heard.
- `BagGame` learns what it opens for: the mode, its list state, its pockets as traced (all but the mail's for the PC, only the
  berries' in the first place to plant and cook) and where its manager hangs from. It takes the shared `FieldSystem`, as the
  team screen follows it in the same scenario. The refusal keeps the list's pointer.
- `TeamGame` opens in mode 10 through states 0, 16 and then 9 or 11, and its Yes/No has a window outside the application,
  emptied one frame before the state changes for yes and two for no.
- `SaveData` gets page 16, its slots empty with kind 30.
- Unit tests:
  - the Bag to sell and the one to cook with others stay silent (`NoBagWithAnotherMode`);
  - a manager in the PC's or the Poffin place that doesn't run, or whose arguments aren't the controller's context;
  - one Poffin, none, and a count that can't be read; N with the berry's menu open; the messages in English;
  - T over the refusal with the PC's cursor in its team window;
  - no Yes/No in another state, nor with its window emptied.
- By ear (criterion 9), after copying the DLLs into the player's install.

## 6. Steps

- [x] Step 1 — `BagGame` on the shared `FieldSystem`, and `OverworldApplication.FindInChild`; suite green.
- [x] Step 2 — `BagScreen` with the four Bags, and T over the PC: the Bag scenarios but the Poffins'.
- [x] Step 3 — `ReadPoffinCount`, the two messages and N: the two scenarios of criterion 4.
- [x] Step 4 — `TeamScreen` in mode 10 and `TeamSpeech`: giving to a Pokémon that holds nothing.
- [x] Step 5 — `TeamYesNo` and `GameSpeech`: the four scenarios of the swap.
- [x] Step 6 — An implementation note with the Bag's facts of section 1, the glossary's "Poffin", both user guides (the Bag's
  places and N) and ISSUE-02; then the check by ear.

It fits the increment of 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — The Bag is looked for in its three places and told by its own structures, not by recognising the PC or the Poffin
  application first: the controller's data, context and manager pointing to each other is already the proof.
- **D2** — N answers while the screen shows the count, also with the berry's menu open. The shop's N needs its list; here the
  count never leaves the screen.
- **D3** — One Poffin is said in the singular, as one unit of an item is.
- **D4** — T skips the PC's team window under a Bag instead of making `PcScreen` null there, which would say the window's entry
  again on coming back from any screen: a change nobody asked for.
- **D5** — `Shortcut.Money` keeps its name: it is the key's, and renaming it would touch the tool for nothing heard.

## 9. Implementation

- The red run came before the steps: every fake and step was written first, the fourteen scenarios failed with the
  Bag unheard, and then the core was written in one go. So steps 1 to 5 have no green suite between them.
- The Bag's note is [bag-screen.md](../../implementation/bag-screen.md).
- The scenarios' new steps are in their own binding, `BagFromOtherScreensSteps`, not in `BagSteps` or `TeamSteps`.
- Criterion 9, checked by ear on 2026-12-28 with the DLLs of `570932f`, from slots 2 to 5: all right.

## 10. Review

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| 1 | generic-standards | hard | `SavedGame.cs:7` | The class summary no longer says all it reads: the Poffins. | fixed |
| 2 | generic-standards | hard | `BagScreen.cs:85` | The saved game's offset in the context is a bare 0. | fixed |
| 3 | generic-standards | judgement | `BagScreen.cs:43` | The PC's and the Poffins' offsets cite the plan, not a source file. | justified: found by trace, in the screen module as every other |
| 4 | generic-standards | judgement | `BagView.cs:13` | Takes a whole `SavedGame` for one count. | justified: the plan's design; the count is read only on the press |
| 5 | generic-standards | judgement | `GameSpeech.cs`, `Shortcut.cs` | `Money` now also says Poffins. | justified: D5 |
| 6 | generic-standards | judgement | `TeamGame.cs` | The held item 149 is repeated in the fakes and steps. | justified: any non-zero item, as the older team steps |
| 7 | generic-standards | judgement | `BagScreen.cs` `Find` | Without a Bag, the overworld's child is read up to three times a frame. | justified: a few reads |
| 8 | generic-standards, generic-spec | judgement | `TeamSpeech.cs:66` | A team screen first seen over a message is silent from the start menu too. | justified: the plan's rule; no normal path finds it so |
| 9 | generic-standards, generic-spec | judgement | `TeamTests.cs`, `BagTests.cs` | No unit test of the Yes/No with its window emptied (plan §5), nor of a hosted Bag that isn't the running screen. | fixed: two tests |
| 10 | generic-standards | judgement | `TeamYesNo.cs` | No test with its two pointers unreadable. | justified: as the other Yes/No finders (ISSUE-02) |
| 11 | generic-spec | judgement | `TeamGame.cs` `AskToSwap` | The question is one page in the fake; the game writes two. | justified: pages are the text boxes'; checked by ear |
| 12 | generic-spec | judgement | `BagGame.cs` `WriteHost` | The PC scenarios run with no PC team window under the Bag. | justified: the window speaks only on changes, and T has its unit test |
| 13 | standards-core | judgement | `BagScreen.cs:43` | The plan gives where a Bag hangs from to `OverworldApplication`; the offsets are `BagScreen`'s. | justified: they are the Bag's own layout; `OverworldApplication` only follows a pointer |
| 14 | standards-core | judgement | `BagTests.cs` | D2, D3 and D4 are heard by the player and have unit tests only, no scenario (atdd). | justified: edge cases the plan lists as unit tests |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the story's notes said nothing of an empty Poffin's kind, which is 30 and not 0: found in a dump.
- Gates: `scripts/sanchin check`.
- Friction: the trace kit has no way to log a screen's fields each frame, so its scripts were copied and extended again, as in
  ST-75. The index of the implementation notes had another session's changes, so the Bag's note is left for delivery.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: nothing to the check by ear. The reviews found no defect in behaviour; a test the plan listed (the Yes/No with
  its window emptied) was missing, found by both generic reviews.
- Gates: `dotnet test`, `dotnet format`, `scripts/sanchin check`, the dated rules, both reviews. The end-to-end suite was
  not run: the tool and the launcher don't change.
- Friction: `scripts/install-tool.ps1` on a worktree's network path can't read the commit (git's "dubious ownership"),
  so `installed.json` records none, as in ST-65 and ST-75.

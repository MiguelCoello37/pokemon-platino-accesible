# Plan — The page to choose a move to forget, and the evolution's Yes/No, are heard (ST-85)

[Docs](../../index.md) · [Plans](index.md)

**Story:** [ST-85 — Hear the moves when a Pokémon learns a new one outside a battle](../../stories/st-85-forget-a-move-outside-battle.md)

Memory facts: [the Pokémon data screen in memory](../../implementation/pokemon-data-screen.md#choosing-a-move-to-forget-st-85).
They were traced frame by frame on 2026-12-27 and aren't repeated here.

## 1. Current state

- The page is the Pokémon data screen in mode 2. `PokemonDataScreen.Find`
  (`src/AccessiblePlatinum.Core/PokemonDataScreen.cs:77`) leaves it out three times: it only takes mode 0 (line 86);
  it asks the overworld for its child (line 81), and after an evolution the child is the battle; and it wants the
  Pokémon's place to be under the count (line 87), and a TM opens the page with a count of 1 and the Pokémon's place
  in the team (4 of 1 in the trace).
- `MovesPageReader.ReadMoves` (`src/AccessiblePlatinum.Core/MovesPageReader.cs:40`) already reads the four moves with
  their PP. `ReadSelection` (line 25) reads the cursor only in steps 7 and 8; this page chooses in step 9.
- `MovesPageSentence.Sheet` (`src/AccessiblePlatinum.Core/MovesPageSentence.cs:77`) already says a selected move as
  criterion 1 asks, but it is private and takes a `KnownMove` of the page.
- `OverworldYesNo.Find` (`src/AccessiblePlatinum.Core/OverworldYesNo.cs:29`) finds a Yes/No from a script's manager. Its
  checks of the `Menu` and its window (lines 45 to 54) are the ones the evolution's needs; where the `Menu` is, isn't.
- `GameSpeech` (`src/AccessiblePlatinum.Core/GameSpeech.cs`) orders the speech: the Pokémon data before the team and the
  text boxes (line 117), the Yes/No stopped before the text boxes and said after them (lines 138 to 143). `Repeat`
  (line 162) and `Place` (line 238) ask the screen on top first.
- **The evolution's messages are heard today.** This version of the core, run over dumps of the real game, said "wants
  to learn", "can't learn more than four", the two questions and "didn't learn", each once, and T repeated the question
  with the Yes/No open. No text box work is needed.
- On the page itself, today's core says nothing with T, and "Ahora no" with J, K and L, after an evolution and with a
  TM: no other reader takes this screen for its own.

## 2. Design

### Telling the two screens (D1)

- `AddressTable` gets `ScreenDrawing` (`0x021BF87C`, `gSystem.vblankCallback`, just before `ScreenData`),
  `PokemonDataDrawing` (`0x0208C6A5`) and `EvolutionDrawing` (`0x0207C5C1`): the function each screen gives the game to
  draw itself, both in the game's fixed code. `RomVersions` cites the trace.
- `DrawnScreen` (new, static) — `Find(IMemory, AddressTable, uint drawing)`: the running screen's data when that
  function is the one drawing; null with another, with none (between screens) or when it can't be read.

It is the same rule whoever opened the page: an evolution after a battle, by a stone or a Rare Candy, a TM, a tutor,
the move reminder or the move deleter.

### The page

- `LearnMoveScreen` (new, static) — `Find(IMemory, AddressTable)`: a `LearnMoveView` when `DrawnScreen` gives the
  Pokémon data, its arguments are in mode 2, the page is 3 or 5 and the cursor 0 to 4. It doesn't look at the count, the
  Pokémon's place or the data type. The offsets it shares with `PokemonDataScreen` and `MovesPageReader` become
  `internal const` there, as `BattlePartyTask` shares its own.
- `LearnMoveView` (new) — the page, the cursor, the known moves (`MovesPageReader.ReadMoves`,
  found by their place: at the move deleter there can be fewer than four), the number of the move to
  learn (0 for none) and the last text the screen wrote (`String` at `+0x694`; null when it can't be read).
- `SheetSentence` (new) — `Of(number, left, maximum)`: the data of a move and the whole of it. It is
  `MovesPageSentence.Sheet` taken out, which then uses it; nothing heard changes.
- `LearnMoveSentence` (new) — what is said of the selected entry, as data and whole:
  - battle moves page: the sheet; the new move with all its PP (`MoveSentence.Data`) and `MessageId.NewMove` before the
    whole, never before the name alone (D4);
  - contest moves page: name and `MessageId.MovePp`, joined; the same "Nuevo: " rule (D5);
  - the fifth entry with no move to learn: `PokemonDataWords.MoveCancel()`, alone, on both pages (D6);
  - with the page's title before (`MessageId.Sentences`), when the page has changed.
- `PokemonDataTexts` gets `HmWarningEntry` (156 of bank 455) and `PokemonDataWords`, `HmWarning()`.
- `LearnMoveSpeech` (new) — keeps the view it last saw and whether the warning is on.
  - It appears: the whole entry, interrupting. No title.
  - Another page: title and entry. Another cursor: the entry. Both interrupt, and `DataCursor` starts again.
  - **The warning** is on while the last text the screen wrote is the warning (D2). It is compared only when that text
    changes, so the cartridge isn't read in every frame. It comes on: the warning, interrupting. It goes: the entry.
  - Gone: `Silence()` if something of it was said, and nothing is kept.
  - `Repeat()`: the warning while it is on; otherwise the entry without the title. `Press(direction)`: a datum of the
    entry, also while the warning is on.
  - Words that can't be read: `MemoryUnreadable` in their place, once per selection.

### The evolution's Yes/No

- `YesNoMenus` (new, static) — `Read(memory, menuAddress, bgConfig)`: the `ListView` of a `Menu` of two options whose
  window is drawn on those layers. It is what `OverworldYesNo` does from its line 45, which then uses it.
- `EvolutionYesNo` (new, static) — `Find(IMemory, AddressTable)`: with `DrawnScreen` giving the evolution, the `Menu` at
  `+0x40` and the layers at `+0x00`. The freed `Menu` stays pointed at after the answer; its window has no layers from
  that very frame, so it counts as closed.

### `GameSpeech`

- `_learnMove` runs right after `_pokemonData`: before the team screen, which comes back after a TM, and before the
  Yes/No and the text boxes. `Repeat` and `Place` ask it right after `_pokemonData`.
- `_yesNo` looks for the overworld's and, without one, the evolution's: they are never on screen together, and what is
  said, stopped and repeated is the same (D3).

No new `MessageId`. The tool and the launcher don't change.

## 3. Constitution checklist

- atdd: ok — the story's scenarios; unit tests only for what no scenario tells
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "page to choose a move to forget" goes into the glossary's Pokémon data
- fallos-esperados-sin-excepciones: ok — no screen is null; words that can't be read end in a message
- solid: ok — each screen is new modules; `GameSpeech` only composes and routes
- god-module: ok — telling the screen, its layout, its sentences and what is said are apart; the normal data screen
  doesn't learn about this mode
- magic-address: ok — the three addresses in the address table, offsets named and cited, the entry in the ROM table
- literal-speech-text: ok — existing message ids and the game's own words

## 4. Risks

- **The page closes about 18 frames after the answer** (0.3 seconds, the fade): what is spoken stops then, not on the
  press. Reading the fade's step would need the page's manager, which each opener keeps in a different place (D1).
- `OverworldYesNo` and `MovesPageSentence` are reshaped: their scenarios (`menus.feature`, `summary.feature`) and unit
  tests stay green with no change.
- [ISSUE-02](../../issues/issue-02-lists-unreadable-memory.md): with the memory unreadable the evolution's Yes/No counts
  as closed too. Not fixed here; add it to the issue.
- Traced after a battle's evolution and with a TM. The page without a move to learn was traced by clearing that number
  as the TM's page opened, not at the move deleter. A tutor, the reminder, a stone and a Rare Candy are from the
  decompilation: same screen, same function, same mode.

## 5. Tests

- The thirteen scenarios of `tests/features/learn-move.feature`, all red today: nothing of the page or of this Yes/No is
  said.
- `RunningScreen.Show` also writes the drawing function, 0 unless given, so no fake leaves another's behind.
- `LearnMoveGame` (new fake): the page as each opener leaves it. After an evolution: data type 0, place 0 of 1. In the
  overworld: data type 1, the move to learn or 0, and **place 4 of 1**, as traced, so the scenario fails if the core checks the place. The last
  text goes through the frames the trace saw: the cursor changes one frame before its description is written. Closing
  keeps the page 18 frames, then no drawing function, then the evolution's.
- `EvolutionYesNoGame` (new fake, an `IMenuGame` registered in `Menus` as "evolution's Yes/No"): after the answer the
  window has no layers and the `Menu` is still pointed at, with other values two frames later.
- `LearnMoveSteps` and `EvolutionYesNoSteps`: only the steps the suite lacks. J, K, L, T, "time passes" and "is selected"
  exist.
- Unit tests: `DrawnScreen` (another function, none, unreadable); the warning on the contest page; right and left under
  the warning change nothing; a data word that can't be read; J on the contest page goes to the PP.
- By ear (criterion 10), after copying the DLLs into the player's install. In slot 2 the tool never saw the question
  being written, so T says only the answer there: answer No and go round, and the questions are heard and repeated.
  Criterion 10 leaves the move deleter out; if the player can reach them in Canalave City, listen there too, as that page
  was only traced by hand.

## 6. Steps

- [x] Step 1 — `AddressTable`, `RomVersions`, `DrawnScreen` and `RunningScreen.Show`, with their unit tests.
- [x] Step 2 — `YesNoMenus` out of `OverworldYesNo`, suite green; then `EvolutionYesNo`, its fake and `GameSpeech`: the
  four Yes/No scenarios.
- [x] Step 3 — `SheetSentence` out of `MovesPageSentence`, suite green.
- [x] Step 4 — `LearnMoveScreen`, `LearnMoveView`, `LearnMoveSentence`, `LearnMoveSpeech` and `GameSpeech` on the battle
  moves page: appearing in both places, the new move, moving, J, K, L and T, closing.
- [x] Step 5 — The HM warning, and the contest moves page.
- [x] Step 6 — The fifth entry without a move to learn: the scenario of criterion 11.
- [x] Step 7 — Glossary (Pokémon data), both user guides, ISSUE-02; then the check by ear.

It fits the increment of 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — The screens are told by the function that draws them, not by the overworld's child nor by the evolution's
  structure. The child is another application after a battle; reaching the page's manager would need one path per opener
  (battle, start menu, script, reminder).
- **D2** — The warning is told by the last text the screen wrote, not by its step (10), which is in that manager. The
  trace saw the warning there exactly while it is on, on both pages.
- **D3** — One `ListSpeech` for the overworld's and the evolution's Yes/No.
- **D4** — "Nuevo" goes before the whole move only; J, K and L say its name alone, as in the battle's
  [forget-move screen](st-62-forget-a-move.md).
- **D5** — On the contest moves page J, K and L go through the name and the PP (the user, 2026-12-27). Its contest data
  come with [ST-59](../../stories/st-59-summary-contest-moves.md).

- **D6** — The move deleter's page is heard in this story (Q1; the user, 2026-12-27; criterion 11): the same page with the
  game's word to leave in the fifth place. The warning needs no rule for it: the game never writes it there.

## 9. Implementation

- The scenarios' background wrote the types capitalised ("Viento") while the expected sentences have them in lower
  case; the type is said as the cartridge gives it (as ST-57), so the table was corrected.
- `Spoken` (the data and the whole of a selection) got its own file: `SheetSentence` and `LearnMoveSentence` share it.
- The unit tests of `DrawnScreen` go through the page's session: the core is internal.

## 10. Review

On 2026-12-27, over `b6e6e66..61b3c24`. The project pass, over planning documents and project rules, added nothing.
The user decided findings 1 and 2 and left the internal ones to the developer.

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| 1 | generic-spec | judgement | `LearnMoveSpeech.cs` | A save state loaded during the HM warning, or onto it, left the warning stale or unheard | Fixed, with two unit tests |
| 2 | generic-standards | judgement | `LearnMoveSpeech.cs` | With the warning's words unreadable, A on an HM move says nothing | Left: with the cartridge unreadable the moves already say so (user) |
| 3 | generic-standards | judgement | `LearnMoveSpeech.cs`, `PokemonDataView.cs` | The comparison of two texts was written twice | Fixed: `GameString.Same` |
| 4 | generic-standards | judgement | `LearnMoveTests.cs` | The drawing function's address repeated `RunningScreen`'s | Fixed |
| 5 | generic-standards | judgement | `SheetSentence.cs` | Joins data as `MovesPageSentence` does | Left: one line, a different list |
| 6 | generic-standards | judgement | `EvolutionYesNoGame.cs`, `LearnMoveGame.cs` | Write layouts other fakes also write | Left: each fake writes its own screen's memory, as traced |
| 7 | generic-standards | judgement | `LearnMoveScreen.cs` | Takes offsets made `internal` in two readers | Left: the plan's design |
| 8 | generic-standards | judgement | `LearnMoveSentence.cs` | Takes the page enum to tell two pages | Left: it also gives the page to `Title` through the view |
| 9 | generic-standards | judgement | `LearnMoveTests.cs` | Unit tests of what the player hears | Left: states no criterion names; the plan lists them |

## 11. Retro

### Planning

- Corrections: the tech lead recommended a story of its own for the move deleter; the user wants it here.
- Repeated questions: none.
- Escaped: the story's note said the evolution's page has data type 1; it is 0. And the move deleter, which opens the
  same page, wasn't seen while refining: found reading who opens it.
- Gates: `scripts/sanchin check`.
- Friction: the trace kit needed a scratchpad copy with a per-frame `watch` once more, the fourth story. Running the
  core over dumps in a throwaway program settled in a minute whether the messages are heard.

### Delivery

- Corrections: none from the user during delivery.
- Repeated questions: none.
- Escaped: none at the check by ear: all was heard well (the user, 2026-12-27). The reviews found the warning stale
  after a loaded save state. The move deleter's page wasn't checked by ear: it stays traced by simulation only.
- Gates: `dotnet test`, `dotnet format`, `scripts/sanchin check`, the pre-push hook, the generic review and the project
  review.
- Friction: the scenarios' table wrote the types capitalised and the expected sentences didn't; found on the first
  green run. `scripts/install-tool.ps1` over the worktree's network path couldn't read its commit (git's "dubious
  ownership"), as in ST-75.

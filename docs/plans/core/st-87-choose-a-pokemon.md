# Plan — The team screen is heard when a person or the Bag asks for a Pokémon (ST-87)

[Docs](../../index.md) · [Plans](index.md)

**Story:** [ST-87 — Hear the team screen when a person or the Bag asks for a Pokémon](../../stories/st-87-choose-a-pokemon.md)

**Build after:** [ST-86](st-86-bag-from-other-screens.md), from its merge. Section 2 says what it reuses.

Memory facts: [the team screen open for something else](../../implementation/party-screen.md#open-for-something-else-st-87).

## 1. Current state

- `TeamScreen.Find` (`src/AccessiblePlatinum.Core/TeamScreen.cs:60`) gives a view only in mode 0, the start menu's, and
  knows only its states: choosing is 0 and 1, a menu 2 and 15 (line 90). The other modes choose in states 4, 8 and 21 too,
  and show the list of moves in 6.
- `TeamSpeech.Started` (`src/AccessiblePlatinum.Core/TeamSpeech.cs:63`) says the entry alone when the screen appears: what
  it asks isn't read then.
- `TeamSentence.MemberLine` (`src/AccessiblePlatinum.Core/TeamSentence.cs:52`) always says the HP, and the battle's switch
  screen shares it (`src/AccessiblePlatinum.Core/BattleSwitchSentence.cs:36`).
- `ReadMenu` (`src/AccessiblePlatinum.Core/TeamScreen.cs:105`) fits the Day Care's menu as it is. The list of moves is the
  same `Menu` in another window, but always with four rows, the empty ones with no action. `MenuWraps`
  (`src/AccessiblePlatinum.Core/TeamScreenView.cs`) tells by the count, so it would be wrong with fewer than four moves.
- The text boxes already say every message the screen writes. T doesn't reach them through the team screen in these modes.
- The word on each panel is only drawn: no text of it is left in memory. It has to be worked out with the game's own rule.
- `TeamTests.NothingWithAnotherMode` (`tests/AccessiblePlatinum.Core.Acceptance/TeamTests.cs:38`) expects silence in mode 5.

## 2. Design

### From ST-86, not built here

- `TeamScreen.FindApplication`, `TeamYesNo`, its place in `_yesNo`, and T over the team screen: the page, then the answer.
- Mode 10, and a screen that appears in `TeamMode.Other` saying nothing.

If any of them lands different from its plan, this section is adjusted before step 1.

### Which screen, and what it is doing

`TeamScreen.Find` accepts, besides 0 and 10, the modes 3, 5, 6, 7, 8, 9, 16, 18 and 19, each a named constant. The rest
stay null: contests (13), the Frontier (2, 17, 22, 23), mail, Poffins, capsules and eggs.

| `TeamMode` | States |
|---|---|
| `Choosing` | 1, 4, 8 and 21; and 0, but in modes 7, 8 and 10, which open to write something |
| `Menu` | 2 and 15 as today; 6, the list of moves, with its window at + 0x244 |
| `Moving` | 28 |
| `Other` | the rest: messages, the Yes/No (10 and 27), an item being used |

- `Question` is also read while choosing, in every mode but 0: ST-52 says no question from the start menu.
- A question that is read and is empty is `Other`: the Sacred Ash asks nothing and lets nobody be chosen (D2).
- The count of the list of moves is that of its rows with an action; the empty ones are always last (D1). With it,
  `MenuWraps` is right with no change: the game's list wraps only with four moves.

### What is said

- `TeamSpeech`: a screen that appears choosing says its question and the entry with `MessageId.Asked`; with no question,
  the entry. Everything else follows the rules there are: moving says the entry, a menu its question and option, closing
  it the entry, T what is selected.
- `TeamYesNo` accepts state 27 too: teaching, forgetting, giving up, and a trade of a Pokémon with a ball capsule. It is
  the same `Menu` at + 0x700. State 10 serves giving from the Bag (mode 9) with no change.

### The word of a panel

- `WordedPanel` (new, in the view; null on the button that leaves and in every mode but 6 and 16): of the selected Pokémon,
  its slot, species, form, gender and whether it is an egg; and the party, the item and the move of the arguments.
- `PanelWords` (new) — `Of(WordedPanel)`: the word as the ROM writes it, or null when anything can't be read (D3). It reads
  the ROM only when an entry is said, not in every frame.
  - An egg is unable, for both.
  - To teach: learned when the Pokémon knows the move (`PartyPokemonBlocks`, `PokemonBlocks.Knows`); if not, able when the
    bit of the TM is set in the species' data.
  - A stone: able when one of the species' evolutions is by using that item, whatever the gender or with the Pokémon's.
- `SpeciesData` (new) — the two tables of the cartridge: `LearnsMachine(species, form, machine)` and
  `EvolvesWith(species, item, gender)`, each null when it can't be read. The forms with a member of their own are Deoxys,
  Wormadam, Giratina, Shaymin and Rotom.
- `RomTable` gets `SpeciesDataFile` (396) and `EvolutionsFile` (392); `TeamTexts` the five words, entries 175 to 179.
- `TeamSentence.Entry` with a `WordedPanel`: name, word, level, gender, condition, held item and position; an egg, its
  word and position. A word that can't be read makes the entry `MemoryUnreadable`, as a name does (D3). `MemberLine` keeps
  its result, so the switch screen doesn't change.

`GameSpeech` only builds the new modules. The tool and the launcher don't change.

## 3. Constitution checklist

- atdd: ok — the story's scenarios; unit tests only for what no scenario tells
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "panel word" goes into the glossary
- fallos-esperados-sin-excepciones: ok — no screen, no menu or no Yes/No is null; an unreadable word ends in a message
- solid: ok — the rule of the words is a module of its own; `GameSpeech` only composes
- god-module: ok — the memory's layout stays in `TeamScreen`, the cartridge's in `SpeciesData`, the rule in `PanelWords`
  and the wording in `TeamSentence`
- magic-address: ok — modes, states, offsets, files and entries are named and cite their trace; no new fixed address
- literal-speech-text: ok — no new message: the words are the ROM's and the rest are ids there are

## 4. Risks

- It shares `TeamScreen`, `TeamSpeech`, `TeamYesNo` and `TeamGame` with ST-86, planned but not built: starting before its
  merge means solving the same conflicts twice.
- The start menu's team screen and the battle's switch screen must sound the same: their scenarios stay green unchanged.
- An item with no effect moves the cursor to the button that leaves (7) while its message shows. `Other` says nothing of it.
- Leaving with B sets the cursor to 7 and starts fading out on the same frame: nothing is said, as today.
- The Day Care, the trades, the stones and a known move were traced by rewriting the screen's arguments before it opened,
  not from a person or an item. Not traced: an egg, a stone that works, and a Pokémon with a form of its own.
- The Spanish ROM writes the words in capitals ("APTO"), as it does the names. They are said as written; the check by ear
  tells how NVDA reads them.
- [ISSUE-02](../../issues/issue-02-lists-unreadable-memory.md): unchanged; ST-86 adds the team screen's Yes/No to it.

## 5. Tests

- The 21 scenarios traced `# ST-87`. By reading, all are red today: each opens a mode that gives no view, and asserts an
  entry, an option or an answer that nothing says. The one for closing is red at its first step that hears the entry, and
  the one for coming back at the answer. Step 1 runs them to confirm it.
- `TeamGame` gets the question while choosing, a state for each mode's choosing, the Day Care's menu, the list of moves
  with its empty rows, and the item, the move and the party in its arguments. It writes the ROM's two tables so the
  scenarios' words come out of the real rule.
- `TeamTests.NothingWithAnotherMode` takes mode 13, of a contest, which stays silent.
- Unit tests:
  - the list with two moves: "1 de 2", and down on the last one says it again;
  - the Sacred Ash: no entry when it opens, and T says its message;
  - modes 7 and 8 fading in say no entry;
  - a cursor on 7 during a message says nothing;
  - a stone for one gender, on each; a form with its own member; an HM, whose bit is in the last group;
  - a word, a species' data or a party that can't be read;
  - the Yes/No in state 27 with its window emptied, and none in another state.
- By ear (criterion 10), after copying the DLLs into the player's install.

## 6. Steps

- [x] Step 1 — `TeamGame` in the new modes and the steps of the scenarios; run them and see each red for its reason.
- [x] Step 2 — `TeamScreen` with the modes and states, and `TeamSpeech` with the question: criteria 1, 2, 4 (a person's egg)
  and 9.
- [x] Step 3 — The Day Care's menu and the list of moves: criterion 5, and T over a message (6).
- [x] Step 4 — `TeamYesNo` in state 27: criteria 7 and 8.
- [x] Step 5 — `SpeciesData`, with its unit tests.
- [x] Step 6 — `PanelWords`, `WordedPanel` and `TeamSentence`: criteria 3 and 4.
- [x] Step 7 — The glossary's "panel word" and "team screen", which is no longer only the start menu's; both user guides;
  then the check by ear.

It fits the increment of 2 days with ST-86 merged: one screen that already exists, one new rule. If it doesn't, steps 5 and
6 are the ones that stand apart.

## 7. Open questions

None.

## 8. Decisions

- **D1** — The list of moves counts only the moves the Pokémon knows: "1 de 2" with two, not "1 de 4". The user's choice,
  2026-12-27: the cursor never reaches the empty rows.
- **D2** — The Sacred Ash, which asks nothing, is heard only by its messages. The user's choice, 2026-12-27.
- **D3** — The word is worked out with the game's rule from the memory and the cartridge, because the screen only keeps it
  drawn. If that can't be read the whole entry says so: without its word the player could take the Pokémon for able.
- **D4** — One story, not two: the people and the Bag share the modes, the states and the question, and only the words are
  apart.

## 9. Implementation

- ST-86 landed as its plan said: nothing of section 2 changed.
- The scenarios were seen red together, all 21 because the screen was silent; then the core was written in one go, so steps 2
  to 6 have no green suite between them.
- `CountChoosable` counts the rows with an action of every menu of the screen, not only of the list of moves: the others have
  no empty row.
- Traced with the built tool in the player's game, hidden, its speech to a file, on 2026-12-28: the move deleter; an Antidote
  with no effect; PP Up and its moves; giving an Antidote over a held item; Tóxico and Excavar on the whole team; forgetting a
  move, and giving up before and after the page to choose it. Rewriting the arguments: the Day Care, a trade, a stone and a
  known move. The two tables were read in the ROM for Eevee, Pikachu, Nidorina, Kirlia, Snorunt, Sunkern and the five species
  with forms. Still not seen: an egg, a stone that works, and mode 8.
- Criterion 10, checked by ear on 2026-12-28 with the DLLs of `d93a729`, from slot 1: all right.

## 10. Review

Generic and project passes went to two sub-agents, one for the standards and one for the spec.

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| 1 | generic-standards | judgement | `SpeciesData.cs` | The first TM repeats `ItemNumbers.FirstTm`. | fixed |
| 2 | generic-standards | judgement | `TeamSentence.cs` | `Worded` repeats `MemberLine`. | fixed: one `Line` |
| 3 | generic-standards | judgement | `TeamScreen.cs` | No test with a question that can't be read. | fixed |
| 4 | generic-standards | judgement | `TeamGame.cs` | Two comments say what the code does. | fixed |
| 5 | generic-standards | judgement | `TeamUse.cs` | `StartMenu` is unused. | fixed: used |
| 6 | standards-core | judgement | `TeamSpeech.cs` | A question that can't be read is left out and nothing says so. | justified: as the screen's menus (ISSUE-02); the entry is heard |
| 7 | standards-core | hard | `TeamScreen.cs` | `CountChoosable` takes a whole `MenuView` for two values (solid, I). | fixed |
| 8 | standards-core | hard | `TeamScreen.cs` | `ReadPanel` takes a whole `TeamMemberView` for two values (solid, I). | fixed |
| 9 | standards-core | judgement | `TeamScreen.cs` | The reader knows that the start menu's question isn't said. | justified: the plan's design (section 2) |
| 10 | standards-core | judgement | `TeamGame.cs` | The fake also writes the cartridge's tables and the party. | fixed in part: the tables are `FakeSpeciesData`; the party is the screen's argument |
| 11 | standards-core | judgement | `ChoosePokemonTests.cs` | Offsets as loose numbers in the tests that tamper. | justified: plain numbers on purpose, as in `TeamTests` |
| 12 | spec | hard | `ChoosePokemonTests.cs` | The unreadable word's test fails earlier, at the species' data. | fixed: with an egg |
| 13 | spec | judgement | user guides | Contests and the Battle Frontier aren't among what isn't heard. | fixed |
| 14 | spec | judgement | user guides | They say PP restored, not raised. | fixed |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the story didn't say how to count a list of moves with empty rows, nor what is heard with the Sacred Ash, which
  asks nothing; the user answered both here.
- Gates: `scripts/sanchin check`.
- Friction: the trace kit was copied and extended again, now to rewrite a screen's arguments before it opens, which reached
  five uses no save state had. ST-86 was planned at the same time over the same screen: reading its plan before writing this
  one settled what each builds.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: nothing to the check by ear. The reviews found no defect in behaviour; one unit test the plan listed (the
  unreadable word) passed without reaching what it names, found by the spec review.
- Gates: `dotnet test`, `dotnet format`, `scripts/sanchin check`, the dated rules, both reviews. The end-to-end suite was
  not run: the tool and the launcher don't change.
- Friction: none in the code. A throwaway copy of BizHawk and of the tool, its speech written to a file beside the trace
  kit's actions, heard every use before the player did, in several runs at once; it was built by hand from the note of
  ST-83. `scripts/install-tool.ps1` still records no commit from a worktree.

# Plan — The core says when and where a Pokémon was met (ST-67)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-67 — Hear when and where a Pokémon was met](../../stories/st-67-summary-met.md)

## 1. Current state

- The notes are a list of sentences: `PokemonDataSentence.Notes` returns nature, characteristic and favourite flavour
  (`src/AccessiblePlatinum.Core/PokemonDataSentence.cs:93`), and `Page` and `Data` say them
  (`PokemonDataSentence.cs:36`, `PokemonDataSentence.cs:52`). ST-55 left the place between the nature and the
  characteristic free (D6 of its plan).
- `PartyPokemonBlocks.Decrypt` returns only blocks B and D (`PartyPokemonBlocks.cs:66`) and `PokemonBlocks` names of
  them the IVs, the fateful flag and the egg place (`PokemonBlocks.cs:20-50`). The dates, the met place, the level
  it was met at, the game it came from and the trainer who got it are in the same decrypted bytes and nothing reads
  them.
- **Nothing in the project formats a game text with values in it.** `GameText.Speech` leaves every format code out
  (`GameText.cs:7`; `CharCodes.cs:27`, a code is `0xFFFE`, its number and a length). The sentences of ST-55 were whole
  texts; the one of this story is a template: bank 455's entries 49 to 64 hold the date, the place and the level as
  format codes (`{STRVAR_1 74, 1, 0}` the month's name, `{STRVAR_1 51, 2, 0}` a number, `{STRVAR_1 4, 4, 0}` the
  place's name), with line breaks and colour codes (`unk_02092494.c`, `InitializePokemonMetInfoString`).
- Which of the 16 sentences the game writes is decided from the fateful flag, the egg place, the met place and
  whether the trainer who got it is the player (`DeterminePokemonStatus`, `unk_02092494.c`): statuses 0 to 14 are
  entries 49 to 63 in order and status 15 is entry 64, with the place of the game it came from
  (`InitializeAlternateMetInfoString`). Statuses 16 to 20 are an egg's notes ([ST-66](../../stories/st-66-summary-egg.md)).
- The names come from three banks of the texts file, not from bank 455: the month's name from `TEXT_BANK_MONTH_NAMES`
  and the place's from `TEXT_BANK_LOCATION_NAMES`, `TEXT_BANK_SPECIAL_MET_LOCATION_NAMES` or
  `TEXT_BANK_MYSTERY_GIFT_EVENT_NAMES`, by the range the place's number falls in: below 2000, 2000 to 2999, 3000 on
  (`StringTemplate_SetMetLocationName`, `string_template.c`; `sub_02017038`, `unk_02017038.c`).
- Whether the Pokémon is the player's own is a comparison the screen makes between the Pokémon's trainer and the
  player: trainer ID, gender and name (`DoesMonOTMatchPlayer`, `window.c:892`). The Core reads the Pokémon's trainer
  name and ID from the screen (`PokemonDataScreen.cs`) but nothing of the player's.

Facts of the game and where they were looked up: [data screen](../../implementation/pokemon-data-screen.md); step 1
adds to that note.

## 2. Design

### Which sentence, and when

The sentence is written for every Pokémon of the notes page that isn't an egg (an egg's notes stay the title alone
until ST-66, as D1 of the ST-55 plan says), whichever of the 16 origins it has. They are one table of the game and one
rule, so doing the caught ones and not the rest would cost the same and leave a hole; the story names them all in
criteria 1 to 3 (user's wording of the origins; the check by ear covers the ones the player has).

`MetOrigin` (new, static, pure): `Of(isPlayersOwn, fateful, eggPlace, metPlace)` → the number 0 to 15 of the game's
status, the same chain of conditions as `DeterminePokemonStatus` without its egg branch. The special places it
compares (`SpecialMetLoc_GetId(0, 55)`, `(1, 0)`, `(1, 1)`, `(1, 2)`, `(1, 9)` to `(1, 11)`, `(2, 1)`) are named
constants with the game's source beside them. It is a function of numbers, tested apart.

### What the blocks give

`PartyPokemonBlocks.Decrypt` keeps also blocks A and C. `PokemonBlocks` gets, each named as the game names it:

- Block A: the trainer's ID.
- Block C: the game it came from (`originGame`).
- Block D: the trainer's gender, the date of its egg, the date it was met, the met level and, in D, the places
  of both; and block B's alternative places, which the game takes over from D when D holds the fateful-encounter
  marker (`MON_DATA_EGG_LOCATION` and `MON_DATA_MET_LOCATION`, `pokemon.c:1159-1175`). `EggPlace` (ST-55) becomes the
  one rule of that, and a `MetPlace` is its twin.
- `IsPlayers(...)`: the Pokémon's trainer ID and gender against the player's, and its name against the player's:
  the three of `DoesMonOTMatchPlayer`. The player's ID and gender are in the screen's arguments
  (`PokemonSummary`: `OTID`, `OTGender`) and the player's name is a string the screen points to; the contract
  between this reader and the screen reader, written here once: `PokemonDataScreen` reads them from where step 1
  finds them and gives the view a `Player` (ID, gender, name) next to the blocks.

### The words

`MetWords` (new, internal, over `IRom` and `RomWords` as `PokemonDataWords`): `Month(n)` of bank `MonthNamesBank`
(1 to 12; anything else the first, as the game does), `Place(number)` by the three ranges, and the template of an
origin, which is entry `49 + status` of bank 455 and, for the status 15, entry 64 with the place of the game it came
from (`SpecialMetLoc_GetId(1, n)` by game, `InitializeAlternateMetInfoString`). The banks and entry numbers live in
`PokemonDataTexts` / a new `MetTexts`, per ROM version, and are cited from the note: the numbers of the banks are
`TEXT_BANK_MONTH_NAMES`, `TEXT_BANK_LOCATION_NAMES`, `TEXT_BANK_SPECIAL_MET_LOCATION_NAMES` and
`TEXT_BANK_MYSTERY_GIFT_EVENT_NAMES` minus one (as bank 455 is `TEXT_BANK_POKEMON_SUMMARY_SCREEN`'s line 456 of
`generated/text_banks.txt`), looked up in step 1.

### The template

`GameTemplate` (new, static, pure): `Format(ushort[] characters, values)` → the text of a game message with values.
It reads the characters as `CharCodes` does, and:

- replaces a value's format code with the text of the value at the index the code names (an unknown index or code is
  left out, never spoken, as `GameText` does);
- drops the colour codes;
- turns the game's line break into a space or, as the user asked (D1), a comma: **a break after a line that ends in
  a value (the date, the place) is ", "; any other break a space**. A line that ends in a full stop keeps it, and a
  comma is never added after one.

The values of a Pokémon are text already made: the month's name, the place's name and the numbers as the game
writes them (the day and the level without padding, the year as two digits with zeros after "20": the codes'
own parameters, read in step 1).

### What is said

`PokemonDataSentence.Notes` puts the sentence of when and where between the nature and the characteristic, and
`Page` and `Data` keep joining the notes as they do. It is one element of the list, so J, K and L say it whole.
When the words or the blocks can't be read: `MemoryUnreadable`, as the page does (D5 of the ST-55 plan). A date or a
place the game would have as zero (the Pokémon of an event with no date) is said as the game writes it:
`Month(0)` is January, the place 0 is the game's "mystery zone" name; no sentence of our own.

Contract with the tool and the launcher: none. Everything passes through `IMemory` and the ROM.

## 3. Constitution checklist

- atdd: ok — the story's four scenarios, red before the code
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`; the classification, the template and the blocks are
  functions of bytes
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "trainer's notes", "met", "hatched", "egg", "place", "level" are the game's words in
  names and scenarios
- fallos-esperados-sin-excepciones: ok — a read that fails, a checksum that doesn't add up or a bank without the entry
  is null and ends in `MemoryUnreadable`
- solid: ok — one reader of the blocks, one pure rule (`MetOrigin`), one template formatter, one words class; the
  sentence class gains one element of its list
- god-module: ok — the classification, the template and the words are apart; `PokemonDataSentence` stays the only
  one that knows what a page says
- magic-address: ok — offsets and special places named and cited from the note; banks and entries in the ROM table
- literal-speech-text: ok — the sentence, month and place are the game's text; the only text of ours is the comma,
  a character of the template's join, not a word

## 4. Risks

- **The first template of the project.** A wrong reading of a format code (its parameters, the padding of the year)
  gives a sentence that sounds right with a wrong date. Mitigation: step 1 reads the real bytes of the entries and
  of a real Pokémon of the save state and writes them in the note; the fake ROM's templates are written from that
  note and not from the code; and the check by ear (D2).
- **The game takes the place from block B in some Pokémon** (the marker in D): if it is missed, the place is the
  marker's name. The rule is the same one `EggPlace` already carries and is tested with both.
- **The player's own is three comparisons.** A Pokémon of the player's whose name was changed, or whose trainer is
  another with the same name, is the game's own result: we follow its comparison, not our idea of it.
- **Wrong months and places in a ROM version we don't have.** The banks are the Spanish ROM's, as the rest of the
  ROM table: other versions fail with `MemoryUnreadable` until their numbers are added.
- **Size.** The unknowns are the codes' bytes and the player's fields; both are step 1, before anything is built.

## 5. Tests

`tests/features/summary.feature`, the four ST-67 scenarios (already there, `@pending`, red because the sentence is not
heard), with:

- `PokemonDataGame`: the Pokémon's blocks with the dates, places, level, origin game and trainer; the player's
  fields in the screen's arguments; the month, place and the 16 templates in the fake ROM, written from the note.
- New steps for the scenarios' wording: "was caught on route 201 at level 5 on May 3rd 2009", "hatched in … from an
  egg got on …", "was traded and met on …" (another trainer's own: the game's "apparently met").
- Scenario 3 says "traded": in the game's data it is a Pokémon whose trainer is not the player; the step sets
  that, nothing more.

NUnit:

- `MetOriginTests` (through what the player hears, as the tests project can't see the Core's internals): the 16
  statuses from their conditions; both marker orders for the places.
- `GameTemplateTests`: values, colour codes, the comma after a date or a place and a space after any other break, a
  full stop kept, an unknown code left out.
- `PokemonDataNotesTests`: the real Pokémon of the trace with its date and place; a place from each of the three
  banks; a Pokémon of an event with no date; an egg's notes still the title alone; a bank without the entry is
  `MemoryUnreadable`.

By ear, criterion 5: the player's Spanish Platinum, slot 1: the sentence of a caught Pokémon and one that hatched,
against the game's screen; the other origins the player has.

## 6. Steps

- [x] 1 — Trace on the hidden BizHawk: the bytes of bank 455's entries 49 to 64 and of the month and place banks,
  the player's fields in the arguments, and the dates and places of a Pokémon of the save state in slot 1 and of
  one that hatched if the save has it; write them in the data screen note and keep the Pokémon's bytes as the test
  vector. Scenarios run with `ACCESSIBLE_PLATINUM_RUN_PENDING=1`, red because the notes say no such sentence.
- [x] 2 — Blocks A and C and the new fields of `PokemonBlocks`; `IsPlayers` and the view's `Player`; tests with the
  real vector.
- [x] 3 — `MetOrigin` and its tests.
- [x] 4 — `GameTemplate` and its tests.
- [x] 5 — The ROM table entries, `MetWords`, the sentence in `Notes`; `PokemonDataGame`, the steps and the scenarios
  green; the NUnit cases of §5.
- [x] 6 — The stack docs' checks and the user guide (what is heard on the notes page); on Windows, build the
  launcher and the end-to-end suite, copy the new files to the user's install, and check by ear.

They fit the 2 days: ST-55 carried the project's first decryption in the same time, and what is new here — the
codes of a template — is small and read in step 1 before it carries anything.

## 7. Open questions

## 8. Decisions

- **D1** — The game's line breaks are said as a comma after a line that ends in a date or a place, and as a space
  anywhere else (asked of the user, 2026-12-18: "con comas").
- **D2** — The 16 origins are done together (statuses 0 to 15), because they are one table and one rule of the game;
  the check by ear covers the ones the player has (criterion 5).
- **D3** — An egg's notes stay the title alone until ST-66 (D1 of the ST-55 plan); the statuses 16 to 20 are not read.
- **D4** — The comparison with the player is the game's own, three fields, and its player's fields come from the
  screen's arguments (step 1 finds them); a failed read is `MemoryUnreadable`, never a guessed "caught by you".
- **D5** — The sentence is formatted from the game's own message with the game's own month and place, never rebuilt
  from words of ours. *Why:* the game's text differs by language and by origin; criterion 1 says "as the game writes
  it".
- **D6** — The place's rule (block B's place when D holds the fateful marker) is one, in `PokemonBlocks`, shared with
  the egg place of ST-55 (`HasFavouriteFlavour`).

## 9. Implementation

Followed the plan; the deviations:

- **Step 1 was a read of the RAM copy of 2026-12-15, not a new BizHawk run.** The 4 MiB of Main RAM of slot 1 on the
  notes page were already on disk from ST-55, and the Pokémon's blocks, the arguments and the player's fields are all
  in them; the texts came from the cartridge through `RomText` (a throwaway console, not committed). The save has no
  Pokémon that hatched or was traded, so those origins are covered by the fake's data, from the decompilation's
  layout. What was found is in the [data screen note](../../implementation/pokemon-data-screen.md).
- **The player's name is not a `String`** (the plan's contract left it open): the arguments point to raw characters
  ended by `0xFFFF`, so `PokemonDataScreen` reads them as such, 8 at most, and `PlayerTrainer` holds them.
- **`MetTexts`** (bank and entry numbers of the months, places and the sixteen sentences) is a new class of the ROM
  table, held by `PokemonDataTexts.Met`, instead of more arguments of its constructor.
- **`MetWords` makes the whole sentence** (origin, values, template) and `PokemonDataSentence.Notes` only places it:
  the plan said the same in other words.
- **Scenario of AC 4 changed.** It pressed L from the start of the page and expected the nature, but the data beside
  the page (name, ball, item) come first in the list, so L says "Turtwig". It now goes through the sentences with J
  from the end, as the ST-55 scenario does, and still says the sentence stands between the nature and the
  characteristic. The user was told at the close.
- **The fake's sentences are the fake's own**, in the shape of the game's (codes of values, colour and line break),
  because the game's text can't enter the repository; some of them break the line after a value, to test the comma.
- **`ARealPokemon…` tests** use the same real Pokémon of ST-55 and add its place, date and level.
- **After the review:**
  - "place" became **met location** in the code and the glossary ([met location](../../glossary/met-location.md)),
    since the glossary's "place" is something on a map; `MetLocations` holds every number of the game's kinds of
    location and `PlayerTrainer.Owns` the comparison with the player.
  - The tests of §5 are in one class, `PokemonDataMetTests`, not three; `GameText.IsSpace` and `TryLetter` were opened
    to the template, and `PlayerTrainer.SameAs` was added so the view can tell two readings apart.
  - **A location the bank has no name for is said as the game does** ("Lugar lejano", the entry of the events'
    bank), not as unreadable; this is `StringTemplate_SetMetLocationName`'s own rule, so D4 does not apply to it.
  - **If the sentence can't be read, only it says so** (the user, 2026-12-19: the rest of the notes are still
    heard); the whole page is unreadable only when the blocks can't be read, as before.
  - The scenario of AC 4 also presses L and K over the sentence.
- **By ear (criterion 5), 2026-12-19:** the user heard the sentence of a Pokémon they caught on their Spanish
  Platinum: "Funciona". The hatched and other origins were not in their save.

## 10. Review

Decompilation check (`DeterminePokemonStatus`, `StringTemplate_SetMetLocationName`, month clamp, game places): no
differences found. Findings, before any fix:

| # | Source | Kind | Where | Finding | Proposed action |
|---|---|---|---|---|---|
| 1 | generic-standards | judgement | `MetWords.Sentence`, `PokemonDataSentence.Notes` | One unreadable part of the new sentence makes the whole notes page unreadable, nature and characteristic included | Ask the player; or fix |
| 2 | spec | judgement | `MetWords.Place` | An unknown place says the game's "far away place" instead of failing, which plan §5 and D4 did not say | Record in §9 (it is the game's own rule) |
| 3 | spec | judgement | `summary.feature` AC 4 | The rewritten scenario presses only J; K and L over the sentence aren't tested | Add a K step |
| 4 | spec | judgement | story criterion 3 | Only "traded" has a scenario; event origins have NUnit cases only, as the scenario delta says | Accept |
| 5 | standards-core | hard | `PokemonBlocks.cs`, `PokemonDataScreen.cs` offsets | magic-address: offsets are named but have no source beside them | Cite the structure and note page beside each |
| 6 | standards-core | judgement | `MetOrigin.cs` | Origin numbers 0 to 15 are bare literals | Name them |
| 7 | standards-core | judgement | `MetWords.GamePlace` | Game and place numbers unnamed | Name them |
| 8 | standards-core | judgement | `MetOrigin.cs` comments | Two comments say what, not why | Name the constants, drop them |
| 9 | standards-core | judgement | glossary | "place" means a map exit in the glossary; here it is where a Pokémon was met; new terms are not in it | Add the terms |
| 10 | generic-standards | judgement | `PokemonBlocks.IsPlayers`, `PlayerTrainer.SameAs`, `PokemonBlocks` | The comparison lives in the blocks; the blocks do three jobs | Move the comparison to `PlayerTrainer` |
| 11 | generic-standards | judgement | `PokemonBlocks.NameTerminator`, `ReadPlayer` | Two copies of the name loop and of the terminator | Share one |
| 12 | generic-standards | judgement | `MetOrigin`, `MetWords`, `PokemonBlocks` | Place numbers 2000, 3000, 3001, 3002 are split over three files | One named type |
| 13 | generic-standards | judgement | `MetWords.YearDigits` | Named as digits, used as a modulus | Rename |
| 14 | generic-standards | judgement | tests | No case for the unknown-place fallback; K and L untested | Add cases |
| 15 | spec | judgement | plan §9 | Unrecorded: `GameText.IsSpace`/`TryLetter`, `PlayerTrainer.SameAs`, tests in one class, the fallback of 2; §6 step 6 still open | Record |

Outcome: 1 changed as the user chose (2026-12-19: only the sentence says it can't be read); 2, 15 recorded in §9;
3 and 14 fixed (K and L added; the unknown-location case was already a test case); 4 accepted (event origins are
NUnit cases, as the scenario delta says); 5, 6, 7, 8, 9, 10, 11, 12, 13 fixed, the user having asked for the internal
ones to be decided without asking one by one.

## 11. Retro

### Planning

- Corrections: none from the user. The story said "caught" and "hatched" as if two origins; the game has sixteen
  sentences for fifteen origins of a Pokémon that is not an egg, written from a template with values in it, and
  the project had no way to fill one.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: the validator and `git` run from WSL, not from the Windows side of the shared path.

### Delivery

- Corrections: one from the user's rule on failure (the rest of the notes must still be heard if the new sentence can't
  be read); the plan had left it as "unreadable", like the page.
- Repeated questions: none.
- Escaped: the scenario of AC 4 asked L from the start and expected the nature, which the list never says first; it
  was found when the scenarios first ran, not by the review.
- Reviews: the generic and project review of the core found 13 internal findings (names, a glossary clash, where
  code lives, citations) and no difference with the decompilation; the spec review found no hard finding.
- Gates: `scripts/check --no-pending`, `scripts/windows-checks.ps1` (21 end-to-end tests).
- Friction: `scripts/check` runs the other stories' `@pending` scenarios by default, and its Berry failures looked like
  mine; `--no-pending` is the gate. The Windows side of git can't read the worktree ("dubious ownership"): git runs
  through WSL.

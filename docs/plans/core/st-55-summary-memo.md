# Plan — The core says the trainer's notes of a Pokémon's data (ST-55)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-55 — Hear the nature, characteristic and favourite flavour of a Pokémon](../../stories/st-55-summary-memo.md)

## 1. Current state

- The notes page is a page with no data: `PokemonDataSentence.Page` gives its title alone
  (`src/AccessiblePlatinum.Core/PokemonDataSentence.cs:36`) and `Data` gives an empty list
  (`src/AccessiblePlatinum.Core/PokemonDataSentence.cs:49`), so J, K and L say nothing
  (`src/AccessiblePlatinum.Core/PokemonDataSpeech.cs:73`). ST-54 left the seam: "ST-55 to ST-60 add a page each".
- `PokemonDataScreen.Find` reads 0x54 bytes of the screen from 0x250 (`PokemonDataScreen.cs:30`), which already
  hold what the sentences of nature and flavour need and nothing reads: the nature at 0x283 and the favourite
  flavour at 0x29B, both inside that window (offsets 0x33 and 0x4B of the fields).
- **Nothing in the project reads a Pokémon's encrypted data.** The characteristic is computed by the game from
  the six IVs and the personality, and the IVs live in the Pokémon's data blocks, encrypted
  (`PokemonDataBlockB`, `ref/pokeplatinum/include/struct_defs/pokemon.h`). The screen doesn't keep them.
- The page's sentences are the game's own text in bank 455 of the ROM (`PokemonDataTexts`,
  `PokemonDataTexts.cs:6`): nature `24 + nature`, flavour `0x41` to `0x45` and `0x46` for none, characteristic
  `0x47 + 5 × stat + IV mod 5` (`unk_02092494.c`, `InitializeNatureRelatedString`, `InitializeFlavorAffinityString`
  and `InitializeIVsString`). No game text goes into the repository.
- Whole page: `DataPage` joins title, beside and page data with ", " between data
  (`PokemonDataSentence.cs:30`); the notes are full sentences ("Naturaleza alegre."), which end in their own stop.

Facts of the game and where they were looked up: [data screen](../../implementation/pokemon-data-screen.md); the
rest of this plan adds to that note in step 1.

## 2. Design

### Which sentences, and when

The page of notes is the screen of `unk_02092494.c`'s case for a Pokémon that isn't an egg:

- **Nature**: always.
- **Characteristic**: always.
- **Favourite flavour**: unless the Pokémon is fateful and has an egg place (the game's statuses 9 to 14, a Pokémon
  of a special egg): the game shows no flavour for it (user, 2026-12-15).
- An egg shows other sentences: [ST-66](../../stories/st-66-summary-egg.md). Until then an egg's notes are
  heard as their title alone, like any page without data (user, 2026-12-15); the egg bit is the screen's own
  (0x2A0, bit 28).
- When and where it was met go between the nature and the characteristic in the game:
  [ST-67](../../stories/st-67-summary-met.md). The list of sentences leaves that place free.

### What the screen already holds

`PokemonDataFields` gets `Nature` and `FavouriteFlavour` (the screen's `preferredFlavor`, 0 to 4, 5 for none) and
`IsEgg`, from the bytes `PokemonDataScreen` already reads. A nature of 25 or more says no nature, as the game's
`InitializeNatureRelatedString` does.

### What it doesn't: the Pokémon's blocks

`PartyPokemonBlocks` (new, static, `Read(IMemory, uint partyPointer, int slot)`) reads a team Pokémon's 8 + 128
bytes and returns its decrypted blocks, or null:

- Where the Pokémon is: the screen's arguments point (first field, +0x00) to the `Party`; the Pokémon of slot `n`
  is at `party + 8 + n × 0xEC` (`party.h`; `PokemonSummaryScreen_MonData`, `SUMMARY_DATA_PARTY_MON`). The data
  type 1 the screen already requires is that kind. It is the contract between this reader and the screen reader:
  written here, once.
- How: the game's encryption, as in `pokemon.c` (`Pokemon_DecryptData`, `BoxPokemon_GetDataBlock`): the blocks
  are shuffled by `(personality >> 13 & 31) mod 24` and each 16-bit word is xored with the next number of the
  game's generator seeded with the checksum (`DecodeData`, `math_util.c`).
- Checked: the sum of the 64 decrypted words must equal the checksum the Pokémon holds; if not (a Pokémon written
  at that moment, or a wrong pointer) the read is null and the page is `MemoryUnreadable`. The game checks the
  same (`checksumFailed`).
- The blocks are named as the game names them (A to D). ST-55 uses B (IVs, fateful encounter) and D (egg place);
  ST-67 will use D's dates and places and B's, from the same reader.
- Only the notes page reads them: no other page pays for it, and the view of another page says nothing of them.

`Characteristic` (new, static, pure): `Of(personality, ivs)` → (stat, remainder); the game's rule: starting from
the stat `personality mod 6` and going on in the order HP, Attack, Defense, Speed, Special Attack, Special
Defense, the first highest IV wins (`unk_02092494.c`, `InitializeIVsString`). It is a function of numbers, tested
apart.

### The words

`PokemonDataTexts` (ROM table): `NatureFirstEntry` 24, `FlavourFirstEntry` 0x41 and `NoFlavourEntry` 0x46,
`CharacteristicFirstEntry` 0x47. `PokemonDataWords` gets `Nature(n)`, `Flavour(f)` and
`Characteristic(stat, remainder)`, each a message of bank 455 or null.

### What is said

`PokemonDataSentence` gets the notes as the page's own list: `Notes(view)` = nature, characteristic, flavour (the
last only when it exists). `Page` and `Data` use it for `TrainerNotes`, with the same beside list as the
information page. Words that can't be read, or a null blocks read: `MemoryUnreadable`, as the information page.

The sentences of this page carry their own full stop, so they are not joined with a comma: `MessageId.StoppedSentences`
(new, "{0} {1}") joins them. Whole page: title, beside, then the sentences.

`PokemonDataSpeech` doesn't change: it asks `PokemonDataSentence` for the page and for its data. `PokemonDataView`
gets the blocks of the Pokémon (null for any page but the notes).

`SameReading` includes what was read of the blocks (D1 of the ST-54 plan keeps its meaning).

Contract with the tool and the launcher: none. Everything passes through `IMemory` and the ROM.

## 3. Constitution checklist

- atdd: ok — the story's two scenarios, red before the code
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`; the decryption and the characteristic are functions of bytes
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "trainer's notes", "nature", "characteristic", "flavour" are the game's words, in
  names and scenarios
- fallos-esperados-sin-excepciones: ok — a read that fails or a checksum that doesn't add up is null and ends in
  `MemoryUnreadable`
- solid: ok — one reader of the blocks, one pure rule, one sentence class that gains a page's list
- god-module: ok — the blocks' reader, the characteristic and the words are apart; `PokemonDataSentence` stays
  the only one that knows what a page says
- magic-address: ok — offsets named and cited from the note; entries in the ROM table
- literal-speech-text: ok — message id for the join; the nature, flavour and characteristic are the game's text

## 4. Risks

- **First decryption of the project.** A wrong shuffle or key gives garbage IVs and a wrong characteristic with a
  sentence that sounds right. Mitigation: the checksum (a wrong decryption doesn't add up), a real Pokémon of the
  save as a test vector, and the check by ear against the game's screen (D2).
- **The fake's encryption repeats the algorithm.** A test that encrypts and decrypts with the same code proves
  nothing; the real vector of step 1 is the independent check.
- **The party pointer's layout** (`Party` at +0x00 of the arguments, +8, stride 0xEC) comes from the decompilation
  and is traced in step 1 before anything is built on it.
- **Unknown values** (a nature past 24) say nothing for that sentence, like the game; a flavour of 5 says the game's
  own "none" sentence.
- **Pokémon written mid-change** (D1 of ST-54): covered by the checksum and by the two equal frames.

## 5. Tests

`tests/features/summary.feature`, the two ST-55 scenarios, with:

- `PokemonDataGame` — the party's Pokémon as the game keeps them: the data blocks encrypted, with personality, IVs,
  fateful flag and egg place; the nature and the flavour in the screen's fields.
- New steps: "the player presses right and the data show the trainer's notes" (the scenario's wording) and
  "the data show the trainer's notes of the first Pokémon".
- The fake ROM gets the nature, flavour and characteristic entries of bank 455.

NUnit:

- `PartyPokemonBlocksTests`: a real Pokémon (step 1) decrypts to a valid checksum and the species the screen
  shows; a changed byte fails the checksum; every one of the 24 orders finds block B.
- `CharacteristicTests`: the rotation by personality, ties, and the 30 sentences by stat and remainder.
- `PokemonDataTests`: a Pokémon of a special egg has no flavour sentence; an egg's notes say the title alone and
  J, K and L nothing; a nature past 24 and a bad checksum say what can be said and `MemoryUnreadable`.
- `MessagesTests`: `StoppedSentences` in English.

By ear, criterion 3: the save state in slot 1 and the notes of the first Pokémon, against the game's screen.

## 6. Steps

- [x] 1 — Trace on the hidden BizHawk: the party pointer and the Pokémon's bytes, the nature and flavour fields of
  the screen; add them to the data screen note, and keep the Pokémon's bytes as the test vector. Scenarios run with
  `ACCESSIBLE_PLATINUM_RUN_PENDING=1`, red because the notes are silent.
- [x] 2 — `PartyPokemonBlocks` and its tests (the real vector, the checksum, the 24 orders).
- [x] 3 — `Characteristic` and its tests.
- [x] 4 — The ROM table, `PokemonDataWords`, the fields of the screen (`Nature`, `FavouriteFlavour`, `IsEgg`) and
  the blocks in the view, only on the notes page.
- [x] 5 — `MessageId.StoppedSentences`, `PokemonDataSentence.Notes` and the notes in `Page` and `Data`; `PokemonDataGame`
  and the steps; scenarios green; the NUnit cases of §5.
- [ ] 6 — A "trainer's notes" section in the stack docs' checks; on Windows, build the launcher and the
  end-to-end suite, copy the new files to the user's install, and check by ear.

They fit the 2 days: the one unknown piece is the decryption, and step 1 and the checksum reduce it before it
carries anything.

## 7. Open questions

## 8. Decisions

- **D1** — An egg's notes are heard as their title alone until ST-66 (asked of the user, 2026-12-15).
- **D2** — A Pokémon of a special egg has no flavour sentence, as in the game (asked of the user, 2026-12-15).
- **D3** — The nature and the flavour come from the screen's own fields; only the characteristic and the egg place
  need the Pokémon's blocks. *Why:* the screen already computed them; reading them again from the blocks would
  repeat the game's rule for nothing.
- **D4** — The sentences are joined with a space, not a comma (`MessageId.StoppedSentences`), because each carries its
  own full stop.
- **D5** — The blocks are read only on the notes page and checked against their checksum; a failed one is
  `MemoryUnreadable`, never a guessed sentence.
- **D6** — ST-67 adds its sentence between the nature and the characteristic in `Notes`, from the same
  `PartyPokemonBlocks`; this plan does not read its dates or places.

## 9. Implementation

Deviations from the plan, none of them changing the design:

- **The join is `MessageId.StoppedSentences`, not `Sentences`.** `Sentences` already exists (it adds a full stop
  between two whole sentences: `"{0}. {1}"`); the notes' sentences carry their own stop, so the new one is `"{0} {1}"`.
- **Egg place from block D, offset 0x16.** The plan said "block D" without the offset; the game's
  `MON_DATA_EGG_LOCATION` is `EggLocation_DP` in block D, and block B's 0x1C only when D holds the fateful
  place. Only "an egg place that isn't 0" matters here, which D's alone answers.
- **A nature of 25 or more leaves its sentence out** and the page goes on with the rest (the plan's §2 and §4
  said so, §5 said "unreadable"); a nature below 25 whose words can't be read is unreadable.
- **No NUnit test of `Characteristic` or `PartyPokemonBlocks` apart from the tool.** The tests project can't see
  the Core's internals (no `InternalsVisibleTo` in the project and none in the decisions), so `PokemonDataNotesTests`
  tests them through what the player hears: the 30 characteristics, the tie rules, the 24 orders of the blocks and
  the real Pokémon of step 1 (136 bytes of slot 1) with its changed-byte cases.
- `PokemonBlocks` holds only blocks B and D: the two the notes read; ST-67 adds what it needs of D and C.
- **The fake game** (`PokemonDataGame`) writes a party with each team Pokémon encrypted by the tests'
  `EncryptedPokemon`, written from the note and not from the Core's code; every nature and characteristic has a
  sentence in its ROM, the scenarios hear "alegre" and "Le gusta correr.".


## 10. Review

Reviews of the commit on the branch, from the merge-base with `main`. Outcome column: filled in as each is decided.

| # | Source | Kind | Where | Finding | Proposed action | Outcome |
|---|---|---|---|---|---|---|
| 1 | generic-standards | judgement | `EncryptedPokemon.cs:6-8` | The comment names `PartyPokemonBlocksTests`, which doesn't exist: the real-Pokémon check is in `PokemonDataNotesTests` | fix | fixed |
| 2 | generic-standards, spec | judgement | `PokemonDataSteps.cs` | "the data show the trainer's notes" repeats the ST-54 step "…the page of the trainer's notes" with the same body | fix: one method, two phrasings | fixed: one method, two phrasings |
| 3 | generic-standards | judgement | `PokemonDataScreen.cs` `ReadBlocks` | The slot isn't compared with the count of Pokémon before reading; only the checksum catches a wrong one | fix | no change: `Find` already compares the shown Pokémon with the count and a read past the memory fails to null |
| 4 | generic-standards | judgement | `PokemonDataSentence.cs` `Notes`/`Data` | Unreadable words of the nature, characteristic or flavour, and the notes' `Data` of an egg, aren't tested | open issue | left as a note: no defect to reproduce; to test when a page next needs the same words |
| 5 | standards-core | hard | `RomVersions.cs:~52` | The four new entry numbers (24, 0x41, 0x46, 0x47) carry no source beside them (magic-address) | fix: cite the note beside them | fixed: cited beside them |
| 6 | standards-core | hard | `PokemonDataTests.cs` `ANatureThatDoesNotExistHasNoSentence` | A bare `0x283` in a test that the fake already knows | fix: a setter on the fake's datum | fixed: `Datum.ShownNature` |
| 7 | standards-core | judgement | `PokemonDataSentence.cs` `Notes` | The rule "a Pokémon of a special egg has no favourite flavour" and the call to `Characteristic` sit in the page's wording class | fix: `PokemonBlocks.HasFavouriteFlavour` | fixed: `PokemonBlocks.HasFavouriteFlavour` |
| 8 | standards-core | judgement | `PokemonDataWords.cs`, `Characteristic.cs` | `CharacteristicsPerStat` and `RemainderBase` are one fact in two constants; `NatureCount` and `FlavourCount` repeat the field comments | fix: share the constant | fixed: `Characteristic.SentencesPerStat`; the counts of natures and flavours stay as the game's own numbers in `PokemonDataWords` |
| 9 | standards-core | judgement | `PartyPokemonBlocks.cs` | Two reasons to change: the party's layout (`Read`) and the storage format (`Decrypt`) | justify: they're two methods, and the layout is three constants | justified: `Decrypt` is its own method; the layout is three named constants and one read |
| 10 | standards-core | judgement | `PartyPokemonBlocks.cs`, `PokemonBlocks.cs`, `PokemonDataScreen.cs` | Offsets and strides named in code, not in the ROM version's table | justify: the same in every Platinum, cited from the note | justified: the same in every Platinum version, and each is cited from the implementation note |
| 11 | standards-core | judgement | `PokemonDataTexts.cs` | A 16th positional int in the constructor (long parameter list) | open issue | left as a note for the architect: sixteen ints, easy to transpose |
| 12 | standards-core | judgement | `PokemonDataView.cs` | The view carries the blocks, null off the notes page | justify: ST-67 and later pages read them the same way | justified: the pages after this one read the same blocks (ST-67) |
| 13 | standards-core | judgement | `PokemonDataSentence.cs` `Notes` | Takes the whole view and reads two parts | justify: as `Information` | justified: the same shape as `Information` |
| 14 | standards-core | judgement | `PokemonDataSentence.cs` `Page`/`Data` | Each branches on the page and repeats the egg check; a new page edits both | open issue | left as a note for the architect: a new page edits both |
| 15 | standards-core | judgement | `PokemonDataGame.cs`, `EncryptedPokemon.cs` | The fake repeats the Core's numbers and the order table | justify: deliberate, the real vector is the independent check | justified: deliberate, so a slip in the Core shows as a failure; the real vector is the independent check of the encryption |
| 16 | spec | judgement | `summary.feature:71-85` | AC 1/2 name the title and the beside data and K, L and T; the scenarios check the three sentences and J | justify: ST-54's scenarios hold the rest; the cursor is ST-54's | justified: the ST-54 scenarios hold the title, the beside data and the cursor; this story adds only what the notes say |
| 17 | spec | hard | plan §2, §3, §5, D4 | They still name `MessageId.Sentences` | fix: `StoppedSentences` | fixed |
| 18 | spec | judgement | plan §4 vs `PokemonDataWords.Flavour` | §4 says an unknown flavour says nothing; the code says the game's "none" sentence | justify (the game's own text for 5) and fix §4 | fixed: §4 now says the game's own "none" sentence |
| 19 | spec | judgement | `PokemonDataScreen.ReadBlocks` | A guard on the party pointer the plan doesn't state | justify in plan | justified: a pointer outside the memory is a read that fails, as D5 says |
| 20 | spec | judgement | `docs/stack/by-ear.md` | Doesn't say a special-egg Pokémon has no flavour; the slot is assumed | fix: add the line; slot 1 holds the notes page (user, 2026-12-15) | fixed: the line was added; slot 1 holds the notes page (user, 2026-12-15) |

## 11. Retro

### Planning

- Corrections: the story assumed the three sentences were on the screen's own data; the characteristic is
  computed from encrypted IVs, so the plan carries the project's first decryption. Two player-facing edges were
  asked: an egg and a Pokémon of a special egg.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: the validator and `git` run from WSL, not from the Windows side of the shared path.

### Delivery

- Corrections: none from the user. The plan asked for NUnit tests of `Characteristic` and `PartyPokemonBlocks`
  apart, but the tests project can't see the Core's internals; they went through what the player hears. The plan
  also named a message id (`Sentences`) that already existed with another meaning.
- Repeated questions: none.
- Escaped: none.
- Gates: `dotnet test`, `dotnet format`, `scripts/sanchin check`, `scripts/windows-checks.ps1` (21/21), by ear
  (user, 2026-12-15).
- Friction: the Core targets netstandard2.0, so no `Span`; `Characteristic` as a class and as a method of
  `PokemonDataWords` collided; quoting through PowerShell, `wsl.exe` and Git Bash took scripts in the scratchpad.

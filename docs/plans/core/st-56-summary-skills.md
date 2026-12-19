# Plan — The core says the stats and the ability of a Pokémon (ST-56)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-56 — Hear the stats and the ability of a Pokémon](../../stories/st-56-summary-skills.md)

## 1. Current state

- A page of the data is said by `PokemonDataSentence`: the title, the data beside every page and the page's own, as
  a list that J, K and L go through (`PokemonDataSentence.cs:33` `Page`, `PokemonDataSentence.cs:59` `Data`). Only the
  information and the notes pages have own data; any other page is its title alone and has no data (`Page` returns
  the title, `Data` an empty list).
- The stats page already has its title (`PokemonDataWords.Title`, entry 109 of bank 455).
- The stats and the ability are in the fields the screen keeps and `PokemonDataScreen` already reads whole
  (`PokemonDataScreen.cs:82`, 0x54 bytes from 0x250): HP, maximum HP, Attack, Defense, Special Attack, Special
  Defense and Speed, two bytes each from 0x274, and the ability at 0x282 ([data screen](../../implementation/pokemon-data-screen.md)).
  `PokemonDataFields` holds the bytes (`SameReading`) but exposes none of these.
- Nothing in the ROM table says where the stats' labels or the abilities' names and descriptions are.
- Facts of the game looked up on 2026-12-19, from the user's Spanish ROM with the decompilation beside
  (`DrawSkillsPageWindows`, `window.c:1138`): the labels are entries 110 (HP) to 115 (Speed) of bank 455, in the
  order HP, Attack, Defense, Special Attack, Special Defense, Speed, and 116 the ability's; in Spanish "PS",
  "Ataque", "Defensa", "At. Esp.", "Def. Esp.", "Veloc." and "Habilid.". The ability's name is bank 610 and its
  description bank 612, both by the ability's number (`TEXT_BANK_ABILITY_NAMES` and `TEXT_BANK_ABILITY_DESCRIPTIONS`
  of `generated/text_banks.txt`, minus one); ability 65 is "Espesura" and its description "Potencia los ataques de
  tipo Planta en un apuro.", with a line break in the middle. The screen prints the numbers with no padding.
  Step 1 writes these in the note.

## 2. Design

`PokemonDataSentence` gains the page's own data for the stats, as one more arm of what it already does for the
information and the notes: `Own(view)` is the list the page has (the information's, the notes', the stats') and
`Page` and `Data` use it; the egg's rule stays (an egg has no notes and no stats: the title alone).

The stats' list, in the screen's order, is **seven data**:

1. the HP: the label, the current and the maximum ("PS 17 de 23"),
2. to 6. Attack, Defense, Special Attack, Special Defense and Speed: each its label and its number ("Ataque 12"),
7. the ability: its label, its name and its description ("Habilidad: Espesura. Potencia la hierba."), as one datum,
   as criterion 2 says.

The words:

- `SkillsTexts` (new, in the ROM table as `MetTexts` is, held by `PokemonDataTexts.Skills`): the first label entry
  (110, the seven labels follow) and the banks of the abilities' names and descriptions.
- `PokemonDataWords` gains `StatLabel(stat)`, `AbilityLabel()`, `AbilityName(ability)` and
  `AbilityDescription(ability)`, each null when the ROM can't give it, as its neighbours.
- The three sentence shapes are messages of ours (`literal-speech-text`): a stat (`label number`), the HP
  (`label current de maximum`) and the ability (`label: name. description`), in both languages. The game's
  own words are the labels, the name and the description; "de" and the punctuation are the joins, as in the
  information page.

`PokemonDataFields` exposes `Hp`, `MaximumHp`, `Attack`, `Defense`, `SpecialAttack`, `SpecialDefense`, `Speed` and
`Ability`, read by `PokemonDataScreen` from named offsets cited from the note, next to the ones it reads already.

When any word can't be read, the page is `MemoryUnreadable` and so is its data (as the information page does): the
stats are one list that is read whole, not sentences that can fail apart as the notes' are (D3).

Contract with the tool and the launcher: none. Everything passes through `IMemory` and the ROM.

## 3. Constitution checklist

- atdd: ok — the story's two scenarios, red before the code
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "stats", "ability", "page" and "Pokémon data" are the glossary's words
- fallos-esperados-sin-excepciones: ok — an entry the ROM doesn't have is null and ends in `MemoryUnreadable`
- solid: ok — the sentence class gains an arm of a list it already has; the words class four lookups
- god-module: ok — `PokemonDataSentence` stays the only one that knows what a page says; the labels' and banks'
  numbers live in the ROM table
- magic-address: ok — the screen's offsets are named and cited from the note; the banks in the ROM table
- literal-speech-text: ok — the labels, name and description are the game's; the joins are messages in both
  languages

## 4. Risks

- **The screen's stats are the ones the game prints**, not the Pokémon's own numbers: that is what the player's eyes
  get and what the story asks for. They were read for two Pokémon in ST-54 (the table of the note); step 6 checks them
  against the screen with the real game.
- **Abbreviated labels.** The real Spanish labels are "At. Esp.", "Def. Esp.", "Veloc." and "Habilid.": a screen
  reader may say them badly. Following the story ("the game's label") and the story's scenarios, the labels are the
  game's; the check by ear decides whether any is worth changing (D1).
- **A new Pokémon's stats on the first frame.** Changing Pokémon writes the screen over two frames; the page is said
  once two in a row read the same (D1 of the ST-54 plan), and the stats are in the same fields, so no new rule.

## 5. Tests

`tests/features/summary.feature`, the two ST-56 scenarios (already there, `@pending`), with the fake game writing
the stats, the ability and its words from the note.

New steps: "the player presses right until the data show the stats" and "the data show the stats of the first
Pokémon". They move page by page, as the screen does.

NUnit (`PokemonDataStatsTests`):

- the three-digit stats and an HP of zero are said as written, with no padding;
- a Pokémon with another ability says its own name and description;
- an ability the ROM has no name or description for makes the page, and each datum, `MemoryUnreadable`;
- the stats of an egg are not said: the title alone;
- the stats are read in the order of the screen: HP, Attack, Defense, Special Attack, Special Defense, Speed.

By ear, criterion 3: the player's Spanish Platinum, slot 1, with the stats page of a Pokémon: the numbers against
the screen and how the abbreviated labels sound.

## 6. Steps

- [x] 1 — Write what was read of the ROM in the data screen note (labels, banks, the ability of the trace) and the
  scenarios' steps; the two scenarios run with `ACCESSIBLE_PLATINUM_RUN_PENDING=1` and a filter for ST-56, red
  because the stats page has no data.
- [x] 2 — `PokemonDataFields`' stats and ability, read by `PokemonDataScreen` from named offsets; the fake game
  writes them; a test on the fields through what is heard.
- [x] 3 — `SkillsTexts` in the ROM table and the four lookups of `PokemonDataWords`, with the fake ROM's words.
- [x] 4 — The messages and the stats' list in `PokemonDataSentence`; the scenarios green; the NUnit cases of §5.
- [x] 5 — The user guide's two copies (what is heard on the stats page) and the by-ear note of the stack docs.
- [x] 6 — On Windows, build the launcher and run the end-to-end suite, copy the new files to the user's install, and
  check by ear with slot 1.

They fit the 2 days: ST-55 and ST-67 did the harder reading (blocks, templates); here the fields are already read
and the words are plain entries.

## 7. Open questions

## 8. Decisions

- **D1** — The labels are the game's own, abbreviations included (the story, criterion 1); whether any is worth
  expanding is a question for the check by ear.
- **D2** — The HP is said "label current de maximum" (the story's wording, criterion 1), not as the team screen says it.
- **D3** — The ability, its name and its description are one datum (criterion 2), and the stats page is
  readable whole or not at all.

## 9. Implementation

Followed the plan; the deviations:

- **`HasOwnData` and `Own`** replace the two `if`s that named the information and the notes pages in `Page` and `Data`:
  the three pages with data go through one path, and the notes keep their own join (`Stop`), the others `Join`.
- **The labels are read through `PokemonDataWords.StatLabel(stat)`** with the HP as stat 0, so the page says the stats in the
  order of the screen with no table of ours.
- **The fake game's stats** are `Datum.Stats` (Attack to Speed) and the team's HP and maximum; the ability is `Datum.Ability`
  and `SetAbilityWords` gives it words after the data open (the lines of a description are joined by the game's line break).
- **`PokemonDataStatsTests`** has the five cases of §5, in one class.
- **Windows:** the launcher built, the format of the three projects and the end-to-end suite (21) green; the new
  DLLs were copied to the user's install. ST-57's session overwrote them afterwards and they were rebuilt and copied
  again from this branch.
- **By ear (criterion 3), 2026-12-19:** the user heard the stats page of a Pokémon of the save state in slot 1 on their
  Spanish Platinum: "Bien". The abbreviated labels ("At. Esp.", "Def. Esp.", "Veloc.", "Habilid.") were left as the game has them.

## 10. Review

Done by the developer on the whole diff against the story, the plan and the constitution (no sub-agents, to spare
the user's usage); the decompilation was checked for `DrawSkillsPageWindows`: the order of the fields, the labels and
the two ability banks match. Findings:

| # | Source | Kind | Where | Finding | Proposed action |
|---|---|---|---|---|---|
| 1 | spec | judgement | `PokemonDataSentence.Stats` | The page is `MemoryUnreadable` as a whole when the ability's words are missing, where the notes say only the sentence that fails | Accept: plan D3 says it |
| 2 | standards | judgement | `PokemonDataStatsTests` | `System.Action` and `System.StringComparison` written in full | Fixed: `using System;` |
| 3 | spec | judgement | scenarios | Only the Turtwig's stats are in scenarios; the three-digit, zero-HP and other-ability cases are NUnit | Accept: as the plan's §5 says |

Outcome: 1 and 3 accepted, 2 fixed. No hard findings.

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: the plan's push of `main` collided with another session's claim of ST-57; the second try went through.

### Delivery

- Corrections: none from the user; the first run of the test for another ability failed because the fake wrote a
  raw line feed instead of the game's line break, fixed in the fake.
- Repeated questions: none.
- Escaped: none.
- Reviews: one pass by the developer, three findings, no difference with the decompilation.
- Gates: `scripts/check --no-pending`, `scripts/windows-checks.ps1` (21 end-to-end tests).
- Friction: another story's session overwrote the DLLs of the user's install before the by-ear check; rebuilt and copied again.

# Plan — Every person of Sinnoh is heard by their looks or their name (ST-47)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-47 — Hear who the people of the whole game are](../../stories/st-47-people-of-sinnoh.md) · **Other plans:** none; the
tool and the launcher don't change.

## 1. Current state

- `PeopleOfMap` calls a person by their looks only when `ReviewedPeople.Contains(map)` or the looks are
  `KnownAnywhere`; elsewhere the name is `Person` (`src/AccessiblePlatinum.Core/PeopleOfMap.cs:38-42`).
- `ReviewedPeople` lists the maps from Twinleaf Town to Jubilife City.
- `Looks.Of` returns thing, Pokémon, rival or person; `KnownAnywhere` marks the player's mother, Rowan and the
  assistant (`Looks.cs:30`, `Looks.cs:101-103`).
- `PersonLooks.Names` gives a reviewed name per `graphicsID`; the looks without one are heard as "Persona"
  (`PersonLooks.cs:6-91`). Story characters are heard by their looks: "Hombre de pelo azul", "Comandante
  Galaxia", "Hombre de gabardina" (plan [st-35](st-35-people.md), D2).
- `PersonNames` holds the Spanish and English text of every `PersonNameId` (`PersonNames.cs:10`,
  `PersonNames.cs:84`).
- A person's `localID` and map are in the record `PeopleOfMap` reads (`PeopleOfMap.cs:23-28`).

From the game's data (pret/pokeplatinum, commit `79f40c4`):

- Looks of people with no name today: 27 (Teala, a receptionist), 64, 65 (Snowpoint's), 88-90 and 139 (unused),
  126-138 (gym leaders, Elite Four, champion), 141-145 (Cheryl, Riley, Marley, Buck, Mira), 149, 150, 170-172
  (unused), 166 (Oak), 167 (Jasmine), 168 (gym guide), 169 (Palmer), 214 (Charon), 215-219 (the Frontier's
  brains), 231-235 (attendants), 242 (the game director).
- Some characters with a name of their own share their looks with ordinary people. In each map's
  `events.json` their `local_id` names them, and its position in the list is the record's `localID` (to confirm
  in step 1):

| Name | Looks | Map (number), `localID` |
|---|---|---|
| Bebe | BATTLE_GIRL | 115, 0 |
| Keira | IDOL | 86, 32 · 117, 6 |
| Mr. Goods | ARTIST | 86, 6 |
| Mr. Backlot | MIDDLE_AGED_MAN | 370, 1 |
| Mr. Fuego | MIDDLE_AGED_MAN | 205, 4 |
| Eldritch | SAILOR | 33, 16 · 44, 2 |
| Dr. Footstep | COLLECTOR | 375, 0 |
| Mindy | BEAUTY | 170, 1 |
| Julia | BEAUTY | 158, 0 |
| Wilma | EXPERT_F | 364, 0 |
| Meister | HIKER | 499, 0 |
| Felicity | BEAUTY | 11, 0 |
| McDexter | GENTLEMAN | 118, 0 |

## 2. Design

**No reviewed maps.** `ReviewedPeople` and `Looks.KnownAnywhere` go away: a person is called by their looks'
name on every map.

**Every looks has a name.** `PersonLooks` gets the looks listed above, with new `PersonNameId`s and their texts.
Characters with their own looks get their name: "Roco", "Gardenia", "Mananti", "Brega", "Fantina", "Inverna",
"Acerón", "Lectro", "Alecrán", "Gaia", "Fausto", "Delos", "Cintia", "Profesor Oak" and so on. Cyrus, the three
commanders and Looker change from their looks to their name ("Helio"…). Grunts stay "Recluta Galaxia". The
other new looks get a name by looks ("Recepcionista", "Mujer", "Guía de gimnasio"…).

**Named people with shared looks.** A new `NamedPeople` maps (map number, `localID`) to a `PersonNameId`, with
the table above. `PeopleOfMap.Call` asks it first and falls back to the looks. It applies only to records whose
looks are a person, so a thing that repeats a `localID` isn't named. A name given there makes a different
`PersonCall`, so ST-35's numbering keeps working: the other battle girls of that map are numbered without Bebe.

*Why a table by map and `localID`:* the looks can't tell Bebe from any battle girl, and the map and looks can't
either (Hearthome City has Mr. Goods and another artist). The `localID` doesn't change while they walk.

**Wording.** The names stay in `PersonNames`, as ST-35's, not read from the ROM: most of these characters aren't
trainers, and one source is simpler than two. The Spanish and English names are checked against the texts of the
player's ROM and the decompilation, without copying game text into the repository.

## 3. Constitution checklist

- atdd: ok — the two scenarios of the delta go red first (step 2)
- core-puro: ok — only core tables and logic change
- adaptadores-finos: n/a — the tool doesn't change
- lenguaje-del-dominio: ok — "person" as in the glossary; its entry is updated (step 5)
- fallos-esperados-sin-excepciones: n/a — nothing new is read from memory
- god-module: ok — `NamedPeople` holds who is who, `PersonLooks` the looks, `PeopleOfMap` only joins them
- solid: ok — a new named person is a table row
- magic-address: ok — map numbers, `localID`s and `graphicsID`s are in tables that cite their source
- literal-speech-text: ok — every name is a `PersonNameId`

## 4. Risks

- `localID` as the position in `events.json` isn't confirmed. Step 1 checks it against the build's data.
- Some names of the table, or some character this plan missed, may be wrong: criterion 3 says that is a bug
  later. Step 1 looks for others the game's texts call by name.
- `sanchin check` may reject ST-35's plan once `ReviewedPeople.cs` is deleted; if so, it goes to the adapter's
  `legacy` list with a comment, as in earlier cases.

## 5. Tests

- Scenarios of `tests/features/people.feature` (the story's delta): add "A person is heard by their looks
  anywhere in the game" and "A character with a name of their own is heard by it"; remove "Beyond Jubilife City a
  person is heard as a person".
- Steps: `PeopleSteps` learns Roark, Cynthia, Cyrus and Commander Saturn.
- Units in `PeopleTests`: every `graphicsID` from 0 to 275 that is a person has a name other than `Person`
  (criterion 3); each row of `NamedPeople` is called by its name; a thing with a named `localID` isn't heard; an
  ordinary person of the same looks on that map keeps the looks' name.

## 6. Steps

- [x] 1 — Check the data: how `local_id` numbers the records, the table of section 1 against each map's texts,
  other characters the texts call by name, and the spelling of every name in the ROM's language and in English.
- [x] 2 — Scenarios red: update `people.feature` and the steps; red because Route 205's people are "Persona".
- [x] 3 — Delete `ReviewedPeople` and `KnownAnywhere`; names for every looks in `PersonLooks` and `PersonNames`
  (unit test first).
- [x] 4 — `NamedPeople` and its use in `PeopleOfMap` (unit tests first). Scenarios green.
- [x] 5 — Glossary "person": by their name when they have one of their own. Run `scripts/sanchin check`.
- [x] 6 — By ear, with the user (criterion 4): Oreburgh City, its gym leader as "Roco".

## 7. Open questions

## 8. Decisions

- **D1** — Ordinary trainers, though the game names them when a battle starts, are heard by their looks; the
  names are for the story's characters and the secondary ones (user, technical grill).
- **D2** — Supersedes D2 of ST-35's plan: characters are heard by name before they introduce themselves
  (the story's criterion 2).
- **D3** — Names live in the project's tables, not read from the ROM (section 2).
- **D4** — Only the core plan.

## 9. Implementation

- Step 1 confirmed `localID` as the position in `events.json`, from 0 (`mapproc.c`, `ProcEventBase`).
- Three rows of `NamedPeople` aren't in section 1's table, found in the game's texts and trades: Roseanne (Sandgem's lab,
  map 422, 2), and the trade partners Hilary (Oreburgh City, 54, 1) and Norton (Eterna City, 76, 0), named as the
  original trainer of the Pokémon they give, as Mindy is. "McDexter" is Dexter, the contest's MC.
- Spanish names are those of the user's ROM, "Sr. Curiosidades", "Abuela Ela" and "Plutón" (Charon) among them.
- `GalacticCommander`, `BlueHairedMan` and `ManInTrenchCoat` were removed: every character with those looks has a name.
- Looks of the Frontier's and the Wi-Fi Plaza's attendants are "Recepcionista"; the unused looks are "Hombre" or
  "Mujer".
- The unused receptionist looks (28) is "Recepcionista": no map has it.
- Exception to criterion 2: Looker disguised as a grunt in Team Galactic's Eterna building is heard as "Recluta
  Galaxia", as the game shows them (user, 2026-12-10).
- The decompilation is now in `ref/pokeplatinum` ([note](../../implementation/decompilation.md); user, 2026-12-10).

## 10. Review

Two sub-agents over the story's diff, 2026-12-10: one for the generic review and the standards, one for the spec.

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| 1 | generic-standards | hard | `people.feature` | The new scenarios are still `@pending`. | Removed in the close commit, as the process says. |
| 2 | generic-standards, generic-spec | judgement | `PeopleTests.cs` | The every-looks test skips what it doesn't hear. | Fixed: it counts the looks heard. It was only checking the first objects, and found looks 28 without a name. |
| 3 | generic-standards | judgement | `PeopleTests.cs` | No test shows a Pokémon with a named `localID` isn't named. | Fixed: test added. |
| 4 | generic-standards | judgement | `PeopleSteps.cs` | Each new character edits two regex lists and a switch. | Not done: four names don't pay for the change (user left it to the developer). |
| 5 | spec | hard | plan, section 9 | "Four rows" where three are listed. | Fixed. |
| 6 | spec | judgement | `NamedPeople.cs` | Disguised Looker is heard as a grunt. | Kept, recorded in section 9 (user). |

No finding against the project's standards.

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the story didn't say whether ordinary trainers count as characters with a name (D1).
- Gates: `scripts/sanchin check`.
- Friction: long scripts through `wsl.exe` go in the scratchpad; the skills are read from the 0.1.12 Windows
  cache while WSL has 0.2.2.

### Delivery

- Corrections: the decompilation is kept in the repository's folder, ignored by git, not downloaded piece by
  piece; the first state copied back for the ear check was Jubilife City's, not Oreburgh's.
- Repeated questions: none.
- Escaped: the every-looks unit test only checked the first objects the fake memory holds, and hid looks 28
  without a name (found fixing a review finding).
- Gates: `dotnet format`, `dotnet test`, `scripts/sanchin check`.
- Friction: reaching Oreburgh City for the ear check: the player's Ctrl+R restarted BizHawk and the saved game was
  in Jubilife City; it isn't known where the Oreburgh progress went. The validator has no way to retire a scenario of an
  implemented story: ST-35 lost its delta line and went to the adapter's `legacy` list (user).

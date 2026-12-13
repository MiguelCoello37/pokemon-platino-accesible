# Plan — The core says the information page of a Pokémon's data (ST-54)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-54 — Hear the information page of a Pokémon's data](../../stories/st-54-summary-info.md)

## 1. Current state

- Nothing reads the data screen. It runs over the overworld, so `TeamScreen.Find`
  (`src/AccessiblePlatinum.Core/TeamScreen.cs:63`) is null while it is open and `TeamSpeech` silences and forgets
  (`src/AccessiblePlatinum.Core/TeamSpeech.cs:34`); when the team screen comes back it says its selected entry
  again.
- T goes to the screen that is on (`src/AccessiblePlatinum.Core/GameSpeech.cs:112`); J, K and L to the
  forget-move sheet or else the places of the map (`src/AccessiblePlatinum.Core/GameSpeech.cs:152`).
- `DataCursor` (`src/AccessiblePlatinum.Core/DataCursor.cs:9`) already goes through a list of data as criterion 4
  asks.
- `PokemonHeading` (`src/AccessiblePlatinum.Core/PokemonHeading.cs`) says name, level and gender joined; the page
  needs each apart.
- `ItemWords` (`src/AccessiblePlatinum.Core/ItemWords.cs`) reads an item's description, not its name.

Where the screen is in memory and what the trace showed: [data screen](../../implementation/pokemon-data-screen.md).
The tool already passes the memory, the ROM, T, J, K and L, so **the tool doesn't change**.

## 2. Design

### Finding the screen

`PokemonDataScreen` (new, static) — `Find(IMemory, AddressTable)`, over `OverworldApplication`: the application
whose data points back to its arguments, with a team Pokémon, mode 0, a page from 0 to 7 and a shown index under
the count. It returns a `PokemonDataView`: page, index, whether it is closing (state 18 or 19), the Pokédex mode
and the Pokémon's fields. Null for anything else, or when anything can't be read; so the data opened from a
battle or from the PC say nothing.

### The words

- `RomTable` gets `PokemonDataTexts` (bank 455 and the entries the note lists), the item names' bank 392 and the
  Sinnoh numbers' file 387. `ItemTexts` or `ItemWords` gets the name of an item.
- `PokemonDataWords` (new) — a page's title, the game's words for no item and no number, and the Pokédex number
  of a species: from file 387 in Sinnoh mode, the species number otherwise.
- Species, nickname and trainer's name come from memory; types and items from the ROM by number.

### What is said

`PokemonDataSentence` (new) gives a page as its title, the data beside it and the page's own data, each a list:

- Beside, in this order: name, level, gender (unless hidden; a symbol kept in the name counts, as
  `PokemonHeading` does), status condition, ball, item (the game's word when there is none), then "variocolor",
  "Pokérus" or "Pokérus curado", and the markings as one datum, "marcas: círculo, estrella".
- Information page: "N.º 002" (3 digits, as shown), "especie: {0}", "tipo: {0}" or "tipo: {0} y {1}",
  "entrenador original: {0}", "número ID {0}" (5 digits), "puntos de experiencia {0}", "para el siguiente nivel
  {0}" (0 at level 100).
- Any other page has no data: neither beside nor its own (criterion 5).

The whole page is "{title}. {beside, comma separated}. {page, comma separated}"; with no data, the title alone.
ST-55 to ST-60 add a page each here.

`PokemonDataSpeech` (new), run by `GameSpeech.AfterFrame` before `TeamSpeech`:

- It says the whole page, interrupting, when the screen appears and when the page or the Pokémon changes, once
  **two frames in a row read the same** (D1).
- A change of page or Pokémon resets its `DataCursor`; J, K and L go through beside plus page data, and say
  nothing on a page with none.
- T says the whole page again. Closing or gone: `Silence()`, and nothing is kept.
- Words that can't be read: `MemoryUnreadable` in their place.

`GameSpeech.Repeat` asks it first; `GameSpeech.Place` gives it J, K and L while it is on screen.

`MessageId`, new: `DataPage`, `Species`, `TypeOne`, `TypeTwo`, `Item`, `DexNumber`, `OriginalTrainer`,
`TrainerId`, `ExperiencePoints`, `ToNextLevel`, `Shiny`, `Pokerus`, `PokerusCured`, `Markings` and the six marks,
each in Spanish and English. The level, gender and status conditions exist.

## 3. Constitution checklist

- atdd: ok — the story's scenarios
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "Pokémon data", not "summary", in names and scenarios
- fallos-esperados-sin-excepciones: ok — no screen is null; words that can't be read end in a message
- solid: ok — new modules; a later page adds to `PokemonDataSentence` alone
- god-module: ok — the screen's layout, its words, its sentences and what is said are apart; `GameSpeech` only
  composes and routes
- magic-address: ok — offsets named and cited from the note; files, banks and entries in the ROM table
- literal-speech-text: ok — message ids; titles, names, types and items are the game's text

## 4. Risks

- **Markings, shiny, Pokérus, egg and a national Pokédex weren't traced**, only read from the decompilation: the
  save had none. A wrong bit shows as a mark that isn't on screen.
- **A change of Pokémon is half written for a frame** (D1). If a slower console frame left it half written for
  two, the old level and experience would be said and kept until the page or the Pokémon changed. Never seen;
  accepted by the user (2026-12-13).
- **The team screen's data address is reused** by this screen: the back pointer is what tells them apart.
- **With the national Pokédex the number past 999** doesn't exist in Platinum, so 3 digits hold.

## 5. Tests

`tests/features/summary.feature`, the eight ST-54 scenarios, with:

- `PokemonDataGame` — the screen over the team of `TeamGame`: arguments, back pointer, fields, states. Plain
  numbers, as in every fake.
- The fake ROM gets bank 455, the item names and the Sinnoh numbers.

NUnit, `PokemonDataTests`:

- A first frame of a Pokémon change, new species with the old level, says nothing.
- No view with another mode, another data type, or a back pointer to something else.
- Markings, Pokérus infected, level 100, no item, two types, no Pokédex number, national mode.
- J, K and L on a page with no data say nothing; T says its title.
- The leaving page is heard as "Cerrar", its word alone (criterion 7 has no scenario for it).
- `MessagesTests`: the new messages in English.

By ear, criterion 8: the save state in slot 1, which opens on a Pokémon's information page.

## 6. Steps

- [x] 1 — `PokemonDataGame`, the fake words and the steps; `@pending` off the ST-54 scenarios; red because
  nothing is said.
- [x] 2 — `PokemonDataScreen` and the view.
- [x] 3 — The ROM table, `PokemonDataWords` and the item's name.
- [x] 4 — The messages and `PokemonDataSentence`, with `PokemonHeading`'s parts apart.
- [x] 5 — `PokemonDataSpeech`, T and J, K and L in `GameSpeech`; the NUnit tests.
- [x] 6 — A "Pokémon data" section of checks in the stack docs; on Windows, build the launcher and the
  end-to-end suite, copy the new files to the user's install, and check by ear.

They fit the 2 days.

## 7. Open questions

## 8. Decisions

- **D1** — The page is said when two frames in a row read the same: a change of Pokémon writes the screen over
  two. It costs one frame.
- **D2** — The labels are the project's words, in full, not the game's abbreviations (asked of the user,
  2026-12-13; criterion 1 of the story changed). Page titles, types, items and "no item" stay the game's.
- **D3** — The leaving page is heard by the word in its middle ("Cerrar"), not by the prompt beside the A button.
- **D4** — On a page no story covers, J, K and L say nothing: there is no datum to go through, and they don't
  fall through to the places of the map.

## 9. Implementation

- `PokemonDataTexts` and `ItemTexts.NamesBank` joined the ROM table; `TeamSentence.Condition` is shared.
- The closing scenario ended expecting the team entry after L; off the map L says "Ahora no", as on every such
  screen, so the scenario now hears that (asked of the user, 2026-12-13).
- `@pending` comes off at close, not in step 1.
- By ear (criterion 8): heard by the user on 2026-12-13, all well.

## 10. Review

| Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|
| generic-spec | judgement | `PokemonDataSpeech.cs` | A change of Pokémon half written for two frames is said and never corrected. | Not fixed: accepted by the user as a risk (§4). |
| generic-standards | hard | `PokemonDataSentence.cs` | `Number` took the whole view for two values (solid, I). | Fixed. |
| generic-standards | hard | `PokemonDataWords.cs` | Took `ItemTexts` for one bank (solid, I). | Fixed: `ItemWords.Name`. |
| generic-standards | judgement | `PokemonDataSpeech.cs` | J, K and L built the data twice. | Fixed. |
| generic-standards | judgement | `PokemonDataScreen.cs` | The level's experience was read and never used. | Fixed: removed. |
| generic-standards | judgement | `PokemonDataGame.cs` | `Species` named the size of a table. | Fixed. |
| generic-standards | judgement | `PokemonDataSentence.cs` | A later page edits both checks of the information page. | Kept: the next page story splits them with a second case to shape it. |
| generic-standards | judgement | `PokemonDataScreen.cs` | Offsets are in the reader, not the address table. | Kept: named and cited, as `TeamScreen` does. |
| generic-standards | judgement | `PokemonDataScreen.cs` | An unreadable screen says nothing. | Kept: §2, as every screen reader. |
| generic-standards | judgement | `PokemonDataTests.cs` | Audible behaviour pinned in NUnit. | Kept: §5, edge cases beside the scenarios. |
| generic-standards | judgement | `PokemonDataSentence.cs` | `Join` repeats other sentences' join. | Kept: one line, as its siblings. |
| generic-standards | judgement | `PokemonDataSentence.cs` | Inconsistent experience would give a huge number left. | Kept: only in the accepted case of §4. |
| generic-spec | judgement | plan §6 | Step 6 was ticked with the check by ear pending. | Fixed. |
| standards-core | judgement | `PokemonDataSentence.cs` | `IdDigits` named a range, not digits. | Fixed: `ShownIdRange`. |

The project review found nothing else.

## 11. Retro

### Planning

- Corrections: criterion 1 said "the labels are the game's words" while its example said them in full; the
  game's are abbreviated. The user chose the full ones.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: `scripts/sanchin claim` from the main checkout needs `--as tech-lead`.

### Delivery

- Corrections: none to the code. The closing scenario expected silence after L on the team screen, which says
  "Ahora no" there as on any screen off the map; the user kept that.
- Repeated questions: none.
- Escaped: none.
- Gates: `dotnet test`, `dotnet format`, `scripts/sanchin check`, `scripts/windows-checks.ps1` (21/21), by ear.
- Friction: another session was using BizHawk for ST-63; its queued messages arrive only between its turns, so
  the Windows checks waited for BizHawk to be free. ST-54 merges first and ST-63 rebases on it.

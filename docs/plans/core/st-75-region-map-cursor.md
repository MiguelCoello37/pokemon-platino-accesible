# Plan — the core says the square under the region map's cursor (ST-75)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-75 — Hear the region map under its cursor, and fly to a city](../../stories/st-75-region-map-cursor.md)

## 1. Current state

- Nothing reads the region map. While it is open T finds no screen of its own and falls through
  `GameSpeech.Repeat` (`src/AccessiblePlatinum.Core/GameSpeech.cs:146`).
- It is an application over the overworld in its three forms, so `OverworldApplication.Find`
  (`src/AccessiblePlatinum.Core/OverworldApplication.cs:43`) finds it, and its data point back to its arguments, the
  `TownMapContext`, at +0x2C: traced on 2026-12-26 with Fly, the Map of the Bag and the wall map
  ([the region map](../../implementation/region-map.md)). The other readers of that application tell theirs by their own
  arguments (`src/AccessiblePlatinum.Core/TeamScreen.cs:68`, `src/AccessiblePlatinum.Core/BagScreen.cs:51`), so none
  takes the map for its own.
- The game keeps the name it writes in a `String` (`TownMapAppData` +0x88), already with Mt. Coronet's and the Fight
  Area gate's exceptions, and empty on a square with no block or with a place not revealed.
- **The name is late.** The cursor changes in one frame; the name is empty in that one and written in the next. It is
  also emptied for a frame and written again, on the same square, when the arrow is released (both traced).
- `GameString.Read` (`src/AccessiblePlatinum.Core/GameString.cs:22`) reads a `String`, `GameText.Speech`
  (`src/AccessiblePlatinum.Core/GameText.cs:29`) says it, `RomWords.Text`
  (`src/AccessiblePlatinum.Core/RomWords.cs:16`) reads the game's own texts. Fly's question is entry 0 of bank 615 of
  the Spanish ROM (read on 2026-12-26).
- `PokemonDataSpeech` is the first screen of `GameSpeech.AfterFrame` (`src/AccessiblePlatinum.Core/GameSpeech.cs:104`),
  so that stopping it never cuts the team screen's entry that comes back.

**The tool doesn't change**: T is already `Shortcut.RepeatPage`.

## 2. Design

### Reading the map

- `RegionMapScreen.Find` (new, static) returns a `RegionMapView`, or null: the `OverworldApplication` whose data +0x2C
  is its arguments, with a mode of 0 to 2, a graphics manager and the main state 3 (fading in) or 4 (main loop).
  Opening (0 and 1) and closing (6 and later) are no view.
- `RegionMapView`: whether it is Fly's map, and the `RegionMapSquare` under the cursor, **null while the game is still
  writing it**. It is settled when the movement stage (graphics manager +0x13) is under 2 and, if the square has a
  block (+0xA0 not null), the name isn't empty (D1).
- `RegionMapSquare`: its column and row, whether the player is there (+0x20 and +0x24 of the data), whether it has a
  name, the name's characters (null when they can't be read), and its `FlyDestination`, null for none.
- `FlyDestinations.At` (new, static) reads the game's list (graphics manager +0x9C: the count, then at +0x08 the
  0x1C-byte entries: map header +0x00, special number +0x0A, unlocked +0x14) and matches as
  `TownMap_GetFlyLocationAtPos` does: by the header under the cursor (+0x20 of the graphics manager), and the three
  special ones by their square too — (9,28), (26,18) and (26,17). A `FlyDestination` says whether it can be flown to now
  and whether it is a town of its own or, as Pal Park's, one square of a route.

### What is said

- `RegionMapSentence` (new), from the messages, the name being the game's:

| New `MessageId` | es | en |
|---|---|---|
| `RegionMapNotVisited` | {0}, sin visitar | {0}, not visited |
| `RegionMapCanFly` | {0}, puedes volar | {0}, you can fly |
| `RegionMapYouAreHere` | {0}, estás aquí | {0}, you are here |
| `RegionMapYouAreHereUnnamed` | Estás aquí | You are here |

  The name first; then "sin visitar" for a town that can't be flown to, or, in Fly's map only, "puedes volar" for Pal
  Park's square when it can; "estás aquí" always last (D2). A square with no name is null, unless the player is there.
  The opening with Fly is the game's question, a space and the square.
- `RegionMapTexts` (new, in `RomTable`): bank 615, question 0. ST-77 adds the descriptions to it.
- `RegionMapSpeech` (new) keeps the last settled square and its sentence:

| Frame | Said |
|---|---|
| The map's first settled square | the opening, interrupting |
| The square isn't settled | nothing; the last one is kept |
| The cursor is on the same square | nothing |
| The cursor moved to a square that sounds different, or after one with no name | its sentence, interrupting |
| The cursor moved to a square that sounds the same | nothing |
| The cursor moved to a square with no name | `Silence()` |
| No view after one | `Silence()` once; nothing is kept |

  `Repeat()` says the kept square's sentence, interrupting, without the question; nothing on one with no name. The
  buttons aren't read: a press at the edge, or A where the player can't fly, moves no cursor.
- `GameSpeech`: `RegionMapSpeech.AfterFrame` beside `PokemonDataSpeech`, before the team screen; `Repeat` asks it
  first of all when it is on screen.

### For ST-76 and ST-77

Their parts go beside these, not in them: the list of places needs every block and its name from the ROM, which this
story doesn't. `FlyDestinations` and `RegionMapTexts` are what they reuse.

## 3. Constitution checklist

- atdd: ok — the story's scenarios
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "region map", "square" and "fly destination" are in the glossary
- fallos-esperados-sin-excepciones: ok — a map that can't be read is no screen; a name or question that can't is
  `MemoryUnreadable`
- solid: ok — new modules; only `GameSpeech`, the composition point, and the version's table are edited
- god-module: ok — reading the screen, matching destinations, wording and deciding what to say are apart
- magic-address: ok — offsets, states, stages and the special squares named and cited; the bank in `RomVersions`
- literal-speech-text: ok — message ids; the names and the question are the game's

## 4. Risks

- **A name half written.** Without the rule of the settled square, every move would stop the speech and could lose the
  name. The fake writes the late name and the emptied one as traced, so the scenarios would catch it.
- **Pal Park's square, the Pokémon League and a revealed place** aren't reachable in the player's saves: they come from
  the decompilation. The destinations' list, with its headers and special numbers, was read in the player's memory.
- **Freed memory**: closing leaves the data in place for some frames (states 6, 8 and 7, traced); only 3 and 4 are a
  view.
- **An arrow held** gives a square every six frames, so names cut each other fast: it is what criterion 7 asks, and it is
  listened to in the check by ear.

## 5. Tests

The scenarios of the rule "The cursor" of `tests/features/region-map.feature` (its `@pending` off at close; the other
rules keep theirs), with:

- `RegionMapGame` — the application, its context, the graphics manager, the name's `String`, the blocks and the twenty
  destinations; each move with its frames as traced: the cursor with an empty name (stage 2), the name (stage 2), stages
  1 and 0, and on release the name emptied for a frame. The other bytes not zero.
- `RegionMapSteps` — reusing the steps of speech and T. "Time passes and the player presses nothing" is bound in
  `ListSteps` and only passes frames: it serves as it is.

NUnit, `RegionMapTests`: no map with other arguments, a mode or a state out of range; nothing said and nothing stopped
while the name is late or emptied; Pal Park's square in the Bag's map is its name alone, and with the player on it
"Ruta 221, puedes volar, estás aquí"; each square of the League by its own destination; from one square with no name to
another; a diagonal move; an unreadable name and an unreadable question say `MemoryUnreadable`; the messages in English.

By ear, criterion 11, from slot 1 (Fly's map in Veilstone City, checked on 2026-12-26; check it again first). In
Hearthome's Pokémon Center the wall map is at the top right; the Map is the third of the Bag's key items.

## 6. Steps

- [x] 1 — `RegionMapGame` and `RegionMapSteps`; the scenarios run, filtered to the rule, and are red because nothing is said.
- [x] 2 — `RegionMapScreen`, `RegionMapView` and `RegionMapSquare`, with the settled square, and `FlyDestinations`.
- [x] 3 — `RegionMapTexts`, the messages and `RegionMapSentence`.
- [x] 4 — `RegionMapSpeech` and `GameSpeech`: every scenario of the rule green.
- [x] 5 — `RegionMapTests`; the region map in both copies of the user guide.
- [x] 6 — The check by ear with the user, with the new DLLs in their install.

They fit the 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — The square is said once the game has finished writing it, one game step after the cursor moves (about a
  thirtieth of a second), instead of reading the name from the ROM at once: the game's `String` is what the player
  would see, exceptions and hidden places included, and needs no table of maps.
- **D2** — When two endings meet, "estás aquí" goes last ("Ruta 221, puedes volar, estás aquí"): criterion 2 says the
  player's square ends with it, and criterion 3 what goes after the name.
- **D3** — The map is said from the fade in (state 3), when its name is already written, and interrupts, as the battle Bag
  does (ST-72, D3).

## 9. Implementation

As designed, with these differences:

- `FlyDestinations.At` is `TryReadAt`: a list that can't be read, or with more than twenty entries, is told apart from
  a square with no destination, and counts as a map that can't be read.
- A square whose name can't be read is looked at again in the next frames, so its name is said once it can.

## 10. Review

- generic-standards: a map whose graphics or destinations can't be read is silent — left as designed (user).
- generic-standards: an unreadable name stayed as the error with T — fixed, with a test.
- generic-standards: with Fly's question unreadable the square isn't said after the error — left as it is (user).
- generic-standards: no test held the movement stage with the name written — added.
- generic-standards: no test of unreadable graphics or destinations, nor of state 0 — added.
- generic-standards: no guard on the cursor's limits — not done: no screen is known to need it.
- standards-core: the glossary's "fly destination" was only a square that can be flown to now — glossary corrected.
- spec: two differences with the design weren't recorded — recorded in section 9.
- standards-core: the user guides don't say which squares are silent or not repeated, nor "puedes volar" — left as they
  are (user).
- by ear: criterion 11 passed on 2026-12-26, with the user's Spanish Platinum.

## 11. Retro

### Planning

- Corrections: none from the user.
- Repeated questions: none.
- Escaped: the refinement's traces were pictures and dumps; only a trace per frame showed that the name comes a frame
  after the cursor.
- Gates: `scripts/sanchin check`.
- Friction: the kit has no action that logs a screen's fields each frame; a throwaway copy of `actions.lua` did it.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: none; criterion 11 passed by ear on 2026-12-26.
- Gates: `scripts/check --no-pending`, `scripts/sanchin git-hook pre-push`.
- Friction: `scripts/check` runs every story's pending scenarios, whose failures hide the story's own result;
  `scripts/install-tool.ps1` on a worktree's network path records "unknown commit" and exits 255 though it installed.

# Plan — J, K and L point at the people of the map, in "Personas" and in "Todos" (ST-35)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-35 — Find the people of the map with J and L](../../stories/st-35-people.md) · **Other plans:** none; the
tool and the launcher don't change (J, K, L and Shift+J, K, L already reach `GameSpeech`).

## 1. Current state

- `PointSpeech` (`src/AccessiblePlatinum.Core/PointSpeech.cs:11`, after step 2; it was `PlaceSpeech`) is the selection
  J, K and L move: it reads the map's points (`PointSpeech.cs:118`), keeps those of the category (`PointSpeech.cs:48`),
  orders them by steps to their nearest tile, then kind, then id, and remembers the selected one by its `PointKey`
  (`PointSpeech.cs:59`). A key no longer found means nothing selected, so the nearest is said. Shift+J, K, L count the
  category (`PointSpeech.cs:82`).
- `PointKind` has `Door` and `Connection` (`Place.cs:7`); `PointKey` is kind and id (`Place.cs:17`). `Place` has
  fixed tiles (`Place.cs:44`): it can't follow someone who walks, nor say which way they look. It implements
  `IPointOfInterest` (`IPointOfInterest.cs:9`).
- `Category` lists `All`, `Connections`, `Places` by the kinds they hold (`Category.cs:11-13`).
- `PlaceSentence` says name and steps (`PlaceSentence.cs:19`), the steps from `Steps.To` (`Steps.cs:12`), and reads
  the rival's name and the player's gender from `SavedGame` (`PlaceSentence.cs:24`).
- `Overworld.TryRead` reads the `FieldSystem` pointers from `saveData` (0x0C) to `mapMatrix` (0x2C)
  (`Overworld.cs:15-19`); `OverworldView` gets the map, the player's tile, the doors, the map matrix and the saved
  game (`OverworldView.cs:28`). Nothing reads the map's objects.
- `GameSpeech` builds `PointSpeech` (was `PlaceSpeech`) without the ROM's words (`GameSpeech.cs:32`); `RomWords` reads a text of a bank
  (`RomWords.cs:16`), and each `RomVersion` names its banks (`RomVersions.cs:31-34`).

Where the game keeps the people (pret/pokeplatinum, commit `79f40c4`; to be confirmed by the trace of step 1):

- `FieldSystem` + 0x38: `MapObjectManager *mapObjMan` (include/field/field_system.h).
- `MapObjectManager` (src/map_object.c:32): `maxObjects` at 0x04, `mapObj` (the array) at 0x124.
- `MapObject` (src/map_object.c:45), 0x128 bytes: `status` 0x00, `localID` 0x08, `mapHeaderID` 0x0C, `graphicsID`
  0x10, `facingDir` 0x28, `xInitial` 0x4C, `zInitial` 0x54, `x` 0x64, `z` 0x6C.
- `status` bit 0 is "in use" (`MAP_OBJ_STATUS_0`, set on creation, src/map_object.c:559); bit 9 is
  `MAP_OBJ_STATUS_HIDE` (include/constants/map_object.h:24). An object whose hidden flag is set isn't created at all.
- `facingDir`: 0 north, 1 south, 2 west, 3 east (include/constants/map_object.h:5-8).
- The player is the object with `localID` 0xFF (`LOCALID_PLAYER`, include/constants/scrcmd.h:15).
- `graphicsID` is the looks, numbered as generated/object_events_gfx.txt (line n is id n−1; `BERRY_SPROUT` is 4096,
  `INVISIBLE` 8192). A `VAR_n` looks is resolved when the object is made (src/map_object.c:684), so memory holds the
  real one. The assistant is `PLAYER_F` (Maya) when the player is a boy and `PLAYER_M` (León) when a girl
  (res/field/maps/route_202/scripts.s:23-27). The rival is `BARRY`, the mother `MOM`, Rowan `PROF_ROWAN`.
- The species names are bank 412 of the texts (`TEXT_BANK_SPECIES_NAME`, generated/text_banks.txt; line n is bank
  n−1, as bank 368 of `BattleTexts`).

## 2. Design

**A point of interest.** What J, K and L go through stops being only a place: a *point of interest* is a place, a
connection or a person (new glossary term; ST-36's map items will be one more). The modules move to it:

- `PointKind` (was `PlaceKind`): `Door`, `Connection`, `Person`. `PointKey` (was `PlaceKey`): kind and an id — a
  door's or access's position, as today, or a person's `localID`, which doesn't change while they walk (AC 4).
- `IPointOfInterest`: `Key`, `NearestTile(player)`, and `Sentence(player tile, naming)` → the whole sentence or
  null when what its name needs can't be read. `Place` implements it with today's `PlaceSentence`; `Person`
  with `PersonSentence`. Both share the steps wording, moved from `PlaceSentence.Directions` to a `Steps` module.
- `PointSpeech` (was `PlaceSpeech`) keeps the selection, the order (steps, then kind, then id) and the category
  keys unchanged, over `IPointOfInterest`. It reads `PointsOfMap.Read(view)`: `PlacesOfMap` plus `PeopleOfMap`.
- `Category` gets `People` ("Personas", empty: "No hay personas") after `Places`; `All` holds `Person` too.

**Reading the people.** `Overworld.TryRead` also reads `mapObjMan` (`FieldSystemPointersLength` grows to 0x3C);
outside main RAM, the screen isn't the overworld (as the other pointers, plan core/st-19 D3). `OverworldView`
gets `ReadMapObjects()` → the raw records (`MapObjectRecord`: in use, hidden, local id, map, looks, facing,
initial tile, tile), or null when unreadable. `PeopleOfMap.Of(view, objects)` keeps those in use, not hidden, of
`view.Map`, not the player, and whose looks are a person or a Pokémon (D3); names and numbers them (D5).

**Names.** `Looks` maps a `graphicsID` to what it is: a thing (not heard), a Pokémon (its species number), a known
character (rival, mother, Rowan, Maya, León), or a person with a reviewed `PersonNameId`. `ReviewedPeople` holds the
maps from Twinleaf Town to Jubilife City (D4): there, a person is said by `PersonNames.Text(id, language)`;
elsewhere as "Persona". Known characters are named anywhere: the rival from `SavedGame.ReadRivalName()`.
A Pokémon is named with `RomWords.Text(speciesBank, species)`; `RomVersion` gets the bank (412), and `GameSpeech`
gives `PointSpeech` the words.

**Sentence.** `Joined(name, steps, facing)`: "Chica 2, 3 a la izquierda, 2 arriba, mirando a la derecha". New
`MessageId`s: `PeopleCategory`, `NoPeople`, `LookingUp`, `LookingDown`, `LookingLeft`, `LookingRight`; the
numbered name reuses `PlaceNumbered` ("{0} {1}").

*Why this shape:* the selection, order and category rules (ST-19, ST-26) hold for people as they are; only what
a point is and how it's said differ. A person isn't a place (glossary), so they get a common interface rather than
a `Place` with moving tiles.

## 3. Constitution checklist

- atdd: ok — `people.feature` and the changed `categories.feature` scenarios go red first (step 3)
- core-puro: ok — reading and naming are core, through `IMemory` and `IRom`
- adaptadores-finos: n/a — the tool doesn't change
- lenguaje-del-dominio: ok — "person" is in the glossary; "point of interest" is added to it (step 2); the code says
  `Person`, `PeopleOfMap`, `PointOfInterest`, never NPC or event object
- fallos-esperados-sin-excepciones: ok — `ReadMapObjects` returns null when unreadable, and `PointSpeech` says
  `MemoryUnreadable`, as for the doors (D6)
- god-module: ok — `PointSpeech` only selects; reading (`PeopleOfMap`), looks (`Looks`), names (`PersonNames`) and
  wording (`PersonSentence`, `Steps`) are their own modules
- solid: ok — a new kind of point plugs in at `PointsOfMap`, a `PointKind` entry and a `Category` row
- magic-address: ok — every offset is a named constant citing pret/pokeplatinum and the trace of step 1
- literal-speech-text: ok — every wording is a `MessageId` or a `PersonNameId`

## 4. Risks

- The offsets are the decompilation's, not yet seen in the Spanish ROM. Step 1 traces them before anything relies
  on them, on the hidden desktop ([the implementation notes](../../implementation/index.md)).
- Whether objects of the map just left stay in the array after crossing a connection: `mapHeaderID` filters them
  anyway; the trace says whether it's needed.
- The rename `PlaceSpeech` → `PointSpeech` touches the ST-19/25/26/30 tests; do it alone, green, in step 2.
- Size: the looks table is long (~280 ids, ~55 with a reviewed name). It is data, not logic; one unit test per
  kind of looks, and AC 10 is checked by ear.

## 5. Tests

- Scenarios: all of `tests/features/people.feature`, and the seven changed ones of
  `tests/features/categories.feature` (the story's delta).
- Fake game: `PlacesGame` gets a map object manager — `AddPerson(looks, x, z, facing, shown)`, `Walk`, `Turn`,
  `Remove` (clears "in use") — so the steps "the map has a girl …" write real records. The girl is `LASS`, the
  scientist `SCIENTIST_M`, the hiker `HIKER`, the Pokémon Center and Poké Mart as today. `FakeRom` gets bank 412.
- Units: `PeopleOfMapTests` (not in use, hidden, other map, the player, a thing, an unreadable record),
  `LooksTests` (a thing, a Pokémon, each known character, a reviewed name, beyond Jubilife), numbering
  (same name, order by initial column then row, kept while walking).

## 6. Steps

- [x] 1 — Trace: in BizHawk, from save state slot 3 in Twinleaf Town, read `FieldSystem`+0x38 and the records
  (status, local id, map, looks, facing, tiles) of every object, and once more after walking to Route 201. Write
  the confirmed layout in this plan's Implementation section and in `docs/implementation/`.
- [x] 2 — Refactor, green: `PlaceKind`/`PlaceKey`/`PlaceSpeech` → `PointKind`/`PointKey`/`PointSpeech`,
  `IPointOfInterest`, `Steps` out of `PlaceSentence`, `PointsOfMap`. Glossary: "point of interest". No behaviour
  changes; every test green.
- [x] 3 — Scenarios red: remove `@pending` from `people.feature` and update the seven `categories.feature`
  scenarios; add the fake map objects and the steps. Red for the right reason ("Personas" doesn't exist).
- [x] 4 — `Overworld`/`OverworldView` read the map objects (unit tests first).
- [x] 5 — `Looks`, `ReviewedPeople`, `PersonNameId`/`PersonNames` (Spanish and English), species bank in
  `RomVersion`; unit tests.
- [x] 6 — `PeopleOfMap`, `Person`, `PersonSentence`, numbering; `Category.People`; `GameSpeech` wiring. Scenarios
  green.
- [x] 7 — The reviewed names, proposed from the Spanish trainer classes ("Joven", "Chica", "Montañero",
  "Criapokémon", "Científico"…), for the user to check by ear (AC 10, 11).

## 7. Open questions

## 8. Decisions

- **D1** — Names by looks are proposed by the developer, from the game's Spanish trainer classes where one fits,
  and the user corrects them by ear at the end (AC 10) (user, technical grill).
- **D2** — Story characters the player hasn't been introduced to yet are heard by their looks, not their name:
  Cyrus "Hombre de pelo azul", Mars "Comandante Galaxia", Looker "Hombre de gabardina" (wording reviewed with the
  rest). Only the four of AC 6 are named (user, technical grill).
- **D3** — A thing is not a person: Poké Balls (ST-36), signposts, mailbox, berry soil and sprout, boulders, rocks,
  cut trees, vents, books, briefcase, snowball, doors, cave paintings, the unused furniture, `INVISIBLE`, the
  `DUMMY_`/`UNK_` ids, and every `PLAYER_*` looks other than `PLAYER_M` and `PLAYER_F`. A Pokémon is every
  species looks (Pikachu … Giratina, the Rotom forms as Rotom, the Distortion World lake guardians). Every other
  looks is a person.
- **D4** — "From Twinleaf Town to Jubilife City" is Twinleaf Town, Route 201, Lake Verity (both), Verity Lakefront,
  Verity Cavern, Sandgem Town, Route 202, Jubilife City, every building of those (ReviewedPlaces's maps, with their
  upper and lower floors) and the Route 218 gate to Jubilife City.
- **D5** — Numbers count the people shown at the press with the same name, ordered by initial tile, column then
  row. One the game shows later on the same map can shift the numbers; the story's maps don't do it while the
  player can press, so no more is kept.
- **D6** — Map objects that can't be read make the whole press say "memory unreadable", as the doors do, also in
  "Lugares": a list with a part missing would be wrong without saying so.
- **D7** — Only the core plan: the keys already reach `GameSpeech`, and the tool has no new key.

## 9. Implementation

- **Step 1 (trace, 2026-12-09).** The layout of section 1 holds in the Spanish ROM, field by field; it is in
  [map-objects](../../implementation/map-objects.md). Not traced: the crossing to Route 201 (the walk stayed in
  Twinleaf Town in two runs), so the `mapHeaderID` filter stays as designed. `localID` repeated once (a person and
  a thing); people didn't share one, so the key stays `localID`.
- **Step 2.** `PlaceKey.Position` is `PointKey.Id`. `IPointOfInterest` has `Say(view, language)` instead of
  `Sentence(player tile, naming)`: each point already knows its tile and its words, and `PointSpeech` needs only
  the sentence. `PlacesOfMap` stays and `PointsOfMap` wraps it. The glossary's "place" no longer lists "point of
  interest" among the words to avoid.
- **Step 3.** The `@pending` tag stays on `people.feature` until the close commit (delivery.md §3.2), so the story's
  scenarios run with `ACCESSIBLE_PLATINUM_RUN_PENDING=1`. No separate red run was made: the steps and the core were written
  together, so that the scenarios were seen green, not red (see the retro). The scenarios that say "the map has a girl …
  and no other person" stand on Lake Verity (a map with no connections, within the reviewed ones, D4) made up with the
  doors the scenario names: the made-up town of the other categories scenarios, Canalave City, is beyond Jubilife City, where
  the girl would be "Persona". `the player has chosen the category` shows an empty map first when none is shown, since
  the Background chooses before any map is. The categories scenarios changed are the delta's seven and an eighth, "The
  category keys say the memory can't be read", which pressed Shift+J to reach "Lugares".
- **Steps 4-6.** As designed. `Person` gets its words from a `PersonSentence`, built by `PointSpeech` with the
  `SpeciesWords` of `GameSpeech`; `PeopleOfMap` numbers by a `PersonCall` (species, looks name, kind), so two people with the
  same name are numbered, wherever the name comes from. `Looks.Of` decides thing, Pokémon, rival or person; its tables
  (things, species) and `PersonLooks` (a person's reviewed name by looks) are data. `PointsOfMap` also fails on unreadable
  map objects (D6). Unit tests: `PeopleTests` (things, looks of a person, objects not shown or not in use, unreadable
  objects).
- **Step 7.** The names are in `PersonNames` (generated from a table of looks, Spanish and English); the person looks with
  no name there say "Persona". They are proposals to correct by ear (AC 10), and the species bank 412 is the
  decompilation's: neither AC 10 nor AC 11 is checked yet.

- **Deviations found by the reviews.** `ReviewedPeople` reviews more maps than D4 lists, on purpose (the user kept them): the
  Union Room (466), the basements of the Pokémon Centers of Jubilife City and Sandgem Town (474, 485), the second floor of
  the southwest house of Jubilife City (517) and the upper floors of the Global Terminal (567, 568). The planned `LooksTests`,
  `PeopleOfMapTests` and numbering units became `PeopleTests` (things, looks of a person, objects not shown or not in use,
  unreadable objects); known characters, species, beyond Jubilife City and numbering are covered by the scenarios. The map
  objects are read by `MapObjects`, which `OverworldView` calls. A person the game stops showing is forgotten at the next
  frame (`PointSpeech`), not at the next press; a facing the game doesn't have isn't said.

## 10. Review

Two reviews over the diff from `main`, each run by a sub-agent; findings not yet decided.

| # | Source | Kind | Where | Finding | Proposed action |
|---|---|---|---|---|---|
| 1 | spec | hard | `PointSpeech.cs:57-66` | AC 4: the selected key stays when its person stops being shown; if they come back (same `localId`) J and L go on from them, not from the nearest. The scenario can't tell (one person left). | Clear `_selected` when its key isn't in the list; give the scenario a third person. |
| 2 | standards | hard | `OverworldView.cs` (`ReadMapObjects`, 17 constants) | god-module: the view reads doors, land and now the map objects' layout. | Extract a `MapObjects` reader, as `PlacesOfMap` does. |
| 3 | standards | hard | `PersonSentence.cs:17` | solid I: takes the whole `OverworldView` for `SavedGame` and `Player`. | Pass those two. |
| 4 | standards | hard | `PeopleOfMap.cs:39` | A comment says "characters"; the glossary avoids that word. | "the people the player knows". |
| 5 | spec | judgement | `ReviewedPeople.cs` | Goes beyond D4: the Union Room (466), the Pokémon Centers' basements (474, 485), the Jubilife house's 2nd floor (517), the Global Terminal's upper floors; people there get reviewed names, not "Persona". Not recorded in the plan. | Keep and record, or cut to D4's list. |
| 6 | spec | judgement | `PersonSentence.cs` | A facing outside 0-3 is said as "mirando a la derecha". | Say the steps only. |
| 7 | spec | judgement | `people.feature` | No scenario moves a numbered person; none runs T, a held key or the start menu with people. | Add a numbered person who walks; the ST-26 key scenarios cover the rest. |
| 8 | spec | judgement | plan, section 9 | `LooksTests`, `PeopleOfMapTests` and numbering units became one `PeopleTests`; known characters, species, beyond Jubilife and numbering have no unit test (scenarios cover them). | Record in Implementation. |
| 9 | spec | judgement | story delta / `categories.feature` | The delta lists seven changed scenarios, the diff changes eight; several reach "Lugares" with `Shift+L, Shift+L` instead of the choose step. | Add the eighth to the delta; prefer the choose step. |
| 10 | standards | judgement | `PeopleTests.cs` | Builds the session by hand, not from the one place. | Share a helper. |
| 11 | standards | judgement | `Looks.cs:18-21`, `PeopleOfMap.cs:12` | Unnamed game ids (148, 0/97/99/140, 255). | Name and cite them. |
| 12 | standards | judgement | `Category.cs:11`, `PointsOfMap.cs:13` | `All` lists its kinds by hand; `PersonSentence` is threaded through `PointsOfMap`. | Derive `All`; move the composition to `GameSpeech`. |
| 13 | standards | judgement | several | Names that still say "place" for points (`_places`, `places`, `PlaceNumbered` for people), a raw tuple repeated, `Person.Say` and `SpeciesWords` only forward, the facing switch twice, `PersonNames` public, some comments say what. | Tidy; or leave. |

Outcomes: 1 fixed (`PointSpeech` forgets a selected person the game stops showing at the next frame; a scenario selects the
second of three, makes them leave and come back, and hears the nearest) — the user chose "start again from the nearest". 2, 3
and 4 fixed (`MapObjects` reads the objects, `OverworldView` only points to them; `PersonSentence` takes the saved game and the
player's tile). 5 kept and recorded (the user chose to keep the extra maps). 6 fixed (a way the game doesn't have isn't said).
7 fixed for the numbered person who walks (scenario added); the key scenarios of ST-26 stay as they are. 8 and 9 recorded
(the story's delta lists the eighth changed scenario and the two new ones). 10, 12 and 13 left as they are: `PeopleTests`
builds its session as `HiddenPathsTests` does; `Category.All` and the point kinds are listed by hand as the other categories
are; the names that still say "place" are the ones of ST-19 to ST-30 and renaming them would touch their plans. 11 fixed for
the ids of `Looks`; the player's local id stays named in `PeopleOfMap`. The user decided 1, 5 and 6; the rest was left to the
developer ("decide tú").

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the map object layout is read from the decompilation and left to the trace of step 1.
- Gates: `scripts/sanchin check`.
- Friction: quoting `awk` through PowerShell → wsl.exe; scripts in the scratchpad instead.

### Delivery

- Corrections: the user chose, on the reviews, that a selected person who is no longer shown and comes back starts again
  from the nearest, that the extra maps stay reviewed, and that an unknown way of looking isn't said.
- Repeated questions: none.
- Escaped: the selected person staying selected while not shown (found by the spec review); the made-up town of the other
  categories scenarios (Canalave City) is beyond Jubilife City, so the people scenarios needed another host map (Lake
  Verity). The scenarios were never seen red: the steps and the core were written together. AC 10 and 11 (names by ear, and the
  species bank 412 in the real ROM) are not checked.
- Gates: `dotnet format`, `dotnet test`, `scripts/sanchin check` (the five older plans that cite `PlaceSpeech.cs` still have to be listed as
  legacy in the adapter by the user, who chose to do it).
- Friction: Git Bash rewrites paths for `wsl.exe`, so every command ran from a script in the scratchpad through PowerShell;
  the trace of Route 201 never left Twinleaf Town in two runs; a broad `Stop-Process` on EmuHawk was refused (it would have
  closed the user's own BizHawk).

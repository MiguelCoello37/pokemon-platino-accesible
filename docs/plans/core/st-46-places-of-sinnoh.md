# Plan — Every place of Sinnoh has its name (ST-46)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-46 — Hear the places of the whole game by their names](../../stories/st-46-places-of-sinnoh.md) · **Other plans:** none; the
tool and the launcher don't change.

## 1. Current state

- `DoorNames.Of(from, to)` picks the first rule that applies: a pair, a room, a way back, then what the two
  maps are (`src/AccessiblePlatinum.Core/DoorNames.cs:9-56`).
- `ReviewedPlaces` holds the names seen from outside, the rooms and the pairs, up to Jubilife City
  (`ReviewedPlaces.cs:55-108`). Beyond it a door is "Edificio", "Cueva" or "Puerta" (`DoorNames.cs:59-65`).
- Gates and ways out that say where they lead are one `PlaceNameId` each, `GateToRoute218`, `ExitToRoute203`
  and so on (`PlaceNames.cs`).
- `ConnectionNames` already gives every route, city and area outside its `PlaceNameId` (`ConnectionNames.cs:11`).
- `DoorPlaces` numbers the places of a map whose names are equal (`DoorPlaces.cs:31-37`), and `PlaceSentence`
  words a `PlaceNameId` (`PlaceSentence.cs:24-39`).
- `MapKinds` has a kind for every map with doors (`PlacesTests.cs`, `EveryMapADoorLeadsToHasAKind`).

From the game's data (pret/pokeplatinum, commit `79f40c4`, counted 2026-12-11):

- 165 maps are seen from outside with no reviewed name, besides Pokémon Centers and Poké Marts; some are unused.
- About 25 gates have two sides outside.
- Rooms on the same floor with a name of the game's are few; the rest stay "Puerta".

## 2. Design

**A name with a destination.** `DoorNames.Of` returns `DoorName(PlaceNameId Name, PlaceNameId? To)`. `GateTo`
and `ExitTo` take the destination; every other name has none. A `PlaceNameId` converts to a `DoorName`, so the
connections' places don't change. Two places are numbered together only when name and destination are equal.

**Wording of "to".** `PlaceNames` holds, per language, the phrase to each destination ("a la ruta 208",
"a Ciudad Corazón", "al Jardín Trofeo"; "to Route 208"), and `GateTo` and `ExitTo` are "Caseta {0}" and
"Salida {0}". The pair ids of today go away. The way back from a room (`ExitToJubilifeTv`,
`ExitToThePokemonCenter`) takes the same shape.

**Gates, one row each.** `ReviewedGates`: gate map → its two sides. A door from one side to the gate is
`GateTo` the other side; a door of the gate to an outside map is `ExitTo` that map. It replaces `Pairs` for
gates. A gate with the same area on both sides (the south gate of the Cycling Road) says that area both ways.

**Ways out that say where.** A set of maps whose doors to the outside are `ExitTo`: Oreburgh Gate, Ravaged
Path, Eterna Forest, Wayward Cave, and every map with a way outside of Mt. Coronet and Victory Road (D1).

**Seen from outside.** `ReviewedPlaces` gets a row for every map a door outside leads to: its name, or
`House`. A building or cave the game gives no name has its row too, as `Building` or `Cave`. Pokémon Centers
and Poké Marts keep coming from `MapKinds`. The `Building`/`Cave` fallback stays for doors inside natural areas
not listed.

**Wording.** Names stay in the project's tables (ST-47, D3). English from the decompilation's texts, Spanish
from the same message of the player's ROM; only names are copied, never other game text. A name comes from the
building's sign, else from what the game's people or the area call it.

## 3. Constitution checklist

- atdd: ok — the three scenarios of the delta go red first (step 2)
- core-puro: ok — core tables and logic only
- adaptadores-finos: n/a — the tool doesn't change
- lenguaje-del-dominio: ok — "place" as in the glossary
- fallos-esperados-sin-excepciones: n/a — nothing new is read from memory or the ROM
- god-module: ok — `ReviewedGates` holds the gates, `ReviewedPlaces` the places, `PlaceNames` the texts
- solid: ok — a new place or gate is a table row
- magic-address: ok — map numbers are named or commented, with their source
- literal-speech-text: ok — every name is a `PlaceNameId` with its text per language

## 4. Risks

- A name read wrong from the data is a bug later (criterion 6).
- Some maps counted as seen from outside are unused or never reached; they get a row and no care.
- Gates and caves not found by their map's name: step 1 lists every map with two ways outside and checks it.
- `sanchin check` may reject earlier plans whose cited lines move; if so, they go to the adapter's `legacy`
  list with a comment, as before (ask the user).

## 5. Tests

- Scenarios of `tests/features/places.feature` (the story's delta): the three `@pending` of ST-46; remove
  "Beyond Jubilife City the names are generic". The ones of ST-19 stay green.
- Units in `PlacesTests`, over every door of `GameDoors`: every destination seen from outside has a row
  (criterion 6); every `GateTo` and `ExitTo` has a destination with its phrase; each `ReviewedGates` row has a
  door on each side; every `PlaceNameId` has its text in es, en and the fallback.

## 6. Steps

- [x] 1 — List from the data every destination seen from outside, gate, cave with ways out and named room,
  with its name in both languages.
- [x] 2 — Scenarios red, with the steps of `PlacesSteps`.
- [x] 3 — `DoorName` with a destination and its wording, replacing the pair ids (unit tests first; the suite
  stays green).
- [x] 4 — `ReviewedGates` and the maps whose ways out say where (unit tests first).
- [x] 5 — The rows of `ReviewedPlaces` and their texts (the every-destination test first). Scenarios green.
- [x] 6 — `scripts/sanchin check`; by ear with the user in Oreburgh City (criterion 7).

## 7. Open questions

## 8. Decisions

- **D1** — Mt. Coronet and Victory Road are each one cave: every way outside from any of their maps says where
  it leads (criterion 5).
- **D2** — The outside of Mt. Coronet is told by its slope: "Salida a la ladera norte" and "Salida a la ladera
  sur" ("Exit to the north slope", "Exit to the south slope"). The game calls both "Monte Corona" (user).
- **D3** — Wayward Cave's two ways out, both to Route 206, are "Salida a la ruta 206 1" and "2" (user).
- **D4** — Only the core plan.

## 9. Implementation

- The rows of `ReviewedPlaces` and the texts were generated once from the decompilation and the player's ROM
  by throwaway scripts; names come from the signs, else from the area's name.
- Gate sides and the ways that say where are in `ReviewedGates`; `DoorName` carries the destination.
- The only new room is the Hall of Fame ("Hall de la Fama"); its way back is "Puerta", as the hallway has no name.
- Four rows of two ST-19 scenarios said the generic names that criteria 2, 4 and 5 replace; they changed
  and are in the story's delta (`~`), which didn't list them.
- The removed outline stays tagged `@deprecated`.

## 10. Review

- Reviewed inline by the developer (no sub-agents): the door names of every map, dumped in Spanish and read.
- (standards, fixed) `ReviewedGates` stated twice which doors say where they lead.
- Criterion 7 (by ear): checked by the user.

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the story didn't say how to tell apart ways out to areas with one name, or two to one route (D2, D3).
- Gates: `scripts/sanchin check`.
- Friction: the `sanchin:tech-lead` skill doesn't load in the Windows app; read from WSL's marketplace copy.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: the story's delta didn't list the ST-19 rows that said the generic names its criteria replace (four rows).
- Gates: `dotnet format`, `dotnet test`, `scripts/sanchin check`, `scripts\windows-checks.ps1`.
- Friction: the session was asked for "la 50", which doesn't exist; the story meant was ST-46.

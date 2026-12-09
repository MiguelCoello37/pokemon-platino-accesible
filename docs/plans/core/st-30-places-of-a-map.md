# Plan — The places of a map are found in one module, and their speech only says them (ST-30)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-30 — Which places a map has is found apart from how they are said](../../stories/st-30-places-of-a-map.md) ·
**Other plans:** none; the tool doesn't change

## 1. Current state

- `PlaceSpeech.TryReadMap` (`src/AccessiblePlatinum.Core/PlaceSpeech.cs:103-129`) reads the overworld, then the
  map's doors (`OverworldView.ReadDoors`, `:120`) and which hidden paths are still hidden
  (`HiddenPaths.StillHiddenFrom`, `:120`), and joins doors and connections into one list
  (`MapPlaces.Of(...).Concat(MapConnections.Of(...))`, `:127`). A new kind of place would edit this line and the
  read before it.
- `PlaceSpeech.Press` (`:42-76`) filters by category, orders by steps, kind and position (`:49-55`), and keeps the
  selected `PlaceKey`. `PressCategory` (`:83-98`) counts the category's places. Neither names a kind.
- `PlaceSentence.Name` (`src/AccessiblePlatinum.Core/PlaceSentence.cs:40`) chooses the numbered wording with
  `place.Key.Kind == PlaceKind.Connection ? AccessNumbered : PlaceNumbered`: an `if` on a kind inside what is
  said, which a kind that is numbered differently would edit.
- `MapPlaces` (renamed `DoorPlaces` by this story) makes places from doors; `MapConnections`
  (`src/AccessiblePlatinum.Core/MapConnections.cs:10`) from connections. Only `PlaceSpeech` calls them.
- `Category` (`src/AccessiblePlatinum.Core/Category.cs:11-15`) already holds kinds as rows; `PlaceKind`
  (`src/AccessiblePlatinum.Core/Place.cs:7-11`) is the list of kinds.

## 2. Design

- New core module `PlacesOfMap` (`src/AccessiblePlatinum.Core/PlacesOfMap.cs`), static:
  `IReadOnlyList<Place>? Read(OverworldView view)` — every place of the view's map, in every category; **null
  when the map's memory can't be read** (its doors or the land of a hidden path), as `HiddenPaths.StillHiddenFrom`
  and `OverworldView.ReadDoors` already say it. It reads the doors and the still-hidden paths and concatenates
  the places of each kind. It is the one place a new kind adds a line to (criterion 1).
- `MapPlaces` is renamed `DoorPlaces` (D1): beside `PlacesOfMap`, "map places" would say the wrong thing.
  `MapConnections` keeps its name.
- `Place` carries the wording of its number: a new constructor parameter `MessageId numbered`, given by the module
  that makes it — `DoorPlaces` passes `PlaceNumbered`, `MapConnections` passes `AccessNumbered`. `PlaceSentence`
  uses `place.Numbered` and no longer names a kind (D2).
- `PlaceSpeech.TryReadMap` keeps reading the overworld (it decides "not now" and follows the map) and then calls
  `PlacesOfMap.Read(read)`; null is said as `MemoryUnreadable`, as today. It no longer reads doors or hidden paths
  and no longer names a kind. Its summary comment drops "doors and connections".
- Ordering by kind (`ThenBy(place.Key.Kind)`) stays in `PlaceSpeech`: it orders by the enum's order, so a kind added
  at the end sorts after the others without editing it.

**A kind such as people (criterion 2)** would change only:

1. `Place.cs` — a `PlaceKind.Person` entry.
2. `Category.cs` — the category that holds it (a row, and `All` lists it), with its `MessageId` name and empty
   message in `MessageId.cs` and `Messages.cs`.
3. A new `MapPeople.cs` that makes people's places, with their numbered wording, and whatever reader of the
   overworld it needs.
4. `PlacesOfMap.cs` — one more list in the concatenation.

`PlaceSpeech.cs`, `PlaceSentence.cs`, `GameSpeech.cs` and `GameSession.cs` aren't edited.

Why not an interface per kind of place (`IPlaceFinder` with one implementation each, registered in a list): there
are two kinds today, each a static function of the map; a list of three lines in `PlacesOfMap` is the table the
[solid](../../architecture/standards/solid.md) standard asks for, and an interface would add a type with no
behaviour of its own.

## 3. Constitution checklist

- atdd: n/a — nothing the player hears changes; the scenarios of `places.feature`, `connections.feature` and
  `categories.feature` check it stays so (criterion 3)
- core-puro: ok — `PlacesOfMap` is core, reads only through `OverworldView`
- adaptadores-finos: n/a — the tool doesn't change
- lenguaje-del-dominio: ok — "place", "map", "door", "connection" and "hidden path" are in the glossary;
  `PlacesOfMap` and `DoorPlaces` say them
- fallos-esperados-sin-excepciones: ok — `PlacesOfMap.Read` returns null for memory that can't be read, and
  `PlaceSpeech` says `MemoryUnreadable` for it, as today
- god-module: ok — `PlaceSpeech` loses finding places; `PlacesOfMap` has only that
- solid: ok — a new kind of place plugs in at `PlacesOfMap`'s list, a `PlaceKind` entry and a `Category` row;
  `PlaceSentence` no longer branches on a kind (D2)
- magic-address: n/a — no address is added or moved
- literal-speech-text: n/a — no text is added; the numbered wordings stay `MessageId`s

## 4. Risks

- Memory unreadable **after** the overworld was read (the doors' table, or a hidden path's land) is said today at
  `PlaceSpeech.cs:120-124`. `HiddenPathsTests.LandThatCantBeReadIsSaidAndTheSelectionStays` covers the land; no
  test covers the doors. Step 1 adds one, before moving the code, so it is green before and after.
- `Follow` must still run before the places are read, so a new map clears the selection even when its doors
  can't be read (`PlaceSpeech.cs:119`).

## 5. Tests

- Every scenario of `places.feature`, `connections.feature` and `categories.feature`, and `HiddenPathsTests`,
  unchanged (criterion 3).
- New: in the acceptance project, beside `HiddenPathsTests`, a test that J, K or L on a map whose doors' table
  can't be read says "No puedo leer la memoria del juego". It goes through `GameSession`, so it holds across the
  move.

## 6. Steps

- [x] 1 — The doors-unreadable test, green on today's code. `dotnet test` green.
- [x] 2 — `Place` takes its numbered wording; `MapPlaces` renamed `DoorPlaces`; `PlaceSentence` uses
  `place.Numbered`. `dotnet test` green.
- [x] 3 — `PlacesOfMap.Read`, and `PlaceSpeech.TryReadMap` through it. `dotnet test` and `scripts/check` green.

They fit in half a day.

## 7. Open questions

None.

## 8. Decisions

- **D1** — `MapPlaces` becomes `DoorPlaces`: it makes places from doors only, and `PlacesOfMap` beside a
  `MapPlaces` would read as the same thing. Internal, called from one place.
- **D2** — The wording of a place's number travels with the place, set by the module that makes it, instead of
  `PlaceSentence` branching on the kind: otherwise a kind numbered its own way would edit what is said, which
  criterion 2 forbids.
- **D3** — No interface per kind of place: see §2, "Why not".

## 9. Implementation

- Built as designed. The doors-unreadable test (`HiddenPathsTests.DoorsThatCantBeReadAreSaidAndTheSelectionStays`)
  makes the last door's last byte unreadable (`PlacesGame.SetDoorsReadable`): pointing the doors to nowhere, as
  the map matrix test does, made the overworld itself unreadable and said "Ahora no", not the memory message.
- Files changed for a kind such as people, as listed in §2, still hold: `PlaceSpeech`, `PlaceSentence`,
  `GameSpeech` and `GameSession` have no kind in them.

## 10. Review

No hard findings. Source `generic-*` found nothing beyond what these two reports hold.

| # | source | kind | where | finding | action / outcome |
|---|---|---|---|---|---|
| 1 | standards-core | judgement | `PlacesOfMap.cs:19-21`, `Place.cs` `PlaceKind`, `Category.cs` | A new kind still adds a line, an enum entry and a row. | justify: they are the table the solid standard asks for (§2, D3); `PlacesOfMap` is the one composition point of kinds |
| 2 | standards-core | judgement | `PlacesOfMap.cs:11` | Takes the whole `OverworldView`. | justify: `HiddenPaths.StillHiddenFrom` already takes it; a narrower type would add one with no other user |
| 3 | standards-core | judgement | `Place.cs` `Numbered` | A place carries which wording says its number. | justify: D2; looking it up from the kind would put back the `if` on a kind the story removes |
| 4 | standards-core | judgement | `PlaceSpeech.cs:53` | Orders by `Key.Kind`, the enum's order; the story says speech doesn't name kinds. | justify: it orders by the enum's value without naming a kind (§2, last bullet); a new kind sorts after the others |
| 5 | standards-core | judgement | `DoorPlaces.cs:36`, `MapConnections.cs:22-23` | Two ways of numbering repeated names. | justify: already so before this story, out of its scope |
| 6 | standards-core | judgement | `PlacesGame.cs` `DoorKind` | Constant with no source for its index. | fix: the comment names the order of the events the fake writes |
| 7 | spec | judgement | story criterion 2 | The story names "the kinds, the category and the module"; the plan also lists `MessageId.cs`, `Messages.cs` and a new `MapPeople.cs`. | justify: the category's name and the maker of the places are part of "the category that holds it" and "a kind"; the speech isn't edited, as the criterion ends |
| 8 | spec | judgement | `PlaceSentence.cs:30-38` | Names that read the saved game switch on `PlaceNameId`; a person's name might edit it. | justify: unchanged by this story; a person's name is a decision of the story that adds people |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/check`.
- Friction: the fake for a doors table that can't be read took a second try: pointing it to nowhere made the whole overworld unreadable.

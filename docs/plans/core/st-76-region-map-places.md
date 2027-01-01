# Plan — the core lists the region map's places and takes the cursor to one (ST-76)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-76 — Find a place of the region map with J and L, and take the cursor to it](../../stories/st-76-region-map-places.md)

## 1. Current state

- `RegionMapScreen.Find` (`src/AccessiblePlatinum.Core/RegionMap/RegionMapScreen.cs:42`) gives the square under the cursor, or a
  null square while the game writes it, and then not even where the cursor is.
- `RegionMapSpeech.AfterFrame` (`src/AccessiblePlatinum.Core/RegionMap/RegionMapSpeech.cs:31`) says each square the cursor
  settles on, and stops the speech on one with no name: on the way of Shift+G it would cut "Caminando hasta…".
- With the region map open, J, K, L, G, Shift+G and the category keys go to `PointSpeech`
  (`src/AccessiblePlatinum.Core/GameSpeech.cs`), which finds no overworld and says "Ahora no"
  (`src/AccessiblePlatinum.Core/Map/PointSpeech.cs:208`). Its category and selection stay as they were.
- `Category` (`src/AccessiblePlatinum.Core/Map/Category.cs:9`) sorts points of the overworld by their kind, and
  `Walking` (`src/AccessiblePlatinum.Core/Walk/Walking.cs:11`) walks over tiles, doors, water and lifts: neither fits a grid
  with no walls.
- `FlyDestinations.TryReadAt` (`src/AccessiblePlatinum.Core/RegionMap/FlyDestinations.cs:35`) reads the whole list for one square.
- `IPad.Hold` (`src/AccessiblePlatinum.Core/IPad.cs:13`) already holds a direction, or none, and leaves A and B to the
  player.
- **Everything the list needs is in memory while the map is open**, but the names: the block list, the main matrix's map
  headers and which hidden places are revealed. The names are bank 433 of the ROM, by the number each map header keeps;
  the table of headers is in the game's fixed code ([the region map](../../implementation/region-map.md#the-list-of-places-planning-of-st-76-2026-12-30)).
  With them, the player's ROM gives 63 names over 182 squares.

**The tool doesn't change**: the keys are bound, and `BizHawkPad` holds the directions.

## 2. Design

### Reading the places

- `RegionMapView` gains the cursor's square as a `Tile`, there also while the square is null, and the addresses the places
  are read from: the matrix, the block list, the fly destinations, and the revealed flags. `RegionMapScreen` stays the only one
  that knows `TownMapAppData`.
- `FlyDestinations.TryRead` (replaces `TryReadAt`) reads the list once; its `At(header, column, row)` matches as today.
- `RegionMapNames` (new): the number of a square's name, from its map header and the table of headers. A header 0 is one of
  the thirteen squares out of the matrix, as `LoadMapName` has them: (20,12) is the gate of the Battle Frontier, the rest
  Mt. Coronet.
- `RegionMapBlocks` (new, static) gives the squares with a name the game shows: each block with no hidden flag or with a
  revealed one, with its `Tile`, name number, map header, signpost type and `FlyDestination`. Null when anything can't be read.
- `RegionMapPlace` (new): a name number, its squares and an optional number; `NearestSquare(cursor)`. **Squares with the
  same name are one place**, even with two map headers, as Route 210's, or apart, as Route 211's (D1).
- `RegionMapCategory` (new), one row each, as `Category`:

| Category | Squares | Shown in |
|---|---|---|
| `FlyDestinations` | a destination that can be flown to now | Fly's map |
| `CitiesAndTowns` | signpost type 0 | all |
| `Routes` | signpost type 1, but the Eterna Forest and Seabreak Path | all |
| `OtherPlaces` | the rest | all |
| `All` | every one | all |

  A row filters squares and then groups them, so Route 221 in "Destinos de vuelo" is its one square. In that category alone,
  the two squares of the League are two places, numbered from top to bottom; with only one that can be flown to, it is one
  with no number. The two exceptions of the routes are `OutdoorMaps.EternaForestOutside` and `OutdoorMaps.SeabreakPath`.

### What the keys do

- `RegionMapPlacesSpeech` (new) keeps the category and what is selected (the name and its number), and answers J, K, L, G,
  Shift+G and the category keys, all interrupting. It reads the places at each press, not each frame.
- Order: the steps from the cursor to the nearest square of each, then its row, then its column (D2).
- When the map appears it takes the first category shown in it, with nothing selected. The overworld's are `PointSpeech`'s
  and aren't touched.
- Words: `Joined` with the name and `Steps.To`; `RegionMapNotVisited` around the name when the nearest square's destination
  is a town that can't be flown to; `PlaceNumbered` for the League; `WayHere`, `WalkingTo` and `AllCategory` as they are.
  A category with nothing says its name and 0. Places or a name that can't be read are `MemoryUnreadable`.

| New `MessageId` | es | en |
|---|---|---|
| `FlyDestinationsCategory` | Destinos de vuelo | Fly destinations |
| `CitiesAndTownsCategory` | Ciudades y pueblos | Cities and towns |
| `RoutesCategory` | Rutas | Routes |
| `OtherPlacesCategory` | Otros lugares | Other places |

### The cursor's way

- `CursorWay` (new) holds the pad to one square, fixed when it starts. After each frame, from the cursor alone:

| Frame | Pad | Said |
|---|---|---|
| The column differs | left or right | nothing |
| Only the row differs | up or down | nothing |
| On the square, which isn't settled | no direction | nothing |
| On the square, settled | released | `Arrived`, without interrupting |
| The player holds a direction | no direction until they let go, then released | `Stopped`, interrupting |
| Shift+G again | released | `Stopped`, interrupting |
| No view | released | nothing |

- Sideways first, then up or down, never diagonally: the order the steps are said in (D3). Never `run`: B closes the map.
- The cursor takes the new square in the first frame of a move and the game reads no arrow until the move ends, so changing or
  letting go of the arrow in the next frame never oversteps (traced: a square every six frames).
- **It is quiet** from the start until the square where it ended is settled, stopped or not. Meanwhile `RegionMapSpeech` keeps
  the square, so T is right, and neither says it nor stops the speech (D4).
- There is no limit of frames: while the magnifier opens or closes the game takes no arrow, and the way goes on after (D5).

### Where it plugs in

- `RegionMapSpeech.AfterFrame` reads the view once and gives it to `CursorWay` and to `RegionMapPlacesSpeech`.
- `RegionMapSpeech` also implements the interfaces of the keys, which `GameSpeech` asks of the screen on view
  ([ST-96](st-96-screens-by-registering.md)); `Place`, `Way`, `Walk` and `Category` of `GameSpeech` don't change:

  | Interface | Member | Keys |
  |---|---|---|
  | `IGoesThrough` | `Press(Direction)` | J, K, L |
  | `ILeadsTheWay` | `Way()`, `Walk()` | G, Shift+G |
  | `IHasCategories` | `Category(Direction)` | the categories |

  It hands them to `RegionMapPlacesSpeech`. A null answer lets the key go on to the overworld's places, so the map never gives one.
- `GameSpeech`, the composition point: only what the region map's entry is built with, the pad and the words.
- `AddressTable` gains `MapHeaders`, `0x020E60B0`. The bank of the names is the one `MetTexts` already has.

### For ST-77

Its description after "Has llegado" hangs from the end of the quiet, and its blocks from `RegionMapBlocks`.

## 3. Constitution checklist

- atdd: ok — the rule "The places and the cursor's way"; NUnit only for what the scenarios can't show
- core-puro: ok — only `IMemory`, `IRom`, `IPad` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "square", "fly destination" and "category" are in the glossary; `category` gains the region map's
- fallos-esperados-sin-excepciones: ok — what can't be read is null and is said as `MemoryUnreadable`
- solid: ok — new modules and rows; only the composition point, the version's table and the map's own readers are edited
- god-module: ok — reading, grouping, choosing and moving the cursor are apart
- magic-address: ok — the table of headers in `AddressTable`; offsets, squares and lengths named and cited
- literal-speech-text: ok — message ids; the names are the game's

## 4. Risks

- **Not traced yet**: the matrix's pointer (`+0x30`) and the revealed flags (`+0x02`) come from the decompilation, between fields
  that were traced; and the cursor held by the project was never seen. Step 1 traces both before any code.
- **The pad is shared** with `Walking`. Opening a map ends a walk, which releases the pad once, before any way starts.
- **A while the cursor is on its way** is the player's: over a city that can be flown to, it flies there.
- **ST-92 is in progress** and edits `Walking` and one line of `GameSpeech`. This plan doesn't touch `Walking`.
- Hidden places, Pal Park and the League can't be reached in the player's saves: they rest on the decompilation and on the fake.

## 5. Tests

The scenarios of the rule "The places and the cursor's way" of `tests/features/region-map.feature`; its `@pending` comes off at
close, and the descriptions' stays. With:

- `RegionMapGame`: the block list, the matrix, the table of headers and bank 433, from the squares it already has; the signpost
  type from their kind. Each frame it moves the cursor by `FakePad.GameDirection`, with the frames traced, so the fake never obeys
  sooner than the game.
- Steps: "the player has chosen the map category", "the region map closes", "the cursor's way ends", "the player presses … after the
  cursor has moved 2 squares", "the cursor is on", "the cursor stays where it was", "Fly's map is still open". The keys' steps
  are `PlacesSteps`' and `WalkSteps`'.

NUnit, `RegionMapPlacesTests`: two headers with one name are one place; Mt. Coronet and the gate, out of the matrix; the Eterna Forest
and Seabreak Path aren't routes; a hidden place once revealed; the League with one square that can be flown to has no number, and in
"Todos" is one place; two places as far as each other; a block list, a matrix or a name that can't be read. `CursorWayTests`: never B
nor A; over squares with no name nothing stops "Caminando hasta…"; stopped on one, "Parado" isn't cut; an arrow still held after
stopping moves nothing; closing releases the pad; the messages in English.

By ear, criterion 13. The slot it names is no longer that one: on 2026-12-30 slot 2 is outdoors in Solaceon Town with a Staraptor that
knows Fly. Look at it again first.

## 6. Steps

- [ ] 1 — A hidden trace from a copy of a slot with Fly: the matrix, the flags, the blocks and the table of headers against the
  names on screen; and an arrow held over several squares, turned and let go, frame by frame. Correct the note if it differs.
- [ ] 2 — The fake and the steps; the scenarios run, filtered to the rule, and are red because the keys say "Ahora no".
- [ ] 3 — `RegionMapView`, `FlyDestinations`, `RegionMapNames`, `RegionMapBlocks`, with their tests; ST-75's scenarios stay green.
- [ ] 4 — `RegionMapPlace`, `RegionMapCategory`, `RegionMapPlacesSpeech` and the messages: J, K, L, the categories and G green.
- [ ] 5 — `CursorWay`, the quiet of `RegionMapSpeech` and its entry in `GameSpeech`: every scenario of the rule green.
- [ ] 6 — The glossary's `category`, both copies of the user guide, and the tool heard in the trace kit (`-Tool`) in the three maps.
- [ ] 7 — The check by ear with the user, with the new DLLs in their install.

They fit the 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — A place is a name, not a map header: the player hears one "Ruta 211", and two entries that sound the same couldn't be told
  apart. The nearest of its squares is the one counted.
- **D2** — Two places as far as each other go from top to bottom and then from left to right, so L and J always give the same order.
- **D3** — The cursor goes in two straight stretches. Diagonally it would take at most some two seconds less on the longest way, and
  `IPad` would have to hold two directions for this alone.
- **D4** — The quiet belongs to the way and not to each message: any square on the way, with a name or not, would cut what is being said.
- **D5** — The way has no "No hay camino": the grid has no walls, and what delays the cursor is the magnifier, which ends by itself. The
  player can always stop it.

## 9. Implementation

## 10. Review

## 11. Retro

### Planning

- Corrections: none from the user.
- Repeated questions: none.
- Escaped: the story's check by ear names a save state's slot, which had changed; no other finding.
- Gates: `scripts/sanchin check`.
- Friction: the user was away from home, so no new save state could be made; the traces the design rests on are step 1.

### Delivery

- Corrections:
- Repeated questions:
- Escaped:
- Gates:
- Friction:

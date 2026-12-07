# Plan — The core says the places of the map and goes through them (ST-19)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-19 — Go through the places of the map with J and L](../../stories/st-19-places.md) · **Other plans:** [tool](../tool/st-19-places.md)

**Draft.** The story went back to the product owner on 2026-12-08 with the doubts this
plan found. The facts of §1 and the design hold whatever the answers; §7 says what waits.

## 1. Current state

- `GameSession.Press` knows two shortcuts, T and C
  (`src/AccessiblePlatinum.Core/GameSession.cs:56`).
- The only reader of the overworld is `StartMenu`, through `AddressTable.ScreenData`
  (`src/AccessiblePlatinum.Core/StartMenu.cs:51`). Nothing reads the map or where the
  player stands.

### How the game keeps the doors

Read in `pret/pokeplatinum` (commit `79f40c4`: `include/field/field_system.h`,
`include/location.h`, `include/struct_defs/events.h`, `src/map_header_data.c`,
`src/overlay005/fieldmap.c`, `include/savedata.h`, `include/savedata_misc.h`):

| Structure | Field | Offset |
|---|---|---|
| `FieldSystem` | `saveData`, `mapHeaderData`, `location` (pointers) | `0x0C`, `0x14`, `0x1C` |
| `Location` | `mapHeaderID`, `x`, `z` (4 bytes each): the map and the player's tile | `0x00`, `0x08`, `0x0C` |
| `MapHeaderData` | how many bg, object, warp and coord events (4 bytes each) | `0x00` |
| | where each kind starts (pointers; 0 when there are none) | `0x10` |
| | the events: each kind is its count (4 bytes), then its entries | `0x20` |
| events | size of a bg, object, warp and coord event | `0x14`, `0x20`, `0x0C`, `0x10` |
| `WarpEvent` | `x`, `z`, `destHeaderID`, `destWarpID` (2 bytes each) | `0x00` |
| `SaveData` | the body; the page of `MiscSaveBlock`, number 10: its `pageID` and `location` | `0x14`; `0x200C4`, `0x200CC` |
| `MiscSaveBlock` | `rivalName`: up to 8 characters, ended by `0xFFFF` | `0x724` |

- A door is a warp event. Outdoors the tiles count across all Sinnoh; indoors, from the
  room's corner. The map's number and its events change in the same frame.
- The player enters a building by stepping into its door's tile, and leaves by standing
  on the exit's tile and pressing towards the street: that is "aquí".
- 593 maps, at most 20 doors each. Their names in the decompilation
  (`generated/map_headers.txt`, in the order of their numbers) tell what each one is
  and its floor: `_POKECENTER_`, `_MART`, `_HOUSE`, `_1F`, `_B1F`, `_ELEVATOR`. With the map's type
  (town, outdoors, indoors, cave) they settle every stair of the buildings.
- Every door that leads to an `UNUSED_` map is one the player can't reach: the two of Jubilife
  City, two in Sunyshore City, and six forgotten in a corner of upper floors.
- **Scripts move the doors not in use out of reach.** Lake Verity is two maps, with
  high and low water; on the lakefront both have doors at (80, 843) and (81, 843), and a
  script moves one pair to z 840. So "same destination" and "same spot" aren't
  enough for criterion 9: they are two versions of one place. The same happens at the other lakes,
  Route 214, Route 228, Iron Island, Mt. Coronet and Spear Pillar.

### In the user's ROM

Traced on 2026-12-08 on a hidden BizHawk 2.11.1, from a copy of the save state in slot 3:

- Every offset is as above. Twinleaf Town is map 411, with its four doors in this order:
  rival's (105, 875), player's (116, 885), northeast (116, 875), southwest (106, 885).
- The check of §2 held in each frame in the town, with the start menu open and in the
  rival's house (map 412), and never while the game faded or in the start menu's first screen, for 270 frames.
- `x` and `z` change once per step, when the step begins. Entering the house: 58 frames with no
  overworld, then the new map with its own doors. Never a mix of the two.
- The rival's name was read whole.

The names the Spanish game shows, read from the ROM's texts. Signs: "Laboratorio Pokémon",
"Edificio Jubileo", "Poké-reloj S.A.", "Dojo PKMN", "Jubileo TV", "Terminal Global". Areas:
"Lago Veraz", "Caverna Veraz", "Senda Desolada", "Puerta Pirita".

## 2. Design

### The contract with the tool

`Shortcut` gets `PreviousPlace`, `SelectedPlace` and `NextPlace`. `GameSession.Press` doesn't change
its signature.

### Modules

- `Overworld` (new, static) — the layout of §1. `static bool TryRead(IMemory, AddressTable, out
  OverworldView? view)`, as `RowanScreen.TryRead`: false when the memory can't be read; a null view when the
  running screen isn't the overworld. It is the overworld when the four event pointers are
  exactly where the counts put them, and no kind has more events than fit. `ReadDoors` and
  `ReadRivalName` are asked only on a press.
- `OverworldView` (new) — the map, the player's tile and where the doors are.
- `MapKinds` (new, data) — for each map its kind (outdoors, Pokémon Center, Poké Mart, house,
  building, cave, lift, unused) and its floor, one line per map with its name in the
  decompilation. Made once from the decompilation's names and types, then read by eye.
  A second, short table says which maps are versions of another (Lake Verity with low water).
- `PlaceNames` (new, data) — the reviewed names by map, as `PlaceNameId`, with one text table per
  language through `Translations`.
- `MapPlaces` (new, pure) — from the map, its doors and those tables to its places:
  drops the unused ones, joins the doors with the same destination (versions counted as
  one) or the same spot, names each place and numbers the repeated names in the order
  the game keeps the doors. That gives "Casa 1" to the northeast house, wherever the player is.
- `PlaceSpeech` (new) — the selected place, what the three keys do, and what is said.
- `MessageId`: the generic names, "Salida", the stairs, the lift, the steps in each direction,
  "aquí", "No hay lugares", "Ahora no".

### What the keys do

1. Memory that can't be read: `MemoryUnreadable`. Not the overworld: "Ahora no", and the selected place is kept.
2. The places are read again at each press. None: "No hay lugares".
3. They are ordered by the steps to their nearest door; equal ones, as the game keeps
   them. With none selected, or the selected one gone, the first. Otherwise L takes the
   next one, J the one before, both going round, and K the same.
4. The place is said interrupting. T never reads it: `GameSpeech.Repeat()` doesn't change.

After each frame `PlaceSpeech` looks only at the map's number: another map, in the overworld,
leaves none selected. So leaving a town and coming back with no press in between
selects none (criterion 5), and a battle or the Bag keeps it.

## 3. Constitution checklist

- atdd: ok — the story's scenarios; unit tests only for the tables
- core-puro: ok — the tables are code, nothing is read from disk
- adaptadores-finos: n/a — in the tool's plan
- lenguaje-del-dominio: ok — "place" is in the glossary; the layout module keeps the game's names
- fallos-esperados-sin-excepciones: ok — unreadable memory is said on a press; in a frame nothing is said, as for C
- god-module: ok — layout, data, the list of places and the speech are separate
- magic-address: ok — no new address; offsets and map numbers are named and cite their source
- literal-speech-text: ok — every name and message has an id; the rival's name is the game's text

## 4. Risks

- **A door moved out of reach** is joined with the version in use and could be the
  nearest of the two, a few steps off. Not at Lake Verity, reached from the south. Beyond
  Jubilife City, checked when their names are reviewed.
- **Map numbers** were traced only for 411 and 412, and their doors lead to the
  decompilation's numbers; the rest are taken from it.
- **Only the Spanish Platinum was traced.**

## 5. Tests

`tests/features/places.feature`, and unit tests: every map has a kind; each door that joins two
floors goes up one way and down the other; every `PlaceNameId` has its text in both languages.

- `PlacesGame` (new, beside `StartMenuGame`) writes the structures with plain numbers and other
  events before the doors, so a wrong size can't pass. "Goes to a battle" and "the Bag" go through
  no screen's data, then another structure whose counts and pointers don't match.
- `StartMenuGame` writes its own overworld: the scenario with the start menu open needs both
  in one `FieldSystem`.
- Twinleaf Town, Jubilife City, Oreburgh City and the interiors use the real map numbers and
  tiles: they are the decompilation's facts, not the game's text.

By ear: in the [tool's plan](../tool/st-19-places.md).

## 6. Steps

- [ ] 1 — The three shortcuts, the steps and `PlacesGame`. ST-19's scenarios are red because no place is heard.
- [ ] 2 — `Overworld`, and the keys' answers with no places, outside the overworld and with unreadable memory.
- [ ] 3 — `MapKinds` with its unit tests, `MapPlaces`, and the generic names with their numbers.
- [ ] 4 — `PlaceSpeech`: the steps, the order, going round, and the selected place across frames.
- [ ] 5 — `PlaceNames`: Twinleaf Town to Jubilife City, and the rival's name. All green; `dotnet test` and
  `dotnet format --verify-no-changes` clean.
- [ ] 6 — The tool's plan.

## 7. Open questions

- **Q1** — The story's doubts (the product owner's). They change only the names of some
  places: more kinds in `MapKinds`, more entries in `PlaceNames`, or doors left out in `MapPlaces`.

## 8. Decisions

The tech lead's, on 2026-12-08.

- **D1** — What each map is comes from a table of the project's, not from the game's memory: the
  game doesn't tell a Poké Mart from a house, nor up from down.
- **D2** — The names on signs are in the project's text table, worded as the game does. The
  sign's whole text never enters the repository, and the game doesn't keep the name of
  another map in memory to read it from there.
- **D3** — The overworld is told by its events pointing where they must, not by the address of its
  code, as in ST-17's D1.
- **D4** — The selected place is remembered by where it leads, not by its position in the list,
  which changes as the player walks.
- **D5** — One story: the six steps fit the 2 days, as the 593 kinds are made from the
  decompilation's names and only about a dozen names are reviewed by hand.

## 9. Implementation

## 10. Review

## 11. Retro

### Planning

- Corrections: none yet.
- Repeated questions: none.
- Escaped: the story was set ready without listing the doors of the game: doors
  between rooms, the inside of caves and the assistant's mailbox had no name in the criteria.
- Gates: `scripts/sanchin check`.
- Friction: listing every door with a script over the decompilation's `events.json` took minutes and
  found all the gaps; it would have served the refinement too.

### Delivery

- Corrections:
- Repeated questions:
- Escaped:
- Gates:
- Friction:

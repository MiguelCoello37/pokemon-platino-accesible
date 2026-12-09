# Plan — J, K and L point at the Poké Balls on the ground, in "Objetos" and in "Todos" (ST-36)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-36 — Find the Poké Balls on the ground of the map with J and L](../../stories/st-36-map-items.md) ·
**Other plans:** none; the tool and the launcher don't change (J, K, L and Shift+J, K, L already reach `GameSpeech`).

## 1. Current state

Read on branch `st-35-people`: ST-35 is in progress, and this story builds on what it adds. The developer starts
once ST-35 is merged and checks this section against `main` then.

- `PointSpeech` is the selection J, K and L move, over `IPointOfInterest`. It orders the points of the category by
  steps, then kind, then id, and a selected key no longer found means the nearest is said, which is already AC 5's
  "nothing left selected". `AfterFrame` reads the overworld every frame and `Follow` forgets the selection when the
  map changes.
- `PointsOfMap.Read` is the one module that lists every kind: places and people.
- `Category` has `All`, `Connections`, `Places`, `People`, in that order; `All` holds doors, connections and people.
- `OverworldView.ReadMapObjects` reads the map objects manager and its records into `MapObjectRecord` (in use,
  hidden, local id, map, looks, facing, initial tile, tile). ST-35 traced the layout in the implementation notes.
- `PeopleOfMap` keeps the records in use, not hidden, of this map, not the player, and not a thing. The Poké Ball
  looks is among `Looks`'s things (ST-35 D3), so a Poké Ball is already never a person (AC 6). People's numbers are
  counted at each press (ST-35 D5).
- `PlaceSentence` joins a name and `Steps.To`, sideways first; `MessageId.PlaceNumbered` is "{0} {1}".

Where the game keeps them (pret/pokeplatinum, commit `79f40c4`): an item on the ground is a map object of the map's
object events whose looks is the Poké Ball (`OBJ_EVENT_GFX_POKEBALL`, generated/object_events_gfx.txt). Picking it up
runs the common item script, which sets its flag and removes the object; one whose flag is set isn't created when the
map loads. A hidden item is a background event of the map, not a map object, so nothing the tool reads holds it.

The gap: no kind, category, wording or numbering for Poké Balls.

## 2. Design

**A map item is one more point of interest.** `PointKind` gets `MapItem`, after `Person`. `MapItem : IPointOfInterest`
has the key `(MapItem, localID)`, its tile, and its number or none; it says `Joined(name, steps)` where the name is
"Poké Ball" or `PlaceNumbered("Poké Ball", n)`. No facing: a Poké Ball doesn't look anywhere.

**Reading them.** `MapItemsOfMap.Read(view, numbers)` takes the records of `view.ReadMapObjects()` in use, not hidden,
of `view.Map`, whose looks is the Poké Ball (`Looks.IsPokeBall(id)`, the one id named next to the things), and makes a
`MapItem` of each with `numbers.Of(localId)`. Null when the records can't be read, as the people (ST-35 D6).
`PointsOfMap.Read` adds them after the people.

**Numbers fixed on the visit (AC 4).** `MapItemNumbers` remembers every Poké Ball seen on the map since the player
entered it: local id and initial tile. A Poké Ball's number is its place among all of them, from left to right and, in
the same column, from top to bottom, by initial tile; none when fewer than two were seen. One picked up stays among the
seen, so the others keep their number. `PointSpeech.Follow` resets it when the map changes; `AfterFrame` and every
press show it the Poké Balls in memory (D1).

**Category.** `Category.MapItems` ("Objetos", empty: "No hay objetos") goes after `People`; `All` also holds
`MapItem`. New `MessageId`s: `MapItemsCategory` ("Objetos" / "Objects"), `NoMapItems` ("No hay objetos" / "No
objects"), `PokeBall` ("Poké Ball" in both).

*Why this shape:* Poké Balls are map objects, read where the people are read, and ST-35's selection, order and
categories hold for them as they are. Only the numbers differ: a person's are counted at each press, a Poké Ball's
must outlive its neighbours being picked up, so they need a memory of the visit, kept apart from the selection.

## 3. Constitution checklist

- atdd: ok — `map-items.feature` goes red first, for the right reason ("Objetos" doesn't exist) (step 2)
- core-puro: ok — reading, numbering and wording are core, through `IMemory`
- adaptadores-finos: n/a — the tool doesn't change
- lenguaje-del-dominio: ok — "map item" is in the glossary; the code says `MapItem`, `MapItemsOfMap`, `MapItemNumbers`,
  never item ball or object
- fallos-esperados-sin-excepciones: ok — unreadable records make `MapItemsOfMap.Read` null, and the press says
  `MemoryUnreadable`, as the people and doors do
- god-module: ok — `PointSpeech` gains only the reset and the feeding of `MapItemNumbers`; reading, numbering and wording
  are their own modules
- solid: ok — the new kind plugs in at `PointsOfMap`, a `PointKind` entry and a `Category` row, as ST-35 left it
- magic-address: ok — no new address; the Poké Ball looks id is a named constant citing pret/pokeplatinum and the trace
- literal-speech-text: ok — "Poké Ball", "Objetos" and "No hay objetos" are `MessageId`s

## 4. Risks

- ST-35 isn't merged: its review may reshape `PointSpeech`, `PointsOfMap` or `Looks`. Step 1 starts by checking
  section 1 against `main`.
- The Poké Ball looks id and the removal on pick-up are the decompilation's. Step 1 traces them on Route 201 or 202
  in the Spanish ROM, on the hidden desktop (implementation notes), before anything relies on them.
- Anything else the game draws with the Poké Ball looks would be heard as one. The trace looks at the story's maps;
  one found elsewhere is a bug for later.
- `AfterFrame` now reads the map objects every frame in the overworld (D1). If a frame grows slow, the reading stays
  but only from the map change until the first press (noted in Implementation).
- The acceptance step "the map has …" already parses places and people (ST-35's people steps); its lists now mix
  Poké Balls and a hidden item too.

## 5. Tests

- Scenarios: all of `tests/features/map-items.feature` (the story's delta). The categories scenarios don't change:
  none counts the categories (ST-35 refined them).
- Fake game: the map objects of ST-35 get `AddPokeBall(x, z)` (the Poké Ball looks, a free local id) and a pick-up
  that lets a frame pass, removes the object (clears "in use") and lets another frame pass, as the game does while the
  player walks up and presses A. "A hidden item" adds nothing to what the tool reads (D2).
- Units: `MapItemsOfMapTests` (not in use, hidden, another map, a person, an unreadable record), `MapItemNumbersTests`
  (one alone has no number, left to right then top to bottom, kept after a pick-up, reset on another map, a Poké Ball
  first seen after the others).

## 6. Steps

- [x] 1 — Check section 1 against `main` after ST-35's merge. Trace: in BizHawk, on Route 201 or 202, read the map
  objects, find the Poké Ball's looks id and local id, pick it up and read again (in use cleared or the record gone).
  Write the findings in this plan's Implementation and in ST-35's map objects note of the implementation notes.
- [x] 2 — Scenarios red: remove `@pending` from `map-items.feature` for the run (it stays until the close commit, as
  ST-35 did), add the fake Poké Balls, the pick-up and the steps. Red because "Objetos" doesn't exist.
- [x] 3 — `MapItemNumbers`, unit tests first.
- [x] 4 — `Looks.IsPokeBall`, `MapItemsOfMap`, `MapItem`, `PointKind.MapItem`, unit tests first.
- [x] 5 — `Category.MapItems`, the `MessageId`s, `PointsOfMap`, and `PointSpeech` feeding the numbers. Scenarios green.
- [x] 6 — End-to-end suite green; AC 8 checked by ear on Route 201 or 202.

## 7. Open questions

## 8. Decisions

- **D1** — The numbers count every Poké Ball seen on the map since entering it, looked at every frame in the overworld
  and at every press; a picked-up one stays among them. Looking only at presses would miss one picked up before the
  first press, and its neighbours' numbers would then differ from those set on entering (user, technical grill: the
  summary was accepted).
- **D2** — A hidden item is a background event of the map, which the tool doesn't read, so the step "a hidden item 1
  step up" writes nothing the tool reads, and the scenario guards that a later reader of the map's events doesn't
  make hidden items heard. The fake doesn't model what the tool doesn't read (ST-28).
- **D3** — Only the core plan: the keys already reach `GameSpeech`, and the tool has no new key.

## 9. Implementation

- Step 1: section 1 matches `main` after ST-35 (`PointsOfMap`, `PeopleOfMap`, `Looks`, `Category`, `PointSpeech` as described). The Poké Ball looks is id 87: line 88 of generated/object_events_gfx.txt (pret/pokeplatinum, commit `79f40c4`), already among `Looks`'s things. Traced in the real game on 2026-12-09, on a hidden BizHawk from the save state in slot 6, on Route 204: three map objects with looks 87 stood in use, and picking one up with A freed its record while the other two stayed (written in the map objects note of the implementation notes).
- Step 2: the scenarios run green once the fake has Poké Balls: `MapItemSteps` (adds them, picks them up, "has pressed"), `PlacesGame.PickUpObject` (a frame, the object stops being used, a frame). `PeopleSteps`'s "the map has" step also takes Poké Balls, because two steps can't match one sentence. "A Poké Ball isn't a person" goes to "Personas" with Shift+J: the category step cycles through the others and would say "Personas, 1" twice.
- Steps 3 and 4: `MapItemNumbers`, `MapItem`, `MapItemsOfMap`, `Looks.IsPokeBall`, `PointKind.MapItem`. The acceptance project sees only the public surface, so the numbering is unit-tested through the tool in `MapItemTests` (left to right then top to bottom, a later one takes its place, another map starts again, an unused or hidden one and a person aren't heard).
- Step 5: `Category.MapItems` after `People`, three `MessageId`s, `PointsOfMap` adds the items, `PointSpeech` resets the numbers on a map change and reads the items every frame (D1). Whole suite green, `dotnet format` clean.
- Step 6: whole suite green; AC 8 checked by ear by the user on Route 204 (2026-12-09), from the launcher built after the review fixes: it went well.

## 10. Review

Run on commit `f2538b6` by two reviewers, standards and spec. No hard violation of a documented standard. Findings and what was done:

- Steps 1 ticked without the real-game trace: done afterwards (step 1 above).
- Tests missing: an unreadable record, J and L after a selected Poké Ball is picked up, a Poké Ball that appears after the first press: added to `MapItemTests`.
- Smells: `MapItemNumbers.See` renamed `Remember`; the 87 is one constant for the tests (`MapItemSteps.PokeBall`); a test name said "object" where the glossary says map item.
- Left as it is: a Poké Ball that appears after the player entered, or the tool starting mid-map after a pick-up, can number differently from the numbers at entry (the tool only knows what it saw); a warp to the same map id doesn't renumber; the per-frame reading was not timed. AC 8, by ear, is still to do.

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the plan was written over ST-35's unmerged branch, so it names ST-35's modules without file and line
  (the validator checks them against `main`); step 1 re-checks it on `main`. The scenario "A Poké Ball isn't a
  person" would pass on ST-35's code once the fake has Poké Balls: it guards ST-35 D3.
- Gates: `scripts/sanchin check`.
- Friction: quoting through PowerShell → wsl.exe again; scripts in the scratchpad instead.

### Delivery

- Corrections: the user chose to trace the real game in slot 6 (Route 204) instead of only listening, and to let the developer decide the internal review findings.
- Repeated questions: none.
- Escaped: step 1 was ticked without its real-game trace and the plan's unit tests (`MapItemsOfMapTests`, `MapItemNumbersTests`) were written as acceptance-level `MapItemTests`, because the acceptance project sees only the public surface; the reviewers caught both.
- Gates: `dotnet test`, `dotnet format --verify-no-changes`, `scripts/sanchin check`.
- Friction: the hidden desktop launcher took many tries until the old `run.ps1` (C# with a `StringBuilder` command line) was found in an earlier scratchpad; walking to a ball was blocked, so the player was placed by writing memory.

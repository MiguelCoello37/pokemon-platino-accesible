# Plan — Each map with rules of its own says them itself, and the shared modules ask the player's map (ST-95)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-95 — A map with rules of its own is added in one place](../../stories/st-95-maps-with-rules-of-their-own.md) ·
**Other plans:** none (the tool and the launcher don't change)

## 1. Current state

- **The ways.** `WayOfMap.TryReadGround` picks the ground by asking for the Canalave Gym's map, then for a room with a
  lift, then for the Pastoria Gym's (`src/AccessiblePlatinum.Core/WayOfMap.cs:159`). A player who surfs gets the water's
  ground in Pastoria too (`src/AccessiblePlatinum.Core/WayOfMap.cs:187`). It adds Pastoria's buttons to the shut tiles
  (`src/AccessiblePlatinum.Core/WayOfMap.cs:208`).
- **What is in the way.** `Blocked` leaves out who stands in the Canalave Gym, whose ground minds them by floor.
  `Standing` counts Veilstone's bags and tyres, which the game marks hidden. `GoalHeight` serves only Canalave's ground.
- **The hints' floors.** `TryReadFloor` walks through Veilstone's bags (`src/AccessiblePlatinum.Core/WayOfMap.cs:108`) and
  `TryReadPool` builds Pastoria's floor (`src/AccessiblePlatinum.Core/WayOfMap.cs:123`). Each serves one gym's V.
- **The lifts.** `MapLifts` chooses between `RoomLifts` and `CanalaveGym`; `LiftWatch` asks it
  (`src/AccessiblePlatinum.Core/LiftWatch.cs:7`). `Walking` knows no map.
- **The points.** `PointsOfMap` names three gyms (`src/AccessiblePlatinum.Core/PointsOfMap.cs:19`), one of them again to
  number its things each frame. `DoorPlaces` asks `HearthomeGym` for a door's name
  (`src/AccessiblePlatinum.Core/DoorPlaces.cs:31`).
- **Four of the five modules are static**, so nothing can hold them as one kind. `CanalaveGym` is an instance, with the
  memory and the addresses (`src/AccessiblePlatinum.Core/GameSpeech.cs:67`).
- **V is already open**: `HintSpeech` goes through a list of `IGymHint`, written in `GameSpeech`
  (`src/AccessiblePlatinum.Core/GameSpeech.cs:76`).

## 2. Design

**The interfaces**, each in its file. A map implements only those of what it has.

| Interface | Asked | What it says | Implemented by |
|---|---|---|---|
| `IMapWithRules` | `bool Has(uint map)` | Whether a map is this one, or one of its rooms. | all, through the others |
| `IMapWithGround` | `bool TryReadGround(WayAsked asked, out IGround? ground)` | The ground its ways go over. False when what it needs can't be read; a null ground when the way goes over what any map's would. | Canalave, Pastoria, `RoomLifts` |
| `IMapWithStanding` | `IEnumerable<MapObjectRecord> InTheWay(IReadOnlyList<MapObjectRecord> objects)` | Which map objects shut the tile they are on, instead of those that do on any map. | Veilstone, Canalave |
| `IMapWithLifts` | `bool TryReadBits(OverworldView view, out uint bits)` and `bool TryRead(OverworldView view, out LiftSet lifts)` | Where each lift is, cheap enough for every frame; and its lifts as they are now. False when they can't be read. | Canalave, `RoomLifts` |
| `IMapWithPoints` | `IReadOnlyList<IPointOfInterest>? PointsOf(OverworldView view)` | Its own points of interest; null when they can't be read. | Hearthome, Veilstone, Pastoria |
| `IMapWithDoorNames` | `DoorName? DoorAt(uint map, Tile tile)` | The name of a door; null for one with none of its own. | Hearthome |

The last five extend the first. `WayAsked` is a record of what a ground may need, all of it read already by `WayOfMap`: the
view, the terrain, the avatar's state, the map objects and the goal's `PointKey?`, null when only a floor is walked.

**`MapsWithRules`** (new) holds the maps and answers `T? Of<T>(uint map) where T : class, IMapWithRules`: the first that
is a `T` and has the map, null on any other map. It names none of them.

**Where they are listed: `GameSpeech`**, the composition point of
[decision 0004](../../architecture/decisions/0004-solid.md), next to the hints:

```csharp
var maps = new MapsWithRules(new IMapWithRules[]
{
    new HearthomeGym(), new VeilstoneGym(numbers), new PastoriaGym(),
    new CanalaveGym(memory, addresses), new RoomLifts(IronIslandLifts.Rooms),
});
```

What a map needs, such as the memory, the addresses or the visit's numbers, reaches it by its constructor. No interface
carries it for the maps that don't need it.

**The maps.**

- `HearthomeGym`, `VeilstoneGym` and `PastoriaGym` become sealed classes. Their constants and static members stay: their
  hints and what is heard without a key use them.
- `VeilstoneGym.InTheWay`: the objects in the way on any map, and its bags and tyres although hidden.
- `CanalaveGym.InTheWay`: none. Its ground takes who stands, by floor, and the goal's height, which moves here from
  `WayOfMap` with the rule that whatever isn't a person is on the first floor.
- `PastoriaGym.TryReadGround`: a null ground for a player who surfs, before reading the water. Otherwise `PastoriaGround`
  with the buttons that would move the water. `PastoriaGround` takes those tiles as an optional argument and its `Step`
  refuses them; `CanEnd` doesn't, so that a way can still end on one. `PoolFloor` gives none, as its search steps on them.
- `RoomLifts` takes its rooms as a table. Iron Island's three go to `IronIslandLifts` (new), with their heights.

**Who asks.**

- `WayOfMap` takes `MapsWithRules` instead of `CanalaveGym`. `TryReadGround` asks `IMapWithGround` first: false is false,
  a ground is used, and with none, or a null one, it goes on with the rule of surfing. `Blocked` and `TryReadFloor` ask
  `IMapWithStanding`, and on any other map take `MapObjects.Standing`, today's rule without Veilstone's exception.
- `WayOfMap.TryReadFloor(view, walkedThrough, out floor)`: `VeilstoneHint` says which objects are walked through.
- `WayOfMap.TryReadStanding(view, out StandingMap)` replaces `TryReadPool`: the terrain, the shut tiles and the player's
  height and level on a bridge. `PastoriaHint` makes its `PoolFloor` of them.
- `LiftWatch` asks `IMapWithLifts` itself and `MapLifts` is deleted. On a map with none it keeps no bits and `See` is
  true, as now.
- `PointsOfMap` becomes an instance over `MapsWithRules`, the people, the visit's numbers and `ExaminedOfMap`: `Read(view)`,
  `Remember(view)` and `Forget()`, for another map. `PointSpeech` takes it and loses the numbers and the examined things. The
  map's own points go where Veilstone's are now, so numbers are given in the same order.
- `PlacesOfMap.Read` takes `MapsWithRules` and gives `DoorPlaces.Of` the map's `IMapWithDoorNames?`, all that it needs.
- `Walking` doesn't change.

**A failed read** keeps today's behaviour because each answer keeps its own way to say it: false or null from the map ends in
false or null from the module that asked, and "map with no rules" is told by `Of` returning null, never by a failed read.

| Can't be read | Today, and after |
|---|---|
| Canalave's features, walls or lifts; a room's lift; Pastoria's water, on foot | G and Shift+G: the memory can't be read |
| Surf's badge or team, in Pastoria on foot | Nothing: it isn't asked |
| Hearthome's features; Veilstone's objects | J, K, L, G and Shift+G: the memory can't be read |
| The lifts during a walk | The walk ends saying so |
| The lifts on a busy frame | The task isn't taken for a ride |
| What V needs | V: the memory can't be read |

**Criterion 3, shown with [ST-93](../../stories/st-93-pokemon-league-lifts.md).** The five maps of the Pokémon League have
lifts of the same feature as Iron Island's, that only go up. Code that would change:

| File | Change |
|---|---|
| `PokemonLeagueLifts.cs` | New: the table of its five rooms, an `IMapWithGround` and `IMapWithLifts` over a `RoomLifts` of that table. Its ground is `RoomLiftGround` with one rule on top: no step onto a lift that is up, which has no ride to give. |
| `GameSpeech.cs` | One line in the list. |

Neither `WayOfMap`, `LiftWatch`, `Walking`, `PointsOfMap`, `RoomLifts` nor Iron Island's table changes, and "Ascensor sube"
exists. As the way never steps onto a lift that is up, the walk never waits there for a ride. Two things depend on what
ST-93 traces: its open doubts, which are the product owner's, and the limits of frames of `LiftRide` and `LiftWatch`, which
are for any lift and would be raised if a ride of the League's is longer.

**Why this shape.** One interface with everything would make Hearthome answer for lifts, against interface segregation. A
table of functions by map id would leave each map's rules outside its module. `IGround` stays as it is: it was already
the seam for grounds, and only who picks one changes.

**With [ISSUE-10](../../issues/issue-10-overworld-read-many-times-a-frame.md).** Both edit `PointSpeech`, `PointsOfMap` and
`GameSpeech`'s wiring, so they aren't built at the same time. This story goes first: after it, every map's rule takes the view
it is given and none reads the overworld by itself, so the fix can share one view a frame without touching a map's
module. If the fix lands first, this plan stands, and its steps 5 and 6 start from the `PointSpeech` it leaves. This story
doesn't try to lower the reads. It adds one: `Remember` asks for the map's points, which in Hearthome's two trainer rooms
reads the saved game's features once a frame.

## 3. Constitution checklist

- atdd: ok — nothing the player hears changes; the existing scenarios are the proof, and step 1 adds the units missing for criterion 4
- core-puro: ok — `IMemory` and `IRom`, through what exists
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "map with rules of its own" enters the glossary, and the types are named after it
- fallos-esperados-sin-excepciones: ok — every read keeps its result; section 2 lists what each failure says
- solid: ok — a new map plugs in at `GameSpeech`; five narrow interfaces, and `WayAsked` carries only what some ground uses
- god-module: ok — `WayOfMap`, `PointsOfMap` and `DoorPlaces` lose a reason to change; each map's module has one, its map
- magic-address: ok — no new address; the rooms' constants move with their names and sources
- literal-speech-text: ok — no message changes

## 4. Risks

- **A difference no test sees.** The three likely places: a player who surfs in Pastoria, a way that ends on a button,
  and the order in which things are numbered. Step 1 covers the first; the features cover the other two.
- **Hidden bags in a room change.** `Standing` asks each object's own map; now the player's map is asked first, and then the
  object's. They differ only between the frames of a room change, when no way is worked out.
- **Two maps with the same rule for one id** would leave the second unheard: `Of` takes the first. The ids are constants
  of each module and none is shared.
- **Lines cited by closed plans.** Sanchin's check fails when a cited line is past the end of its file. Section 6 says
  how each step minds it.
- **[ISSUE-06](../../issues/issue-06-other-level-of-a-bridge.md)** stays as it is: `MapObjects.Standing` matches by tile, as today.

## 5. Tests

- The whole suite, with no expectation changed: `canalave-gym`, `hearthome-gym`, `pastoria-gym`, `veilstone-gym`,
  `iron-island`, `ways`, `walk`, `places` and the units of each gym. A step that needs an expectation changed is wrong.
- **New units, in step 1**, green on today's code and through the public surface, as the core's types are internal:
  - Hearthome's trainer room with the saved game's features unreadable: J and G say that the memory can't be read.
  - Pastoria with Surf's badges unreadable, on foot: G still says the way.
  - Pastoria with the player surfing: G says the way over the water.
  - The lifts unreadable in the middle of a walk, in Canalave and in a room of the cave: the walk ends saying so. Only if
    no unit has it.
- **Criterion 2** is checked by a search, in the review: none of the five names, nor `IronIslandLifts`, in `WayOfMap`,
  `LiftWatch`, `Walking`, `PointsOfMap`, `PlacesOfMap`, `DoorPlaces` or `PointSpeech`, in code or in comments that explain a
  condition. The note of where a number was traced may stay.
- **In the real game**, step 7.

## 6. Steps

Each step ends with `scripts/check` green, and is a commit.

- [x] 1 — The units of section 5, on today's code.
- [x] 2 — `IMapWithRules`, `MapsWithRules` and its list in `GameSpeech`, with `IMapWithLifts`: `CanalaveGym` and `RoomLifts`, an
  instance over `IronIslandLifts`, implement it. `LiftWatch` asks it; `MapLifts` goes.
- [x] 3 — `IMapWithGround`, `WayAsked` and `IMapWithStanding`: `TryReadGround` and `Blocked` name no map; `GoalHeight` goes to
  `CanalaveGym` and the buttons to `PastoriaGround`.
- [x] 4 — The hints' floors: `TryReadFloor` with who is walked through, and `TryReadStanding` instead of `TryReadPool`.
- [x] 5 — `IMapWithPoints`, and `PointsOfMap` as an instance that `PointSpeech` takes.
- [x] 6 — `IMapWithDoorNames`, through `PlacesOfMap` to `DoorPlaces`.
- [x] 7 — The glossary's "map with rules of its own"; the search of criterion 2; `scripts/check --no-pending`; and,
  as the player chose (D10), [the trace kit](../../implementation/trace-kit.md) with `-Tool`, hidden and silent, on
  copies of the save states there are for these maps: the same keys with the build of `main` and with this one, and what is
  said compared line by line.

They fit the 2 days: seven small moves of code that exists, and no fact of the game to find.

**The lines cited by other plans.** `scripts/check` runs Sanchin's check, so each step sees them. The highest line cited of
each file that changes, on 2026-12-31:

| File | Lines now | Highest line cited |
|---|---|---|
| `WayOfMap` | 348 | 252 |
| `PointSpeech` | 247 | 235 |
| `PointsOfMap` | 38 | 30 |
| `DoorPlaces` | 64 | 37 |
| `PlacesOfMap` | 24 | 19 |
| `GameSpeech` | 291 | 256 |
| `LiftWatch` | 51 | 7 |
| `VeilstoneGym` | 222 | 96 |

`WayOfMap` should end near 300 lines, so none is expected to break; `PointSpeech` is the closest. If one does, the citation
keeps its file and drops its line, as ST-45 did (`c863d23`), in the commit that shortens the file. It isn't pointed at another
line: a closed plan tells what the code was. No code is kept or padded for a citation, and no plan goes to `legacy`.

## 7. Open questions

## 8. Decisions

- **D1** — Five narrow interfaces over `IMapWithRules`, not one with empty answers: each map declares only what it has
  (criterion 1, and interface segregation).
- **D2** — The list is in `GameSpeech`, not in a module of its own. It is already where new things plug in, and where a gym's
  hint and what is heard without a key are wired: a gym with all of them still touches one existing file.
- **D3** — What a map needs reaches it by its constructor, so the interfaces carry only the view and what was read of it.
- **D4** — A null ground means "as on any map". Pastoria needs it for a player who surfs, and it isn't a failed read.
- **D5** — What is in the way is one answer that replaces the usual one, not two, one that adds and one that takes away. The
  maps that add start from `MapObjects.Standing`.
- **D6** — `Remember` asks for the map's points again instead of a sixth interface for numbering, as it does with the other
  things. It costs a read a frame in two rooms.
- **D7** — `RoomLifts` over a table, with Iron Island's apart: the rule is the game's feature for any room with a lift, and the
  rooms are the map's. The League's is the second table.
- **D8** — No lift that only goes up is built now: no map would use it and nothing could test it. Section 2 shows that it
  fits in the League's own module.
- **D9** — `IGymHint` stays as it is: a hint needs the ways, which need the list of maps, and it is already open to new gyms.
- **D10** — The real game is checked by comparing what the build of `main` and this one say, hidden and silent, on copies of
  the player's save states. There is no check by ear: the player's choice (2026-12-31).

## 9. Implementation

Built on 2026-12-31 in the seven steps, after ISSUE-10, whose view read once a frame is the one every map's rule takes. The
design held as written. What the plan didn't say:

- **D6's extra read** is of the saved game's features, not of the overworld: `OverworldReadsTests` passes as it was. In
  Hearthome's trainer rooms the features are now read twice a frame, once for the mark of the blue tile, as before, and once to
  number.
- **`CanalaveGym`** answers `TryRead` for its lifts, so what gave its floors is `TryReadFloors`, now private.
- **`MapObjects.Standing`** is new: today's rule was private to `WayOfMap`.
- **`PastoriaGround`**'s tiles that no step takes are passed by the gym's module, and the comments of `LiftWatch`, `RoomLift` and
  `RoomLiftGround` no longer name the cave where they explain a rule of any room.
- **Between steps 2 and 3** `WayOfMap` took both `CanalaveGym` and `RoomLifts` for one commit.
- **No citation broke**: `WayOfMap` ends with 308 lines and `PointSpeech` with 247.
- **The claim** was made after the worktree was created: the main checkout had another session's uncommitted story (ST-96).

**Criterion 2.** None of the five names, nor `IronIslandLifts`, is in the seven shared modules. `LiftWatch` keeps the note of
where its number was traced.

**The real game (step 7).** The build of `main` (0637203's code) and this one, hidden and silent, with the same keys on copies of
save states, those left by earlier traces among them. What was said, and the frame it was said in, is the same line by line; only
the "Listo" of the tool's second start, before any state is loaded, moved some frames.

| Map | Heard with both |
|---|---|
| Veilstone Gym, two states | The list and its ways, the hint, a hit without effect, a walk |
| Pastoria Gym, two states | The list and its ways at two levels of the water, the hint, a button stepped on, a walk |
| Canalave Gym | The list and its ways over all its floors, two walks with a ride each |
| Iron Island: B3F, B2F's left room, B1F's right room | The list and its ways over the lift, a walk with a ride in each |
| Hearthome Gym: entrance and both trainer rooms | The list with its marked doors and the blue tile, walks through the three doors of the first room, the tile stepped on |
| With no rules: Hearthome City, Canalave City on the bike, Route 205 | The list and its ways, a walk |

There was no save state inside the Hearthome Gym: the character walked there from one in the city. Not compared, as no state has
it: surfing in the Pastoria Gym, which a unit covers.

## 10. Review

Over the merge-base `a7b4065`, in two passes each of two sub-agents, 2026-12-31. No finding changes what is heard, so the
developer decided them all. The Pastoria, Canalave and Hearthome comparisons of step 7 were run again after the fixes, with the
same result.

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| 1 | generic-standards | judgement | `IMapWithPoints.cs` | `Remember` relies on `PointsOf` to number the map's things, and the interface didn't say it is asked every frame. | Fixed: its comment says so |
| 2 | generic-standards | judgement | `WayOfMap.cs` | Two `TryReadStanding` overloads gave different things. | Fixed: the private one is `TryReadWalkable` |
| 3 | standards-core | hard | `WayAsked.cs` | It carried the whole `AvatarState`, of which only surfing is asked (solid, I). | Fixed: `bool Surfing`, against section 2's "the avatar's state" |
| 4 | spec | judgement | `CanalaveGymTests.cs`, `IronIslandTests.cs` | The two new units of a walk would pass with `LiftWatch.See` ignoring a failed read: the ground said the same first. | Fixed: they spoil the lifts between steps, and fail with that mutation |
| 5 | spec | judgement | `map-with-rules.md` | It read as one module for each room of the cave. | Fixed |

The generic pass over the spec found nothing.

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check` and `scripts/dated-rules`.
- Friction: commands quoted through `wsl.exe` lost their variables and quotes; scripts in files worked. ST-92's plan had
  ST-93's lifts as rows of Iron Island's table, which criterion 3 rules out.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: none failed. A review found two new units that didn't guard what they named: a unit written green needs the mutation it is
  for.
- Friction: another session's uncommitted story in the main checkout blocked the claim. The 45 pending failures had to be compared
  by hand with a baseline. The save states of these maps were spread over temporary folders and had to be opened to know where each
  was. The user asked for a session of its own to improve these.

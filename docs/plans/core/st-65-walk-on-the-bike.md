# Plan — The walk rides the bike, and brakes in time (ST-65)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-65 — Shift+G walks to what is selected while on the bike](../../stories/st-65-walk-on-the-bike.md) ·
**Other plans:** [tool](../tool/st-65-walk-on-the-bike.md) (B only when asked)

## 1. Current state

- Shift+G answers "Ahora no" to any state of the avatar but on foot and surfing
  (`src/AccessiblePlatinum.Core/PointSpeech.cs:121`); the bike is `AvatarState.Other`
  (`src/AccessiblePlatinum.Core/OverworldView.cs:134`).
- The walk holds a direction until the character is where it ends (`src/AccessiblePlatinum.Core/Walking.cs:366`), and
  each direction goes with B (`src/AccessiblePlatinum.Core/IPad.cs:13`). On the bike, B changes the gear.
- It lets go only when it has arrived, or for something that has to be faced from rest
  (`src/AccessiblePlatinum.Core/Walking.cs:331`).
- `Terrain` knows no bike: bike bridges are a wall, and very tall grass, snow and mud are floor
  (`src/AccessiblePlatinum.Core/Terrain.cs:144`). `WayOfMap` makes it and picks the ground by the avatar's state
  (`src/AccessiblePlatinum.Core/WayOfMap.cs:107`).

What the game does, with its addresses, frames and traces, is in
[riding the bike](../../implementation/riding-the-bike.md). What the design rests on: the slow gear stops dead; the fast
one rolls up to 2 tiles after letting go; a corner is exact in both; a wall, a person or a door stops the bike dead.

## 2. Design

### Contract with the tool: `IPad.Hold`

```csharp
/// From the next frame on, until the next call: that direction and no other, whatever the player presses, with B too
/// when `run`; with null, no direction at all. Without `run`, B is the player's.
void Hold(Heading? direction, bool run = false);
```

The walk passes `run` on foot and surfing, as today, and never on the bike.

### Modules

- **`OverworldView`**: `AvatarState.OnBike`, and `ReadBike()`, null when it can't be read: a `BikeMotion` with the speed
  and whether letting go rolls on (`Rolls`: the fast gear, and not on Cycling Road, D4).
- **`BikeBrake`** (new, static, pure): `bool LetsGo(IReadOnlyList<Stretch> way, WalkEnd end, BikeMotion bike)`.
- **`BikeTiles`** (new, static): the behaviours the bike can't enter, and the heading a bike bridge is ridden in.
- **`Terrain`**: is told whether the walker is on the bike; `Step` asks `BikeTiles` then. Its bike bridge rule for
  who isn't on it doesn't change.
- **`Walking`**: asks the state each frame, for `run`, and `BikeBrake` before holding a direction.

### `BikeBrake`

1. Which tile the bike has to stop on. A way to a point that is stood on (`WalkEnd.On`) stops at its end;
   to one faced from rest (`FacingFromRest`), one step before it. A person or a door (`Facing`, `Through`) stops the bike
   by itself: no tile. Nor does a way that starts surfing: the water stops it.
2. From the last stretch back: a stretch with fewer than 3 steps to its stop asks for a stop at the end of the stretch
   before it too. A stretch with 3 or more doesn't, and nothing before it stops.
3. If the first stretch has a stop, with `room` steps to it: it lets go when the bike rolls, its speed isn't 0, and
   `room < min(3, speed + 1)`.

It keeps nothing between frames: with the speed and the way of each frame it lets go all along the braking, and holds
again from rest when it stopped short.

A jump is a stretch of one step, so it asks for a stop before it when it needs one after it, and the bike never rolls
over a ledge the way doesn't jump.

### The walk

- `PressWalk` no longer refuses the bike. "Ahora no" stays for the other states.
- In `Push`, in its order: arrival; the rest before a faced thing; the 60 frames; the shore; then, on the bike, no
  direction while `BikeBrake.LetsGo`; else the direction.
- Everything else is as it is: what is said, what ends it, going through a door, starting to surf (D5).

### The way on the bike

`WayOfMap` reads the avatar's state before it makes the `Terrain`. G and Shift+G share the way, so on the bike G too goes
round what the bike can't enter, over the bike bridges, and says "No hay camino" where only walking gets there (D3).

## 3. Constitution checklist

- atdd: ok
- core-puro: ok
- adaptadores-finos: n/a
- lenguaje-del-dominio: ok
- fallos-esperados-sin-excepciones: ok
- solid: ok
- god-module: ok
- magic-address: ok
- literal-speech-text: ok

## 4. Risks

- At full speed there are 4 frames a tile, and the way is worked out again on each: over 60 ms it would turn late. ST-84
  measured under 10 ms after the first search, which happens at rest.
- Someone who steps into the way while the bike is at speed can leave it a new way too short to brake in: it rolls up to
  2 tiles past and comes back.
- Bike slopes stay floor (out of the story): in the slow gear, or without a run-up, the game takes the bike back down and
  the walk tries again until the player stops it.
- Not traced: Cycling Road, bike bridges, the tiles the bike can't enter, a ledge, and surfing from the bike.

## 5. Tests

- `tests/features/walk.feature`, the story's delta. The row "the bike" comes out of "Shift+G says not now".
- `WalkingGame` rides as traced: the two gears, speed 0 to 3 with 13, 8, 6 and 4 frames a step, rolling on after letting
  go, stopping dead against what is in the way, and B changing the gear. `PlacesGame` writes the speed, the gear and the
  flags. "The player is on the bike" is in the fast gear, the one that can go past.
- "The ride turns and ends where the way says" ends at a person, who stops the bike without any braking. What needs the
  brake is in `WalkTests`, tile by tile and in both gears: a connection after 1 to 5 tiles, after a corner with 1, 2 and 3
  left, and after two short stretches; a thing faced from rest round a corner.
- `WalkTests` too: `OnTheBikeTheWalkStillSaysNotNow` goes; B is never held on the bike, and is on foot; a direction
  and Shift+G say "Parado" and the bike rolls on 2 tiles in the fast gear, none in the slow one; on Cycling Road the walk
  goes up without letting go; a ledge; surfing from the bike; a bike that can't be read.
- `BikeBrake` alone: each speed against 0 to 4 steps of room.
- `WayTests`, on the bike: over a bike bridge along it and not across; round very tall grass, snow and mud, and "No hay
  camino" with nothing else; on foot, the same ways as today.

## 6. Steps

- [x] `IPad.Hold` with `run`, with the [tool's plan](../tool/st-65-walk-on-the-bike.md); `FakePad`.
- [x] `AvatarState.OnBike`, `ReadBike`; the fakes' bike; Shift+G rides in the slow gear: the first scenario.
- [x] `BikeBrake`, its tests and those of `WalkTests` in the fast gear; the second scenario.
- [x] `BikeTiles` in `Terrain`; `WayTests`.
- [x] `docs/user-guide.md` and `docs/user-guide.es.md`: Shift+G on the bike, that it keeps the gear, that it can roll on
  after "Parado", and Cycling Road.
- [x] On the player's game, hidden, from the slots in Canalave City
  ([walking with the tool itself](../../implementation/trace-kit.md#walking-with-the-tool-itself)): to a door, a person and
  a signpost, in both gears. Then by ear, criterion 3.

## 7. Open questions

## 8. Decisions

- **D1** — The walk keeps the player's gear and brakes in time, instead of changing to the slow one, which always stops
  dead. So in the fast gear, when the player stops it, the bike rolls on up to 2 tiles after "Parado" (the user,
  2026-12-27).
- **D2** — On Cycling Road the walk lets go on arriving, as anywhere else, and the game takes the bike down the slope
  after "Has llegado" (the user, 2026-12-27).
- **D3** — On the bike the way goes only where the bike goes, and the walk never gets off it: criterion 1 asks to ride. A
  way through very tall grass would end pushing against it.
- **D4** — On Cycling Road the walk never brakes: letting go there speeds the bike up. Nothing on its bridge needs it.
- **D5** — Where the way starts surfing, the walk does as on foot and the player is off the bike from there: the game
  puts it away, not the walk.
- **D6** — The brake is worked out from the speed and the way of each frame, not planned at the start: a way worked out
  again needs nothing else.

## 9. Implementation

- `BikeBrake` has no tests of its own: it is internal, and the suite uses the core's public surface. Its table (each speed
  against the steps left) is checked by what the walk holds in one frame, in
  `OnTheBike` tests of `WalkTests`. A stop with 0 steps left is only checked by the thing faced from rest.
- The tests of the walk on the bike are in a second file of `WalkTests` (`WalkTests.OnTheBike.cs`), and the fake's bike in
  `RiddenBike`, not in `WalkingGame`.
- `BikeMotion` has its own file.
- The connection of the brake's tests is Snowpoint City's, one tile wide: beside Twinleaf Town's there are others where
  the way could end.
- The way's `Terrain` is the bike's to its end, also past water that takes the player off it: what only walking crosses
  there stays a wall until the player is ashore and the way is worked out again.
- The last step onto a tile the bike can't enter isn't a way either (`Terrain.StopsBike`): the last step doesn't ask
  `Step`, which the plan missed.
- "Gear" is in the glossary, with rolling on and Cycling Road.
- On the player's game, hidden, from the two save states in Canalave City (2026-12-27): two doors and two people in the
  fast gear, a door and a person in the slow one; all ended where the way said, with B never held and the gear kept. The
  city has no signpost the tool goes to and no connection, so nothing there is braked for: a throwaway copy of the core
  took people as things faced from rest, and eight walks to them (seven in the fast gear, last stretches of 1 to 10 tiles)
  stopped on the tile before the person or the corner, none past it. On foot, B is still held. The core took 14 ms or less
  a frame but for one frame of 101 ms.
- By ear, the ride and Cycling Road go well (the user, 2026-12-27).
- Stopped by the player at full speed, the bike went on 2 or 3 tiles after "Parado", by the frame of the press: the third
  is the one it was already entering. The story and the guide keep "up to two" (the user, 2026-12-27).

## 10. Review

| Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|
| generic-spec | hard | WayOfMap.LastStepOf | the way's last step could enter snow, mud, very tall grass or a bridge across, on the bike | fixed, with its tests in `WayTests` |
| standards-core | hard | docs/glossary | the bike's gears had no entry | fixed: [gear](../../glossary/gear.md) |
| standards-core | hard | WalkingGame, RiddenBike, WalkTests.OnTheBike | comments saying what | fixed with names |
| generic-standards | judgement | Terrain.Step | the bike bridge's comment headed the bike's rules too | fixed: each rule on its own line |
| generic-standards | judgement | BikeTiles, Terrain | the bike bridges' range twice | fixed: only in `BikeTiles` |
| generic-standards | judgement | BikeTiles.Stop | reads as an order to the bike | fixed: `Blocks` |
| spec | judgement | docs/user-guide.md, .es.md | "without getting off" isn't true where the way goes into the water | fixed in both |

## 11. Retro

### Planning

- Corrections: the tech lead recommended the slow gear and staying next to the person on Cycling Road; the user chose to
  keep the gear and to let the bike roll.
- Repeated questions: none.
- Escaped: the story didn't say that the fast gear rolls on, nor what Cycling Road does; asked in planning (D1, D2).
- Gates: `scripts/sanchin check`.
- Friction: the slow gear was described to the user as over twice as fast as running, before it was traced; it is a third
  faster (6 frames a tile against 8). The trace kit needed a per-frame `watch` again, the fourth story that writes it.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: the planning traces let go only as the bike took a tile, so the third tile after "Parado" was found in the
  hidden run; and the plan missed that the way's last step doesn't ask `Terrain.Step`, found by the generic spec review.
  Nothing escaped to the check by ear.
- Gates: `dotnet test` run in parts at the same time, `dotnet format`, `scripts/sanchin check`, four mutants of the brake,
  the end-to-end suite, both reviews.
- Friction: the save states planned for the hidden run had nowhere the bike has to brake for. The throwaway tool that
  walks was built for the third time (ST-83, ST-84); the kit still lacks it.

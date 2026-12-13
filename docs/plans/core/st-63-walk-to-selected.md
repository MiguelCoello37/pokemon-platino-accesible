# Plan — The core walks the character to what J and L have selected (ST-63)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-63 — Walk to what J and L have selected with Shift+G](../../stories/st-63-walk-to-selected.md) · **Other plans:** [tool](../tool/st-63-walk-to-selected.md) (the key and the D-pad)

## 1. Current state

- The core presses nothing but the touch screen (`src/AccessiblePlatinum.Core/ITouchScreen.cs:4`). It looks at the
  game after each frame (`src/AccessiblePlatinum.Core/GameSession.cs:96`) and reads the buttons the game saw
  (`src/AccessiblePlatinum.Core/NewPresses.cs:21`).
- `PointSpeech` holds the selection; G picks the selected point, or the nearest, and says its way
  (`src/AccessiblePlatinum.Core/PointSpeech.cs:86`).
- `WayOfMap.TryFind` gives the stretches from `view.Player` to a point (`src/AccessiblePlatinum.Core/WayOfMap.cs:25`);
  `WayFinder` takes the last step whatever the end tile holds (`src/AccessiblePlatinum.Core/WayFinder.cs:25`).
- A point says its name only inside its whole sentence (`src/AccessiblePlatinum.Core/IPointOfInterest.cs:23`).
- `OverworldView` reads neither the overworld's running task nor the player's avatar
  (`src/AccessiblePlatinum.Core/Overworld.cs:52`). The map objects give each object's tile and facing, the
  player's among them (`src/AccessiblePlatinum.Core/MapObjects.cs:12`).
- The start menu and a conversation leave the running screen the overworld's, so G works then
  (plan core/st-43, section 9).

### What the game does (pret/pokeplatinum `79f40c4`, and a hidden BizHawk on the user's save in slot 3, Floaroma Town, 2026-12-13)

- `FieldSystem + 0x10` is its running task: 0 while the character walks free, set by the start menu (X) and by
  a door entered or left (`include/field/field_system.h`).
- `FieldSystem + 0x3C` is the player's avatar; at `+0x1C` its state: 0 on foot, 1 on the bike, 2 surfing
  (`include/player_avatar.h`, `include/constants/player_avatar.h`). Traced: 0 on foot.
- The player's map object takes the tile it goes to as the step **starts**; the location follows 2 frames later.
  A step is 16 frames walking and 8 running. A step from another facing turns first (about 6 frames).
- Changing the held direction as soon as the map object is on the corner tile turns exactly there, running, with
  no extra step (four turns traced). Releasing during a step ends the walk at that step's tile.
- Pushing into the Pokémon Center's door sets the task in the frame the push starts, and the map changes about
  36 frames later.
- Inside, the player arrives on the exit mat; holding down there sets the task and leaves.
- A warp entrance east, west or south (`0x62`, `0x63`, `0x65`, `0x6C`, `0x6D`, `0x6F`) and stairs east or west
  (`0x5E`, `0x5F`) lead out only when pushed that way from their tile; north entrances, escalators and warp
  panels on stepping on them (`src/overlay005/field_control.c`, `Field_CheckMapTransition`,
  `Field_CheckTransition`).
- Holding B runs only with the running shoes, and does nothing else on the overworld while walking
  (`src/player_move.c`, `PlayerAvatar_IsRunButtonHeld`).

## 2. Design

### Contract with the tool: `IPad`

```csharp
/// The D-pad and the run button, which the project holds for the player while it walks them.
public interface IPad
{
    /// Whether the player held a direction of the D-pad in the last frame.
    bool PlayerHoldsDirection { get; }

    /// From the next frame on, until the next call: that direction and B held and no other direction,
    /// whatever the player presses; with null, no direction at all.
    void Hold(Heading? direction);

    /// The D-pad and B are the player's again.
    void Release();
}
```

`Heading` becomes public. `GameSession.Start` takes the pad. `Shortcut.Walk` is new.

### Modules

- **`Walking`** (new): the one walk under way. It is given the point's `PointKey` and goes on frame by frame:
  decides what the pad holds and says how it ended. It knows nothing of the selection.
- **`PointSpeech`**: `PressWay` and the new walk share one "pick": the map read, and the selected point of the
  category or the nearest, or what to say instead.
- **`IPointOfInterest`**: gives its name alone (`Name`, used by `Say` too) and whether it is **faced** instead of
  stepped on (a person, a Poké Ball, an obstacle).
- **`OverworldView`**: `Busy` (the task), `OnFoot` (the avatar), read with the pointers `Overworld` already reads.
- **`Terrain`**: `WarpPush(tile)`, the direction a warp tile has to be pushed to lead out, or none.

### Shift+G

1. With a walk under way: end it, say "Parado" (interrupting).
2. The pick. No overworld, busy, or not on foot: "Ahora no", and the selection stays.
3. Nothing in the category: what K says. No way: "No hay camino". Way empty: "Aquí".
4. Otherwise say "Caminando hasta {name}" (interrupting) and hand the point's key to `Walking`.

### Each frame of a walk, in this order

1. No overworld, or busy: the walk ends, nothing said (D6); except when pushing into a door or out of a warp
   (step 5). Memory that can't be read ends it with the unreadable-memory message.
2. The map changed, or the player is more than one tile from where they were (a save state loaded): it ends,
   nothing said; except on the step onto the goal (a connection's tile is on the next map), which arrives.
3. `PlayerHoldsDirection`: "Parado"; the pad holds nothing until the player lets the D-pad go, then is released
   (D3).
4. The player's tile is their map object's (it leads the location). The point is read again by its key and the
   way worked out again, only when the player, the target or any map object has moved (D2). Point gone or no way:
   "No hay camino", released.
5. Arrival:
   - a faced point: one step left and the player already faces that way → release, "Has llegado";
   - any other point, way empty (standing on it): if the tile has a warp push, hold it (leaving); else release,
     "Has llegado";
   - a door ahead on the last step: holding it enters. Once the task starts, or while leaving, the walk releases
     the pad and waits: map changed → "Has llegado"; task over on the same map (a locked door) → nothing.
6. Otherwise hold the first stretch's direction.
7. 60 frames holding with neither the player's tile nor facing changing: "No hay camino", released (D5).

Messages said after a frame ("Has llegado", "No hay camino", unreadable memory) don't interrupt; "Parado",
said on the player's press, does (D7).

Why per frame in the core and not a list of button presses: criteria 6 and 7 need the game read again while it
walks, and the tool stays a translator ([adaptadores-finos](../../architecture/standards/adaptadores-finos.md)).

### Messages

New ids: `WalkingTo` ("Walking to {0}" / "Caminando hasta {0}"), `Arrived` ("You're there" / "Has llegado"),
`Stopped` ("Stopped" / "Parado"). `NoWay`, `WayHere` and `NotNow` exist.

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

- Every risk of the way itself (plan core/st-43, section 4): terrain the game changes while it runs, bridges,
  ice, bike slopes. On foot the walk now runs into them; the 60 frames stop it instead of pushing forever.
- A connection tile that is water (kept by the user in ST-43): the walk pushes into it and ends with "No hay
  camino".
- Triggers on the way (a trainer's eye, a story event, tall grass) end the walk by design.
- Someone walking in a one-tile corridor can leave no way for a moment, and the walk ends with "No hay camino"
  (criterion 7 as written).
- Escalators, north entrances and warp panels weren't traced: the walk steps on them and waits for the map to
  change only if the task starts.
- Working the way out again is a search over the map; it runs only when something moved, with the cells already
  read kept for the walk.

## 5. Tests

- `tests/features/walk.feature`, the 14 scenarios of the delta. They need a fake pad and a fake that moves the
  character frame by frame over the drawing: tile and facing on the player's object, location behind, running
  with shoes, doors that take the task and change the map, the avatar state. `ToolSession` builds the pad.
- `WalkTests` (acceptance, through the tool), for what the criteria ask with no scenario: across a counter; a
  target that moves; a connection; an exit mat pushed out of; a locked door says nothing; a save state loaded
  mid-walk; 60 frames without progress; L choosing another keeps the goal; holding Shift+G counts once;
  Shift+G interrupts; after stopping, a direction moves the character again.

## 6. Steps

- [x] `IPad`, `Shortcut.Walk`, `OverworldView.Busy`/`OnFoot`; the fake pad and the walking fake game.
- [x] `Name` and faced on the points; the pick shared by G and Shift+G; "Ahora no", "Aquí", "No hay camino",
  nothing in the category.
- [x] `Walking`: straight and turning walks on open floor, arrival on a tile, "Caminando hasta", "Has llegado".
- [x] Doors, warp pushes, faced points and the counter.
- [x] Stopping by direction and by Shift+G; the game taking the character; loads and map changes.
- [x] Working the way out again, no way mid-walk, the 60 frames; `WalkTests`; `@pending` off at the close.
- [x] On the user's game, hidden, from copies of the save states: the core walks over the real memory to a door,
  a person, a Poké Ball and an exit mat (the Poké Ball walk not to its end: section 9).

## 7. Open questions

## 8. Decisions

- **D1** — The walk holds the D-pad and B through `IPad`; B is held always, so the game runs when the shoes and
  the place allow (criterion 2) without reading either. It never presses A, Y or anything else.
- **D2** — The way is worked out again from the player's tile whenever something on the map moved, instead of
  following the stretches of the start: one rule for turns, people in the way and moving targets.
- **D3** — The press that stops the walk doesn't move the character: the D-pad is held empty until the player
  lets go (the user, 2026-12-13; criterion 5).
- **D4** — A walk to a warp that needs one more push gives it, so it goes out of a building by its mat (the
  user, 2026-12-13; criterion 3).
- **D5** — 60 frames (about a second) without moving or turning end the walk with "No hay camino" (the user,
  2026-12-13).
- **D6** — "The game takes the character" is the overworld's running task, or no overworld: one signal for
  battles, conversations, menus, events and warps.
- **D7** — What is said after a frame doesn't interrupt the game's own speech.
- **D8** — Surfing answers "Ahora no", as the bike does (the user, 2026-12-13; surfing is out of the story).

## 9. Implementation

- `OverworldView.ReadOnFoot()` reads the avatar only when Shift+G asks, and can say it couldn't.
- `Walking.Start` is given the reader of the map's points by `PointSpeech`, which keeps the numbers of the
  visit; `Walking` holds neither.
- The way is worked out again when the player's object or any other object moves (a turn alone doesn't count): a target only
  moves as an object. `WayOfMap.TryReadWarpPush` answers which way a warp is pushed.
- The two plans were done in one session, one after the other, without sub-agents.
- Hidden BizHawk, 2026-12-13, a throwaway copy of the tool that pressed the shortcuts itself and kept the
  speech in a file, over copies of the save states: the Pokémon Center of Floaroma Town and through its door,
  across the counter to the nurse and out by the exit mat, and a boy, ending next to him. A walk to a
  Poké Ball (slot 2) was ended, silently, by a double battle on the way; no other Poké Ball in the slots had a
  way (criterion 6 seen; the faced arrival seen on people only).
- By ear (criterion 11): heard by the user on 2026-12-14, all well, a direction and Shift+G stopping the walk too.
- `@pending` comes off at close, not in step 1.

## 10. Review

| Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|
| generic-spec | hard | `Walking.cs` | A battle or event one step short of a floor goal was taken for a door: the walk stayed under way and could say "Has llegado". | Fixed: only a door or a warp push passes through (`WalkEnd`). |
| generic-spec | judgement | `Walking.cs` | Shift+G while a door opens said "Parado" and the character still went in. | Fixed: "Ahora no", and "Has llegado" is heard. |
| generic-spec | hard | `PointSpeech.cs` | Next to a person or Poké Ball and facing it, it said "Caminando hasta" instead of "Aquí". | Fixed. |
| generic-spec | judgement | `Walking.cs` | A save state one tile away on the same map doesn't end the walk. | Kept: the design tells a load by a jump of more than one tile. |
| generic-standards | hard (solid, I) | `Walking.cs`, `IPointOfInterest.cs` | `Start` and `Name` took the whole `OverworldView`. | Fixed. |
| generic-standards | judgement | `Terrain.cs`, `WayOfMap.cs`, `Walking.cs`, `BizHawkPad.cs` | The land cache as a raw dictionary; vague names; comments saying what. | Fixed: `LandCells`, names, comments. |
| generic-standards | judgement | `WalkingGame.cs`, `WalkSteps.cs` | The fakes repeat the facing numbers and the step. | Kept: the suite writes the game's numbers on its own. |
| standards-core | judgement | `IPointOfInterest.cs`, `Place.cs` | A flag plus a test of the point's kind would need editing for a new way of ending. | Fixed with the first finding: each point says its `WalkEnd`. |
| spec | judgement | `WalkSteps.cs` | "the walk has not pressed A" passes by itself. | Kept: `IPad` has no A. |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the story doesn't say what Shift+G does while surfing; asked in planning (D8).
- Gates: `scripts/sanchin check`.
- Friction: none.

### Delivery

- Corrections: none from the user. The reviews found three defects, fixed with a test each.
- Repeated questions: none.
- Escaped: none.
- Gates: `dotnet test`, `dotnet format`, `scripts/sanchin check`, `scripts/windows-checks.ps1` (21/21), by ear.
- Friction: ST-54 was delivered at the same time and shares BizHawk and the user's install, so this story waited
  for it to merge and rebased on it; one conflict, both adding messages at the end of `MessageId`.

# Plan — The Pastoria Gym's buttons, what the water does, and ways over the ground it leaves (ST-78)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-78 — Find the buttons of the Pastoria Gym and hear the ways its water leaves open](../../stories/st-78-pastoria-gym-buttons.md) · **Other plans:** none (the tool and the launcher don't change)

## 1. Current state

- **The points of a map** are joined in `PointsOfMap.Read` (`src/AccessiblePlatinum.Core/PointsOfMap.cs:13`); the
  buttons are coord events, not map objects, so nothing reads them. The nearest thing is the blue tile: a place that is
  a tile of the floor, with a kind of its own (`Place.cs:15`, `Category.cs:11` and `:13`).
- **What is heard on stepping on a tile** is `BlueTileSpeech`, which speaks at the step and holds only for a walk to
  that tile (`BlueTileSpeech.cs:46`). Nothing waits for something the game is doing.
- **A way** is searched by `WayFinder.Find` over what `WayOfMap` gives it (`WayOfMap.cs:47`): `Terrain.Step`
  (`Terrain.cs:105`), which knows walls, water to surf, ledges and bridges, and no height. The walker is a `Spot`, a tile
  and whether up on a bridge (`Terrain.cs:7`). The last step is taken whatever the ground (`WayFinder.cs:49`), if
  `KeepsLevel` lets it (`Terrain.cs:151`): right for a door or a person, wrong for a button on another level.
- **The land** is read up to its tiles (`LandData.cs:15`); the heights are in the same member of the cartridge, unread.
- **The saved game's features** are read already (`SavedGame.cs:66`), and the player's map object only up to its tile
  (`MapObjects.cs:20`); its height is right after.
- **A walk** says "Has llegado" when the character starts onto the goal's tile (`Walking.cs:275`), and ends without a word
  when a task takes the character. It searches the way again at each tile.

The facts of the gym, the traces and the rule of the heights are in
[the gym's note](../../implementation/pastoria-gym.md). What this plan leans on:

- Stepping on a button of another colour: the task starts 15 frames after the character takes the tile, the saved byte
  changes 1 frame later, and the task ends some 95 frames after the byte (159 between down and up), 2 frames after the
  ground takes the water's new height. The three colours and the water up are traced. The character's height doesn't change.
- A model of the game's rules over the player's ROM gives every way and "No hay camino" of the scenarios and the eight
  states of the puzzle. No tile is reached at two heights in one state. It has to look only at the plates the land's
  strips name: looking at them all gives 14 tiles a height the game doesn't use.

## 2. Design

**`PastoriaGym`** (new, static): the gym's facts. Map 122; the ten buttons, each its tile, its colour and its number,
in a table cited to `events.json`; `WaterOf(view)`, the level from the first byte of the features with id 1, none
elsewhere, with another id or with a byte above 2; false when the saved game can't be read. `WaterLevel` (new enum):
Low, Middle, High, each the level a colour leaves, so the colour pressed and the level are one value.

- `ButtonsOf(view)`: the ten points, empty on another map. They don't depend on the water, so neither do their numbers.
- `ButtonsThatMove(level)`: the tiles of the other two colours.

**`GymButton : IPointOfInterest`** (new): `PointKind.GymButton` (new, last), id its place in the table, one tile,
`WalkEnd.On`, entered from every side. Its name is `NumberedThing.Named`; `Say` joins it with the steps, as the others.
`Category.All` and `Category.Places` hold the kind, and `PointsOfMap.Read` adds the points.

**`LandHeights`** (new): the heights of a land, from the BDHC after its tiles, props and model. `Read(rom, file, land)`
is null when the cartridge doesn't give them or a count or an index goes out of the member; `At(x, z)` gives the
heights the game would weigh at the centre of a tile, in whole units (16 a tile): it finds the strip as the game does,
goes through the plates of its list and works out each plane, slopes too. `LandData` keeps the tiles; both share where
the member is. `LandCells` keeps the heights read beside the tiles, so a walk reads each land once.

**`IGround`** (new, internal): what `WayOfMap` asks of the ground. `Start(tile, onBridge, height)`, `Step`, `Jump`,
`CanEnd(spot, heading)` and `Unreadable`. `Terrain` implements it as it is today, `CanEnd` being its `KeepsLevel`, and
ignores the height. `Spot` gains `Height`, 0 wherever the height decides nothing, so the ways of every other map don't
change.

**`PastoriaGround : IGround`** (new): the gym's, over a `Terrain`, the heights and the level. The height of a tile for a
walker at a height is the game's rule: of the tile's own heights, the nearest; the water's when the tile is in its plate,
(1,2) to (25,39), the water is above and nearer, or the tile has none.

- `Start`: the tile's height for the height the map object has, which halfway through a step is in between.
- `Step`: what `Terrain.Step` allows, and besides: less than 20 of difference; not at the water's height on `0x59`; on
  `0x56`, `0x57` and `0x58`, only from height 0, 32 and 64.
- `CanEnd`: the same without the wall, so it serves a button, a person, the exit and the statues, which are walls.
- `Jump`: none.

**`WayOfMap`** picks the ground in one method, by the map, and both `TryFind` and `TryReadFloor` use it; with no level
to read in the gym, it answers false, as with any memory that can't be read. The buttons that would move the water join
what blocks a way. The finder looks at the ends before the steps, so the goal's own button isn't shut.
`MapObjectRecord` gains `Height`, read at 0x74 (`pos.y`, 12 bits of fraction) and rounded.

**`WaterSpeech`** (new), run by `GameSpeech.AfterFrame` after `_walking`. It keeps the level of the last frame of the
gym. When the level changes while the overworld runs a task and the player is on a button of that colour, it waits for
the task to end and says the button and the level, without interrupting. Leaving the overworld or the map forgets both.
"Has llegado" was said when the character started onto the tile, over 100 frames before, so the order needs no more.

**Texts** (`MessageId`): `OrangeButton`, `GreenButton`, `BlueButton` ("Botón naranja" / "Orange button"…),
`LowWater`, `MiddleWater`, `HighWater` ("agua baja" / "low water"…), joined by `Joined`.

Why this shape: the water isn't a wall that opens and shuts, it is a height, and the game's own rule is short. A table of
which tiles each level opens would put the game's map in the repository, against the vision. Putting the gym's rules in
`Terrain` would make every map's ground know a gym.

**For [ST-79](../../stories/st-79-pastoria-gym-hint.md)**: `PastoriaGround` takes the level as a value, not from memory,
so a search can ask for the floor at a level other than today's. No more is built for it here.

## 3. Constitution checklist

- atdd: ok — the story's scenarios, red before any code
- core-puro: ok — `IMemory`, `IRom` and `ISpeech` only, through what exists
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — gym button and water level are in the glossary; the decompilation's "yellow" isn't used
- fallos-esperados-sin-excepciones: ok — a member cut short or with wrong counts is null and ends in the message of the unreadable memory
- solid: ok — new modules; `WayOfMap` picks the ground in one place, and `Terrain` keeps its behaviour behind `IGround`; `Category`, `PointKind`, `PointsOfMap` and `GameSpeech` are the composition points
- god-module: ok — the gym's facts, the heights of a land, the gym's rule of a step and what is said are apart
- magic-address: ok — 0x74, the id 1, the plate, the behaviours and the 20 are named and cited to the decompilation and the traces
- literal-speech-text: ok — message ids, in both languages

## 4. Risks

- **Every way of the game goes through `WayOfMap`.** Step 3 changes its ground with no scenario of the gym in play: the
  suites of ways, walks and the Veilstone hint stay green before the gym's ground is added.
- **The strips.** A reading of the heights that ignores them passes the scenarios and is wrong in the real gym, on the
  tiles of the crossings. The units cover them, and step 7 compares with the real game.
- **.NET Framework in BizHawk**: a gym's way reads the tiles and the heights of two lands, some 11 KB, once per walk
  or press. Step 7 looks at the time of a press.
- **A trainer who comes up to the player** stays where they stop. Every walkway they stand on is wider than one tile.
- **Someone on the other level of a crossing** would block it ([ISSUE-06](../../issues/issue-06-other-level-of-a-bridge.md)).
  Nobody stands on one in this gym.
- **G while the water moves** answers for the level it is going to: the byte changes at once. The character can't walk
  meanwhile, and Shift+G says "Ahora no".

## 5. Tests

- `tests/features/pastoria-gym.feature`, the scenarios of ST-78, with `ACCESSIBLE_PLATINUM_RUN_PENDING=1` and a filter
  that leaves out those of ST-79.
- **The floor of the scenarios**, columns 0 to 25 and rows 0 to 43, everything else wall. It is made up
  ([decision 0003](../../architecture/decisions/0003-read-the-rom.md)): corridors laid out so that the model of section 1
  gives every answer of ST-78's scenarios, and those of ST-79's hints, 6 buttons from coming in. It isn't the gym's:

  ```
  ##########################
  ##########################
  ##########################
  ##########################
  #############H############
  ###HHHHHwHHHHH############
  ###H######################
  ###H54M21LLLLLLLLLLLLLLLLL
  #########################L
  #############HHHHH#######L
  #############H###########L
  #############5###########L
  #############4###########L
  #######MMMwMMM#####HH####L
  #######M#####M######H####L
  #######M#####2######HH54#L
  #######M#####1######H##M#L
  #######M#####L######H##M21
  #######M#####L######H##M##
  #######M#####L######H##M##
  #######M#####L######H##M##
  #######4#####L######H##M##
  #######5#####L#####MwMMM##
  #######H#####L#####MH##M##
  ######HHHH###LLLL##MwMMM##
  ######H#########L###H##M##
  ###MMMwMMMMMMM##L###H##M##
  ###M##H######M##L###H##M##
  ###M##H##LLLLwLLL###H##M##
  ###M##H##1###M######H##M##
  ###M##H##2###M######H##M##
  ###M##H##M###M######H##M##
  ###4##H##4###M######H#####
  ###5##H##5###M######H#####
  ###HHHHHHHHHHwHHHHHHH#####
  #############M############
  #############M############
  #############M############
  #############4############
  #############5############
  #############H############
  #############H############
  #############X############
  ##########################
  ```

  `H` is dry ground at 64 and `X` the exit's mat, at 64 too; `5`, `4`, `M`, `2`, `1` and `L` are at 56, 40, 32, 24, 8 and
  0 with `0x59`; `w` is at 0 with nothing else, a walkway that floats. The Leader is at 13,4. The green button at 10,30
  and the orange one at 9,14 fall on walls, which changes nothing: no scenario walks to them.
- **`DrawnMap`** takes heights by character and writes the BDHC of each land: one plate per tile, one strip per row.
- **`PastoriaGymGame`** (new) in the suite: the floor, the byte, and the frames of the trace after a step onto a button
  of another colour. `WalkingGame.Gym` stops being Veilstone's own class: a small interface of the suite, with what
  `WalkingGame` calls today and the end of a step, that both gyms implement. The fake says by a rule of its own which
  step the water allows and the height the character is left at, so that a wrong one in the core doesn't hide; the walks
  of the scenarios go through it.
- "1 step from the button" is a neighbour the player can step from with that water, not always the same: with the water
  up, 3,33 is under it.
- **Units**, through the tool where something is heard:
  - `LandHeights`: a slope; two plates on a tile, one of them outside its strip's list; a tile on the edge of two strips;
    a member cut short, or with an index out of range, is null.
  - The gym's ground: `0x56`, `0x57` and `0x58` from the right height and from another; under and over at one crossing;
    a statue, on a wall, has a way; a way asked for halfway up some stairs.
  - The water's speech: a saved state loaded with another level says nothing, nor does coming in; a walk to a button
    already pressed says only "Has llegado"; the features of another map leave G with the message of the memory.
  - The wording in English.

## 6. Steps

- [x] 1 — `DrawnMap`'s heights, the floor, `PastoriaGymGame` and the steps; the scenarios of ST-78 red for the right
  reason (no button in the list, a way through the water). `@pending` stays until the close.
- [x] 2 — `PastoriaGym`, `GymButton`, the kind, the categories and the texts: the scenarios of criteria 1 and 2 green.
- [x] 3 — `IGround`, with `Terrain` behind it, and `Spot.Height`: nothing heard changes, the whole suite green.
- [x] 4 — `LandHeights` with its units, and `MapObjectRecord.Height`.
- [x] 5 — `PastoriaGround` and the buttons that block, in `WayOfMap`: the scenarios of criteria 5, 6 and 7 green.
- [x] 6 — `WaterSpeech`: the scenarios of criteria 3 and 4 green.
- [x] 7 — With the player's permission, a hidden and silent BizHawk over a copy of slot 1: the core's ways, run over
  dumps of the game's memory with the water down, at the middle and up, against the scenarios' and the walked ones; and
  the time of a press. Mind [the kit's warning](../../implementation/trace-kit.md#the-actions) on moving the character.
- [x] 8 — The player's guide in both languages, `scripts/check` green, the build installed (`scripts/install-tool.ps1`)
  and criterion 8 by ear.

They fit the 2 days.

## 7. Open questions

## 8. Decisions

- **D1** — The heights are the game's, read from the cartridge and worked out with its own rule; no list of what each
  level opens.
- **D2** — Reading them is within [decision 0005](../../architecture/decisions/0005-terrain-from-the-rom.md): they are
  the terrain of a land, in the member already read, for an aid to moving that says nothing the screen doesn't show. Its
  point 1 names walls and behaviours as what the terrain was then known to hold; its risk named the gyms' mechanisms.
- **D3** — The level comes from the saved game, not from the plate in memory: it is the one the story's note traced, and
  the two agree whenever no task runs.
- **D4** — The buttons are a table in the core, as the doors of the Hearthome Gym: the game's events give their tile but
  not their colour, only a script's number.
- **D5** — The end of the water is the end of the task, not a count of frames: the time depends on how far it moves.
- **D6** — Heights in whole units: every plate a crossing asks an exact height of is flat, and on stairs the game's
  fractions (56.03) decide nothing.
- **D7** — No player-facing choice was open after the story; the technical ones were the tech-lead's, as the player asked.

## 9. Implementation

- `0x59` shuts a tile only where its height comes from the water, not whenever it equals the water's: a walkway level
  with it is dry (`TerrainCollisionManager_WillPlayerCollide`). The plan's "not at the water's height" left no way
  over the middle walkways in the scenarios' floor.
- The floor of the scenarios writes `m` for the plan's `M`: `DrawnMap` reads `M` as the Mart's door.
- Step 7: a dump of the player's game (slot 1, in the gym), with the player's tile, height and the water patched, gave
  the core the same nine ways and "No hay camino" as the scenarios; a press took 4 ms at most after the first (44 ms),
  on .NET 8. With the water up the Leader has a way from 3,6, and the people the floor leaves in reach have theirs.

## 10. Review

| Source | Kind | Finding | Outcome |
|---|---|---|---|
| generic-spec | hard | A state loaded while the water moves kept the press and said it (`WaterSpeech`). | Fixed, with its unit. |
| generic-spec | judgement | A state with a menu open on a button, from another level, would speak. | Kept: the same memory as a press. |
| generic-spec | judgement | A person or statue with no plate inside the water's plate would take the water's height. | Compared with the real game in step 7. |
| generic-spec | hard | Units weak or missing: the edge of two strips, a loaded state, coming in, the upper walkway, a tile with no height. | Fixed. The English wording is checked on the message table, as in the other gym. |
| generic-standards | hard | Unnamed offsets of the BDHC; comments that said what. | Fixed. |
| generic-standards | judgement | Two switches over the water level; the cell of a tile worked out twice. | Fixed. |
| generic-standards | judgement | `WayOfMap` asks the map (solid, O); `ButtonsOf` takes the view (solid, I). | Kept: section 2 makes one method the composition point, and the gyms read the view alike. |
| generic-standards | judgement | `Terrain` and `LandCells` read heights too; `Low`/`High` against the glossary's "down"/"up"; a new kind touches three lists. | Kept: section 2's shape and words. |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the model that gave the scenarios' ways looked at every plate; the game looks only at those of a strip. The
  ways were the same, but a tile's height wasn't. Found by reading `bdhc.c` again after a trace that disagreed.
- Gates: `scripts/sanchin check`.
- Friction: moving the character far by writing its tile makes the game keep the wrong land in use, and two traces
  showed walls that aren't there. The kit's note now says so, and how to tell.

### Delivery

- Corrections: none; criterion 8 passed by ear on 2026-12-26.
- Repeated questions: none.
- Escaped: the plan's rule for `0x59`, read to the letter, left the scenarios without their ways; the scenarios caught
  it and the game's code settled it. The spec review found the press a loaded state kept, and weak units.
- Gates: `scripts/check --no-pending`, `scripts/sanchin check`.
- Friction: comparing with the real game took one memory dump, patching the player's tile, height and water, and a
  throwaway program over the core; no walking in BizHawk. `scripts/install-tool.ps1` records no commit for a worktree
  under `\\wsl.localhost`, which Windows' git refuses as of dubious ownership.

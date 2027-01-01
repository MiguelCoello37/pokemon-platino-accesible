# Tracing the real game: the kit

[Docs](../index.md) · [Implementation notes](index.md)

`scripts/trace/` runs the player's Spanish Platinum in a BizHawk that nobody sees
or hears, plays a list of actions on it, and leaves pictures and main RAM dumps
to read. It is how the screens of [ST-62](forget-move-screen.md) and
[ST-69](battle-switch-screen.md) were traced; before it, each story rebuilt the
same scripts in a temporary folder (2026-12-19).

Ask the player first: it is hidden and silent, but it runs their BizHawk.

## Running it

From PowerShell on Windows:

```powershell
powershell -ExecutionPolicy Bypass -File \\wsl.localhost\ubuntu\home\miguel\projects\pokemon-platino-accesible\scripts\trace\run.ps1 -Actions C:\path\actions.txt
```

- `-Work` is the folder it works in, `%TEMP%\ap-trace` by default: outside the
  repository and without spaces, which break BizHawk's command line.
- `-Rom` is the game; by default the `.nds` in the repository's root, or in the primary checkout's from a worktree. It is
  copied to `rom.nds` in the work folder.
- States left by `save` are loaded from the folder of the actions' file too: they are copied into the work folder.
- Any state of the [collection](#the-collection-of-states) is loaded by its name, too; one next to the actions wins. A state found nowhere stops the run.
- `-TimeoutSeconds` stops BizHawk if the actions never end (240 by default).
- `-Keep` is how many runs' results stay in the work folder, this one's among them (10 by default).

It copies the player's slots (`slot1.State` to `slot9.State`) and saved game
into the work folder, so a run never touches them, and writes a `config.ini`
from the player's own with the sound off, no speed limit, no update check and
the saved game in the work folder
([hidden and silent](bizhawk-window.md#running-it-hidden-and-silent)).

What a run leaves is `log.txt` (each action with the frame it ended on), the pictures and the dumps. They are in a folder
of their own, `runs\<date and time>`, whose path the run prints last: note that one, as `out\` is only a link to the last
run's. The oldest are deleted past `-Keep`.

**A run that fails exits with 1** and ends its log and its errors with the line that is wrong and why:

```
FAILED line 10, until 20 tile 1,1: 20 frames passed without tile being 1,1; it is 701,592 @254971
```

- All the lines are read before the first is played, so an unknown action, a misspelt button or field, a missing number or a
  word too many costs the seconds BizHawk takes to open.
- It also fails on a state BizHawk doesn't load, a key that isn't in `Shortcut.cs`, a team screen that never opens for
  `team`, a limit of `until` that passes, and on reaching `-TimeoutSeconds`.

## The collection of states

`%USERPROFILE%\AccessiblePlatinum-states` holds the save states to trace with, outside the repository because the game
never enters it. Each is named by its place, then the spot or the situation: `hearthome-gym-entrance.State`,
`battle-...` in a battle. `states.tsv` says of each its map and tile, what it is good for and where it came from. The
player's slots change; these don't.

```powershell
powershell -ExecutionPolicy Bypass -File scripts\trace\states.ps1 list gym
```

```powershell
powershell -ExecutionPolicy Bypass -File scripts\trace\states.ps1 add -From 3 -Name eterna-gym-entrance -About "Before the first trainer."
```

- `-From` is a slot's number, 1 to 9, or a `.State` file, such as one left by `save`.
- `add` plays the state hidden before storing it, writes down its map and tile, and prints where its picture is. It never
  replaces one that is there, and refuses one that BizHawk doesn't load.

## The actions

One per line in a text file; blank lines and lines starting with `#` are skipped.

| Action | What it does |
|---|---|
| `load slot3.State` | Loads a copied slot, then two frames. |
| `watch tile task` | Logs these [fields](#fields) in every frame of the actions that follow. `watch changes tile task`: only the ones that change. `watch stop` ends it, and another `watch` replaces it. |
| `field cursor 0x021BF880->0x34->0x18:u32` | Gives a name to a [field](#fields), for the lines after it. |
| `until 600 task none` | Goes on when a field has a value, or fails after 600 frames. `until 600 speed not 0`: when it has another one. |
| `until 600 said Has llegado` | Goes on when the tool says a text with these words in it, written exactly as it says them; only with `-Tool`. A text said during the last action that took frames counts too, so it goes right after the `key`. |
| `until 600 free` | Goes on when the character is the player's: the overworld is the screen and nothing has run in it for four frames. |
| `set speed 0` | Writes a value to a field of one number. It [alters the game](#altering-the-game). |
| `repel on`, `repel off` | Holds a repel active. It [alters the game](#altering-the-game). |
| `calm on`, `calm off` | Keeps trainers from challenging the player. It [alters the game](#altering-the-game). |
| `wait 20` | Lets 20 frames pass. |
| `press A [4]` | Holds a button, or several joined with `+`, 4 frames (or the number given), then two frames with nothing. Names as BizHawk's DS pad: `A`, `B`, `X`, `Y`, `Up`, `Down`, `Left`, `Right`, `L`, `R`, `Start`, `Select`. |
| `rep 3 Right 40` | Presses a button 3 times, 4 frames each, with 40 frames after each press. |
| `key RepeatPage` | Presses one of the project's keys, by its name in `Shortcut.cs`; only with [`-Tool`](#hearing-the-tool-itself). |
| `touch 128 96 [4]` | Touches the touch screen at x, y for 4 frames, then two frames with nothing. |
| `probe name` | Logs `PROBE name` and the map and tile the player is at, or `not on a map` in a battle or another screen. |
| `shot name` | `out\name.png`: both screens, the top one on the left. |
| `dump name` | `out\name.bin`: the 4 MiB of main RAM, from `0x02000000`. |
| `save name.State` | Saves the state in the work folder, to load it in a later run. |
| `track 60 [Down+B]` | Holds the buttons (joined with `+`; none if left out) for 60 frames and logs, each frame, the player's map object tile and the location in `out\log.txt`. |
| `team 6 328 264` | After the press that uses an item on a Pokémon, makes the [team screen](party-screen.md) open for another mode, item and move: to hear what a person far away in the story asks. What the game does with the answer isn't that person's. |
| `put 587 642` | Writes the player's tile in its map object and in the location, then two frames. The screen's camera doesn't follow it, so a picture right after shows the old place. |

**Moving the character far with `put` can leave the game walking on another land.** The game keeps up to four lands
loaded and changes them as the character crosses the middle of one (every 16 tiles). A jump over that line confuses it:
some 150 frames later the tiles it asks are those of the land next to it, and there are walls that aren't there, with the
picture still right. Traced in the Pastoria Gym, 2026-12-26. Walk over the line and use `put` only within the same
quarter of a land. To tell: at `LandDataManager + 0x90` (`FieldSystem + 0x28`) there are four pointers to loaded lands,
each starting with its tiles; 4 bytes, the cell of the matrix and the tile, 4 bytes each, and one byte with which of the
four the character is on. That one's tiles must be those of the cell. `put` doesn't write the height either (`pos.y`, + 0x74
of the map object), which decides what can be walked where the ground has levels.

## Fields

What `watch`, `until` and `set` name. These have names already:

| Field | What it holds |
|---|---|
| `tile`, `location` | The tile of the player's map object and of the location, `587,642`. The location follows some frames later. |
| `map` | The location's map number. |
| `facing` | `up`, `down`, `left` or `right`. |
| `height` | The map object's `pos.y`, in the ground's units. Only read. |
| `task` | The overworld's running task: `none`, `script:10004` with the script's number, or `other`. Only read. |
| `avatar` | `walking`, `cycling`, `surfing`, or the state's number (`include/constants/player_avatar.h`). |
| `speed` | The avatar's speed, 0 to 3, which the [bike](riding-the-bike.md) uses. |
| `screen` | `overworld`, or the address of the running screen's data. Only read. |
| `repel` | The steps a repel has left. |

Any other is written as where it starts, how to go on and its type, without spaces:

- **Start**: an address (`0x021BF880`), or one of these, found anew in each frame: `@field` (the `FieldSystem`, also while
  the Bag or another screen is open), `@player` (the player's map object), `@object7` (the first map object with local id 7),
  `@avatar`, `@location`, `@page25` (that page of the saved game) and `@app` (the `ApplicationManager` of the screen opened
  over the overworld).
- **Then** any number of `+0x18`, which adds, and `->0x18`, which follows the pointer that is there and then adds.
- **Type**: `:u8`, `:u16`, `:u32`, signed `:s8`, `:s16`, `:s32`, or `:x8`, `:x16`, `:x32`, shown in hexadecimal.

`@avatar+0x38->0x00:u16` is the bike's gear. A field that can't be read, because a pointer leaves main RAM, is shown as `-`
and no `until` takes it for any value. Memory that was freed still reads as something: the fields of a screen mean nothing
before it opens and after it closes.

The cursor of the [region map](region-map.md#traced-per-frame-planning-of-st-75-2026-12-26), which ST-75 traced with a
copy of the kit, from the counter of Hearthome City's Pokémon Center to its wall map:

```
wait 300
load hearthome-pokecenter-counter.State
field cursorX 0x021BF880->0x34->0x18:u32
field stage 0x021BF880->0x34->0x13:u8
field nameLength 0x021BF880->0x88->0x02:u16
field state 0x021BF880->0x08:u32
press Right 84
press Up 70
until 60 free
press A
until 200 state 4
watch changes cursorX stage nameLength
press Left 14
```

Each line of `watch` starts with `~` and the frame: `~256186 cursorX=13 stage=2 nameLength=0`.

## Altering the game

`set`, `repel` and `calm` write in the game's memory, and say so in the log in lines that start with `ALTERED`. `put` and
`team` write too, without that line. A run with any of them shows how the tool reads and says what is there, but **doesn't
prove that the player can get there**, nor what the game would do by itself. Say in the plan what was altered.

- **`set`** writes once: the game can write over it in the next frame, and nothing else that depends on the value changes.
- **`repel on`** writes 250 steps in each frame, so it never ends and its message never comes: a run with it doesn't prove
  what happens when a repel runs out. As the game's own, it only keeps away wild Pokémon of a lower level than the first of
  the team that can fight. On Route 218, the same 45 rounds over the water met a wild Pokémon without it and none with it
  (2027-01-01).
- **`calm on`** sets to 0 the `trainerType` (+ 0x18 of the map object) of everyone who looks for the player, also of those
  who appear later. They still stand in the way and talk when spoken to, but those who turn to look around may turn in
  another way. It doesn't prove that a walk gets past a trainer. In the Canalave Gym, the same walk was stopped at 22,15
  without it and reached its end with it (2027-01-01).
- **`calm` fails in the two rooms of the Hearthome Gym**: they keep a list of their own, made on coming in.
- Both last until `off`, which puts back what there was, and go on after another `load`.

## Hearing the tool itself

With `-Tool`, the project's own tool runs on the traced game, and what it would say goes into `out\log.txt` among the
actions: a flow can be checked before asking the player to listen (ST-83, ST-87).

```powershell
powershell -ExecutionPolicy Bypass -File scripts\trace\build-tool.ps1
```

```powershell
powershell -ExecutionPolicy Bypass -File scripts\trace\run.ps1 -Tool -Actions C:\path\actions.txt
```

- `build-tool.ps1` copies the player's BizHawk and the code into `%TEMP%\ap-trace-tool` and builds there a tool that
  writes instead of speaking: nothing is heard and the player's install isn't touched. Run it again after each change to
  the code. `-Checkout` builds a story's worktree.
- `[812] SAY! text` is a text that interrupts, and `SAY+` one that waits its turn. The number is the tool's own count of
  frames, not the one after `@` in the actions.
- Start the actions with `wait 600`: BizHawk starts the tool a second time soon after opening (between its frames 115 and
  276 in the traces of 2026-12-28), and it says "Listo" again and forgets what it had said, in the middle of the flow.
- To this tool the speech is never busy: what depends on a text still being said must be checked by ear.
- `run-all.ps1 -Folder C:\path [-Tool]` plays all the `.txt` files of a folder at once and prints their logs. Three or
  four at a time: each is a BizHawk going as fast as it can.

## Comparing two versions

What a change must not alter, or how what is said changes, is heard by playing the same lists with two versions of the tool:

```powershell
powershell -ExecutionPolicy Bypass -File scripts\trace\compare.ps1
```

- It compares this checkout as it is now with `main`. `-Before` and `-After` take a commit, a branch or a checkout's folder.
- `-Lists` is a list of actions or a folder of them; by default `scripts/trace/tours/`, which goes through the gyms, Iron
  Island's cave, some places outdoors, walks into buildings, through a rock and over water and, in `screens-*.txt`, the menus and screens, with T and the keys on each. A story adds its own tour there when none goes through what it changes.
- It prints one line per list and, for each action after which something else is said, both texts. It exits with 0 if all
  is the same, 1 if something differs, and 2 if a list could not be compared: a build that fails, a run that times out or a
  tool that says nothing is never taken as "the same".
- Frame numbers are left out: the tool's second start comes some frames sooner or later in each run, and nobody hears it.
- The fourteen tours take some five minutes. One comparison runs at a time; a second one waits for it.
- It compares what is said, not where the character ends up.

## Long walks over water

Wild Pokémon end a long walk over water (ST-84): `repel on` keeps them away. The steps left are byte `0x14F` of page 25 of
the saved game (`FieldSystem + 0x0C`, found as in [starting to surf](starting-to-surf.md);
`SpecialEncounter.repelSteps`, pret/pokeplatinum `include/struct_defs/special_encounter.h`).

## Reading a dump

`scripts/trace/ram.py`, from WSL (only Python's standard library):

| Command | What it prints |
|---|---|
| `ram.py out/a.bin screen` | The running screen's data (`0x021BF880`): during a battle, the `BattleSystem`. |
| `ram.py out/a.bin tasks` | The main task manager's tasks and their arguments: a screen drawn by a task over the battle, as the forget-move and switch screens, is one of them. |
| `ram.py out/a.bin hex 0x022D40D8 32` | Bytes at an address. |
| `ram.py out/a.bin find 0x022CE924` | Where a 32-bit value, such as a pointer, is stored: what points to a structure. |

Its `Ram` class (`u16`, `u32`, `pointer`, `tasks`, `find`) can be imported by a
throwaway script that reads one story's structures. Such scripts stay in the
scratchpad; what they find goes into a note here.

The addresses are the Spanish Platinum's, as the core's version table has them.

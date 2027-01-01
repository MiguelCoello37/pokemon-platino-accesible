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

It copies the player's slots (`slot1.State` to `slot9.State`) and saved game
into the work folder, so a run never touches them, and writes a `config.ini`
from the player's own with the sound off, no speed limit, no update check and
the saved game in the work folder
([hidden and silent](bizhawk-window.md#running-it-hidden-and-silent)). What it
leaves is in `out\`: `log.txt` (each action with the frame it ended on), the
pictures and the dumps.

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
| `wait 20` | Lets 20 frames pass. |
| `press A [4]` | Holds a button 4 frames (or the number given), then two frames with nothing. Names as BizHawk's DS pad: `A`, `B`, `X`, `Y`, `Up`, `Down`, `Left`, `Right`, `L`, `R`, `Start`, `Select`. |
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

Wild Pokémon end a long walk over water (ST-84). A throwaway action can give the character a repel: page 25 of the saved game
(`FieldSystem + 0x0C`, found as in [starting to surf](starting-to-surf.md)), byte `0x14F`, is how many steps are left of
it (`SpecialEncounter.repelSteps`, pret/pokeplatinum `include/struct_defs/special_encounter.h`). Writing 250 before the
walk keeps them away (traced on Route 218).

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

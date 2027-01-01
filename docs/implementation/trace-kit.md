# Tracing the real game: the kit

[Docs](../index.md) · [Implementation notes](index.md)

`scripts/trace/` runs the player's Spanish Platinum in a BizHawk that nobody sees
or hears, plays a list of actions on it, and leaves pictures and main RAM dumps
to read. It is how the screens of [ST-62](forget-move-screen.md) and
[ST-69](battle-switch-screen.md) were traced; before it, each story rebuilt the
same scripts in a temporary folder (2026-12-19).

Ask the player first: it is hidden and silent, but it runs their BizHawk.

When each step depends on what the last one showed, [play it live](#playing-live) instead of writing the list beforehand.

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

### Moments that had no state

Checks of earlier stories left these out for want of a state. Each was reached by playing live on a copy of the player's game,
without altering it, and then loaded in another BizHawk to see the moment happen (2027-01-01).

| Moment | Left out by | State |
|---|---|---|
| Rowan's lists | [ST-96](../plans/core/st-96-screens-by-registering.md) | `rowan-before-first-list`, `rowan-before-boy-or-girl`, `rowan-before-rival-names` |
| Rowan's Poké Ball | ST-96 | `rowan-before-poke-ball` |
| The forget-move screen of a battle | ST-96 | `battle-before-learning-fifth-move`, `battle-level-up-stats` |
| A real tree to cut | [ST-101](../plans/core/st-101-walk-by-what-takes-it-over.md) | `eterna-city-cut-tree` |
| A locked door | ST-101 | `canalave-city-locked-inn` |
| A connection entered by surfing | ST-101 | `route-219-surfing-to-220` |
| The second room of the Hearthome Gym | [ST-71](../plans/core/st-71-hearthome-gym-doors.md) | `hearthome-gym-room-2` |

Without one still:

- **A door straight from the water** isn't in the game. Of the 1,213 warps of `res/field/maps/*/events.json`, looked up in the
  terrain of the player's cartridge, only one has surfable water beside it: that of a house of Sunyshore City that isn't used, at
  832,750, on a shut tile that is no door. All the others have two tiles of land or more in between.
- **A room of the Hearthome Gym with trainers to beat**: in the states there are, the one of them that was approached neither
  challenges nor answers. It takes a saved game from before that gym.
- **The Pokémon League's lifts and the Snowpoint Temple** ([ST-93](../stories/st-93-pokemon-league-lifts.md),
  [ST-100](../stories/st-100-snowpoint-temple-ice.md)): the player's story, with six badges, hasn't got there.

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
| `why bag-open` | [Reports](#why-is-nothing-heard) why each screen is or isn't heard in that frame, and what each key would do, in the log and in `out\bag-open.txt`; only with `-Tool`. |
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

## Playing live

`live.ps1` opens the game hidden and silent, with the tool, and leaves it standing still: each command plays some actions, prints
what happened and stops it again, so the next step is decided with the last one's answer. It needs `build-tool.ps1`, as `-Tool` does.

```powershell
powershell -ExecutionPolicy Bypass -File scripts\trace\live.ps1 start -State hearthome-pokecenter-counter
```

```powershell
powershell -ExecutionPolicy Bypass -File scripts\trace\live.ps1 do "press A" "wait 60"
```

```
SAY! Hola, te doy la bienvenida al Centro Pokémon.
= @255995 map 101 tile 8,6 facing up, walking, task script:1
```

```powershell
powershell -ExecutionPolicy Bypass -File scripts\trace\live.ps1 store hearthome-nurse-talking "The nurse's first message."
```

```powershell
powershell -ExecutionPolicy Bypass -File scripts\trace\live.ps1 stop
```

- **`start`** takes some 13 seconds. Without `-State` the game is at its title, with a copy of the player's saved game. `-Actions`
  plays a list first and goes on from its end, or from the line that failed.
- **`do`** takes any of [the actions](#the-actions), each in quotes. All are read before the first is played; if one fails, the rest
  aren't played, it exits with 1 and the game stays open where it was. Without actions, it says where the game is.
- **What it prints** is what was said, what the actions log and, after `=`, the frame and where the game is; of `shot` and `why`, the
  file's path. Of `why`, only what is on screen, T and the keys a screen takes: the rest is in its `.txt`. Over 40 lines, the middle
  is left out. Everything is in `log.txt`, in the folder `stop` names.
- **States**: `save name.State` keeps one in the work folder, for `load` in this game or a later one of the same `-Name`.
  `store name "what for"` adds it to the [collection](#the-collection-of-states), after playing it in another hidden BizHawk, and
  writes down if the game was [altered](#altering-the-game) before it. Names don't say a folder, and `save` refuses one that the
  collection has.
- **`stop`** closes the game and names `played.txt`: the list of all that was played, for `run.ps1 -Tool -Actions`. The one of a
  trial through a menu, a conversation, a Yes/No, a walk, a touch and a reloaded state gave the same log, frame by frame, and the same
  4 MiB of RAM (2027-01-01). An action that failed half way is written as the frames it waited; if it wasn't an `until` or a
  `wait`, a comment warns that from there on it isn't the same.
- **A command that takes over `-TimeoutSeconds`** (100) fails, and the game waits there. Long ones go in several, or with a higher limit.
- **A forgotten game** closes after `-IdleMinutes` (20) without commands, and leaves itself as `abandoned.State`: `start -State
  abandoned` goes on from it. A BizHawk that no longer answers is stopped after two minutes by the hidden PowerShell that `start`
  leaves looking after it. Traced with each of the two missing.
- **Two games at once** need a `-Name` each, in all their commands. Without it, `main`: if `start` says it is open already, it may be
  another session's.

## Why is nothing heard?

When something is silent or the wrong screen answers, `why <name>` in the list of actions, at the moment it happens, gives the
reason in one run, with no probe to write (ST-96 put the screens in one list; before, [ISSUE-11](../issues/issue-11-battle-bag-silent-when-first-opened.md)
took a dump and a watch of each opening):

```
wait 600
load battle-ninja-boy-torterra.State
wait 60
press Down
wait 30
press Down
wait 30
press A
wait 150
why bag-open
```

With the code that had that bug, the log says (shortened):

```
WHY   no        BattleBagSpeech: gave up after BattleBagScreen.Find:58, 3 reads: 021BF880=0x022BFCD0, 022BFE6C=0x022D40D8, 022D40D8=0x004D004D
WHY   ON SCREEN page of a text box "¿Qué debería hacer TORTERRA?"
WHY   RepeatPage: no screen answers; TextBoxSpeech says "¿Qué debería hacer TORTERRA?"
```

The third read of the line 58 is the Bag's context, and it holds no pointer: the battle's pointer, `0x022D40D8`, doesn't
lead to the Bag. `out\bag-open.txt` has the same lines with the code of each check under them:

```
BattleBagScreen.Find:58, 3 reads: 021BF880=0x022BFCD0, 022BFE6C=0x022D40D8, 022D40D8=0x004D004D
    | if (!MainRam.TryReadPointer(memory, addresses.ScreenData, out var battle)
    |     || !MainRam.TryReadPointer(memory, battle + SubscreenOffset, out var bag)
    |     || !MainRam.TryReadPointer(memory, bag + ContextOffset, out var context)
    |     || !MainRam.TryReadPointer(memory, context + BattleOffset, out var owner)
```

How to read it:

- **The screens** go in the order of `GameSpeech`, which is the one the keys ask them in. `ON SCREEN` is recognised, with what it
  remembers; `no` isn't, with the check furthest on in its search and, when another ran after it, the last one too; `no keys` is heard by itself and takes no key. A `no` that also
  shows what it remembers was found, but is between two of its moments, as a Bag that is still opening.
- **The reads** are in the order of the code. How many a check made is how far it got: the one that failed is the last, or a
  comparison after it that reads nothing. In a search through a list, `28 times (1 got to 3 reads, ...)` shows the candidate
  that came closest, not the last. The line of the log is a summary: when it isn't clear, the `.txt` has every check.
- **The keys** say which screen answers, which ones on screen don't take the key or have nothing for it at that moment, and what
  would be said and by whom. Each is pressed on a copy of the tool's session, so the run goes on as if nobody had asked: no walk
  starts and no datum moves. With 58 of them in the battle's tour, what was said was the same (2027-01-01).
- **Recognised and silent**: the screen is there but had nothing new to say. What it remembers is in the `.txt`.
- **A state saved with a text on screen** shows no page and `_previousWaiting=True`: the text waits for A, and its page began
  before the tool was listening, so T says nothing. In the game, where the tool saw it begin, T says it.
- It reports the frame after the action before it, and takes two frames. What was said in that frame is in the log, as always.

It knows no screen by name: `scripts/trace/why/`, which only the trace's build has, listens to what the core's own code reads,
so a new screen in `GameSpeech` is reported without touching it. What it does need is the list of screens, `_screens`, and the
other fields of `GameSpeech` it names: if they move on, `why` fails saying which one is missing.

`compare.ps1` builds without it, as it also builds older versions: a list for it has no `why`.

What it can't tell: the value of what was worked out without reading the memory, and why a text was not the right one.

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

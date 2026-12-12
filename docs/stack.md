# Stack

[Docs](index.md)

Chosen by [decision 0001](architecture/decisions/0001-stack.md); read it
for the reasons and the alternatives.

## What the project is built with

- **Platform:** Windows, with NVDA, JAWS or another screen reader.
- **Emulator:** BizHawk 2.11.1 (its NDS core is melonDS). The project is a
  BizHawk external tool written in C#.
- **Information source:** the game's RAM, read while it runs, and the loaded
  ROM, read only, for the words of what the game is showing
  ([0003](architecture/decisions/0003-read-the-rom.md)); never OCR, never a
  modified ROM.
- **Speech:** Tolk (the running screen reader, SAPI as fallback), behind
  the project's `ISpeech` interface.
- **Launch:** a small accessible launcher opens BizHawk with the player's
  ROM and the tool loaded.
- **Language:** C#. Tests with NUnit and Reqnroll (Gherkin).

## Layout

| Path | What it is | Target |
|---|---|---|
| `src/AccessiblePlatinum.Core/` | Pure logic: memory bytes in, speech events out. Knows neither BizHawk nor Tolk. Component `core`. | `netstandard2.0` |
| `src/AccessiblePlatinum.Tool/` | The BizHawk external tool (ST-02). Component `tool`. Built on Windows only; not in `AccessiblePlatinum.sln`. | `net48`: EmuHawk 2.11.1 runs on .NET Framework 4.8 |
| `third_party/tolk/` | Tolk's `Tolk.dll` (built from source) and NVDA's controller client, with their licenses. | x64 native |
| `src/AccessiblePlatinum.Launcher/` | The launcher (ST-06). Component `launcher`. Built on Windows only; not in `AccessiblePlatinum.sln`. | `net48`: comes with Windows 10 and 11 |
| `tests/AccessiblePlatinum.EndToEnd/` | The end-to-end suite (ST-04): starts BizHawk with the tool, the ROM and a save state, and reads what the tool said. Built on Windows only; not in `AccessiblePlatinum.sln`. | `net8.0-windows` |
| `tests/AccessiblePlatinum.Core.Acceptance/` | Acceptance scenarios on the core, step bindings, unit tests. | `net8.0` |
| `tests/features/` | Gherkin feature files, organized by capability; `end-to-end/` belongs to the end-to-end suite, the rest to the acceptance project. | — |

Every project builds with nullable on, the latest C# version and warnings
as errors (`Directory.Build.props`); package versions live in
`Directory.Packages.props`. `global.json` asks for the .NET 8 SDK and rolls
forward to a newer major, so Windows' SDK 10 builds too.

## Tags

| Tag | Meaning | Default `dotnet test` |
|---|---|---|
| `@pending` | Written ahead of its code. | skipped; runs with `ACCESSIBLE_PLATINUM_RUN_PENDING=1` |
| `@e2e` | Needs Windows, BizHawk and the player's own ROM. | not compiled into the acceptance project; the end-to-end suite runs it (its `.runsettings` sets `ACCESSIBLE_PLATINUM_E2E=1`) |

Both are skipped by one Reqnroll hook (`TagHooks`) that reports them as
ignored.

## Build and test in WSL

Needs the .NET 8 SDK (`dotnet --list-sdks` shows an `8.0.x`).

```sh
dotnet build
dotnet test                                        # the default run
ACCESSIBLE_PLATINUM_RUN_PENDING=1 dotnet test      # include @pending, to see them red
dotnet format --verify-no-changes                  # the pre-commit gate
```

The scripts that run the steps every story repeats, each printing only a
short report:

| Script | Where | What it runs |
|---|---|---|
| `scripts/check` | WSL | `dotnet test` with the `@pending` scenarios (`--no-pending`: as the pre-push gate), the format gate and `scripts/sanchin check` |
| `scripts\windows-checks.ps1 [-Checkout <worktree>]` | Windows | the launcher's build, the format gate of the tool, the launcher and the end-to-end suite, and the end-to-end suite; copies `e2e.local.json` into a worktree that lacks it |
| `scripts/merge-story` | WSL, in a story's worktree | the merge of a closed story: rebase onto the remote `main` (a conflict in `docs/stories/index.md` keeps `main`'s rows), the gates, fast-forward and push of `main`, and the worktree removed |
| `scripts\wait-ci.ps1 [-Sha <commit>]` | Windows | waits for GitHub's CI run of the remote `main`, or of that commit, and says whether it passed |

The tool, the launcher and the end-to-end suite build and run on Windows
from the same repository; the tool's and the launcher's instructions
follow, then the end-to-end suite's.

## The tool on Windows

The tool is a BizHawk external tool targeting `net48`, the framework
EmuHawk 2.11.1 runs on. It references BizHawk's own assemblies, so it
builds only where BizHawk is installed: it is not in
`AccessiblePlatinum.sln`, and `dotnet test` in WSL and in CI never sees it.

Needs Windows with the .NET SDK (8 or newer) and, to hear it, NVDA or
another screen reader (SAPI is the fallback).

### Install BizHawk 2.11.1 (once)

1. Download `BizHawk-2.11.1-win-x64.zip` from the
   [2.11.1 release](https://github.com/TASEmulators/BizHawk/releases/tag/2.11.1).
   Its SHA-256 is
   `dd7cbd5e205b09c5bce6afabc4f8aa525acc0bbeb9753b198a8db3fe6a5e5717`
   (`Get-FileHash <zip>`).
2. Extract it outside the repository, for example to
   `%USERPROFILE%\BizHawk-2.11.1`.
3. Point the user variable `BIZHAWK_HOME` at that folder, and open a new
   terminal:

   ```powershell
   [Environment]::SetEnvironmentVariable('BIZHAWK_HOME', "$env:USERPROFILE\BizHawk-2.11.1\", 'User')
   ```

### Build and install the tool

Close EmuHawk first: it locks the tool's DLLs. From PowerShell, with the
repository's WSL path:

```powershell
dotnet build \\wsl.localhost\ubuntu\home\<user>\projects\pokemon-platino-accesible\src\AccessiblePlatinum.Tool
dotnet format \\wsl.localhost\ubuntu\home\<user>\projects\pokemon-platino-accesible\src\AccessiblePlatinum.Tool\AccessiblePlatinum.Tool.csproj --verify-no-changes
```

The build copies `AccessiblePlatinum.Tool.dll`, `AccessiblePlatinum.Core.dll`
and the DLLs of `third_party/tolk/` into `%BIZHAWK_HOME%\ExternalTools\`;
BizHawk ignores the ones that aren't tools. Windows builds write to
`build/windows/`, so they don't clash with WSL's `bin/` and `obj/` in the same
checkout. The second command is the format gate for the tool, which the
WSL gate can't see.

### Open the tool

1. Start `EmuHawk.exe` and open the ROM (*File > Open ROM*); the DS runs on
   the melonDS core.
2. Open *Tools > External Tool > Accessible Platinum*. After each rebuild
   BizHawk asks once whether to trust the tool: answer *Yes*.
3. The tool says "Listo. Platino, español" (in the ROM's language, whatever
   Windows shows) and its window shows it, in a read-only text box with the
   focus. It says it again whenever a ROM is loaded or closed.

### Check it by hand

The end-to-end suite checks that the tool says "Listo. Platino, español" with the real game, not that it is heard. A change to the tool is also checked by ear:

1. With NVDA running, open the tool with the ROM running: NVDA says
   "Listo. Platino, español"; the window shows it.
2. Close NVDA and reopen the tool: the same message is heard through SAPI.
3. Close the ROM (*File > Close ROM*) with the tool open: "No puedo leer la
   memoria del juego"; open the ROM again: "Listo. Platino, español".
4. With the Windows display language in English: still "Listo. Platino, español"
   (the ROM's language wins); with the ROM closed, "Can't read the game's memory".

### Hear a new game

Since ST-07 the tool says each [page](glossary/page.md) of a text box as the game starts writing it, once. With your Spanish Platinum, started from the launcher, and no save to continue from:

1. Start a new game. Every page of Professor Rowan's speech is heard, from the first to the first list of options, and not again while the game finishes writing it.
2. Press A (BizHawk's default for it is the X key) only when a page has been heard: the next page is heard.
3. Press A while a page is still being spoken: the next page interrupts it.
4. With NVDA, pressing X to hurry the writing cuts the page being spoken: NVDA stops its own speech at every key, before the tool knows of it (core plan, D1). With a gamepad, or with NVDA closed (SAPI), the page isn't cut.
5. The game runs as smoothly as before.

Since ST-08, T in the game's window says the page on screen again:

1. On a page, T repeats it whole, with no "t" before or after, and the game doesn't react. T while the repetition is spoken starts it over; held down, it repeats once.
2. At the first list of options, T repeats the question and then the selected option (since ST-09).
3. Shift+T (it opens BizHawk's tool box), Ctrl+T, Alt+T, NVDA+T, and T in another program repeat nothing. With BizHawk's menu open, T moves in the menu.
4. With the game paused (BizHawk's Pause key), and with NVDA closed (SAPI), T repeats the page.
5. On the keyboard for the name, T says nothing.

Since ST-09, the selected option of each of Rowan's [option lists](glossary/option-list.md) is heard with its position, "Info. controles, 1 de 3". BizHawk's default keys for up and down are the arrows:

1. At the first list: the question, then its first option, without cutting the question. Down twice, down once more, up to the first, up once more: each press says its option once, at once; a press past either end says the same option again.
2. T there: the question and then the option.
3. B there says nothing and does nothing. Choose the third option with A: the next page interrupts.
4. After the first list the game asks for a touch on the Poké Ball; since ST-10, C opens it (below). Then the Yes/No of boy or girl, answered No with B and then Sí; the one of the name; the rival's five names; the one of the rival's name: each is heard the same way.
5. In the rival's names, an arrow held down: the list moves and each option is said; with NVDA the speech is cut until the key is released (core plan for ST-09, §4). With NVDA closed (SAPI), the first list is heard the same.

Since ST-10, C in the game's window touches the Poké Ball for you when Rowan asks for it. With NVDA, from the launcher and a new game:

1. Before the ball: C on a page says "Nada que tocar", with no "c" heard; T repeats the page.
2. At the ball: the page, then "Pulsa C para tocar la Poké Ball", once. T: the page and the prompt.
3. An arrow: the game asks again, interrupting, and the prompt is heard after it. C while that page is heard says "Nada que tocar": the game isn't waiting yet.
4. Shift+C, Ctrl+C, Alt+C, and C in another program: nothing is said or touched.
5. C, held down: the ball opens, no "Nada que tocar", and the next page is heard.
6. C on that page: "Nada que tocar".
7. Once with the game paused at the ball: C, then resume: it opens.
8. Once with NVDA closed (SAPI): steps 2 and 5.

If a page is missing by ear, start BizHawk with `ACCESSIBLE_PLATINUM_SPEECH_FILE` set to a file: the tool writes there what it said.

### Hear the start menu

Since ST-17 the selected option of the [start menu](glossary/start-menu.md) is heard, alone, with no position. From the launcher, with NVDA, and the save state in slot 3 (F3), in the player's house. BizHawk's default key for the game's X is S; A is X, and B is Z:

1. S: the selected option, alone, with no position, as a word and not spelled.
2. Down until it has gone round, and up the same: each option at once. The player's name is heard as "…, ficha de entrenador".
3. T: the option again, interrupting.
4. The trainer card with A, then B: the option is heard again on the way back. The same with the Bag.
5. Closing with S, with B and with "Salir": nothing is said. T then says nothing.
6. "Guardar": the game's question is heard, uncut. B: the menu is heard again.
7. Once with NVDA closed (SAPI): 1 and 2, and closing with B in the middle of "…, ficha de entrenador" cuts it. With NVDA the key that closes the menu already cuts the speech, so only SAPI or a gamepad shows that the tool stops it.

The end-to-end suite has no scenario for it: it presses no keys.

### Hear the team screen

Since ST-52 each Pokémon of the [team screen](glossary/team-screen.md) is heard. From the launcher, with NVDA, from a save state with the team screen open or with the start menu's "Pokémon":

1. Open the screen: the selected Pokémon, with its level, gender, HP, condition, whether it holds an item and its position, once.
2. Move over the team: only the new Pokémon, interrupting. Its data match the screen's.
3. Down to the button that leaves: the word it shows, with no position.
4. T: the selected entry again, interrupting.
5. Leave: nothing of the screen is heard any more, and the start menu's option is heard again.

### Hear the Yes/No of saving and of conversations

Since ST-18 the selected answer of the overworld's Yes/No is heard after the question, with its position, as in Rowan's [option lists](glossary/option-list.md); answering stops it. From the launcher, with NVDA. Saving replaces the saved game: first copy `NDS/SaveRAM` from the launcher's BizHawk folder, and put it back with BizHawk closed at the end. The save state in slot 3 (F3) is in Twinleaf Town and holds no saved game: its first save asks once, the second asks twice. BizHawk's default key for the game's X is S; A is X, and B is Z:

1. F3, S, GUARDAR: the question whole, then "SÍ, 1 de 2", as a word and not spelled. Up: again. Down: "NO, 2 de 2". T: the question and the answer.
2. X on NO: the answer stops, and the start menu's GUARDAR is heard.
3. GUARDAR and X on SÍ: the pages after it are heard whole, to the end.
4. GUARDAR again: "SÍ, 1 de 2" after each of the two questions.
5. A question, and Z while the answer is heard: it stops.
6. The nurse of a Pokémon Center, answered Yes and No.

The end-to-end suite has no scenario for it: it presses no keys.

### Hear the places

Since ST-19 J, K and L go through the [places](glossary/place.md) of the map: L the next one further away, J the one before, K the selected one again, each with the steps to its door. From the launcher, with NVDA, and the save state in slot 3 (F3), outside in Twinleaf Town. The game's directions are BizHawk's arrow keys:

1. J, K and L: a place and its steps, with no letter heard from NVDA. Held, once.
2. Walk with K until the exit is "aquí", leave, and find the rival's door the same way.
3. The start menu open: L says a place, T the option. In the Bag: "Ahora no".
4. With Ctrl and Alt, and in another program: nothing.
5. The names of criterion 13 of [ST-19](stories/st-19-places.md), as far as the player's game has got.
6. Once with NVDA closed (SAPI): 1.

Since ST-25 the [connections](glossary/connection.md) of the map are among its places, with the steps to the nearest tile of each [access](glossary/access.md). In Twinleaf Town, from the same save state:

7. L until "Ruta 201", and walk there with K. The last step is "1 arriba", never "aquí".
8. Across the edge, K: "Pueblo Hojaverde, 1 abajo".
9. On Route 201, L all around: "Orilla Veraz" with its three accesses, and "Pueblo Arena".

Since ST-26 Shift+L and Shift+J choose the [category](glossary/category.md) J, K and L go through, "Todos", "Conexiones" or "Lugares", and Shift+K says it. From the same save state:

10. Shift+L: "Conexiones, 1", with no letter heard. L: "Ruta 201". Shift+L held: one category.
11. Shift+J and Shift+L all around, and Shift+K: the same category again.
12. In "Lugares", go into a house: Shift+K still says "Lugares", and L finds the exit.
13. The start menu open: Shift+K says the category, T the option. In the Bag: "Ahora no".
14. With Ctrl or Alt added, and in another program: nothing.

The end-to-end suite has no scenario for it: it presses no keys.

### Hear the moves in a battle

Since ST-20 the selected option of a battle's [moves menu](glossary/moves-menu.md) is heard: a move with its type and its PP, "Vacío", or the button to go back. The words are read from the ROM the player loaded. From the launcher, with NVDA, and the save state in slot 5 (F5), in the first battle with the moves menu open. BizHawk's default keys for the game: the arrows, X for A, and Z for B:

1. F5: the selected move, with its type and its PP.
2. The arrows, all around: Turtwig's two moves, "Vacío" twice and "Salir", each at once. At an edge, silence.
3. T: never the move.
4. Z, and the menu again with X: the move again.
5. X on a move: nothing about the menu closing. In the next turn the move is heard with one PP less.
6. Back with Z, the menu opened by touching the screen with the mouse: silence until an arrow is pressed, and then the move.
7. Once with NVDA closed (SAPI): 1, and Z in the middle of the move cuts it.

The end-to-end suite has no scenario for it: it presses no keys.

### Hear the actions in a battle

Since ST-21 the selected option of a battle's [actions menu](glossary/actions-menu.md) is heard once what is being spoken ends; moving the selection says the new one at once. The words are read from the ROM the player loaded. From the launcher, with NVDA 2026.3 or later, with the same keys:

1. The save state in slot 6 (F6), a wild Bidoof: "Luchar". The arrows, all around: "Bolsa", "Huir" and "Pokémon", each at once. At an edge, silence.
2. X on Luchar, and back with Z: "Luchar" again. The same after the Bag and the Pokémon screen, each with its option.
3. A whole turn: the option is heard after the turn's last text, without cutting it.
4. X before the option is heard: the text stops and the option is never heard.
5. T while the turn's last text is heard and the menu is already open: if a page is on screen, the page and then the option; if not, nothing changes. T once the option was heard never says it.
6. Fight opened by touching the screen with the mouse, and back by touching its button: silence until an arrow is pressed, and then the option.
7. The save state in slot 5 (F5), back with Z: "Luchar", and the arrows say nothing.
8. Once with NVDA closed (SAPI): 1 and 3.

With JAWS or an older NVDA the tool can't tell when the speech ends: the option goes to the screen reader's queue, and T pressed meanwhile loses it.

The end-to-end suite has no scenario for it: it presses no keys.

### Hear the opposing Pokémon

Since ST-24 H says the [opposing Pokémon](glossary/opposing-pokemon.md) in battle as its box on the top screen shows it: the name, the level, the gender, the HP bar as a percentage, the status condition and "capturado". From the launcher, with NVDA. BizHawk's default keys for the game: the arrows, X for A, and Z for B:

1. The save state in slot 5 (F5), H: "Chimchar, nivel 5, macho, 100 por ciento", with no letter heard. Held, once.
2. A hit with X, and H in the next turn: a lower percentage.
3. H when Chimchar has fainted and left, and in the house after the battle: "Ahora no".
4. The save state in slot 6 (F6), a wild Bidoof: H, and again with the Bag and the Pokémon screen open.
5. With Ctrl and Alt, and in another program: nothing. With Shift, the player's Pokémon (below).
6. Once with NVDA closed (SAPI): 1.

The end-to-end suite has no scenario for it: it presses no keys.

### Hear your Pokémon in battle

Since ST-23 Shift+H says the player's Pokémon in battle as its box on the top screen shows it: the name, the level, the gender, the HP left and maximum, and the status condition. From the launcher, with NVDA, with the same keys:

1. The save state in slot 5 (F5), Shift+H: "Turtwig, nivel 5, macho, 20 de 20 PS", with no letter heard. Held, once.
2. Fight with X until Chimchar hits Turtwig, and Shift+H in the next turn: the new HP. Shift+H while the bar goes down: numbers between the old HP and the new.
3. H still says Chimchar. Ctrl+Shift+H, Ctrl+H and Alt+H: nothing. Shift+H in another program: nothing.
4. The save state in slot 6 (F6): Shift+H with the Bag and the Pokémon screen open. With a Potion in the Bag and HP lost, Shift+H after using it: the new HP.
5. Shift+H after the battle, in the overworld: "Ahora no".
6. Once with NVDA closed (SAPI): 1.

The end-to-end suite has no scenario for it: it presses no keys.

Since ST-51 Shift+E says how full the experience bar of the player's Pokémon is, in a single battle. With the same keys:

1. The save state in slot 5 (F5), Shift+E: "Turtwig, experiencia N por ciento", N matching the bar on screen, with no letter heard. Held, once.
2. Win the battle: the new percentage once the game shows the new bar, and a value between the two while it moves. In a level up, while its message and stat lists are shown, 100.
3. H and Shift+H say what they did. E alone, Ctrl+Shift+E, Ctrl+E and Alt+E: nothing. Shift+E in another program: nothing.
4. With the Bag and the Pokémon screen open from the battle: the same.
5. After the battle, in the overworld: "Ahora no".
6. Once with NVDA closed (SAPI): 1.

### Hear a shop

Since ST-48 the clerk's menu of a [shop](glossary/shop.md) and its list of items on sale are heard, with each price and the money; T says the selected item's description and N the money. From the launcher, with NVDA, and the save state in slot 1 (F1), in front of a Poké Mart's counter. BizHawk's default keys for the game: the arrows, X for A, and Z for B:

1. The greeting, then "Comprar, 1 de 3"; down and up through the menu.
2. Buy: the money and the first entry. Down to the end and once more, up to the top and once more.
3. T on an item and on the entry that leaves. N: the money, with no letter heard.
4. Z: silence, the clerk's message and the menu. N: nothing. Leave. N walking: nothing.

The end-to-end suite has no scenario for it: it presses no keys.

## The launcher on Windows

The launcher is what the player runs. It checks BizHawk's version, asks for
the ROM, installs the tool into BizHawk and starts BizHawk with both. It
lives in a folder of its own, outside the repository:

```
AccessiblePlatinum\
  AccessiblePlatinum.Launcher.exe   what the player runs (its DLLs sit beside it)
  Tool\                             what the launcher installs into BizHawk
  BizHawk\                          BizHawk 2.11.1, put there by the player
```

### Build the launcher

Close EmuHawk first. It needs `BIZHAWK_HOME`, because it builds the tool too:

```powershell
dotnet build \\wsl.localhost\ubuntu\home\<user>\projects\pokemon-platino-accesible\src\AccessiblePlatinum.Launcher
dotnet format \\wsl.localhost\ubuntu\home\<user>\projects\pokemon-platino-accesible\src\AccessiblePlatinum.Launcher\AccessiblePlatinum.Launcher.csproj --verify-no-changes
```

The build leaves that folder in `%USERPROFILE%\AccessiblePlatinum\`
(another one with `-p:LauncherDir=<folder>`) and never touches its
`BizHawk\`. After changing the tool, build the launcher and not only the
tool: the launcher installs the copy in its own `Tool\`.

### Put BizHawk next to it and run it

1. Extract `BizHawk-2.11.1-win-x64.zip` ([where to download it](#install-bizhawk-2111-once))
   into the `BizHawk` folder next to the launcher, so that
   `AccessiblePlatinum\BizHawk\EmuHawk.exe` exists. No other BizHawk version
   works.
2. Run `AccessiblePlatinum.Launcher.exe` and choose the ROM (a `.nds` file) in
   the dialog; it is asked on every start.
3. BizHawk opens with the ROM and the tool, and the tool says "Listo. Platino, español".
4. About 1.5 s after it is first activated, the tool hands the focus to BizHawk's main
   window, because BizHawk gives the game no keys while a tool has it
   ([ISSUE-01](issues/issue-01-game-keyboard-focus.md), resolved). The game's window
   comes in front, and the tool's stays open behind it, reachable with Alt+Tab
   ([ISSUE-03](issues/issue-03-tools-window-covers-game.md), resolved).

On each start the launcher copies the tool into `BizHawk\ExternalTools\` if
it changed, and records in BizHawk's `config.ini` that this exact copy is
trusted, so BizHawk doesn't ask. If BizHawk is open and the tool changed, the
launcher asks the player to close it.

It also writes there how BizHawk starts (ST-16), the same every time: the
game's volume at 50% and not muted, and the top screen and the touch screen
side by side, the top screen on the left, upright. The volume is the game's own
sound: with NVDA the speech is as loud as before, checked by ear; through SAPI
it should be too, as BizHawk lowers only the game's sound, but that hasn't been
heard yet (check 8). A change made to either in BizHawk lasts until the next start
from the launcher. Every other setting is kept, the DS's other ones included,
and `config.ini` is rewritten only when something changed.

### Check the launcher by hand

The end-to-end suite starts BizHawk itself, not the launcher. A change to the launcher is checked by ear:

1. Without `BizHawk\`, NVDA running: the missing message, whole.
2. The same with NVDA closed: SAPI says it whole, and the launcher exits.
3. Cancel the dialog: "No has elegido ninguna ROM", uncut.
4. BizHawk freshly extracted, no `config.ini`: choose the ROM; BizHawk asks
   nothing and "Listo. Platino, español" is heard. The game sounds at half
   volume, and the top screen and the touch screen are side by side, the top
   one on the left. Then, without switching windows, press a game key (X, Enter): the game
   reacts ([ISSUE-01](issues/issue-01-game-keyboard-focus.md)).
5. Build the launcher with a changed tool (`-p:Version=1.0.1` is enough)
   while BizHawk is open and run it: it asks to close BizHawk. Close it and
   run the launcher again: no question, "Listo. Platino, español", and in `config.ini` only the
   tool's hash changed, and the volume, the mutes and the layout if they weren't
   already the launcher's.
6. An `EmuHawk.exe` of another version in `BizHawk\` (any program with file
   version 2.10.0 will do): both versions are said and nothing starts.
7. In BizHawk, change the volume (*Config > Sound*), mute the game and choose
   another layout (*NDS > Settings*), and close it. Copy `config.ini` and start
   BizHawk from the launcher: half volume and side by side. Before closing
   BizHawk, which rewrites the whole file, compare the copy with `config.ini`:
   only those settings differ.
8. On one of Rowan's pages, T with BizHawk's volume at 50 and then at 100: the
   speech is just as loud. Once with NVDA and once with NVDA closed (SAPI).

## The end-to-end suite on Windows

It plays no game: it starts BizHawk 2.11.1 with the tool, your ROM and a
save state, with no interaction with any window, and reads what the tool
said. BizHawk opens in sight, takes the focus and speaks through your
screen reader while a scenario runs, so don't type meanwhile. It needs
`BIZHAWK_HOME` ([install BizHawk](#install-bizhawk-2111-once)), and the
repository's own `BizHawk\` next to the launcher doesn't matter.

### Set it up (once per checkout)

1. Make a [save state](glossary/save-state.md): in BizHawk, with your ROM
   running, press Shift+F1 (slot 1). It lands in
   `%BIZHAWK_HOME%\NDS\State\`. Copy it anywhere, for example to the
   repository's root as `start.State`.
2. Create `e2e.local.json` at the repository's root, with absolute paths:

   ```json
   { "rom": "C:\\...\\Pokémon Platino.nds", "saveState": "C:\\...\\start.State" }
   ```

Git ignores `*.State`, `*.State.bak`, `*.nds` and `e2e.local.json`. A
worktree is another checkout: copy both files into it.

### Run it

Close EmuHawk first (it locks the tool's DLLs), then, from PowerShell:

```powershell
dotnet test \\wsl.localhost\ubuntu\home\<user>\projects\pokemon-platino-accesible\tests\AccessiblePlatinum.EndToEnd
dotnet format \\wsl.localhost\ubuntu\home\<user>\projects\pokemon-platino-accesible\tests\AccessiblePlatinum.EndToEnd\AccessiblePlatinum.EndToEnd.csproj --verify-no-changes
```

The test builds the tool, which installs it into `BIZHAWK_HOME`, and runs the
`@e2e` scenarios. Each run uses a temporary folder for its `config.ini`
(the tool is trusted there), the game's save and the speech record, so your
BizHawk's own settings and saves are never touched. That `config.ini` starts
BizHawk as the launcher does: the game at half volume, the top screen and the
touch screen side by side. The second command is the format gate for the suite.

Without `e2e.local.json`, a path that doesn't exist, a file that isn't a
save state or `BIZHAWK_HOME` unset, the scenario fails and lists what is
missing; it doesn't skip.

### How it hears the tool

When the variable `ACCESSIBLE_PLATINUM_SPEECH_FILE` holds a path, the tool
appends to that file each text it said, one per line, once Tolk accepted it.
The player's run never sets it. The suite waits up to 60 s for the text it
expects; if it doesn't come, the failure says what was heard and BizHawk's
window title.

## Rebuild Tolk (only to check or update it)

`third_party/tolk/` holds the DLLs already built, so building the tool
doesn't need this. To rebuild `Tolk.dll` from its pinned commit, install
the Visual Studio Build Tools' C++ x64 tools (needs administrator rights)
and run the script:

```powershell
winget install --id Microsoft.VisualStudio.BuildTools --override "--quiet --wait --norestart --add Microsoft.VisualStudio.Workload.VCTools --includeRecommended"
\\wsl.localhost\ubuntu\home\<user>\projects\pokemon-platino-accesible\scripts\build-tolk.cmd
```

It writes `build\tolk\`; [third_party/tolk/README.md](../third_party/tolk/README.md)
says what was built and its hashes.

## Continuous integration

`.github/workflows/ci.yml` runs on every push to `main` and on every pull
request, on `ubuntu-latest`, and does one thing:
`dotnet test`, the core's acceptance suite. `@pending` and `@e2e` scenarios
are skipped as in the default local run, because the workflow sets neither
`ACCESSIBLE_PLATINUM_RUN_PENDING` nor `ACCESSIBLE_PLATINUM_E2E`. It needs no
ROM, save state or Windows component, and has read-only access to the
repository.

The workflow installs the .NET 8 SDK, but `global.json` rolls forward to the
newest major installed, and `ubuntu-latest` ships newer ones: the first run
built and tested with SDK 11.0.100, and the step `dotnet --version` prints
which SDK each run used. So CI can fail on a newer SDK's warnings
(`TreatWarningsAsErrors`) before WSL, which has only SDK 8, does.

It doesn't build the BizHawk tool or the launcher, run the end-to-end suite
(local, on Windows, with the player's ROM) or check formatting
(`dotnet format --verify-no-changes` is a local pre-commit gate). Whether it
is a required check for merging is a branch protection setting on GitHub, not
part of the repository.

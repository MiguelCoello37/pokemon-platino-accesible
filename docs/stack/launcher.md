# The launcher on Windows

[Docs](../index.md) · [Stack](index.md)

The launcher is what the player runs. It checks BizHawk's version, asks for
the ROM, installs the tool into BizHawk and starts BizHawk with both. It
lives in a folder of its own, outside the repository:

```
AccessiblePlatinum\
  AccessiblePlatinum.Launcher.exe   what the player runs (its DLLs sit beside it)
  Tool\                             what the launcher installs into BizHawk
  BizHawk\                          BizHawk 2.11.1, put there by the player
```

## Build the launcher

Close EmuHawk first. It needs `BIZHAWK_HOME`, because it builds the tool too:

```powershell
dotnet build \\wsl.localhost\ubuntu\home\<user>\projects\pokemon-platino-accesible\src\AccessiblePlatinum.Launcher
dotnet format \\wsl.localhost\ubuntu\home\<user>\projects\pokemon-platino-accesible\src\AccessiblePlatinum.Launcher\AccessiblePlatinum.Launcher.csproj --verify-no-changes
```

The build leaves that folder in `%USERPROFILE%\AccessiblePlatinum\`
(another one with `-p:LauncherDir=<folder>`) and never touches its
`BizHawk\`. After changing the tool, build the launcher and not only the
tool: the launcher installs the copy in its own `Tool\`.

## Put BizHawk next to it and run it

1. Extract `BizHawk-2.11.1-win-x64.zip` ([where to download it](tool.md#install-bizhawk-2111-once))
   into the `BizHawk` folder next to the launcher, so that
   `AccessiblePlatinum\BizHawk\EmuHawk.exe` exists. No other BizHawk version
   works.
2. Run `AccessiblePlatinum.Launcher.exe` and choose the ROM (a `.nds` file) in
   the dialog; it is asked on every start.
3. BizHawk opens with the ROM and the tool, and the tool says "Listo. Platino, español".
4. About 1.5 s after it is first activated, the tool hands the focus to BizHawk's main
   window, because BizHawk gives the game no keys while a tool has it
   ([ISSUE-01](../issues/issue-01-game-keyboard-focus.md), resolved). The game's window
   comes in front, and the tool's stays open behind it, reachable with Alt+Tab
   ([ISSUE-03](../issues/issue-03-tools-window-covers-game.md), resolved).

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

## Check the launcher by hand

The end-to-end suite starts BizHawk itself, not the launcher. A change to the launcher is checked by ear:

1. Without `BizHawk\`, NVDA running: the missing message, whole.
2. The same with NVDA closed: SAPI says it whole, and the launcher exits.
3. Cancel the dialog: "No has elegido ninguna ROM", uncut.
4. BizHawk freshly extracted, no `config.ini`: choose the ROM; BizHawk asks
   nothing and "Listo. Platino, español" is heard. The game sounds at half
   volume, and the top screen and the touch screen are side by side, the top
   one on the left. Then, without switching windows, press a game key (X, Enter): the game
   reacts ([ISSUE-01](../issues/issue-01-game-keyboard-focus.md)).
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

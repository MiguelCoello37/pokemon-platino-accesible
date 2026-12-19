# BizHawk's window

[Docs](../index.md) · [Implementation notes](index.md)

BizHawk 2.11.1's main window, on the user's Windows 11.

## Size and menus

- With the top screen and the touch screen side by side (`ScreenLayout` 2, [bizhawk-config.md](bizhawk-config.md#the-dss-settings)),
  the DS's own picture is 512 × 192; at BizHawk's default size, twice that,
  it is 1024 × 384 and the whole window 1040 × 468, with its title, menu and
  status bars (measured on 2026-12-07, ST-16). One above the other (0), the
  picture is 512 × 768 at the default size.
- The main menu: *File, Emulation, View, Config, Tools, NDS, Help*.
  - *Config*: Controllers…, Hotkeys…, Display…, Sound…, Paths…, Firmware…,
    Messages…, Autofire…, Rewind & States…, File Extensions…, Customize…,
    Profiles…, Speed/Skip, Key Priority, Preferred Cores, Core Settings, Save
    Config, Save Config As…, Load Config, Load Config From….
  - *NDS*: Settings, which opens *MelonDS Settings*: a property grid with
    Screen Layout, Invert Screens, Rotation, Screen Gap and the audio and trace
    settings ([bizhawk-config.md](bizhawk-config.md#the-dss-settings)).
  - *Config > Sound…* opens *Sound Configuration*: Sound Master Enable
    (`SoundEnabled`), Mute Frame Advance, the output method and device, the
    buffer size, and a Volume group with two columns, Normal (`SoundVolume`
    and its Ena., `SoundEnabledNormal`) on the left and RW & FF on the right.
- A `config.ini` BizHawk didn't write shows "Click the blue silhouette below
  for onboarding" over the game for a few seconds.

## Which window is in front

BizHawk makes its main window the owner of an external tool's
(`ToolManager.LoadExternalToolForm`), and Windows keeps an owned window in front
of its owner, whichever has the focus. BizHawk's own tools have no owner by
default (`FloatingWindow`), a setting that reaches only forms implementing
`IToolFormAutoConfig`. The tool clears its `Owner` in `OnLoad`
([ISSUE-03](../issues/issue-03-tools-window-covers-game.md)).

## Driving its menus from a script

What worked and what didn't with UI Automation from PowerShell, ST-16
(2026-12-07). Expect the screen reader to read whatever opens.

- Open a menu with `ExpandCollapsePattern.Expand()` on its menu item. Its items
  then appear among the process's elements.
- Don't `Invoke()` an item that opens a dialog: the call waits for the modal
  dialog and times out, and the dialog never opens. Give the item the focus
  (`SetFocus()`) and send Enter instead.
- The Sound Configuration dialog's controls are legacy panes: no automation id,
  the numeric boxes named only by their value, and `SetFocus()` refused. Find
  the box by its position under the "Normal" label, click it (`SetCursorPos`
  and `mouse_event`), send `{END}+{HOME}100{TAB}`, and click OK. Keys sent
  without a click go to whatever has the focus.
- In MelonDS Settings, a row of the property grid takes
  `ValuePattern.SetValue("Vertical")` and shows it, but OK didn't apply it: the
  layout stayed as it was. Not solved.
- When BizHawk closes, it writes its whole `config.ini`, keeping what the
  launcher wrote and what was changed in its dialogs.

## Seeing it from a script

To look at the game's picture, capture the window from PowerShell: `GetWindowRect`
(user32, through `Add-Type`) on the `MainWindowHandle` of the `EmuHawk`
process, then `System.Drawing.Graphics.CopyFromScreen` over that rectangle,
saved as PNG. The window must be in front; the suite's and the launcher's
BizHawk take the focus.

An end-to-end scenario keeps BizHawk open only about 5 s after its window
appears (the tool says it is ready, 3 s to settle, then it is closed). Run one
scenario as a job (`dotnet test <suite> --no-build --filter
"FullyQualifiedName~ThePlayersSpanishPlatinumIsReady"`), wait for the window,
and capture every 0.7 s until it is gone (ST-16).

## Running it hidden and silent

To trace the real game without touching the user's desktop (planning of ST-07
to ST-10 and ST-16), from PowerShell with P/Invoke. [The trace kit](trace-kit.md)
does all of it:

1. `CreateDesktop("ap-probe", …, 0x10000000)`.
2. `CreateProcess` with `STARTUPINFO.lpDesktop = "ap-probe"` for
   `EmuHawk.exe --config <own config.ini> --lua <script> <rom>`.
3. The `config.ini` has `SoundEnabled` `false`, `Unthrottled` `true`,
   `ClockThrottle` `false`, `UpdateAutoCheckEnabled` `false`,
   `LastWrittenFrom` `"2.11.1"` and its own `"Save RAM"` path
   ([bizhawk-config.md](bizhawk-config.md#settings-the-project-writes)).
4. The Lua script logs to a folder passed in an environment variable and
   ends with `client.exit()`.

From boot to the end of Rowan's lists takes about 8,700 frames, a minute or
so. How Lua touches the touch screen: §1 of
[the core plan of ST-09](../plans/core/st-09-list-options.md).

## With no audio output

Seen on 2026-12-10 (BizHawk 2.11.1): with no speaker or headphones connected, BizHawk stops at a dialog titled
"Initialization Error" ("Couldn't initialize sound device!"), and the tool says nothing. The end-to-end tests that
wait for "Listo" fail with that window title. Connecting an output fixes it.

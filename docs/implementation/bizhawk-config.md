# BizHawk's config.ini

[Docs](../index.md) · [Implementation notes](index.md)

BizHawk 2.11.1 keeps its settings in `config.ini`, a JSON file next to
`EmuHawk.exe`, or the one `--config <path>` names. Read in BizHawk 2.11.1's
source (`Config.cs`, `MainForm.cs`, `ConfigExtensions.cs`, `MelonDS.cs`,
`MelonDS.ISettable.cs`, `XAudio2SoundOutput.cs`, `OpenALSoundOutput.cs`) and
checked with the user's ROM while planning ST-16 (2026-12-07).

## How BizHawk treats the file

- It reads the file when it starts. A key that is missing takes its default,
  so a file with only a few keys is enough.
- When it closes, it writes the whole file (about 100 KB) from what it has in
  memory: anything another program wrote meanwhile is lost.
- Without `LastWrittenFrom` it warns that the file is from an old version.
- Some values look like dates (`UpdateLastCheckTimeUtc`). Read the file with
  Newtonsoft's `DateParseHandling.None`, or they are written back in another
  format (plan launcher/st-06, D8).
- Numbers that stand for a choice (an enum) are written as numbers, not names.

## Settings the project writes

| Key | Meaning | BizHawk's default | Written by |
|---|---|---|---|
| `LastWrittenFrom` | The version that wrote the file, `"2.11.1"`. | — | launcher and suite, in a file they start |
| `TrustedExtTools` | An object: each trusted tool's full path, and `"SHA512:"` with the hash of its content in uppercase hex. A tool not there, or with another hash, makes BizHawk ask. | empty | launcher and suite (ST-06) |
| `SoundVolume` | The game's own sound stream, 0 to 100. Not EmuHawk's volume in Windows: SAPI, which speaks from inside EmuHawk, isn't lowered. Fast-forward multiplies its own `SoundVolumeRWFF` (50) by it. | 100 | launcher and suite: 50 (ST-16) |
| `SoundEnabled`, `SoundEnabledNormal` | Two separate mutes: either one at `false` silences the game, whatever the volume. | `true` | launcher and suite: `true` (ST-16) |
| `UpdateAutoCheckEnabled` | Look for a new version at start. | — | suite: `false` |
| `PathEntries.Paths` | An array of `{ "Type", "Path", "System" }`; `"Save RAM"` for `"NDS"` is where the game's save goes. | BizHawk's folders | suite: the run's own folder |

A hidden trace (see [bizhawk-window.md](bizhawk-window.md#running-it-hidden-and-silent))
also sets `SoundEnabled` to `false`, and `Unthrottled` to `true` and
`ClockThrottle` to `false` so the game runs as fast as it can.

## The DS's settings

They live in `CoreSettings`, under the key
`"BizHawk.Emulation.Cores.Consoles.Nintendo.NDS.NDS"`. BizHawk writes a `$type`
there (`"BizHawk.Emulation.Cores.Consoles.Nintendo.NDS.NDS+NDSSettings, BizHawk.Emulation.Cores"`)
but doesn't need it, and fills in the settings that are missing.

| Key | Meaning | Default | Launcher and suite (ST-16) |
|---|---|---|---|
| `ScreenLayout` | 0 natural (one above the other), 1 vertical, 2 horizontal (side by side), 3 hybrid, 4 top screen only, 5 touch screen only. | 0 | 2 |
| `ScreenInvert` | Swaps the top screen and the touch screen. | `false` | `false`: the top screen on the left |
| `ScreenRotation` | 0 is upright. | 0 | 0 |
| `ScreenGap` | Pixels between the top screen and the touch screen. | 0 | kept |

The layout moves where the mouse touches the touch screen, not the touch
itself: the tool's touch (ST-10) goes to the game as a point of the touch
screen, whatever the layout. Heard on 2026-12-07: with the top screen and the
touch screen side by side, C still opens Rowan's Poké Ball.

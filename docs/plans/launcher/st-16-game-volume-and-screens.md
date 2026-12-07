# Plan — The launcher and the end-to-end suite write BizHawk's volume and screen layout before each start (ST-16)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-16 — BizHawk always starts at half volume and with the screens side by side](../../stories/st-16-game-volume-and-screens.md) · **Other plans:** none; the core and the tool don't change, and the suite's one line is here (D1)

## 1. Current state

- `BizHawkConfig.Trust` reads `config.ini`, or starts one with only
  `LastWrittenFrom`, changes the tool's entry and writes the file only if that entry
  changed (`src/AccessiblePlatinum.Launcher/BizHawkConfig.cs:32`). It is the only
  thing the launcher changes there, and nothing sets the volume or the screens.
- The launcher calls it through `ToolInstaller.Install`
  (`src/AccessiblePlatinum.Launcher/ToolInstaller.cs:51`), just before it starts
  BizHawk (`src/AccessiblePlatinum.Launcher/BizHawkEmulator.cs:54`).
- The suite writes a new `config.ini` for each run and calls the same `Trust`
  (`tests/AccessiblePlatinum.EndToEnd/BizHawkRun.cs:210`,
  `tests/AccessiblePlatinum.EndToEnd/BizHawkRun.cs:229`).

Read in BizHawk 2.11.1's source (`Config.cs`, `MainForm.cs`, `XAudio2SoundOutput.cs`,
`OpenALSoundOutput.cs`, `ConfigExtensions.cs`, `MelonDS.cs`, `MelonDS.ISettable.cs`):

| Setting in `config.ini` | Meaning | Default | This story |
|---|---|---|---|
| `SoundVolume` | The game's volume, 0 to 100. | 100 | 50 |
| `SoundEnabled`, `SoundEnabledNormal` | Two separate ways to mute it; either one at `false` silences the game whatever the volume. | `true` | `true` |
| `ScreenLayout` | 0 natural, 1 vertical, 2 horizontal, 3 hybrid, 4 top only, 5 bottom only. | 0 | 2 |
| `ScreenInvert` | Swaps the two screens. | `false` | `false` |
| `ScreenRotation` | 0 is upright. | 0 | 0 |

- The last three live in `CoreSettings`, under
  `BizHawk.Emulation.Cores.Consoles.Nintendo.NDS.NDS`. BizHawk fills in the DS
  settings that are missing, and doesn't need the `$type` it writes itself.
- **The volume is applied to the game's own sound stream**, not to EmuHawk's volume
  in Windows. SAPI speaks from inside EmuHawk and NVDA from its own program, so
  neither is lowered (criterion 4).
- Fast-forward multiplies its own 50% (`SoundVolumeRWFF`) by `SoundVolume`: it will
  sound at 25%.
- The layout moves what the mouse touches, not the touch itself: the touch of
  ST-10's key goes to the game as a point of the touch screen.

Run on 2026-12-07 with the user's ROM, on a hidden and silent BizHawk with a
`config.ini` of its own:

- With only `LastWrittenFrom`, `SoundVolume` and the three DS settings (no `$type`),
  besides what kept the run hidden, BizHawk started with the screens side by side, a
  512 × 192 picture: Rowan and his text on the left, the touch screen on the right.
- On closing, BizHawk wrote its whole `config.ini` (106 KB) with those values kept, and
  started the same way from it.

## 2. Design

- `BizHawkConfig.ApplyStartSettings()` (new) — sets the six values of §1's table and
  keeps everything else, the other DS settings included. It is the only place that
  holds them.
- `BizHawkConfig.Update(Action<JObject>)` (new, private) — the reading and writing that
  `Trust` does today, now shared: read the file or start one, apply the change, and
  write only if something is different (`JToken.DeepEquals` with a copy made before).
  `Trust` and `ApplyStartSettings` use it.
- `BizHawkEmulator` keeps its `BizHawkConfig` and calls `ApplyStartSettings()` after
  `_installer.Install()` and before `Process.Start`, inside the same `try`.
- `BizHawkRun.WriteConfig` calls `ApplyStartSettings()` after `Trust`, on the run's own
  `config.ini`.

Each setting's name is a constant with its meaning beside it, as `TrustedTools` has.

## 3. Constitution checklist

- atdd: exception → D3
- core-puro: n/a — the core isn't touched
- adaptadores-finos: ok — how BizHawk is started, not what is said or when
- lenguaje-del-dominio: ok — in the glossary "screen" isn't one of the DS's displays, so the method's name avoids it; "top screen" and "touch screen" are the story's words
- fallos-esperados-sin-excepciones: ok — a `config.ini` that can't be read or written already ends in `EmulatorNotStarted`
- god-module: ok — `BizHawkConfig` still changes for one reason, what the project writes in `config.ini`
- magic-address: n/a — reads no game memory
- literal-speech-text: n/a — says nothing

## 4. Risks

- **An open BizHawk** writes its own settings when it closes, over the launcher's. The
  next start from the launcher puts them back.
- **`config.ini` is now rewritten after any change of volume or screens**, not only
  when the tool changes. It is the same safe write as before (a temporary file, then
  replace).
- **The game's window gets wider**: 1024 × 384 for the picture at BizHawk's default
  size, instead of 512 × 768.
- **ST-10 is in progress** and also edits `stack.md`, in other sections. Whoever
  merges second rebases.

## 5. Tests

`BizHawkConfigTests` (new, in the end-to-end project, which already compiles
`BizHawkConfig.cs`), written first, each with a temporary folder and no BizHawk:

1. No `config.ini`: one is created with the six values and `LastWrittenFrom` (AC 2).
2. A `config.ini` with another volume, either mute, another layout, the screens
   swapped or rotated: the six values are back (AC 2).
3. The rest is kept: other settings, another console's, the DS's `$type` and
   `ScreenGap`, the trusted tools, and a text that looks like a date (AC 3).
4. With the six values already there, the file's text doesn't change (AC 3).
5. `Trust` still adds its entry and keeps the rest.

By hand, with the user listening, on Windows:

1. The end-to-end suite: green, the game sounds lower, and the top screen is on the left.
   The developer looks at the screens, here and below (AC 1).
2. The launcher, with its `config.ini` set aside and no other file touched: BizHawk asks
   nothing, "Listo. Platino, español" is heard, the game sounds at half volume, and the
   screens are side by side (AC 2). Then the `config.ini` set aside goes back.
3. With that one, change the volume, mute the game and choose another layout in BizHawk,
   and close it. Start it again from the launcher: half volume and side by side. Between
   the two `config.ini` files, before and after the launcher, only those settings
   differ (AC 2, 3).
4. On one of Rowan's pages, T with BizHawk's volume at 50 and then at 100: the speech is
   just as loud. Once with NVDA and once with NVDA closed, through SAPI (AC 4).

## 6. Steps

- [x] 1 — `BizHawkConfigTests` red; `Update` and `ApplyStartSettings`; green.
- [x] 2 — `BizHawkEmulator` and `BizHawkRun` call it. The launcher and the suite build,
  `dotnet format` is clean for both on Windows, and the suite is green.
- [x] 3 — `stack.md`: how BizHawk starts, in "The launcher on Windows" (with "The other
  settings are kept" made exact) and in "The end-to-end suite on Windows"; checks 2, 3
  and 4 of §5 in "Check the launcher by hand" (AC 5).
- [x] 4 — The checks by hand of §5, with the user: check 3 and the SAPI half of check 4
  skipped at the user's choice (§9).

## 7. Open questions

## 8. Decisions

- **D1** — One plan, in the launcher: the values and the code that writes them are the
  launcher's, and the suite adds one call to a file it already shares (ST-04's plan, D4).
  So the two can't start BizHawk differently.
- **D2** — A muted game sounds again, at 50%, on the next start (the user's choice on
  2026-12-07). The two mutes count as part of the volume, not as "other settings".
- **D3** — No scenario: the settings exist only in BizHawk's `config.ini`, which the core
  doesn't know, and how the game sounds and looks is checked by hand. The unit tests
  cover what is written in the file.
- **D4** — The gap between the screens and the fast-forward volume are left as they are:
  neither changes which screen is on which side or the volume of normal play.
- **D5** — The settings are written in `config.ini` before BizHawk starts, not changed by
  the tool once it is open: the game never starts loud, and a change made while playing
  lasts until the next start, as criterion 2 asks.

## 9. Implementation

- `BizHawkConfig.Section(parent, name)` (private) gets a child object of the file, or
  adds an empty one; `Trust` and `ApplyStartSettings` both use it with `Update`, as §2 says.
  The values are constants too: `HalfVolume`, `SideBySide`, `Upright`.
- `BizHawkEmulator` keeps the `BizHawkConfig` in a field and hands the same one to
  `ToolInstaller`.
- Tests: §5's five, and a sixth, "Trusting the same tool again leaves the file as it was",
  because `Trust` now writes through `Update`. Red: the three tests of the new behaviour
  failed (no file written, the settings left as they were); the no-change test and the two
  of `Trust` passed, as they guard what already held. Green: 6 of 6.
- `stack.md`: §5's check 2 is in check 4 of "Check the launcher by hand"; checks 3 and 4
  are its new checks 7 and 8.
- New, at the user's offer: [docs/implementation/](../../implementation/index.md), a small
  wiki of what was looked up in BizHawk, so it isn't looked up again: its `config.ini`,
  and its window, menus and dialogs, also from a script. Indexed in `docs/index.md`.
- Checks by hand, on 2026-12-07:
  1. The suite, 18 of 18: its 2 scenarios, the 10 unit tests it had and the 6 new. A capture
     of one scenario's window: 1040 × 468, the screens side by side.
  2. The launcher with its `config.ini` set aside: BizHawk asked nothing, "Listo. Platino,
     español" was heard and the game sounded at half volume (the user). A capture on one
     of Rowan's pages: Rowan and his text on the left, the touch screen on the right. The
     new `config.ini` holds only `LastWrittenFrom`, the trust and the six values. The file
     set aside went back, unchanged.
  3. Not done as written: the user chose to skip it. Seen instead: the volume raised to 100
     in BizHawk's Sound dialog was in the `config.ini` BizHawk wrote on closing, with the
     launcher's layout kept, so a change lasts until the next start. That the next start
     puts the values back and changes nothing else rests on the unit tests 2 to 4. The
     layout couldn't be changed from a script ([bizhawk-window.md](../../implementation/bizhawk-window.md#driving-its-menus-from-a-script)).
  4. With NVDA, T on one of Rowan's pages: the speech as loud with the game at 50 and at
     100 (the user). With SAPI: not checked, the user's choice. §1 holds that SAPI isn't
     lowered (the volume scales the game's own stream); no one heard it.

## 10. Review

## 11. Retro

### Planning

- Corrections: none; the user took the three recommendations.
- Repeated questions: none.
- Escaped: the story doesn't say what happens with a muted game. It was settled in the
  grill without changing a criterion (D2). The cross-check found no mismatch: criteria 1
  to 4 have a unit test or a check by hand, and criterion 5 is step 3.
- Gates: `scripts/sanchin check` green.
- Friction: `scripts/sanchin claim` refuses to run from `main` without `--as`; planning
  straight on `main` needs `--as tech-lead`, in the hand-off too.

### Delivery

- Corrections:
- Repeated questions:
- Escaped:
- Gates:
- Friction:

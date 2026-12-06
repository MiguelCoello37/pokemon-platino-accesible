# Plan — The launcher prepares BizHawk and starts it with the ROM and the tool (ST-06)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-06 — The launcher opens the player's ROM in BizHawk with the tool loaded](../../stories/st-06-launcher.md) · **Other plans:** [core](../core/st-06-launcher.md), [tool](../tool/st-06-launcher.md)

The contracts this plan consumes are written in the
[core plan](../core/st-06-launcher.md#2-design) (`Launch.Run`, `IEmulator`,
`IRomChooser`) and the [tool plan](../tool/st-06-launcher.md#2-design)
(`WaitUntilSaid`).

## 1. Current state

There is no launcher. The tool's build installs it only into the developer's
BizHawk (`src/AccessiblePlatinum.Tool/AccessiblePlatinum.Tool.csproj:39-45`).

Run on 2026-12-06 with a copy of BizHawk 2.11.1 without `config.ini` or saves,
as `EmuHawk.exe --open-ext-tool-dll AccessiblePlatinum.Tool "<rom>"`:

- **Issue #3329 doesn't fail on 2.11.1.** With the ROM and the tool requested
  on the command line, the tool's window showed "Listo". Upstream closed the
  issue as fixed in 2.9. No alternative is needed (criterion 5).
- **BizHawk asks "Trust this external tool to run on your device?"** (window
  "Confirm loading") when the DLL isn't trusted; this breaks criterion 4. Trust
  is an entry in `config.ini`, `TrustedExtTools`: the DLL's full path →
  `SHA512:` plus its hash in upper-case hex.
- **With a `config.ini` holding only `LastWrittenFrom: "2.11.1"` and that
  entry, no dialog appeared**: ROM and tool opened by themselves, with no DS
  firmware files. BizHawk fills in the rest of its settings.
- The keyboard focus ended in the tool's window. Whether the game takes the
  keyboard from there wasn't checked (§4).

Read in the 2.11.1 source: BizHawk opens the requested tool after the ROM; if
it can't, it only writes to the console. `EmuHawk.exe` has file version
`2.11.1.0`.

## 2. Design

### The project and the player's folder

`src/AccessiblePlatinum.Launcher/`: `net48`, `WinExe`, x64, outside
`AccessiblePlatinum.sln` (D1). The build leaves a folder ready to use:

```
AccessiblePlatinum\
  AccessiblePlatinum.Launcher.exe, AccessiblePlatinum.Core.dll,
  Newtonsoft.Json.dll, Tolk.dll, nvdaControllerClient64.dll
  Tool\       what goes into BizHawk: the tool, the core, Tolk's DLLs
  BizHawk\    the player extracts BizHawk 2.11.1 here
```

The folder is `$(LauncherDir)`, by default `%USERPROFILE%\AccessiblePlatinum\`
(D5). The project builds the tool first (a `ProjectReference` with
`ReferenceOutputAssembly="false"`). The build never touches `BizHawk\`.

### The classes

- `Program` — `[STAThread]`; wires everything, passes Windows' display
  language, calls `Launch.Run`. A returned text goes to a `MessageBox`;
  otherwise `WaitUntilSaid(20 s)`, and exits. After a good start nothing was
  said, and that wait is one unnoticed second.
- `RomDialog : IRomChooser` — the standard `OpenFileDialog`, filter `*.nds`,
  with the prompt as title. On cancel it waits 300 ms before returning, so
  the screen reader's focus announcement doesn't cut the message.
- `BizHawkEmulator : IEmulator` — `Folder` "BizHawk", `RequiredVersion`
  "2.11.1". `FindVersion` reads the file version of `BizHawk\EmuHawk.exe` as
  `major.minor.build`. `TryStart` calls the installer and starts `EmuHawk.exe`
  with the ROM's quoted full path last, and the BizHawk folder as working
  directory.
- `ToolInstaller` — copies from `Tool\` to `BizHawk\ExternalTools\` each file
  that is missing or whose content differs, then has `BizHawkConfig` record
  the trust.
- `BizHawkConfig` — adds or updates the one `TrustedExtTools` entry of
  `AccessiblePlatinum.Tool.dll` and keeps everything else. The hash is of the
  launcher's own copy in `Tool\`, never of whatever was in `ExternalTools\`.
  Nothing is written when the entry is already right. A missing `config.ini`
  is created with that entry and `LastWrittenFrom`. It writes to a temporary
  file and replaces the original, so a failure never leaves half a file.

`IOException`, `UnauthorizedAccessException`, `Win32Exception` and
`JsonException` are caught in `BizHawkEmulator.TryStart` and become `false`.

## 3. Constitution checklist

- atdd: exception → D6
- core-puro: n/a — the core isn't touched by this plan
- adaptadores-finos: ok — sequence and messages are in `Launch.Run`; copying files and recording trust are how BizHawk is started, not what is said
- lenguaje-del-dominio: ok — "launcher" enters the glossary with the core plan
- fallos-esperados-sin-excepciones: ok — file, process and config failures become `false` and end in `EmulatorNotStarted`
- god-module: ok — dialog, emulator, installer and config are separate classes
- magic-address: n/a — reads no memory
- literal-speech-text: ok — the dialog's title and every message come from the core; the dialog filter is the file pattern "*.nds"

## 4. Risks

- **The launcher answers BizHawk's security prompt for the player** (D2). It is
  limited to one DLL, by the hash of the launcher's own copy.
- **The game may not get the keyboard** while the tool's window has the focus.
  Check 4 finds out. If it doesn't, the story still meets its criteria and the
  finding goes to the product owner as an issue.
- **An open BizHawk** locks the tool's DLLs; with a changed tool the copy fails
  and the player is told to close it. With an unchanged tool a second BizHawk
  opens.
- **BizHawk's own dialogs** remain in cases the launcher doesn't control: a
  file that isn't a ROM, an outdated Windows, a missing Visual C++ runtime, a
  `config.ini` from another BizHawk version, running as administrator, a `;`
  in the path.
- **A stale `Tool\`**: building only the tool and then running the launcher puts
  the older copy back. `stack.md` says to build the launcher, which builds both.
- The launcher's `.cs` files are outside the WSL format gate; `dotnet format`
  runs on Windows, as for the tool.

## 5. Tests

What is decided in the core has its scenarios in the
[core plan](../core/st-06-launcher.md#5-tests). On Windows, by hand until
ST-04; the procedure goes to `stack.md` and the user listens:

1. Without `BizHawk\`: NVDA says the missing message (AC 1).
2. The same with NVDA closed: SAPI says it whole, and the launcher exits (AC 1).
3. Cancel the dialog: NVDA says no ROM was chosen, uncut (AC 3).
4. BizHawk freshly extracted, no `config.ini`: choose the ROM; no BizHawk
   window asks anything; "Listo" is heard (AC 4, 5). Then press a game key and
   note whether the game reacts.
5. Run it again, and once more after rebuilding the tool: no trust prompt, and
   the settings in `config.ini` are kept (AC 4).
6. Another BizHawk version's `EmuHawk.exe` in the folder: both versions are
   said and nothing starts (AC 2). If the user prefers not to download one,
   the core's scenario covers it and §9 says so.

## 6. Steps

After the core plan and the tool plan:

- [x] 1 — The project, its folder layout and `Program` with `RomDialog` and
  `FindVersion`; checks 1, 2, 3 and 6.
- [x] 2 — `ToolInstaller`, `BizHawkConfig`, `TryStart`; checks 4 and 5.
- [x] 3 — `stack.md`: where the player puts BizHawk, how to build and run the
  launcher, the checks, and the launcher's target in the layout table;
  decision 0001's risk gets a dated note that #3329 doesn't fail on 2.11.1.
  `dotnet format` on Windows and `scripts/sanchin check` clean.

## 7. Open questions

## 8. Decisions

- **D1** — `net48`: Windows 10 and 11 include it, so the player installs no
  runtime, and the tool's Tolk classes compile unchanged. Outside the
  solution, because it builds the tool, which needs BizHawk.
- **D2** — The launcher records the trust in `config.ini` (the user's choice).
  Letting the player answer would break criterion 4.
- **D3** — `NativeTolk.cs` and `TolkSpeech.cs` are compiled into the launcher
  as linked sources. A shared library would add a DLL and a fourth project to
  decision 0001's layout for two small files.
- **D4** — The launcher installs the tool into BizHawk on each start when it
  changed (the user's choice), so updating means replacing the launcher's
  folder.
- **D5** — The build leaves the launcher on a Windows folder and not in the
  repository: BizHawk must sit next to it and shouldn't run from a WSL path.
- **D6** — No scenario for what exists only with Windows, BizHawk and a screen
  reader; checked by hand until ST-04, as in ST-02 (tool plan, D7).
- **D7** — Failures are spoken with no window, and the launcher then exits (the
  user's choice, and the story's text). The `MessageBox` is only for when
  speech itself fails.
- **D8** — `Newtonsoft.Json` edits `config.ini`: BizHawk writes it with the same
  library, and .NET Framework's own serializer doesn't promise to keep
  settings it doesn't know. Date parsing is off, so strings stay as they are.

## 9. Implementation

Checked on Windows 11 in Spanish with BizHawk 2.11.1 (2026-12-06); the user
listened to all six checks:

- **1, 2, 3** — the missing message whole with NVDA and with SAPI; the dialog's
  title read, and "No has elegido ninguna ROM" uncut.
- **4** — a copy of BizHawk without `config.ini`, `ExternalTools\` or saves:
  no question, "Listo" heard. **The game doesn't react to the keyboard** while
  the tool's window has the focus (§4's risk):
  [ISSUE-01](../../issues/issue-01-game-keyboard-focus.md).
- **5** — the tool rebuilt with another version while BizHawk was open: "No
  puedo abrir BizHawk…" heard. With BizHawk closed: no question, "Listo", and
  the only line that changed in the 106 KB `config.ini` was the tool's hash.
- **6** — with a small program of file version 2.10.0 named `EmuHawk.exe`, not
  a real older BizHawk: both versions heard, and it wasn't started.

Deviations:

- After the reviews (L1, L6, L7, L8): `FindVersion` returns null on an
  `IOException` or `UnauthorizedAccessException`; the ROM dialog offers `*.*`
  after `*.nds`; `ToolInstaller` reads each file once; `BizHawkConfig` deletes
  its temporary file in a `finally`. Run again by the user on 2026-12-06: the
  launcher rebuilt with the tool changed (BizHawk open: the message; closed:
  no question, "Listo").

- The launcher's folder also holds `AccessiblePlatinum.Launcher.exe.config`,
  which the build generates.
- `Newtonsoft.Json` is 13.0.3, the version BizHawk 2.11.1 ships.

## 10. Review

Over `09621ea...bbe64f5`. Sources: `generic-standards` and `generic-spec`
(the code-review skill, two sub-agents), `standards-<component>` and `spec`
(the project's review). Outcomes are filled in once the user decides.

| # | Source | Kind | Where | Finding | Proposed action |
|---|---|---|---|---|---|
| L1 | generic-standards, standards-launcher | judgement | `BizHawkEmulator.cs:30`, `Program.cs:25` | `fallos-esperados-sin-excepciones`: only `TryStart` is guarded. `FindVersion` (`FileVersionInfo.GetVersionInfo` on an `EmuHawk.exe` that is locked, unreadable or gone after `File.Exists`) or the dialog can throw out of `Launch.Run`; a WinExe then crashes and the player hears nothing. | Fix: catch `IOException`/`UnauthorizedAccessException` in `FindVersion` and treat it as not found, so the player hears the missing message. No new message. |
| L2 | generic-standards, spec | judgement | `BizHawkEmulator.cs:49` | `EmulatorNotStarted` says "if it is already open, close it" for every failure (corrupt `config.ini`, no permission). And with BizHawk open and the tool unchanged, nothing fails: a second BizHawk opens and the player hears nothing. | Justify: core D3 chose one message; §4 accepts the second instance. |
| L3 | spec | hard | `docs/stack.md:153-180` | The plan's check 4 ends with "press a game key and note whether the game reacts"; the checks in `stack.md` drop it, and the run steps promise a playable game without mentioning ISSUE-01. | Fix: add the keyboard step to the checks and a line in the run steps linking [ISSUE-01](../../issues/issue-01-game-keyboard-focus.md). |
| L4 | spec | judgement | §6 step 3, §9 | Step 3 says `dotnet format` on Windows and `scripts/sanchin check` are clean; §9 doesn't say they were run (they were: launcher and tool, format 0; check OK). | Fix: one line in §9. |
| L5 | generic-standards, standards-launcher | judgement | `Program.cs:14` | `literal-speech-text`: `ProductName` ("Accessible Platinum") is the title of the `MessageBox` shown when speech fails; a screen reader reads it. | Justify: a product name, not a message; the same call as ST-02 T1, which the user heard with NVDA. |
| L6 | spec | judgement | `RomDialog.cs:11` | The dialog filters `*.nds` only, with no "all files" entry; a ROM with another extension can't be chosen. The story is silent on it. | Justify: the plan's §2 says `*.nds`; a product question if a player hits it. |
| L7 | spec, generic-standards | judgement | `BizHawkConfig.cs`, `ToolInstaller.cs` | `config.ini` is rewritten whole (indented); entries for old install paths stay trusted; every file in `Tool\` is copied; a failed `File.Replace` leaves `config.ini.new` (the next run overwrites it). | Justify: check 5 showed only the tool's hash changed in a 106 KB file; the stale entries point to paths of the player's own folders. |
| L8 | generic-standards | judgement | `ToolInstaller.cs:30-44` | `Install` reads each file twice (to compare, then the tool's DLL again to hash), and `BizHawkEmulator` only delegates to `ToolInstaller` for the install (Middle Man). Versions travel as strings (Primitive Obsession). | Justify: about a dozen small files once per start; the string version is what BizHawk's file version gives. |
| L9 | spec | judgement | `docs/issues/issue-01-game-keyboard-focus.md` | The root cause rests on reading BizHawk's source (`FormBase.BlocksInputWhenFocused` defaults to true and `ToolFormBase` doesn't override it); no fix was tried. | Justify: the issue says so itself; the fix is the product owner's call. |

Outcome (the user, 2026-12-06): "fix all". Fixed: L1 (`FindVersion` returns null when
`EmuHawk.exe` can't be read, so the player hears where BizHawk must go), L3
(`stack.md`: the keyboard step in the checks and the run steps, linking
ISSUE-01), L4 (§9). L6, L7, L8 fixed where cheap: the dialog also offers
`*.*`; `config.ini.new` is deleted if the replace fails; each file is read once
(L8, the Middle Man note stays). **Not changed:** L2, because telling "already
open" from a failed config or a second BizHawk needs messages the core plan's
D3 and §4 ruled out, and L9, the keyboard, which is ISSUE-01 for the product
owner; L5 (the product name, as in ST-02 T1) and the stale trust entries and
whole-file rewrite of L7 stay justified as proposed.

## 11. Retro

### Planning

- Corrections: none; the user took the four recommendations.
- Repeated questions: none.
- Escaped: the story doesn't say how the tool gets into the player's BizHawk
  nor mentions the trust prompt, though ST-02's delivery had found it. Both
  were settled in the grill without changing a criterion. The cross-check
  found one mismatch, fixed: `Program` skipped the wait after a good start,
  which `Launch.Run`'s result can't tell it. Every criterion has a scenario, a
  manual check or a documentation step.
- Gates: none; no code.
- Friction: none. Running BizHawk before the grill settled #3329 and the trust
  prompt with facts.

### Delivery

See the [core plan](../core/st-06-launcher.md#delivery).

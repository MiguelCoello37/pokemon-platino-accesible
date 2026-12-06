# Plan — One command runs the real game and checks what the tool says (ST-04)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-04 — Local end-to-end suite against the real game](../../stories/st-04-end-to-end-suite.md) · **Other plans:** none; the core doesn't change, and the launcher only lends a source file (D4)

## 1. Current state

- The tool speaks through a `TolkSpeech` it creates itself
  (`src/AccessiblePlatinum.Tool/AccessiblePlatinumTool.cs:21`) and hands it to
  `Startup.Run` (`src/AccessiblePlatinum.Tool/AccessiblePlatinumTool.cs:43-47`).
  Nothing outside BizHawk can tell what was said.
- `@e2e` scenarios are skipped unless `ACCESSIBLE_PLATINUM_E2E=1`
  (`tests/AccessiblePlatinum.Core.Acceptance/TagPolicy.cs`), and none exists.
- The acceptance project takes every feature file
  (`tests/AccessiblePlatinum.Core.Acceptance/AccessiblePlatinum.Core.Acceptance.csproj`),
  and Reqnroll writes each `.feature.cs` next to its feature, so two projects
  must not share one.
- `BizHawkConfig.Trust` records a tool as trusted in any `config.ini` it is
  given (`src/AccessiblePlatinum.Launcher/BizHawkConfig.cs:32`).
- `.gitignore` covers ROMs and game saves, not BizHawk's `.State` files.

Run on 2026-12-06 with the user's ROM and the BizHawk 2.11.1 of `BIZHAWK_HOME`,
as `EmuHawk.exe --config <file> --load-state <file> --open-ext-tool-dll
AccessiblePlatinum.Tool "<rom>"`:

- **It works with no interaction.** The ROM, the state and the tool opened by
  themselves, and 5 s after the start the tool's window showed "Listo. Platino,
  español". BizHawk loads the state before it opens the tool (`MainForm.cs`,
  2.11.1), so the tool starts on the state's memory.
- **`--config` keeps the run apart.** With a `config.ini` holding
  `LastWrittenFrom`, the trust entry, `SoundEnabled: false`,
  `UpdateAutoCheckEnabled: false` and one `PathEntries` entry (`NDS`, `Save
  RAM`, an absolute folder), BizHawk filled in the rest, wrote the game's save
  in that folder, and left its own `config.ini` and `NDS\SaveRAM\` untouched.
- **A missing state file** opens BizHawk's "Exception" window, and the tool never
  opens. **A file that isn't a state** is ignored: the game starts from the
  beginning and the tool says "Listo" all the same.
- A state can be made without hands: a Lua script passed with `--lua` that calls
  `emu.frameadvance()` 600 times, `savestate.save(<path>)` and `client.exit()`.
- `dotnet test` runs from Windows on the repository's WSL path. A `net8.0-windows`
  test project can build a `net48` one first (`ReferenceOutputAssembly="false"`,
  `SkipGetTargetFrameworkProperties="true"`), and a `.runsettings` named in the
  project sets environment variables for its tests.

Those runs used a hidden Windows desktop. The suite uses the normal one (D1),
as ST-06's launcher does.

## 2. Design

### The contract: the tool's speech record

When the environment variable `ACCESSIBLE_PLATINUM_SPEECH_FILE` holds a path,
the tool appends to that file each text it has said:

- one line per text, UTF-8 without BOM, ended by `\n`; a line break inside a text is
  written as a space;
- only after Tolk accepted it (`Speak` returned true), so a text in the record
  was really handed to the screen reader or SAPI;
- the file is opened and closed for each text, so it can be read meanwhile.

Without the variable, which is how the player runs it, nothing changes.

### The tool

- `RecordedSpeech : ISpeech` (new) — wraps another `ISpeech` and writes the
  record.
- `AccessiblePlatinumTool` keeps its `TolkSpeech`, which it disposes, and passes
  `Startup.Run` either that or a `RecordedSpeech` around it, chosen once by the
  variable.

### The suite

`tests/AccessiblePlatinum.EndToEnd/`: `net8.0-windows`, NUnit and Reqnroll,
outside `AccessiblePlatinum.sln`. One command, from PowerShell:

```powershell
dotnet test \\wsl.localhost\ubuntu\home\<user>\projects\pokemon-platino-accesible\tests\AccessiblePlatinum.EndToEnd
```

It builds the tool first, which installs it into `BIZHAWK_HOME`, and its
`.runsettings` sets `ACCESSIBLE_PLATINUM_E2E=1`. It takes only
`tests/features/end-to-end/`, which the acceptance project now excludes.
`TagHooks.cs` and `TagPolicy.cs` are compiled in as linked sources, so
`@pending` works the same.

- `LocalSetup` — reads `e2e.local.json` at the repository's root (found by
  going up from the test's folder to `AccessiblePlatinum.sln`) and
  `BIZHAWK_HOME`. It returns the setup, or everything that is missing, each with
  its path:

  ```json
  { "rom": "C:\\...\\Platino.nds", "saveState": "C:\\...\\start.State" }
  ```

  Missing means: no file, or not valid JSON; no `rom` or `saveState`; a path
  that doesn't exist; a state that isn't a ZIP (its first two bytes aren't
  `PK`), because BizHawk ignores it silently; `EmuHawk.exe` not there or not
  2.11.1.
- `BizHawkRun` — one run of BizHawk, disposable. It makes a temporary folder
  with `config.ini` (§1's settings without `SoundEnabled`, so the game sounds
  (D7); then `BizHawkConfig.Trust`), the game's save folder and the speech record; starts `EmuHawk.exe` with the variable set and
  the BizHawk folder as working directory; and waits for a text in the record. On
  `Dispose` it waits 3 s if something was said (D3), kills BizHawk if it is still
  open and deletes the folder.
- `EndToEndSteps` — the scenario's steps. With something missing the scenario
  **fails** with that list, before BizHawk starts. If the text doesn't arrive in
  60 s, or BizHawk closes, the failure says what was heard and the title of
  BizHawk's main window.

`.gitignore` gets `*.State`, `*.State.bak` and `/e2e.local.json`.

## 3. Constitution checklist

- atdd: ok — the suite's scenario is written first (§5); what the player hears doesn't change, and the unit tests only cover `LocalSetup`
- core-puro: n/a — the core isn't touched
- adaptadores-finos: ok — `RecordedSpeech` copies what was said; it chooses neither text nor moment
- lenguaje-del-dominio: ok — "save state" enters the glossary in step 1
- fallos-esperados-sin-excepciones: ok — a missing setup is a result that ends in the test's message; speech that fails is still `false`. A record that can't be written throws: only the suite sets the variable, and the scenario fails
- god-module: ok — record, local setup, BizHawk's run and steps are separate classes
- magic-address: n/a — reads no game memory
- literal-speech-text: n/a — says nothing new

## 4. Risks

- **The player's saved game.** BizHawk writes the game's save when it closes, and
  after loading a state that is the state's. The run's own save folder is what
  protects it; step 3 checks the real one isn't touched.
- **BizHawk takes the focus** and NVDA reads its windows while a scenario runs
  (D1). Typing meanwhile may go to BizHawk.
- **An EmuHawk open from `BIZHAWK_HOME`** locks the tool's DLLs and the build
  fails. `stack.md` says to close it. The player's BizHawk, next to the launcher,
  is another folder and doesn't matter.
- **A state of another ROM or BizHawk version** may be ignored too. This
  story's scenario would pass anyway; the first one that depends on the state's
  content will catch it.
- **Interrupting the run** (Ctrl+C) can leave BizHawk open, in sight; closing it
  is harmless, because its save folder is the temporary one.
- **Pressing the game's buttons** isn't needed yet. The story that needs it
  decides how; ISSUE-01 affects real key presses.
- The suite's `.cs` files are outside the WSL format gate; `dotnet format` runs
  on Windows, as for the tool.

## 5. Tests

New `tests/features/end-to-end/ready.feature`, tagged `@e2e @pending`, written
first:

```gherkin
Feature: Ready, with the real game
  The tool, inside BizHawk and with the player's own ROM, says it is ready.

  # ST-04: AC 1, 2
  @e2e @pending
  Scenario: The player's Spanish Platinum is ready
    Given the player's ROM and a save state
    When BizHawk starts with them and the tool
    Then the player hears "Listo. Platino, español"
```

Red for the right reason: BizHawk opens, the tool speaks, and the record stays
empty because the tool doesn't write it yet.

Unit tests of `LocalSetup`, with temporary folders (AC 4): no file; not JSON; a
key missing; a ROM that doesn't exist; a state that isn't a ZIP; everything
there.

By hand:

- AC 3 — with the files in place, `git status` lists none of them, and
  `git check-ignore e2e.local.json x.State x.nds` lists all three.
- AC 4 — with `e2e.local.json` renamed, the command fails and says what is
  missing.
- The user hears "Listo. Platino, español" with NVDA during the run, and again
  from the launcher, where nothing is recorded.

## 6. Steps

- [x] 1 — The project, the feature, the `save state` glossary term, the
  acceptance project's exclusion and `.gitignore`; `LocalSetup` with its unit
  tests. `dotnet test` in WSL runs the same tests as before.
- [x] 2 — `BizHawkRun` and `EndToEndSteps`. The developer makes a state with the
  Lua script of §1 and writes `e2e.local.json` with it and the user's ROM; both
  stay out of git. With `ACCESSIBLE_PLATINUM_RUN_PENDING=1` the scenario is red:
  nothing recorded.
- [x] 3 — `RecordedSpeech` in the tool; the scenario is green. The dates of
  `config.ini` and `NDS\SaveRAM\` in `BIZHAWK_HOME` haven't changed.
- [x] 4 — Docs. `stack.md`: how to set up the suite (the file, making a state in
  BizHawk with Shift+F1 and where it lands, copying the file into a worktree) and
  run it, the layout table, the `@e2e` row, and the two "Until ST-04 automates
  it" lines: the checks by ear stay, except the plain "Listo" one. Decision 0001,
  point 8, gets a dated note: not headless, but with no interaction (D1).
- [x] 5 — `dotnet format --verify-no-changes` on Windows for the tool and the
  suite; build the launcher; the checks by hand of §5 with the user listening.

## 7. Open questions

## 8. Decisions

- **D1** — BizHawk runs in sight and speaks through NVDA (the user's choice, over
  a hidden desktop, silent or with SAPI's voice): the run is as close to playing as
  it gets, and the record proves Tolk accepted the text. Decision 0001 says
  "headless"; the story's refinement had already changed that to "no
  interaction with any window", which this meets.
- **D2** — A project of its own, not steps inside the acceptance project: one
  command builds the tool and runs the suite, with no script, and WSL and CI
  never see it.
- **D3** — 3 s between the last check and closing BizHawk, because closing it
  moves the focus and would cut what NVDA is saying.
- **D4** — `BizHawkConfig.cs` is compiled in as a linked source, as the launcher
  does with the tool's Tolk classes (ST-06, launcher plan, D3): the trust format
  stays written once.
- **D5** — The suite starts BizHawk itself instead of the launcher, whose file
  dialog needs someone to answer it. The launcher is still checked by ear.
- **D6** — A file for the record, not a pipe or a socket: it needs no thread in
  the tool, and can be opened to see what was said.
- **D7** — The game's sound stays on during the run, at BizHawk's default volume
  (the user's choice).

## 9. Implementation

- Steps 1-5 done on 2026-12-06. `tests/AccessiblePlatinum.EndToEnd/` holds
  `LocalSetup` (9 unit tests), `BizHawkRun`, `EndToEndSteps` and `.runsettings`;
  the tool got `RecordedSpeech` and reads `ACCESSIBLE_PLATINUM_SPEECH_FILE`.
- Red first, for the right reason: with `RUN_PENDING=1` BizHawk opened and the
  scenario failed after 60 s with "the tool said nothing". Green after
  `RecordedSpeech`, in about 8 s. `config.ini` and `NDS\SaveRAM` in `BIZHAWK_HOME`
  kept their dates.
- AC 3: `git check-ignore -v` lists `e2e.local.json`, `*.State`, `*.State.bak`
  and `*.nds`. AC 4: with the file renamed, the scenario fails and names it.
- The state (`start.State`, 600 frames from boot) was made with the Lua script of
  §1, with BizHawk's sound off and a temporary config.
- Gates: `dotnet test` in WSL, 80 passed, as before; `dotnet format` clean in WSL
  and on Windows for the tool and the suite; the launcher builds.
- `@pending` is dropped from the scenario. `scripts/sanchin check` still asks for
  it until the story is `implemented`, which waits for the review.
- Not done: the by-ear checks of §5 (the user, with NVDA).

## 10. Review

Over `75b0645...d5ab51c`, read by the developer against the constitution
(`atdd`, `adaptadores-finos`, `fallos-esperados-sin-excepciones`,
`lenguaje-del-dominio`, `god-module`, `literal-speech-text`) and the story's
five criteria. All five are met; AC 1 and 4 were run by hand (§9).

| # | Kind | Where | Finding | Outcome |
|---|---|---|---|---|
| R1 | bug | `BizHawkRun.Start` | `WriteConfig` ran outside the `try`, so a missing tool DLL left the temporary folder behind. | Fixed: it is inside the `try`. |
| R2 | judgement | `RecordedSpeech.Speak` | A record that can't be written throws inside `Speak`. | Kept, as §3 says: only the suite sets the variable, and the scenario fails. |
| R3 | judgement | `LocalSetup.Read` | The success path (version 2.11.1) is tested with an injected version, not with a real EmuHawk. | Kept: the real one is exercised by the scenario itself. |
| R4 | smell | `EndToEndSteps` | The expected text is a literal in the feature. | Kept: the scenario states what the player hears; `literal-speech-text` is about code. |

## 11. Retro

### Planning

- Corrections: the user chose visible windows with NVDA; the recommendation was
  hidden and silent. The first version of this plan turned the game's sound off
  without asking; the user wants it on (D7).
- Repeated questions: none.
- Escaped: the cross-check found that decision 0001 says "headless" while the
  story doesn't; a dated note in step 4 settles it.
- Gates: `scripts/sanchin check` green.
- Friction: none. Running BizHawk before the grill showed two things no document
  said: closing it writes the game's save, and a broken state is ignored in
  silence.

### Delivery

- Corrections: none during delivery.
- Repeated questions: none.
- Escaped: a temporary folder leaked when the tool's DLL was missing (R1), found in review.
- Gates: `dotnet test` and `dotnet format` green in WSL and on Windows; `scripts/sanchin check` run below.
- Friction: a shell opened by the harness doesn't inherit the user variable `BIZHAWK_HOME`; set it from the User scope before building. No Python on Windows.

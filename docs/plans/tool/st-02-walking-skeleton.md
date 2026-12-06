# Plan — The BizHawk tool that reads memory and speaks through Tolk (ST-02)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-02 — The tool, opened in BizHawk, reads memory and says it is ready](../../stories/st-02-walking-skeleton.md) · **Other plans:** [core](../core/st-02-walking-skeleton.md)

The contract this plan consumes (`ISpeech`, `Messages`, `Startup.Run`,
`IMemory`) is written once, in the [core plan](../core/st-02-walking-skeleton.md#2-design).

## 1. Current state

There is no tool, no Tolk and no Windows project: the repository holds the
core and its acceptance suite (`AccessiblePlatinum.sln`, ST-01). Facts the
design rests on, checked on 2026-12-06 against the official 2.11.1 release
(`BizHawk-2.11.1-win-x64.zip`, published 2026-05-01):

- **EmuHawk 2.11.1 on Windows runs on .NET Framework 4.8**:
  `EmuHawk.exe.config` says `supportedRuntime … .NETFramework,Version=v4.8`
  and `EmuHawk.exe`, `BizHawk.Client.Common.dll` and
  `BizHawk.Emulation.Common.dll` carry the `.NETFramework,v4.8` target;
  `BizHawk.Common.dll` is `netstandard2.0`. There is no `runtimeconfig.json`.
  So the tool targets `net48`; the core (`netstandard2.0`) is usable from it.
- The zip has an empty `ExternalTools/` folder; EmuHawk loads from there the
  classes that implement `IExternalToolForm` and carry `[ExternalTool]`
  (BizHawk-ExternalTools wiki, *Development quickstart*, written for 2.10).
  `BizHawk.Client.Common.dll` has `IMemoryApi` with `ReadByte`,
  `GetMemoryDomainList` and `UseMemoryDomain`, `ApiContainer`,
  `RequiredApiAttribute` and `ExternalToolAttribute`; `EmuHawk.exe` has
  `ToolFormBase`. Exact 2.11.1 signatures are checked by compiling.
- `dll/BizHawk.Emulation.Cores.dll` names the domains `ARM9 System Bus`,
  `ARM7 System Bus` and `Main RAM`. That the melonDS core exposes
  `ARM9 System Bus` is unverified until the tool runs.
- The wiki template references the BizHawk assemblies by `HintPath` under
  `$(BIZHAWK_HOME)` (no NuGet package); this machine has no BizHawk and no
  C++ toolchain (no Visual Studio, no Windows Kits). Windows has the .NET SDK 10
  and the .NET 8, 9 and 10 runtimes, NVDA, and `winget`.
- Tolk (`github.com/dkager/tolk`, LGPLv3, last commit `e5149f0cb6`, 2024-06-08)
  has no tags or releases. Its `src/Makefile` builds `Tolk.dll` with
  `cl /LD`, but defines `_WITH_JNI` and compiles `TolkJNI.cpp`, which needs a
  JDK's headers. `libs/x64` holds `nvdaControllerClient64.dll` (NVDA, LGPL 2.1,
  `LICENSE-NVDA.txt`) and `SAAPI64.dll` (System Access, license unknown).
- Tolk is "not thread-safe" and finds its screen-reader DLLs in the current
  directory or `PATH`, not next to itself.

## 2. Design

### The project

`src/AccessiblePlatinum.Tool/AccessiblePlatinum.Tool.csproj`, `net48`,
**outside `AccessiblePlatinum.sln`** (D1): references the core project, the
BizHawk assemblies by `HintPath` under `$(BIZHAWK_HOME)` (`EmuHawk.exe`,
`dll/BizHawk.Client.Common.dll`, `dll/BizHawk.Common.dll`,
`dll/BizHawk.Emulation.Common.dll`, `dll/BizHawk.WinForms.Controls.dll`), and
`Microsoft.NETFramework.ReferenceAssemblies` (version added to
`Directory.Packages.props`). It builds on Windows with
`dotnet build src/AccessiblePlatinum.Tool`; a post-build step copies
`AccessiblePlatinum.Tool.dll`, `AccessiblePlatinum.Core.dll` and
`third_party/tolk/*.dll` into `$(BIZHAWK_HOME)ExternalTools/`.

### The classes (thin, [adaptadores-finos](../../architecture/standards/adaptadores-finos.md))

- `AccessiblePlatinumTool` — `[ExternalTool("Accessible Platinum")]`, a
  `ToolFormBase` + `IExternalToolForm`. The window holds one **read-only
  multi-line `TextBox`** with an accessible name, showing the last message
  said, focused when shown (D5). In `Restart()` — called after the
  constructor and again whenever a ROM is loaded — it calls
  `Startup.Run(new BizHawkMemory(apis), speech, language)` and shows the
  returned text. It decides nothing else.
- `BizHawkMemory : IMemory` — `TryReadByte(address, out value)` calls the
  memory API's `ReadByte(address, "ARM9 System Bus")` (the optional domain
  argument, so the current domain of other tools isn't changed). A throw —
  no ROM loaded, unknown domain, BizHawk issue #3329's
  `NullReferenceException` — is caught **here, at the adapter boundary**, and
  becomes `false` (D3).
- `TolkSpeech : ISpeech` — loads Tolk once, `TrySAPI(true)` (SAPI when no
  screen reader runs), `Speak` calls `Output(text, interrupt)`; unloads on
  dispose; returns `false` if Tolk can't load. The Windows UI language is
  `CultureInfo.CurrentUICulture.TwoLetterISOLanguageName`, read in the tool
  and passed to the core.
- `NativeTolk` — our own `[DllImport("Tolk.dll", CharSet = Unicode,
  CallingConvention = Cdecl)]` declarations for `Tolk_Load`, `Tolk_Unload`,
  `Tolk_TrySAPI`, `Tolk_Output`, about twenty lines (D4). Before first use it
  calls `SetDllDirectory` with the folder of the tool's assembly, so
  `Tolk.dll` and `nvdaControllerClient64.dll` are found in `ExternalTools/`
  rather than next to `EmuHawk.exe` (D6).

### Tolk, built from source (inside this story, the user's call)

- `third_party/tolk/` holds `Tolk.dll` (x64) and `nvdaControllerClient64.dll`,
  `LICENSE.txt` (LGPLv3), `LICENSE-NVDA.txt`, and `README.md` with the Tolk
  commit built, the build command, the toolchain and the SHA-256 of each DLL.
  `SAAPI64.dll` is **not** shipped (D4): its license isn't stated, and
  without it only System Access support is lost.
- `scripts/build-tolk.cmd` builds `Tolk.dll` x64 from a pinned commit of
  `dkager/tolk` into a git-ignored `build/tolk/`: the x64 `cl /LD` line of
  `src/Makefile` **without** `/D_WITH_JNI` and without `TolkJNI.cpp`, so no JDK
  is needed (D4). Needs the Visual Studio Build Tools' C++ x64 tools, which
  are not installed here.

## 3. Constitution checklist

- atdd: exception → D7
- core-puro: n/a — the core isn't touched by this plan
- adaptadores-finos: ok — each class translates one thing; every decision is a call into `Startup.Run`
- lenguaje-del-dominio: ok — names and the window's accessible name use "message", "memory"; the glossary gains no term
- fallos-esperados-sin-excepciones: ok — a failing `ReadByte` is caught at the adapter and becomes `false`; Tolk failing to load becomes `Speak == false`; both end in a text
- god-module: ok — the tool class wires, `BizHawkMemory` reads, `TolkSpeech` speaks, `NativeTolk` declares imports
- magic-address: ok — no game address here; `"ARM9 System Bus"` is a named constant citing BizHawk 2.11.1's domain list
- literal-speech-text: ok — the tool says nothing of its own: all text comes from `Messages`; the window shows what `Startup.Run` returns. *(Delivery: the product name "Accessible Platinum" is the menu entry, the window title and the text box's accessible name, which a screen reader reads; a name, not a message — §9, review T1.)*

## 4. Risks

- **The time box (T).** One story holds the tool, Tolk's build from source and
  a manual run on Windows. The user chose to keep the Tolk build inside
  ST-02 rather than split it (ST-07) or use existing DLLs. If the build
  tools, the Tolk build or the first run on BizHawk take more than the
  increment, the developer sends the story back to the product owner for
  that split, with the point of failure written in §9.
- **Installing the Build Tools needs elevation** (UAC, several GB): the
  developer can't do it unattended; the user approves it.
- **`ARM9 System Bus` may not be the melonDS domain name**, or `ReadByte` on
  it may throw (issue #3329 is about `MemoryDomains`). The first run shows
  it; the fallback is the domain list printed to the window, and the
  finding goes to §9 (and to ST-06's issue #3329 work if it is the same).
- **Native DLL search.** `SetDllDirectory` is assumed to cover both
  `Tolk.dll` and the DLL Tolk loads (`nvdaControllerClient64.dll`); if
  EmuHawk's loader or Tolk's own `LoadLibrary` ignores it, the DLLs go next
  to `EmuHawk.exe` for now and the install step in `stack.md` says so.
- **`Core.dll` resolution.** EmuHawk loads tools by path; the tool must find
  `AccessiblePlatinum.Core.dll` in the same folder. Checked on the first run.
- **The 2.11.1 tool API differs from the 2.10 wiki** (`RequiredApi`
  properties, `UpdateAfter` names). Compiling against the real assemblies is
  the check; a difference that changes the design returns to the tech-lead.
- **Formatting.** The Tool's `.cs` files aren't in `AccessiblePlatinum.sln`,
  so the `dotnet format --verify-no-changes` gate doesn't see them in WSL;
  the developer runs `dotnet format` on the project on Windows.
- **NVDA and SAPI can't be heard by an agent.** Criteria 2 and 4 are checked
  by the user at the end of delivery (§5).

## 5. Tests

- **Core behaviour** (criteria 3, 5, 6): the scenarios of the
  [core plan](../core/st-02-walking-skeleton.md#5-tests); this plan adds no
  scenario.
- **Tool** (criteria 1, 2, 4, 7): `(no scenario)` on the story's side,
  verified by hand on Windows until ST-04 automates it. The developer writes
  the procedure in `stack.md`, and the user runs it:
  1. Build the tool and open BizHawk 2.11.1 with `Pokémon Platino.nds` on the
     melonDS core; open *Tools > External Tools > Accessible Platinum*.
  2. With NVDA running: NVDA says "Listo"; the window shows it.
  3. Close NVDA: the same message is heard through SAPI.
  4. Open the tool with **no ROM loaded**: "No puedo leer la memoria del
     juego"; load the ROM: "Listo".
  5. Windows display language English: "Ready".
- **Build** (criterion 1): `dotnet build src/AccessiblePlatinum.Tool` on
  Windows succeeds; `AccessiblePlatinum.sln` still builds and tests in WSL
  (the tool isn't in it).

## 6. Steps

- [x] 1 — Install BizHawk 2.11.1 on Windows outside the repository, set
  `BIZHAWK_HOME`; the tool project builds on Windows with an empty
  `[ExternalTool]` window, and BizHawk lists it under *External Tools*.
- [x] 2 — `BizHawkMemory`: the window shows the byte read (or the failure)
  with the ROM loaded and with none; confirms the domain name and #3329's
  behaviour on 2.11.1 (finding in §9).
- [x] 3 — Visual Studio Build Tools (C++ x64), `scripts/build-tolk.cmd`,
  `third_party/tolk/` with licenses, README, hashes; `.gitignore` for
  `build/`.
- [x] 4 — `NativeTolk`, `TolkSpeech`: the tool speaks a fixed test phrase
  through NVDA, and through SAPI with NVDA closed (the user listens).
  *(Done together with step 5, with the real messages: §9.)*
- [x] 5 — Wire `Startup.Run` (needs the core plan done): the tool says the
  real messages; the window shows the text; language from Windows.
- [x] 6 — `stack.md`: the framework (`net48`), how to install BizHawk and set
  `BIZHAWK_HOME`, build, run and verify by hand; `scripts/sanchin check`
  green.

## 7. Open questions

## 8. Decisions

- **D1** — The tool project stays out of `AccessiblePlatinum.sln` (the
  user's choice): it needs BizHawk's DLLs, absent in WSL and CI, and putting
  it in would break `dotnet test`, the pre-push gate and CI.
- **D2** — The project targets `net48`, the framework EmuHawk 2.11.1 runs on,
  not `net8.0-windows`; the core stays `netstandard2.0`.
- **D3** — Exceptions thrown by BizHawk's memory API are caught in
  `BizHawkMemory` and turned into a failed read: the one place an exception
  becomes a result, at the boundary with a third-party API.
- **D4** — Our own P/Invoke (`NativeTolk`) instead of vendoring Tolk's
  `Tolk.cs`: no LGPL source is compiled into our assembly, only `Tolk.dll`
  is linked dynamically and shipped with its license. `Tolk.dll` is built
  without JNI so no JDK is required, and `SAAPI64.dll` is not shipped.
- **D5** — The tool's window is a read-only text box with the last message
  and an accessible name (the user's choice): a screen reader can read it and
  the player can find what was said.
- **D6** — Tolk's DLLs live in `ExternalTools/` next to the tool, found with
  `SetDllDirectory`; the alternative (next to `EmuHawk.exe`) is the fallback.
- **D7** — Standard `atdd` is met for behaviour in the core (the core plan's
  scenarios) but not for what only exists with BizHawk, NVDA and Windows:
  criteria 2 and 4 are verified by hand until ST-04 gives them `@e2e`
  scenarios. The exception is deliberate and time-limited.

## 9. Implementation

Done on Windows 11 with BizHawk 2.11.1 (zip SHA-256 checked), the .NET SDK
10.0.201 and Visual Studio Build Tools 2026 (18.12.1). Within the time box.

Findings on the first runs (2026-12-06):

- **The 2.11.1 tool API matches the 2.10 wiki** (checked by reflection and by
  compiling): `ToolFormBase`, `IExternalToolForm`, `[ExternalTool(name)]`,
  `[RequiredApi]`, `IMemoryApi.ReadByte(long, string)`. The menu entry is
  *Tools > External Tool* (singular). BizHawk ignores DLLs in
  `ExternalTools/` that don't reference a BizHawk assembly, so the core and
  Tolk's DLLs sit there silently. After every rebuild BizHawk asks once
  whether to trust the tool.
- **`ARM9 System Bus` exists on melonDS**; with Platinum running the tool read
  `0x50` ('P') at `HeaderAddress`. The full list: Main RAM, Shared WRAM,
  ARM7 WRAM, SRAM, ROM, Instruction TCM, Data TCM, ARM9 BIOS, ARM7 BIOS,
  Firmware, ARM9 System Bus, ARM7 System Bus, Waterbox PageData.
- **With no ROM**, `GetMemoryDomainList` throws `NotImplementedException`;
  `Restart()` runs again when a ROM is closed or loaded. Opening the tool from
  the menu didn't hit issue #3329 (that stays ST-06's, from the command line).
- **Heard by the user**: "Listo" through NVDA; "No puedo leer la memoria del
  juego" through NVDA after *File > Close ROM*; "Listo" through SAPI with
  NVDA closed. The window showed each text.
- **Not run by hand**: Windows in English ("Ready"). The user chose to rely on
  the core's scenarios (es, en, fr) plus the run above, where the tool passed
  Windows' `es` to the core: changing the display language means signing
  out.

Deviations:

- **`BizHawkMemory` checks the domain before reading.** BizHawk 2.11.1's
  `ReadByte` doesn't throw on an unknown domain: it logs and reads the current
  one (`MemoryApi.NamedDomainOrCurrent`). Without the check a wrong domain name
  would say "Listo". D3 still holds for the no-ROM case, which throws.
- **D6's mechanism: Tolk's DLLs are preloaded by full path, not found with
  `SetDllDirectory`.** EmuHawk sets the process's DLL directory to its own
  `dll/` folder at start and depends on it (`Program.cs`); replacing it would
  break the loading of native cores. `NativeTolk.TryLoad` calls `LoadLibrary`
  on `ExternalTools\nvdaControllerClient64.dll` and `ExternalTools\Tolk.dll`,
  so the P/Invokes and Tolk's own `LoadLibrary` by name find them loaded. The
  DLLs stay in `ExternalTools/`, as D6 says.
- **Windows builds write to `build/windows/`** (`Directory.Build.props`, for
  every project when `$(OS)` is `Windows_NT`). The first Windows build of the
  tool failed because Windows and WSL shared the core's `obj/` and `bin/`, and
  one's incremental clean removed the other's output. `/build/` is git-ignored.
- **`scripts/build-tolk.cmd` downloads the source archive of the pinned commit**
  with `curl` and `tar` (both in Windows) instead of cloning, and builds with
  `/Brepro`, so two builds give the same `Tolk.dll` byte for byte: the hashes in
  `third_party/tolk/README.md` can be checked by rebuilding. `.cmd` files keep
  CRLF endings (`.gitattributes`, `.editorconfig`), which cmd needs for labels.
- **The text box's accessible name is the tool's name**, "Accessible Platinum",
  the same constant as the menu entry and the window title: a product name, not
  a message, so it isn't in `Messages`.
- **Steps 4 and 5 were done together**: the core was already done, so the tool
  spoke the real messages from the start instead of a fixed test phrase.

## 10. Review

Over `32a4868...99a72c9`. The tool's findings; the core's and the contract's
are in the [core plan](../core/st-02-walking-skeleton.md#10-review).

| # | Source | Kind | Where | Finding | Proposed action |
|---|---|---|---|---|---|
| T1 | standards-tool | judgement | `AccessiblePlatinumTool.cs:28` | The text box's accessible name is the product name, which doesn't say what the control holds; the screen reader reads it to the player. | User's call: keep it (justify), or a `MessageId` such as "last message" (touches the core's table). |
| T2 | generic-standards | judgement | `AccessiblePlatinumTool.cs:55` | `TolkSpeech` is disposed in `OnFormClosed`, which isn't reached if the form is disposed without closing. | Fix: dispose it in `Dispose(bool)`. |
| T3 | spec | judgement | this plan §3, §6 | The checklist says the tool says nothing of its own (see T1); step 4 is ticked though merged into step 5. | Fix: note both in §3 and §6. |
| T4 | generic-spec, standards-tool | judgement | this plan §9; `AccessiblePlatinumTool.cs:45` | English Windows and Tolk's actual interruption weren't checked by ear; the language read has no scenario and no numbered exception. | Justify: D7's manual exception, extended in §9 by the user's choice. |
| T5 | generic-spec | judgement | `Directory.Build.props` | The Windows output redirect applies to every project, a repo-wide change not sent to the tech-lead. | Justify: recorded in §9; named in the retro for the tech-lead. |
| T6 | generic-standards | judgement | `NativeTolk.cs` | Two reasons to change: loading the DLLs, declaring the imports. | Justify: both are the binding to Tolk (D4); about fifty lines. |
| T7 | generic-standards | judgement | `BizHawkMemory.cs:28` | The domain list is scanned on every read. | Justify: one read per start; revisit when reads multiply. |
| T8 | generic-standards | judgement | `TolkSpeech.cs`, `NativeTolk.cs` | `Tolk_Load`/`Tolk_Unload` are process-wide; Tolk loads in a field initializer; an `EntryPointNotFoundException` would escape `Speak`; a missing NVDA client is ignored. | Justify: BizHawk keeps one instance per tool; a missing export is a build error of our own DLL (a programmer error); the NVDA client is optional by design. |
| T9 | standards-tool | judgement | `BizHawkMemory.cs:37` | `catch (Exception)` also turns programmer errors into "can't read the memory". | Justify: D3; BizHawk throws different types for one failure (no ROM, issue #3329). |
| T10 | standards-tool | judgement | `AccessiblePlatinumTool.cs:43-47` | The tool decides when to speak: on every `Restart()`. | Justify: `Restart()` is BizHawk's "the tool starts again"; the plan's design. |
| T11 | standards-tool | judgement | `AccessiblePlatinum.Tool.csproj:39-45` | Building and installing (copy to `ExternalTools/`) in one file. | Justify: the post-build copy is in §2. |
| T12 | spec | judgement | `AccessiblePlatinumTool.cs:46` | `MemoryApi!` would throw outside D3's catch if BizHawk didn't set it. | Justify: `[RequiredApi]` means BizHawk won't open the tool without it. |
| T13 | generic-standards | judgement | `scripts/build-tolk.cmd` | It prints the hashes but doesn't compare them. | Justify: the hash depends on the compiler version; the README says how to compare. |

**Outcome (the user, 2026-12-06):** T2 and T3 fixed in the close commit; after T2
the tool was closed and reopened in BizHawk and showed "Listo" again. T1
justified: the user heard it with NVDA and keeps the product name. T4–T13
justified as proposed.

## 11. Retro

### Planning

- Corrections: the user asked whether CI was needed at all (answered: it is
  optional, and the isolation was needed for the WSL loop anyway), and chose
  to compile Tolk inside ST-02 against the recommendation to make it a story
  of its own.
- Repeated questions: none.
- Escaped: the cross-check found one factual slip in §1 (the .NET versions on
  Windows), fixed; the contract matches the core plan's, and the seven
  criteria are covered or declared manual. The story's time box is the open
  risk (§4), accepted by the user.
- Gates: none; no code.
- Friction: the first draft of the question about the tool project mixed up
  CI with the real constraint (the WSL loop); asking what the constraint was
  first would have saved a round.

### Delivery

- Corrections: none on direction; the user listened to the three checks by ear,
  answered BizHawk's trust prompt and chose not to switch Windows to English.
- Repeated questions: none.
- Escaped: to the reviews: one lifetime fix (T2, generic) and two notes in this
  plan (T3, spec). The plan's two technical misses were found while building,
  by reading BizHawk's source before coding: `ReadByte` falls back silently on
  an unknown domain, and D6's `SetDllDirectory` would have broken EmuHawk's own
  native loading.
- Gates: the first pre-push run failed because it ran in a non-login shell, where
  `uv` isn't on the PATH and the validator falls back to a Python without the
  Gherkin parser; `bash -l` fixes it. The tool has no gate of its own in WSL:
  its build and format are run by hand on Windows.
- Friction: the first Windows build failed because Windows and WSL shared the
  core's `obj/` and `bin/`; the fix (`build/windows/`) touches every project,
  so the tech-lead should know (T5). BizHawk asks to trust the tool after every
  rebuild. The Build Tools needed the user's UAC approval.

# Stack

[Docs](index.md)

Chosen by [decision 0001](architecture/decisions/0001-stack.md); read it
for the reasons and the alternatives.

## What the project is built with

- **Platform:** Windows, with NVDA, JAWS or another screen reader.
- **Emulator:** BizHawk 2.11.1 (its NDS core is melonDS). The project is a
  BizHawk external tool written in C#.
- **Information source:** the game's RAM, read while it runs; never OCR,
  never a modified ROM.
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
| `src/AccessiblePlatinum.Launcher/` | The launcher (ST-06). Component `launcher`. | — |
| `tests/AccessiblePlatinum.Core.Acceptance/` | Acceptance scenarios on the core, step bindings, unit tests. | `net8.0` |
| `tests/features/` | Gherkin feature files, organized by capability. | — |

Every project builds with nullable on, the latest C# version and warnings
as errors (`Directory.Build.props`); package versions live in
`Directory.Packages.props`. `global.json` asks for the .NET 8 SDK and rolls
forward to a newer major, so Windows' SDK 10 builds too.

## Tags

| Tag | Meaning | Default `dotnet test` |
|---|---|---|
| `@pending` | Written ahead of its code. | skipped; runs with `ACCESSIBLE_PLATINUM_RUN_PENDING=1` |
| `@e2e` | Needs Windows, BizHawk and the player's own ROM. | skipped; runs with `ACCESSIBLE_PLATINUM_E2E=1` |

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

The tool, the launcher and the end-to-end suite build and run on Windows
from the same repository; the tool's instructions follow, the launcher's
and the end-to-end suite's come with ST-06 and ST-04.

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
3. The tool says "Listo" (or "Ready", in English Windows) and its window
   shows it, in a read-only text box with the focus. It says it again
   whenever a ROM is loaded or closed.

### Check it by hand

Until ST-04 automates it, a change to the tool is checked by ear:

1. With NVDA running, open the tool with the ROM running: NVDA says
   "Listo"; the window shows it.
2. Close NVDA and reopen the tool: the same message is heard through SAPI.
3. Close the ROM (*File > Close ROM*) with the tool open: "No puedo leer la
   memoria del juego"; open the ROM again: "Listo".
4. With the Windows display language in English: "Ready".

### Rebuild Tolk (only to check or update it)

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

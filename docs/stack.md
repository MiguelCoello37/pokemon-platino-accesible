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
| `src/AccessiblePlatinum.Tool/` | The BizHawk external tool (ST-02). Component `tool`. | what BizHawk 2.11.1 requires |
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
from the same repository; their instructions come with ST-02, ST-06 and
ST-04.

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

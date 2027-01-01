# What the project is built with

[Docs](../index.md) · [Stack](index.md)

- **Platform:** Windows, with NVDA, JAWS or another screen reader.
- **Emulator:** BizHawk 2.11.1 (its NDS core is melonDS). The project is a
  BizHawk external tool written in C#.
- **Information source:** the game's RAM, read while it runs, and the loaded
  ROM, read only, for the words of what the game is showing
  ([0003](../architecture/decisions/0003-read-the-rom.md)); never OCR, never a
  modified ROM.
- **Speech:** Tolk (the running screen reader, SAPI as fallback), behind
  the project's `ISpeech` interface.
- **Launch:** a small accessible launcher opens BizHawk with the player's
  ROM and the tool loaded.
- **Language:** C#. Tests with NUnit and Reqnroll (Gherkin).

## Layout

| Path | What it is | Target |
|---|---|---|
| `src/AccessiblePlatinum.Core/` | Pure logic: memory bytes in, speech events out. Knows neither BizHawk nor Tolk. Component `core`. In folders by subject ([core-folders.md](core-folders.md)). | `netstandard2.0` |
| `src/AccessiblePlatinum.Tool/` | The BizHawk external tool (ST-02). Component `tool`. Built on Windows only; not in `AccessiblePlatinum.sln`. | `net48`: EmuHawk 2.11.1 runs on .NET Framework 4.8 |
| `third_party/tolk/` | Tolk's `Tolk.dll` (built from source) and NVDA's controller client, with their licenses. | x64 native |
| `src/AccessiblePlatinum.Launcher/` | The launcher (ST-06). Component `launcher`. Built on Windows only; not in `AccessiblePlatinum.sln`. | `net48`: comes with Windows 10 and 11 |
| `tests/AccessiblePlatinum.EndToEnd/` | The end-to-end suite (ST-04): starts BizHawk with the tool, the ROM and a save state, and reads what the tool said. Built on Windows only; not in `AccessiblePlatinum.sln`. | `net8.0-windows` |
| `tests/AccessiblePlatinum.Core.Acceptance/` | Acceptance scenarios on the core, step bindings, unit tests. In the core's folders ([core-folders.md](core-folders.md)). | `net8.0` |
| `tests/features/` | Gherkin feature files, organized by capability; `end-to-end/` belongs to the end-to-end suite, the rest to the acceptance project. | — |

Every project builds with nullable on, the latest C# version and warnings
as errors (`Directory.Build.props`); package versions live in
`Directory.Packages.props`. `global.json` asks for the .NET 8 SDK and rolls
forward to a newer major, so Windows' SDK 10 builds too.

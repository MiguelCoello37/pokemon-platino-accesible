# Plan — The core decides how a launch goes and what the player hears (ST-06)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-06 — The launcher opens the player's ROM in BizHawk with the tool loaded](../../stories/st-06-launcher.md) · **Other plans:** [tool](../tool/st-06-launcher.md), [launcher](../launcher/st-06-launcher.md)

This plan is the **provider** of the contract between the core and the
launcher (section 2); the launcher's plan links it.

## 1. Current state

- The core has nothing about launching. `Startup.Run` is the shape to follow:
  it decides, speaks through `ISpeech` and returns the text a window needs
  when speech fails (`src/AccessiblePlatinum.Core/Startup.cs:11-17`).
- `Messages.Text(MessageId, string)` returns fixed texts
  (`src/AccessiblePlatinum.Core/Messages.cs:30-34`); ST-06's messages carry a
  version and a folder, so they need arguments.
- The language step and "the player hears" live in `AnnouncementSteps` with a
  private `FakeSpeech` and language
  (`tests/AccessiblePlatinum.Core.Acceptance/AnnouncementSteps.cs:11-30`).

## 2. Design

**The contract the launcher consumes** (all in `AccessiblePlatinum.Core`):

```csharp
/// The emulator the launcher starts. The core doesn't know which one it is.
public interface IEmulator
{
    string Folder { get; }            // the folder next to the launcher: "BizHawk"
    string RequiredVersion { get; }   // "2.11.1"
    string? FindVersion();            // "major.minor.build"; null when it isn't in Folder
    bool TryStart(string romPath);    // ROM and tool loaded; false when it couldn't be started
}

public interface IRomChooser
{
    string? ChooseRom(string prompt); // null when the player cancels
}

public static class Launch
{
    // Returns null, or the text that couldn't be spoken, for a window to show.
    public static string? Run(IEmulator emulator, IRomChooser romChooser, ISpeech speech, string languageCode);
}
```

`Launch.Run`, in order; each failure says its message, interrupting, and ends:

1. `FindVersion()` is null → `EmulatorMissing`.
2. It isn't exactly `RequiredVersion` → `EmulatorWrongVersion`. The ROM isn't asked for.
3. `ChooseRom(prompt)` is null → `RomNotChosen`. The emulator isn't started.
4. `TryStart(rom)` is false → `EmulatorNotStarted`.
5. Started → the launcher says nothing: the next thing heard is the tool's
   "Listo" (ST-02).

`Messages.Text` gains `params object[] arguments`, applied with
`string.Format` and the invariant culture. ST-03 needs the same for the game
code. New messages:

| MessageId | es | en |
|---|---|---|
| `EmulatorMissing` | No encuentro BizHawk. Pon BizHawk {version} en la carpeta {folder}, junto al lanzador | BizHawk not found. Put BizHawk {version} in the {folder} folder, next to the launcher |
| `EmulatorWrongVersion` | Este BizHawk es la versión {found} y hace falta la {version} | This is BizHawk {found}, and version {version} is needed |
| `ChooseRom` | Elige la ROM de Pokémon Platino | Choose your Pokémon Platinum ROM |
| `RomNotChosen` | No has elegido ninguna ROM | No ROM was chosen |
| `EmulatorNotStarted` | No puedo abrir BizHawk. Si ya está abierto, ciérralo y prueba otra vez | Can't open BizHawk. If it is already open, close it and try again |

`ChooseRom` is the dialog's title, which the screen reader reads. The names in
braces are positional placeholders (`{0}`, `{1}`) in the code.

Acceptance side: `FakeEmulator` and `FakeRomChooser` record their calls.
`FakeSpeech` and the display language become shared by constructor injection,
as `FakeMemory` already is, so `LaunchSteps` reuses the existing steps.

## 3. Constitution checklist

- atdd: ok — every outcome of `Launch.Run` has a scenario written first (§5)
- core-puro: ok — disk, dialog and process sit behind `IEmulator` and `IRomChooser`; version and folder come from the launcher, and "BizHawk" appears only in message texts
- adaptadores-finos: n/a — no adapter in this plan
- lenguaje-del-dominio: ok — "launcher" enters the glossary in step 1
- fallos-esperados-sin-excepciones: ok — the four failures are results, each with its message
- god-module: ok — `Launch` changes when the launch sequence does; wording stays in `Messages`
- magic-address: n/a — reads no memory
- literal-speech-text: ok — all five texts, the dialog's title included, are in `Messages`

## 4. Risks

- **The glossary is being split** in the worktree `glossary-split`
  (uncommitted on 2026-12-06: `docs/glossary/`). The developer adds "launcher"
  wherever the glossary is when the story starts.
- `EmulatorNotStarted` is a plan addition (D3), not in the story's text.

## 5. Tests

`tests/features/launch.feature`, written first and tagged `@pending`:

- **AC 1, 6** — BizHawk isn't in its folder (es, en, fr → English): the player
  hears the missing message with version and folder; isn't asked for a ROM;
  BizHawk isn't started.
- **AC 2, 6** — BizHawk 2.10.0 found (es, en): the player hears both versions;
  isn't asked for a ROM; BizHawk isn't started.
- **AC 3, 6** — the player cancels (es, en): hears that no ROM was chosen;
  BizHawk isn't started. The scenario first asserts the ROM was asked for, with
  the title in that language.
- **AC 4** — the player chooses a ROM: BizHawk is started with that ROM, once,
  and the launcher says nothing.
- **D3** — BizHawk can't be started (es, en): the player hears it.
- **D4** — speech fails: the launcher's window shows the message itself.

The "isn't" steps run after "the player hears", so they can't pass on a
launch that never ran.

## 6. Steps

- [x] 1 — `launch.feature`, `LaunchSteps`, the fakes, "launcher" in the
  glossary; empty types so the scenarios fail on behaviour, not compilation.
- [x] 2 — Arguments in `Messages.Text` and the five messages.
- [x] 3 — `Launch.Run`; all green; `dotnet test` and
  `dotnet format --verify-no-changes` clean.

## 7. Open questions

## 8. Decisions

- **D1** — The launch sequence lives in the core, behind two interfaces
  ([adaptadores-finos](../../architecture/standards/adaptadores-finos.md)), so
  CI proves criteria 1, 2, 3 and 6.
- **D2** — `IEmulator` and not `IBizHawk`: the core knows no emulator
  ([core-puro](../../architecture/standards/core-puro.md)); the launcher
  supplies version and folder.
- **D3** — One message, `EmulatorNotStarted`, for every failure to prepare or
  start BizHawk. The usual cause is an open BizHawk locking the tool's files.
- **D4** — When speech fails, `Run` returns the message itself and not
  `SpeechUnavailable` as `Startup.Run` does: the player needs to know what to
  fix, and the launcher has no window that stays open.

## 9. Implementation

As planned. The 11 cases of `launch.feature` were red first ("nothing was
said", no ROM asked for, nothing started), then green. The glossary split was
still uncommitted in its worktree, so "launcher" first went to
`docs/glossary.md`. The split reached `main` before the merge and the rebase
conflicted there: "launcher" and "emulator" (C2) became
`docs/glossary/launcher.md` and `emulator.md`, with their rows in the index.

## 10. Review

Over `09621ea...bbe64f5`. Sources: `generic-standards` and `generic-spec`
(the code-review skill, two sub-agents), `standards-<component>` and `spec`
(the project's review). Outcomes are filled in once the user decides.

The core's findings; the launcher's and the tool's are in their own plans.
Not a finding: `launch.feature` still carries `@pending`, so the default
`dotnet test` skips its 11 cases; they were run with
`ACCESSIBLE_PLATINUM_RUN_PENDING=1` (29 passed) and the tag goes in the close
commit.

| # | Source | Kind | Where | Finding | Proposed action |
|---|---|---|---|---|---|
| C1 | spec | judgement | `tests/features/launch.feature:12` | Section 2 says every failure is said "interrupting", but only the "isn't in its folder" scenario asserts it; the wrong-version, cancel and can't-start ones would pass if `Launch.Run` stopped interrupting. | Fix: add the step "every message interrupted the previous one" to those scenarios. |
| C2 | standards-core | judgement | `docs/glossary.md`; `IEmulator.cs` | `lenguaje-del-dominio`: "emulator" names a type and is used in the messages' vocabulary, but the glossary has "launcher" only. | Fix: add "emulator" to the glossary (BizHawk is the one the project uses). |
| C3 | generic-standards | judgement | `Messages.cs:46`, `Launch.cs:23` | `Messages.Text(..., params object[])` doesn't tie the argument count to the `MessageId`; a mismatch is a runtime `FormatException`. `Launch.Start` is a loose name. | Justify: a wrong count is a programmer error, and every call is covered by a scenario; ST-03 reuses the same shape. |

Outcome (the user, 2026-12-06): "fix all". C1, C2 fixed (the step added to the three
scenarios; "emulator" in the glossary). C3: a unit test, `MessagesTests`,
formats every message in es, en and fr with two arguments, and the private
`Launch.Start` is now `StartOrExplain`.

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the cross-check is recorded in the [launcher plan](../launcher/st-06-launcher.md#11-retro).
- Gates: none; no code.
- Friction: none.

### Delivery

For the three plans.

- Corrections: none on direction; the user chose to fix every review finding,
  and two of them stayed untouched because fixing them changes the design (L2)
  or belongs to the product owner (ISSUE-01).
- Repeated questions: none.
- Escaped: to the reviews, 13 findings, none a bug in a scenario: one spec gap
  (the "interrupting" rule asserted in one scenario of four), one glossary
  term, and one failure that crashed silently (L1, an unreadable `EmuHawk.exe`),
  which the plan's checklist marked `fallos-esperados: ok` because it looked at
  `TryStart` and not at `FindVersion`. ISSUE-01 reached the user at the first
  run with the game, though the plan's §4 had named it as a risk to check.
- Gates: `dotnet format` and `dotnet test` in WSL were enough for the core; the
  launcher's build and format run by hand on Windows. A perl substitution
  swallowed a `$"` in the launcher while fixing L1 and was caught by reading the
  result, not by a gate.
- Friction: the user had to be present for six hearing checks and one more
  after the fixes. Building a stand-in `EmuHawk.exe` of another version and
  driving BizHawk's windows with UI Automation saved downloading anything.

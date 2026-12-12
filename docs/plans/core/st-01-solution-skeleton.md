# Plan — Solution, core library and its acceptance suite with the pending and e2e tags (ST-01)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-01 — Solution skeleton with the core, its acceptance suite and the pending tag](../../stories/st-01-solution-skeleton.md) · **Other plans:** none

## 1. Current state

No code yet: the repository holds only docs, `scripts/sanchin` and the
adapter. The adapter's code-related fields are placeholders
(`.claude/sanchin.yaml:5-8` says so): `components: [app]`,
`code_reference_globs: ['src/**/*']`, `gates: []`, no `acceptance`.
[stack.md](../../stack/index.md) still reads "Not decided yet".

Environment facts, checked on 2026-12-06:

- WSL has the .NET SDK 8.0.134 (`/usr/lib/dotnet/sdk`); Windows has the
  .NET SDK 10.0.201.
- A throwaway spike confirmed that a `net8.0` test project with
  `Reqnroll.NUnit` 3.3.4 and `NUnit` 4.6.1 compiles feature files outside
  its own folder (`<ReqnrollFeatureFiles Include="..\features\**\*.feature" />`),
  references a `netstandard2.0` library, and that a `[BeforeScenario]` hook
  calling `Assert.Ignore` reports `@pending` and `@e2e` scenarios as
  skipped while `dotnet test` passes.

## 2. Design

### Layout

```
AccessiblePlatinum.sln
global.json                      SDK 8.0.100, rollForward latestMajor (D5)
Directory.Build.props            Nullable, LangVersion latest, TreatWarningsAsErrors (D5)
Directory.Packages.props         central package versions (D5)
.editorconfig                    the style dotnet format enforces
src/AccessiblePlatinum.Core/     netstandard2.0; no BizHawk, no Tolk
tests/AccessiblePlatinum.Core.Acceptance/   net8.0; NUnit 4 + Reqnroll.NUnit 3
tests/features/                  Gherkin, by capability
```

Later stories add `src/AccessiblePlatinum.Tool/` (ST-02) and
`src/AccessiblePlatinum.Launcher/` (ST-06); the adapter's components name
those three folders (D6).

### Core

- `IMemory` — `bool TryReadByte(uint address, out byte value)`. Addresses
  are the DS ARM9 bus; the core knows no emulator names (D3). The BizHawk
  tool will implement it in ST-02.
- `MessageId` — enum of the project's own messages: `Ready`,
  `MemoryUnreadable`. Text and language are not the core's concern here;
  ST-02 adds the string table.
- `SpeechEvent` — immutable class carrying a `MessageId`. The core's only
  output type; ST-02 and ST-03 may extend it (interrupt, arguments).
- `MemoryCheck` — `SpeechEvent Run(IMemory memory)`: reads one byte at
  `MemoryCheck.HeaderAddress = 0x027FFE00` (where the DS keeps its copy of
  the ROM header); success → `Ready`, failure → `MemoryUnreadable` (D2, D3).

### Acceptance suite

- `tests/features/memory-check.feature` — two scenarios, not `@pending`:
  readable memory → `Ready`; unreadable memory → `MemoryUnreadable`. A
  `FakeMemory : IMemory` in the test project is the synthetic memory: a
  dictionary of address → byte, or "unreadable".
- `TagHooks` — one `[BeforeScenario]` hook: a scenario carrying `@pending`
  (on itself, its rule or its feature: `ScenarioInfo.CombinedTags`) is
  ignored with `Assert.Ignore("pending")`; one carrying `@e2e` is ignored
  unless the environment variable `ACCESSIBLE_PLATINUM_E2E` is `1` (D4).
- The decision logic of the hook lives in a small static method
  (`TagPolicy.SkipReason(tags, environment)`) so NUnit unit tests cover
  criteria 4 and 5 directly, without feature files that would themselves
  have to carry the tags.

## 3. Constitution checklist

The constitution has no rules yet ([architecture/index.md](../../architecture/index.md#rules-in-force)).

- decision 0001, point 7 (core is pure, knows neither BizHawk nor Tolk): ok
- decision 0001, point 8 (NUnit + Reqnroll, two levels, `@pending` via `Assert.Ignore`): ok
- decision 0001, point 9 (core and its tests build and run in WSL): ok

## 4. Risks

- **Runtime on Windows.** The test project targets `net8.0`; Windows has
  SDK 10 only. Building works there (roll-forward), running the tests may
  need the .NET 8 runtime or `RollForward=Major` on the test project. ST-01
  is checked in WSL only; this surfaces in ST-02.
- **`TreatWarningsAsErrors` with nullable on `netstandard2.0`.** Some
  nullable attributes are missing from that target; if one is needed, add
  it as an internal polyfill rather than lowering the setting.
- **`dotnet format` and generated code.** Reqnroll's generated code-behind
  lives in `obj/`; the gate must run on the solution, which excludes it.

## 5. Tests

- `tests/features/memory-check.feature` (acceptance, criterion 3):
  - readable memory at the header address → a `Ready` speech event;
  - unreadable memory → a `MemoryUnreadable` speech event.
- `TagPolicyTests` (NUnit unit tests in the acceptance project, criteria 4
  and 5): `@pending` → skip; `@e2e`
  without the variable → skip; `@e2e` with `ACCESSIBLE_PLATINUM_E2E=1` →
  run; no tag → run.
- A manual check for criterion 4 end to end: temporarily tag one scenario
  `@pending`, run `dotnet test`, see it reported as skipped; revert.
- Criterion 1: `AccessiblePlatinum.Core.csproj` targets `netstandard2.0` and
  has no package or project references.
- Criterion 6: `scripts/sanchin check` passes.

## 6. Steps

- [x] 1 — `global.json`, `Directory.Build.props`, `Directory.Packages.props`,
  `.editorconfig`, the solution and the empty core project; `dotnet build`
  green in WSL.
- [x] 2 — The acceptance project with Reqnroll, feature files linked from
  `tests/features/`; `memory-check.feature` red (no core types yet).
- [x] 3 — `IMemory`, `MessageId`, `SpeechEvent`, `MemoryCheck`; steps and
  `FakeMemory`; both scenarios green.
- [x] 4 — `TagPolicy` and its hook, with `TagPolicyTests` red then green;
  the manual `@pending` check.
- [x] 5 — `dotnet format --verify-no-changes` clean.
- [x] 6 — Adapter: `components: [core, tool, launcher]`,
  `code_reference_globs: ['src/**/*.cs', 'tests/**/*.cs']`,
  `acceptance: {run: 'dotnet test', costly: false}`, gates
  `{name: format, run: 'dotnet format --verify-no-changes', level: pre-commit}`
  and `{name: test, run: 'dotnet test', level: pre-push, timeout: 600}`;
  `scripts/sanchin trust`, then `scripts/sanchin check` green.
- [x] 7 — [stack.md](../../stack/index.md): what decision 0001 chose, the layout,
  the tags and the variable, and how to build and test in WSL.

## 7. Open questions

## 8. Decisions

- **D1** — Root name `AccessiblePlatinum` for the solution, projects and
  namespaces.
- **D2** — The smoke behaviour is the memory check ST-02 needs: the core
  reads one byte and emits `Ready` or `MemoryUnreadable`, as message ids
  without text. ST-02 then only wires BizHawk and Tolk to it.
- **D3** — `IMemory.TryReadByte(uint address, out byte value)` over the
  ARM9 bus; a failed read is an expected outcome (BizHawk issue #3329), not
  an exception. The check reads `0x027FFE00`, the RAM copy of the ROM
  header, the same area ST-03 reads.
- **D4** — `@pending` and `@e2e` are skipped by one Reqnroll hook with
  `Assert.Ignore`; `@e2e` runs only with `ACCESSIBLE_PLATINUM_E2E=1`, which
  ST-04 sets. Chosen over a `.runsettings` filter, which wasn't verified.
- **D5** — Strict build for every project: nullable, `LangVersion latest`,
  warnings as errors, central package versions; `global.json` pins SDK
  8.0.100 with `rollForward: latestMajor` so Windows' SDK 10 builds too.
- **D6** — Adapter components `core`, `tool`, `launcher`, one per project
  under `src/`; plans live in `docs/plans/<component>/`. Gates:
  `dotnet format --verify-no-changes` at pre-commit, `dotnet test` at
  pre-push; no edit-level gate, a .NET build per edit being too slow.

## 9. Implementation

- **Running `@pending` on purpose.** The process runs a story's scenarios
  red while they still carry `@pending`; D4's hook skipped them with no way
  back. `TagPolicy` also reads `ACCESSIBLE_PLATINUM_RUN_PENDING=1`, and the
  adapter's `scenarios.run_pending` names that command. A pending `@e2e`
  scenario stays skipped in an e2e run.
- **Order of steps 3 and 4 swapped.** With `TagPolicy` unimplemented the
  hook threw before any step, so the scenarios were red for the wrong
  reason; `TagPolicy` went green first, then the scenarios were red on
  `MemoryCheck`'s `NotImplementedException` and green after.
- **Criterion 4's manual check** became unnecessary: the two scenarios of
  this story carry `@pending` until the close commit, and the default run
  reported them skipped while 8 unit tests passed.
- **Gates need a `glob`** in this validator version: `format` on `*.cs`,
  `test` on `*`. `scripts/sanchin trust` was not run: approving gates is the
  user's decision (it only affects the Claude Code edit hook; `sanchin
  gates` and the git hooks run them regardless).
- **Reqnroll writes `*.feature.cs` next to linked feature files**, not in
  `obj/`; it is git-ignored.
- Package versions: `Microsoft.NET.Test.Sdk` 17.14.1, `NUnit` 4.6.1,
  `NUnit3TestAdapter` 5.2.0, `Reqnroll.NUnit` 3.3.4.
- `ImplicitUsings` is off in `Directory.Build.props`, so `netstandard2.0`
  and `net8.0` projects read the same.

## 10. Review

Generic review (standards and spec sub-agents), then the project's review:
no project standards exist yet, and the code follows decision 0001 points
7 and 8; the project's review added nothing beyond the generic one.

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| R1 | generic-spec | judgement | `TagHooks.cs:12` | The plan's test "`@pending` on the feature only → skip" isn't there; feature- and rule-level tags rely on Reqnroll's `CombinedTags`, untested. | Justify: `TagPolicy` is a pure function over the tag list; that `CombinedTags` includes feature and rule tags is Reqnroll's documented behaviour; dropped the case from §5. |
| R2 | generic-spec | judgement | `TagPolicyTests.cs:20-28` | The `@e2e` skip is tested on `TagPolicy` only; no `@e2e` scenario goes through the hook. | Justify: the hook is the same line for both tags and `@pending` is proven through it; ST-04 brings the first `@e2e` scenario. |
| R3 | generic-spec | judgement | `TagPolicyTests.cs:36-38` | "A pending `@e2e` scenario stays skipped in an e2e run" wasn't asked for. | Justify: `@pending` means not implemented, whatever the level; already in §9. |
| R4 | generic-spec | judgement | `.editorconfig:17-19` | File-scoped namespaces, sorted usings and brace style go beyond "the style dotnet format enforces". | Justify: they are what `dotnet format` enforces; the gate needs them written down. |
| R5 | generic-standards, generic-spec | judgement | `MemoryCheckSteps.cs:23-24` | Gherkin text compared to `MessageId.ToString()`: renaming an enum member silently changes the spec text. | Justify for now: ST-02 brings message text and the steps will assert it. |
| R6 | generic-standards | judgement | `FakeMemory.cs:2`, `MemoryCheckSteps.cs:1` | `using AccessiblePlatinum.Core;` is redundant inside `AccessiblePlatinum.Core.Acceptance`. | Fixed. |
| R7 | generic-standards | judgement | `TagPolicyTests.cs:13-38` | Repeated `n => With(Variable, "1", n)` lambdas; odd parameter order. | Fixed. |
| R8 | generic-standards | judgement | `MemoryCheck.cs` (deleted in ST-03) | `Run` says little about its result. | No change: `MemoryCheck.Run` reads whole at the call site. |
| R9 | generic-standards | judgement | `IMemory.cs:13` | Raw `uint` for an address (primitive obsession). | No change now; revisit with the address tables (ST-03). |
| R10 | generic-spec | judgement | plan §6 step 6 | `scripts/sanchin trust` not run: the edit hook skips the new gates. | The user's to run (approving commands is never the agent's); recorded in §9. |

## 11. Retro

### Planning

- Corrections: the user chose `AccessiblePlatinum` over the recommended
  `PlatinoAccesible` as root name.
- Repeated questions: none.
- Escaped: none found in the cross-check.
- Gates: none yet; this story creates them.
- Friction: none; a spike settled whether Reqnroll compiles feature files
  outside the test project before any question was asked.

### Delivery

- Corrections: none from the user; the review's two fixes (R6, R7) were
  cosmetic.
- Repeated questions: none.
- Escaped: the plan didn't foresee that `@pending` scenarios must run red
  before the tag drops, so D4 needed a run-pending switch; the plan also
  missed that the validator requires a `glob` on every gate, and that
  Reqnroll writes code-behind next to linked feature files.
- Gates: `format` and `test` ran green; `sanchin git-hook pre-push` blocks
  waiting on stdin when run by hand (git passes refs there): run it with
  `</dev/null` or use `sanchin gates --level`.
- Friction: `git commit -- <path>` re-adds a file removed with
  `git rm --cached` while it still exists on disk; the untracking needed
  its own commit.

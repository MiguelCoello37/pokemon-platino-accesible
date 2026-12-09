# Plan — The suite's steps check speech in one class and start the game through one builder (ST-32)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-32 — A scenario starts the game and checks speech in one way](../../stories/st-32-one-way-to-start-a-scenario.md)

Only `tests/AccessiblePlatinum.Core.Acceptance` changes; `src/` doesn't.
It goes after [ST-31](st-31-fake-memory-owner.md), which moves the screen
pointer out of `GameFrames` and `ListSteps.Button` to `Pad`: the lines
cited below are today's, before ST-31.

## 1. Current state

**Speech checks are spread over seven step classes.** Each injects
`FakeSpeech` and asserts on `Said`, `IsSpeaking` or `SilencedAfter`:

- `AnnouncementSteps.cs` — hears, doesn't hear, heard N messages,
  every message interrupted.
- `ActionsMenuSteps.cs` — nothing is being spoken, X is no longer
  being spoken, X is waiting to be heard, hears X once Y ends. Ending speech
  passes a frame through the actions menu's fake (`ActionsMenuSteps.cs`,
  `ActionsMenuGame.cs`), though the frame is the game's, not the menu's.
- `TextBoxSteps.cs` — still hearing, heard only the tool's
  own message, heard X N times, nothing interrupted, stops being spoken
  (before), interrupts, repetition interrupts, hears after, last thing,
  heard N pages.
- `BagSteps.cs` — still hearing the pocket, the pocket
  stops being spoken.
- `MovesMenuSteps.cs` — hasn't heard.
- `LaunchSteps.cs` — the launcher says nothing.
- `PlacesSteps.cs` — a place named X N steps up, a place whose name
  is or starts with X. These read the place sentence's format and the steps'
  own record of places gone through (`_wentThrough`).

"Doesn't hear" (`AnnouncementSteps.cs`) and "hasn't heard"
(`MovesMenuSteps.cs`) are the same check, except the first also fails
when nothing was said.

**Pressing a shortcut and reading the window is repeated.** Four step
classes call `_tool.Game!.Press(shortcut, held)` and then copy
`_tool.Game.WindowText` into `ToolSession.WindowText`
(`BattlePokemonSteps.cs`, `PlacesSteps.cs`,
`TextBoxSteps.cs`, `TouchSteps.cs`); `ListSteps.cs`
copies it after a list appears, and `AnnouncementSteps.cs` after the
start. The copy is a snapshot: a speech failure on a later frame changes
`GameSession.WindowText` (`GameSession.cs`) but not what the
scenario reads, while the real tool shows it after every frame and press
(`AccessiblePlatinumTool.cs`).

**The session is wired in nine places.** `AnnouncementSteps.cs`
starts it for the scenarios, with the touch key `"C"` as its own constant
(`AnnouncementSteps.cs`). Eight NUnit fixtures repeat the same lines by
hand — a `FakeMemory` with the header `"CPUS"`, a `FakeSpeech`, a
`FakeRom`, a `ToolSession`, `GameSession.Start(…, new FakeTouchScreen(),
"C", "es")`: `ActionsMenuTests.cs`, `BagTests.cs`,
`BattlePokemonTests.cs`, `BattlePressesTests.cs`,
`BattleQuestionTests.cs`, `CategoriesTests.cs`,
`HiddenPathsTests.cs`, `MovesMenuTests.cs`. A new argument of
`GameSession.Start` edits all nine. `BattlePokemonTests` and
`CategoriesTests` keep the `GameSession` itself and press through it.

**A frame before the start throws.** `GameFrames.Frame` calls
`_tool.Game!.AfterFrame()` (`GameFrames.cs`), so a fixture must start
the session before any fake passes a frame — which is why
`CategoriesTests.cs` assigns `tool.Game` after building the places.

## 2. Design

**`SpeechSteps`, one binding class for what the player hears.** Every step
whose assertion reads only `FakeSpeech` (what was said, whether it
interrupted, whether it was silenced, whether speech is still going) moves
there with its wording unchanged, from the seven classes above, the
launcher's and the Bag's included. Ending speech is
`FakeSpeech.EndSpeech()` followed by one `GameFrames.Frame()`: the frame in
which the game sees it ended, the same for every screen. "Doesn't hear"
and "hasn't heard" share one check (D3). The step classes left lose their
`FakeSpeech` when nothing else in them uses it.

The places' speech checks stay in `PlacesSteps`: they parse the place
sentence (`NameOf`, the steps' regex) and read `_wentThrough`, which only
the places' steps keep (D2).

**`ToolSession` is the builder of the session, for steps and fixtures.**
It takes the fakes the session runs on in its constructor — `FakeMemory`,
`FakeRom`, `FakeSpeech`, `FakeTouchScreen`, `DisplayLanguage` — which
Reqnroll injects per scenario as it injects them into the steps today,
and exposes them as properties. Its members:

- `Start()` — `GameSession.Start` with the touch key `"C"`, which moves
  here, and records `MessagesAtStart`.
- `Press(Shortcut shortcut, bool held)` — passes the press to the session.
- `WindowText` — read from the session when it exists, the empty string
  before: the window as the real tool shows it, not a snapshot (D1).
- `static ToolSession WithNewFakes()` — for NUnit fixtures: new fakes, the
  header `"CPUS"` revision 0, the language `"es"`, as all eight write today.

A new argument of the session edits `ToolSession`'s constructor, `Start`
and `WithNewFakes` — one file. Fixtures read the fakes they need from the
builder's properties (`tool.Memory`, `tool.Rom`, `tool.Speech`) instead of
building them.

**A frame before the start is only a frame.** `GameFrames.Frame` writes the
buttons and raises `Writing` as now, and calls `AfterFrame` only when the
session exists: the game runs before the tool starts, and the tool sees
nothing of it.

*Why the builder is `ToolSession` and not a new class:* it is already the
one object every step and fixture shares per scenario; a second one would
be shared the same way and hold the same session. *Why `WithNewFakes` is
static:* Reqnroll builds `ToolSession` by its constructor, and a second
constructor would leave it to choose between two.

## 3. Constitution checklist

- atdd: ok — no behaviour of the player's changes; criterion 5 is every scenario and NUnit test, run
  unchanged; criteria 1 to 4 are structure, checked by the review and by `grep` (section 5)
- core-puro: n/a — the core doesn't change
- adaptadores-finos: n/a — no adapter changes
- lenguaje-del-dominio: ok — `SpeechSteps`, `Start`, `Press`, `WithNewFakes` name what they stand for;
  no step's wording changes
- fallos-esperados-sin-excepciones: n/a — no failure the core expects is handled here
- god-module: ok — speech checks leave seven classes for one whose single reason is what the player
  hears; `ToolSession` holds only the session and its wiring
- solid: ok — a new screen's scenarios reuse `SpeechSteps` and `ToolSession.Press` without copying them
  (single responsibility); steps and fixtures get the session from `ToolSession`, not by wiring the core
  (dependency inversion, decision 0004 point 3); the window read live keeps the fake tool honest to the
  real one (substitution)
- magic-address: n/a — no address changes
- literal-speech-text: n/a — no speech text changes

## 4. Risks

- **A scenario that passes because of the snapshot.** With the window read
  live, a scenario whose speech failed on a frame after its last press
  would now read "speech unavailable". None is expected — the scenarios
  that fail speech press after it — but if one turns red, the scenario was
  checking a window the real tool never shows, and the fix is the scenario's
  expectation, raised with the user, not a snapshot back.
- **Ending speech without the menu's frame.** `ActionsMenuGame.Frame` is
  `_frames.Frame()` (`ActionsMenuGame.cs`), so `SpeechSteps` passing the
  frame itself is the same frame; checked by the actions menu's scenarios.
- **Ambiguous bindings.** Moving a step while another class still has the
  same text makes Reqnroll fail every scenario that uses it; each move
  deletes the old binding in the same step.
- **ST-31 in flight.** It edits the same fixtures (`Pad`, `Allocate`) and
  `GameFrames`; this story starts from `main` once ST-31 is merged.

## 5. Tests

- Every scenario in `tests/features`, unchanged, and every NUnit test of
  the suite, green after each step.
- A new NUnit fixture, `GameFramesTests`: a frame passed before the tool
  starts doesn't throw, and the session started afterwards hears the frame
  that follows (criterion 4).
- Criteria 1 to 3, by `grep` in the suite at the end: no `FakeSpeech` in a
  step class other than `SpeechSteps`, `PlacesSteps` and the steps that set
  speech up (`AnnouncementSteps`'s "can't speak"); no `.Game!.Press` or
  `WindowText =` outside `ToolSession`; no `GameSession.Start` outside
  `ToolSession`.

## 6. Steps

- [x] Step 1 — `GameFrames.Frame` calls `AfterFrame` only with a session,
  with its test in `GameFramesTests`.
- [x] Step 2 — `ToolSession` takes the fakes, with `Start`, `Press`, the
  live `WindowText` and the touch key; `AnnouncementSteps` starts through
  it, and the five step classes press through it.
- [x] Step 3 — `ToolSession.WithNewFakes`; the eight NUnit fixtures use it
  and their fakes come from its properties.
- [x] Step 4 — `SpeechSteps` with the steps of `AnnouncementSteps` and
  `MovesMenuSteps` (D3), then `ActionsMenuSteps`'s (ending speech by a
  frame of the game's).
- [x] Step 5 — the steps of `TextBoxSteps`, `BagSteps` and `LaunchSteps`.
- [x] Step 6 — the `grep`s of section 5 come out clean.

## 7. Open questions

## 8. Decisions

- **D1** — The scenario reads the tool's window live from the session, not
  a copy taken after each press; the real tool shows it after every frame
  and press (user, 2026-12-09: "Sí, el plan vale").
- **D2** — The places' speech checks stay in `PlacesSteps`: they need the
  place sentence's format and the places gone through, which are the
  places' steps' knowledge. Criterion 1's "which any screen's scenarios
  use" is read as the checks any screen can use; a check that only the
  places can use is the places' own.
- **D3** — "Doesn't hear" and "hasn't heard" stay two steps sharing one
  check; only "doesn't hear" also fails when nothing at all was said, as
  today — "hasn't heard" is also a `Given`, used before anything is said.
- **D4** — `ToolSession` is the builder, with a static `WithNewFakes` for
  the fixtures and one constructor for Reqnroll.
- **D5** — Before the tool starts, a frame still writes the buttons and lets
  the fakes write; only the tool's `AfterFrame` waits for the session.

## 9. Implementation

Steps 1 to 5 went in one pass, green at the end (1,091 tests), not after
each step: the builder, the fixtures and the speech steps share
`ToolSession`, and a half-moved suite doesn't compile. Deviations:

- **Two speech steps stay out of `SpeechSteps`.** "The launcher says
  nothing" also checks the launcher's window, which only `LaunchSteps`
  holds; it keeps its `FakeSpeech`. "The player is still hearing the page"
  also starts the page in `TextBoxSteps`; it reads `_tool.Speech`, so the
  class no longer injects `FakeSpeech`. `PlacesSteps` keeps its own, as D2.
- **`SpeechSteps` reads the fakes from `ToolSession`** (`tool.Speech`), not
  from its own `FakeSpeech` parameter; it is the same instance Reqnroll
  injects everywhere.
- **`AnnouncementSteps` shrank to the language, the start and the window**:
  it no longer takes the fakes, only `ToolSession`.
- **`ToolSession` exposes more than planned**: `Language` and `TouchScreen` as properties (steps read
  and set them), and `Game` and `MessagesAtStart` with `private set`: only `Start` sets them. The copies
  of the window text in `AnnouncementSteps` and `ListSteps` are gone, as D1 says.
- **`LaunchSteps` keeps its `FakeSpeech`**, an exception to section 5's grep besides `PlacesSteps` and
  the "can't speak" step.
- **Citations the change moved.** This plan, and the plans of ST-09, ST-17, ST-20 and ST-28, cited
  lines of `AnnouncementSteps.cs`, `ActionsMenuSteps.cs`, `MovesMenuSteps.cs` or `TextBoxSteps.cs` that
  no longer exist; they cite the file only, as ST-31 did. ST-28 was added to the adapter's `legacy`
  stories to allow it (user, 2026-12-09).
- `GameFramesTests` asserts the frame before the start through
  `Assert.That((Action)…, Throws.Nothing)`; the lambda overloads of NUnit are
  ambiguous for a `void` method group here.

## 10. Review

No hard findings. Both reviews ran as separate passes by sub-agents: `generic-*` over the diff, `standards-core` and `spec` by the `sanchin:reviewer` briefs. The user left the decisions to the developer (2026-12-09); none is about what the player hears.

| # | source | kind | where | finding | action / outcome |
|---|---|---|---|---|---|
| 1 | generic-standards | hard | `ActionsMenuSteps.cs`, `MovesMenuSteps.cs`, `BagSteps.cs` | `using System.Linq;` and `using NUnit.Framework;` left with no use. | fix: both removed |
| 2 | generic-standards | judgement | `TextBoxSteps.cs`, `WhenThePlayerPressesT` | A block body of one statement, unlike its neighbours. | fix: expression body |
| 3 | generic-standards | judgement | `SpeechSteps.cs` | Holds `_speech` and `_tool`, two paths to the same fake. | justify: `_speech` keeps the 25 checks short; both come from the one `ToolSession` |
| 4 | generic-spec | judgement | `ToolSession.WindowText` | The window is live, not a snapshot: a scenario could read later text. | justify: intended (D1); no scenario changed |
| 5 | generic-spec | judgement | `GameFrames.Frame` | A scenario that forgets "the tool starts" no longer fails at the frame. | justify: D5; `GameFramesTests` covers it, and its steps fail on the empty window or speech |
| 6 | spec | judgement | `LaunchSteps`, `PlacesSteps`, `TextBoxSteps` | Speech checks outside `SpeechSteps`; section 5's grep lists no exception for `LaunchSteps`. | justify: D2 for the places; the launcher's step also checks the launcher's window; "still hearing the page" starts the page first (the reviewer read it as only asserting). Section 9 records the launcher |
| 7 | spec | judgement | plan section 9 | `ToolSession`'s other members, and the removed window copies, not recorded. | fix: recorded in section 9 |
| 8 | standards-core | judgement | `GameFramesTests.cs`, `ToolSession.WithNewFakes` | A fixture on the suite's own plumbing; `WithNewFakes` used by the fixtures. | justify: D5 and the criterion 4 ask for it |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none; the only question put to the user was the
  approval of the plan, since no choice reaches the player.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: planning waited for ST-31's plan, since both edit the same
  fixtures and `GameFrames`; the lines cited here are before ST-31 and will
  have moved when this story starts.

### Delivery

- Corrections: the user left the review decisions to the developer, and added ST-28 to `stories.legacy` so its plan's moved citations could be cleared.
- Repeated questions: none.
- Escaped: none from the reviews; `dotnet test` was green on the first run, and the unused `using`s showed only to the review.
- Gates: `scripts/sanchin check` and `dotnet test`; the check failed on citations to lines of step classes that moved, in four closed plans.
- Friction: the suite has no gate for unused `using`s; the citation check is the second story in a row to need a `legacy` entry to edit a closed plan.

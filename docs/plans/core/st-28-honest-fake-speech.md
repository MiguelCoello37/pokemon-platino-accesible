# Plan — The suite's fake speech keeps `ISpeech`'s contract (ST-28)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-28 — The acceptance suite's speech behaves like the real one](../../stories/st-28-honest-fake-speech.md) ·
**Other plans:** none; the real adapters don't change

## 1. Current state

- `ISpeech` (`src/AccessiblePlatinum.Core/ISpeech.cs:6-13`): `IsSpeaking` is true while something is being said;
  `Speak` returns false when the text couldn't be spoken, so nothing is being said.
- `FakeSpeech.Speak` (`tests/AccessiblePlatinum.Core.Acceptance/FakeSpeech.cs:19-23`) adds the text to `Said`
  before looking at `CanSpeak`: a failed text counts as heard, and `the player hears` (`AnnouncementSteps.cs:46-50`)
  would pass with it.
- `FakeSpeech.IsSpeaking` (`FakeSpeech.cs:17`) has a public setter, and saying a text doesn't change it. Steps and
  tests set it by hand: `TextBoxSteps.cs:29` and `:44`, `ActionsMenuSteps.cs:82`, `ActionsMenuTests.cs:152` and
  `:157`. Only `Silence` clears it (`FakeSpeech.cs:28`).
- The only reader of `IsSpeaking` in the core is `ActionsMenuSpeech` (`src/AccessiblePlatinum.Core/ActionsMenuSpeech.cs:52`),
  which waits for speech to end before saying "Pelea". Its scenarios are the ones that lean on the setter.
- The scenarios with `the speech can't speak` (`announcements.feature:33`, `menus.feature:113`,
  `text-boxes.feature:227`, `launch.feature:75`) check only the window's text, not what was heard.

## 2. Design

All in `FakeSpeech`, plus the steps that set `IsSpeaking`:

- `Speak(text, interrupt)`: when `CanSpeak` is false, records nothing and returns false. Otherwise adds to `Said`,
  sets speaking and returns true. `IsSpeaking` gets a private setter.
- `Silence()`: as today, records the silence and stops speaking.
- New `EndSpeech()`: the speech that was being said ends by itself, as a real engine's does after the text; it
  doesn't count as a silence, since nothing was stopped (D1).
- Steps and tests stop setting `IsSpeaking`:
  - `the player is still hearing …` (`TextBoxSteps.cs:25-45`) asserts the fake is speaking instead of setting it:
    "still hearing" is a fact about what was said, which the scenario must have caused (D2).
  - `EndSpeech` in `ActionsMenuSteps.cs:80-84` and `ActionsMenuTests.cs:155-159` calls `FakeSpeech.EndSpeech()`.
  - `HearThePage` (`ActionsMenuTests.cs:149-153`) drops the setter; if the page isn't said by then, the test frames
    until it is, through the core.

Why not a second list of attempted texts: no scenario needs to know what the core tried to say; the window's text
already shows speech failed.

## 3. Constitution checklist

- atdd: ok — no behaviour of the player's changes; criterion 1 and 2 are checked by `FakeSpeechTests`, pure logic of
  the fake, and criterion 3 by the existing scenarios
- core-puro: n/a — the core doesn't change
- adaptadores-finos: n/a — no adapter changes
- lenguaje-del-dominio: ok — "speech" is in the glossary; `EndSpeech` names what the steps already call it
- fallos-esperados-sin-excepciones: ok — a failed text stays a `false`, as `ISpeech` says
- god-module: ok — the fake keeps one responsibility: standing in for the speech
- solid: ok — this is the substitution principle applied to the fake; no switch is added (decision 0004)
- magic-address: n/a
- literal-speech-text: n/a

## 4. Risks

- A scenario that says "still hearing" before the core has said anything now fails. That is criterion 3: the
  developer lists it in §9 with why it was passing, and fixes the scenario's Given, not the fake.
- `ActionsMenuSpeech` may have depended on `IsSpeaking` staying true after a `Silence`; the scenarios of
  `battle.feature` that wait for "Pelea" are the first to run after step 2.

## 5. Tests

- New `tests/AccessiblePlatinum.Core.Acceptance/FakeSpeechTests.cs` (NUnit, pure logic):
  a failed text isn't in `Said` and doesn't make it speak; a said text makes it speak until `EndSpeech` or
  `Silence`; `EndSpeech` adds no silence.
- Every existing scenario and test, unchanged in what it checks (criterion 3).

## 6. Steps

- [ ] 1 — `FakeSpeechTests`, red; then `FakeSpeech` as in §2 with `IsSpeaking`'s setter still public: green.
- [ ] 2 — The setter goes private; the steps and tests of §1 use `EndSpeech` or assert instead. `dotnet test`
  green; each scenario that changed is listed in §9 with why it passed before.
- [ ] 3 — `scripts/check` green.

They fit in half a day.

## 7. Open questions

None.

## 8. Decisions

- **D1** — Speech ending by itself and speech being stopped stay apart: `EndSpeech` doesn't add to `Silences`,
  so the steps that check a text wasn't stopped (`TextBoxSteps.cs:161`, `:168`) keep meaning the same.
- **D2** — A "still hearing" Given checks instead of making it true: a step that made it true would be the same
  shortcut the story removes.

## 9. Implementation

## 10. Review

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

### Delivery

- Corrections:
- Repeated questions:
- Escaped:
- Gates:
- Friction:

# Plan — The core announces the memory check in the player's language (ST-02)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-02 — The tool, opened in BizHawk, reads memory and says it is ready](../../stories/st-02-walking-skeleton.md) · **Other plans:** [tool](../tool/st-02-walking-skeleton.md)

This plan is the **provider** of the contract between the core and the tool
(section 2); the tool's plan links it.

## 1. Current state

The core has the memory check and nothing that says it aloud:

- `MemoryCheck.Run(IMemory)` reads one byte at `HeaderAddress` and returns
  `SpeechEvent(MessageId.Ready)` or `SpeechEvent(MessageId.MemoryUnreadable)`
  (`src/AccessiblePlatinum.Core/MemoryCheck.cs:9-13`).
- `MessageId` has those two members and no text
  (`src/AccessiblePlatinum.Core/MessageId.cs`); no module holds text or a
  language, and there is no `ISpeech`.
- The acceptance suite covers the check with two scenarios
  (`tests/features/memory-check.feature`) and has `FakeMemory`
  (`tests/AccessiblePlatinum.Core.Acceptance/FakeMemory.cs`).

## 2. Design

**The contract the tool consumes** (all in `AccessiblePlatinum.Core`):

```csharp
public interface ISpeech
{
    // False when the text couldn't be spoken. `interrupt` cuts what is being said.
    bool Speak(string text, bool interrupt);
}

public static class Messages
{
    // The project's own message text. `languageCode` is a two-letter code
    // ("es", "en", anything else); a language without translation gets English.
    public static string Text(MessageId message, string languageCode);
}

public static class Startup
{
    // Checks the memory, says the result through `speech`, interrupting, and
    // returns the text it said (or, when speech failed, the text of
    // MessageId.SpeechUnavailable) for the window to show.
    public static string Run(IMemory memory, ISpeech speech, string languageCode);
}
```

- `MessageId` gains `SpeechUnavailable`.
- `Messages` holds one dictionary per language, keyed by `MessageId`
  (D2). Texts (short, [vision principle 4](../../vision.md#design-principles)):

  | MessageId | es | en |
  |---|---|---|
  | `Ready` | Listo | Ready |
  | `MemoryUnreadable` | No puedo leer la memoria del juego | Can't read the game's memory |
  | `SpeechUnavailable` | No puedo hablar: falta la voz | Can't speak: no speech available |
- `Startup.Run` is one reason to change: what the tool says at start. It
  calls `MemoryCheck.Run`, looks the text up in `Messages`, and calls
  `ISpeech.Speak(text, interrupt: true)`.
- The language is **a parameter**: the core reads no environment
  ([core-puro](../../architecture/standards/core-puro.md)); the tool passes
  Windows' display language.
- Why `Speak` returns a bool: a speech engine that can't speak is an expected
  failure ([fallos-esperados-sin-excepciones](../../architecture/standards/fallos-esperados-sin-excepciones.md)),
  not an exception; ST-03's "unsupported version" and every later message go
  through the same interface.

Acceptance side: `FakeSpeech : ISpeech` in the test project records every
`(text, interrupt)` and can be told to fail.

## 3. Constitution checklist

- atdd: ok — scenarios for criteria 3, 5 and 6 are written first (§5); no unit test
- core-puro: ok — `ISpeech` is an interface, the language is a parameter, no I/O
- adaptadores-finos: n/a — no adapter in this plan
- lenguaje-del-dominio: ok — steps say "the player hears", "the game's memory"
- fallos-esperados-sin-excepciones: ok — unreadable memory and failed speech are results that end in a message
- god-module: ok — `Messages` (text), `Startup` (what is said at start), `MemoryCheck` (the check): one reason each
- magic-address: ok — adds no address; `HeaderAddress` stays named and documented
- literal-speech-text: ok — all player text lives in `Messages`

## 4. Risks

- **Texts in Spanish and English are the project's first translations.** The
  strings above were written by the tech-lead; the user reads them when the
  tool is run (§5, manual).
- **`bool Speak` makes later messages carry a flag nobody reads** if
  `Startup` is the only caller. Accepted: it is the failure path of criterion
  6's `SpeechUnavailable` and costs one line.

## 5. Tests

Written first, tagged `@pending`, in `tests/features/announcements.feature`
(steps in a new `AnnouncementSteps`, `FakeSpeech` beside `FakeMemory`):

- **AC 3 + 6** — memory readable, Windows language `es` → the player hears
  "Listo"; language `en` → "Ready"; language `fr` → "Ready" (English
  fallback). Memory unreadable, `es` → "No puedo leer la memoria del juego",
  and "Listo" is not said.
- **AC 5** — the tool starts twice: both utterances were said with
  interruption.
- **AC 6** — every `MessageId` has a text in Spanish and in English
  (scenario outline over the ids).
- **Speech fails** → the text returned is the `SpeechUnavailable` text.

The negative scenarios ("Listo is not said") first establish that the check
ran (the step asserts an utterance was recorded) so they can't pass empty.

## 6. Steps

- [x] 1 — `announcements.feature` and its steps, `FakeSpeech`; run with
  `ACCESSIBLE_PLATINUM_RUN_PENDING=1`: red because `ISpeech`, `Messages` and
  `Startup` don't exist yet (the project doesn't compile — add empty types so
  they fail on behaviour, not compilation).
- [x] 2 — `ISpeech`, `MessageId.SpeechUnavailable`, `Messages` with both
  languages; the "every message has a text" and language scenarios green.
- [x] 3 — `Startup.Run`; the remaining scenarios green; default run
  (`dotnet test`) and `dotnet format --verify-no-changes` clean.

## 7. Open questions

## 8. Decisions

- **D1** — `ISpeech.Speak(string text, bool interrupt)` returns `bool`, in
  the core. A bool parameter is Tolk's own shape; an enum for queueing modes
  has no second user yet.
- **D2** — The message table is a C# dictionary per language in the core,
  English as fallback (the user chose it over `.resx` files, which add
  `ResourceManager` and satellite assemblies to copy next to the tool, and
  over JSON, which makes the core read files).
- **D3** — `Startup.Run` lives in the core and does the check and the
  speaking, so the tool calls one function and decides nothing
  ([adaptadores-finos](../../architecture/standards/adaptadores-finos.md)).
- **D4** — A speech failure still ends in a text: `SpeechUnavailable`,
  returned for the window to show, because a blind player with no speech has
  only the window's text for a screen reader to find.

## 9. Implementation

Done in WSL, 19/19 scenarios green with `@pending` still on, format clean.
Deviations:

- The new feature reuses the steps "the game's memory holds the ROM header" and
  "can't be read", already bound in `MemoryCheckSteps`. Reqnroll refused the
  duplicate binding, so `FakeMemory` is now shared by constructor injection in
  `MemoryCheckSteps` and `AnnouncementSteps`.
- Step 1's empty types returned `string.Empty`; the red run failed on behaviour
  ("nothing was said", empty texts), not on compilation.

## 10. Review

## 11. Retro

### Planning

- Corrections: none; the user took the recommended message-table format.
- Repeated questions: none.
- Escaped: the cross-check found no mismatch with the tool plan's use of the
  contract; `SpeechUnavailable` and a failing `Speak` are plan additions beyond
  the story's text (D4), recorded as such.
- Gates: none; no code.
- Friction: none.

### Delivery

- Corrections:
- Repeated questions:
- Escaped:
- Gates:
- Friction:

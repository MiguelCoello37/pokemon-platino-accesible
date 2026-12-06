# Plan — The tool's Tolk classes can wait until speech ends (ST-06)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-06 — The launcher opens the player's ROM in BizHawk with the tool loaded](../../stories/st-06-launcher.md) · **Other plans:** [core](../core/st-06-launcher.md), [launcher](../launcher/st-06-launcher.md)

## 1. Current state

- `TolkSpeech.Speak` returns as soon as Tolk accepts the text
  (`src/AccessiblePlatinum.Tool/TolkSpeech.cs:14`). The tool lives on, so that
  is enough for it. The launcher exits after speaking, and SAPI goes silent
  when its process ends.
- `NativeTolk` finds Tolk's DLLs next to its own assembly
  (`src/AccessiblePlatinum.Tool/NativeTolk.cs:25-32`), so it works unchanged
  inside the launcher's executable. Neither class references BizHawk.

## 2. Design

**What the launcher consumes:**

```csharp
// TolkSpeech. Returns when the text has been said, or after `limit`.
public void WaitUntilSaid(TimeSpan limit);
```

- `NativeTolk` declares `Tolk_IsSpeaking` (`bool`, one byte).
- `WaitUntilSaid` waits up to one second for `Tolk_IsSpeaking` to become true
  (SAPI starts asynchronously), then until it is false or `limit` passes. With
  NVDA, which doesn't report it, it returns after that second; NVDA keeps
  speaking in its own process.
- Both files stay where they are; the launcher compiles them as linked sources
  (launcher plan, D3). The tool itself doesn't call the new method.

## 3. Constitution checklist

- atdd: exception → D1
- core-puro: n/a — the core isn't touched by this plan
- adaptadores-finos: ok — waits for the engine; decides no message
- lenguaje-del-dominio: ok — no new term
- fallos-esperados-sin-excepciones: ok — with Tolk not loaded it returns at once; `limit` bounds the wait
- god-module: ok — `TolkSpeech` still changes only for how Tolk speaks
- magic-address: n/a — reads no memory
- literal-speech-text: n/a — says nothing new

## 4. Risks

- A long message cut by SAPI, or a launcher that lingers: both are heard in the
  launcher plan's manual check.

## 5. Tests

By ear, in the [launcher plan](../launcher/st-06-launcher.md#5-tests), check 2.

## 6. Steps

- [x] 1 — `Tolk_IsSpeaking` and `WaitUntilSaid`; the tool builds on Windows and
  still says "Listo".

## 7. Open questions

## 8. Decisions

- **D1** — No scenario: the wait exists only with SAPI and Windows. It is
  checked by ear until ST-04, as in ST-02 (tool plan, D7).

## 9. Implementation

As planned. With NVDA closed, SAPI said the longest message whole and the
launcher exited after 7.7 s; with NVDA it exits after about one second and NVDA
goes on. The tool still says "Listo".

## 10. Review

Over `09621ea...bbe64f5`. Sources: `generic-standards` and `generic-spec`
(the code-review skill, two sub-agents), `standards-<component>` and `spec`
(the project's review). Outcomes are filled in once the user decides.

The tool's only change is `WaitUntilSaid`; the review found it correct on
.NET Framework 4.8 (a `Stopwatch` loop, no overflow; Tolk called only when
loaded and from one thread).

| # | Source | Kind | Where | Finding | Proposed action |
|---|---|---|---|---|---|
| T1 | generic-standards | judgement | `TolkSpeech.cs:27` | `adaptadores-finos`: the wait's timing (one second for SAPI to start, then until it stops) lives in the adapter. A SAPI that finishes inside the first 20 ms poll makes the start wait run out its second. | Justify: it is how the engine behaves, not what is said or when; the cost is a second of delay, heard in check 2. |

Outcome (the user, 2026-12-06): "fix all". T1 stays justified: it is how the engine
behaves, and the cost is a second of delay.

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: none; no code.
- Friction: none.

### Delivery

See the [core plan](../core/st-06-launcher.md#delivery).

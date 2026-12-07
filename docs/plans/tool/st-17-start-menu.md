# Plan — The tool can stop the speech (ST-17)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-17 — Hear the start menu](../../stories/st-17-start-menu.md) · **Other plans:** [core](../core/st-17-start-menu.md), which holds the contract

## 1. Current state

- `TolkSpeech` only speaks (`src/AccessiblePlatinum.Tool/TolkSpeech.cs:22`), and so does
  `RecordedSpeech`, which wraps it (`src/AccessiblePlatinum.Tool/RecordedSpeech.cs:26`).
- `third_party/tolk/Tolk.dll` exports `Tolk_Silence`, which `NativeTolk` doesn't declare.
- The launcher compiles `TolkSpeech.cs` and `NativeTolk.cs` too: it gets the method and
  never calls it.

## 2. Design

- `NativeTolk.Tolk_Silence`: cdecl, returns a one-byte `bool`, as the others.
- `TolkSpeech.Silence()` calls it when Tolk is loaded.
- `RecordedSpeech.Silence()` passes it on and records nothing: the record is of texts said.

## 3. Constitution checklist

- atdd: ok — when to stop is in the core's scenarios; that it stops is checked by ear (criterion 7)
- core-puro: n/a — in the core's plan
- adaptadores-finos: ok — translation only
- lenguaje-del-dominio: ok — no new term
- fallos-esperados-sin-excepciones: exception → D5 — the core plan's: `Tolk_Silence`'s result is dropped
- god-module: ok — each class keeps its reason to change
- magic-address: n/a — no game memory here
- literal-speech-text: n/a — says nothing of its own

## 4. Risks

- **With NVDA the key that closes the menu already cuts the speech**, so `Silence()` is
  only noticed with SAPI or a gamepad: checks 5 and 7 are the ones that prove it.

## 5. Tests

By ear, with the user, from the launcher, with NVDA, and the save state in slot 3 (F3).
BizHawk's default key for the game's X is S; A is X, and B is Z:

1. S: the selected option, alone, with no position, as a word and not spelled.
2. Down until it has gone round, and up the same: each option at once. The player's
   name is heard as "…, ficha de entrenador".
3. T: the option again, interrupting.
4. The trainer card with A, then B: the option is heard again on the way back. The same
   with the Bag.
5. Closing with S, with B and with "Salir": nothing is said. T then says nothing.
6. "Guardar": the game's question is heard, uncut. B: the menu is heard again.
7. Once with NVDA closed (SAPI): 1 and 2, and closing with B in the middle of
   "…, ficha de entrenador" cuts it.

The end-to-end suite gets no scenario: it presses no keys. It must stay green.

## 6. Steps

- [x] 1 — `Tolk_Silence` and the two `Silence()`, with the core's step 1. The tool builds.
- [x] 2 — `stack.md`: a "Hear the start menu" section with the checks of §5.
- [x] 3 — On Windows: `dotnet format` of the tool and the launcher, the end-to-end suite
  green, the launcher built, and the checks with the user.

## 7. Open questions

## 8. Decisions

None of its own: core plan, D5.

## 9. Implementation

- As §2. The tool and the launcher build on Windows and pass `dotnet format --verify-no-changes`.

## 10. Review

With the core's, over `8a60feb...6ac0358`; the rest is in the [core plan](../core/st-17-start-menu.md#10-review).

| # | Source | Kind | Where | Finding | Action and outcome |
|---|---|---|---|---|---|
| 1 | standards-tool, standards-core | judgement | `TolkSpeech.cs:24` | `Tolk_Silence`'s result is dropped: a stop that fails is said nowhere. The checklist marks it ok, citing D5, where an exception would name it. | justify: core plan D5 (the user's choice); the checklist line is an exception naming it — done |

## 11. Retro

### Planning

See the [core plan](../core/st-17-start-menu.md#planning).

### Delivery

See the core plan.

# Plan — The tool tells the core whether something is being spoken (ST-21)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-21 — Hear Fight, Bag, Pokémon and Run in a battle](../../stories/st-21-battle-actions.md) · **Other plans:** [core](../core/st-21-battle-actions.md), which holds the contract

## 1. Current state

- `TolkSpeech` speaks through Tolk. `Tolk_IsSpeaking` works with SAPI and is always false with NVDA
  (`src/AccessiblePlatinum.Tool/NativeTolk.cs:60`).
- `third_party/tolk/nvdaControllerClient64.dll` is the client that comes with Tolk, without `nvdaController_isSpeaking`.
- NVDA has that function since 2026.3. The user has 2026.3.2. Tolk was run with the new client under the old name: it
  finds NVDA and speaks. What NVDA answers and when was measured on 2026-12-08:
  [nvda-speaking.md](../../implementation/nvda-speaking.md).
- The launcher compiles `TolkSpeech.cs` and `NativeTolk.cs` too
  (`src/AccessiblePlatinum.Launcher/AccessiblePlatinum.Launcher.csproj:32`).

## 2. Design

- `third_party/tolk/nvdaControllerClient64.dll` — replaced by `x64/nvdaControllerClient.dll` of NVDA 2026.3.2's
  controller client, unchanged, with the name Tolk looks for (D1). Its README gets the source, the license and the
  hash, and `scripts/build-tolk.cmd` stops copying the old one.
- `NativeNvda` (new) — our declaration of `nvdaController_isSpeaking` (stdcall; returns 0 when it worked). False when
  NVDA isn't running, is older than 2026.3, or the client couldn't be loaded.
- `TolkSpeech.IsSpeaking` — true when Tolk says so, when NVDA says so, or during the 100 ms after a text was accepted:
  NVDA takes 30 to 50 ms to say it is speaking (D2). `Silence()` ends those 100 ms.
- `RecordedSpeech.IsSpeaking` — the inner one's.
- The launcher's project compiles `NativeNvda.cs` too. `WaitUntilSaid` doesn't change: NVDA goes on by itself when the
  launcher ends.

## 3. Constitution checklist

- atdd: ok — what is heard is in the core's scenarios; what the engines answer is checked by ear
- core-puro: n/a — in the core's plan
- adaptadores-finos: ok — it only answers whether something is being spoken; the core decides what to do
- lenguaje-del-dominio: ok — no new term
- fallos-esperados-sin-excepciones: ok — an engine that can't tell is a false
- god-module: ok — NVDA's function is in its own class
- magic-address: n/a — reads no memory
- literal-speech-text: n/a — says nothing of its own

## 4. Risks

- **NVDA says it has finished about 0.3 s before the sound ends**, with the user's voice (IBMTTS). The option is then
  queued behind the end of the text, so nothing is cut; T in that moment loses it. Another voice may differ.
- **The question to NVDA is a call to another process**, 0.2 ms each. It is made only while an option waits.

## 5. Tests

By ear, with the user, from the launcher, with NVDA. BizHawk's default keys for the game: the arrows, X for A, and Z
for B:

1. The save state in slot 6 (F6), a wild Bidoof: "Luchar". The arrows, all around: "Bolsa", "Huir" and "Pokémon", each
   at once. At an edge, silence.
2. X on Luchar, and back with Z: "Luchar" again. The same after the Bag and the Pokémon screen, each with its option.
3. A whole turn: the option is heard after the turn's last text, without cutting it.
4. X before the option is heard: the text stops and the option is never heard.
5. T while the turn's last text is heard and the menu is already open: if a page is on screen, the page and then the
   option; if not, nothing changes. T once the option was heard never says it.
6. Fight opened by touching the screen with the mouse, and back by touching its button: silence until an arrow is
   pressed, and then the option.
7. The save state in slot 5 (F5), back with Z: "Luchar", and the arrows say nothing.
8. Once with NVDA closed (SAPI): 1 and 3.

The end-to-end suite gets no scenario: it presses no keys. It must stay green.

## 6. Steps

- [x] 1 — The new client in `third_party/tolk`, its README and `build-tolk.cmd`. The tool still speaks through NVDA.
- [x] 2 — `NativeNvda`, `TolkSpeech.IsSpeaking` and `RecordedSpeech.IsSpeaking`; the tool and the launcher build.
- [x] 3 — `stack.md`: a "Hear the actions in a battle" section with the checks of §5.
- [x] 4 — On Windows: `dotnet format` of the tool and the launcher, the end-to-end suite green, the launcher built, and
  the checks with the user.

## 7. Open questions

None.

## 8. Decisions

- **D1** — NVDA's own client replaces the one that came with Tolk (the user agreed to download and try it, 2026-12-08).
  It is the same library, newer, LGPL 2.1 too, and Tolk stays as it is: decision
  [0001](../../architecture/decisions/0001-stack.md) holds. Zip: `nvda_2026.3.2_controllerClient.zip`, from
  `https://download.nvaccess.org/releases/2026.3.2/`, SHA-256
  `6ce5e351429a0c992ccfaf3526fee32f2ef13dfa53c5a7189fda11c1f82c957b`; the DLL's,
  `41160c1a1b2cf753d9fa51075eef9da0ca48415d59b1d0015affe5fcea42285c`.
- **D2** — Without the 100 ms, the frame after T would find NVDA silent, the option would go to the queue, and a
  second T would lose it.

## 9. Implementation

As designed. `boolean` in NVDA's header is one byte, so the answer is marshalled as `I1`. The license that comes with
the client is the one already in `third_party/tolk`. The checks of §5 were heard by the user on 2026-12-08, all of them.

## 10. Review

None of its own: the reviews' findings go in the [core plan](../core/st-21-battle-actions.md#10-review).

## 11. Retro

### Planning

See the [core plan](../core/st-21-battle-actions.md#planning).

### Delivery

See the [core plan](../core/st-21-battle-actions.md#delivery).

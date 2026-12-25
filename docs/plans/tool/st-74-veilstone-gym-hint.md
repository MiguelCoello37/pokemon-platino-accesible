# Plan — The tool passes V to the core (ST-74)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-74 — Ask for a hint in the Veilstone Gym](../../stories/st-74-veilstone-gym-hint.md) · **Other plans:**
[core](../core/st-74-veilstone-gym-hint.md), which holds the contract

## 1. Current state

`ShortcutKeys` binds the project's keys (`src/AccessiblePlatinum.Tool/ShortcutKeys.cs:31`); V is free among them. A
bound key goes no further in the window's messages (`:67`).

## 2. Design

One more binding: V is `Shortcut.Hint`. The class's summary names it. Nothing else changes.

## 3. Constitution checklist

- atdd: ok — what V does is in the core's scenarios; the key is checked by ear (criterion 7)
- core-puro: n/a — in the core's plan
- solid: ok — one more entry in the table of bindings
- adaptadores-finos: ok — a key becomes a call
- lenguaje-del-dominio: ok — "hint" is in the glossary
- fallos-esperados-sin-excepciones: n/a — nothing new can fail here
- god-module: ok — `ShortcutKeys` keeps its one reason to change
- magic-address: n/a — no game memory here
- literal-speech-text: n/a — says nothing of its own

## 4. Risks

- None known: in the player's `config.ini` V is bound to no hotkey of BizHawk nor to its DS controller.

## 5. Tests

By ear, with the core's checks: V in the gym and out of it, with no letter heard.

## 6. Steps

- [x] 1 — The binding, after the core's step 4. The tool builds.

## 7. Open questions

## 8. Decisions

None.

## 9. Implementation

As designed.

## 10. Review

No findings of its own; the story's are in the [core's plan](../core/st-74-veilstone-gym-hint.md).

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`, `scripts/dated-rules`.
- Friction: none.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/check`.
- Friction: none.

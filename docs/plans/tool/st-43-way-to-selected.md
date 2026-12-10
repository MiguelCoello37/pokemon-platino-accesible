# Plan — The G key asks for the way (ST-43)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-43 — Hear with G the way to what J and L have selected](../../stories/st-43-way-to-selected.md) · **Other plans:** [core](../core/st-43-way-to-selected.md), which provides `Shortcut.Way`

## 1. Current state

The tool binds each key to a `Shortcut` in one table (`src/AccessiblePlatinum.Tool/ShortcutKeys.cs:33`),
takes the key only in the game's window and passes Windows' repeats on as held (`:64`). No key asks for a
way. G is bound to nothing in the user's BizHawk, as a hotkey or as a button of the DS (its `config.ini`,
2026-12-10).

## 2. Design

One line in the table, `[Keys.G] = Shortcut.Way`, and G in the class's summary. Nothing else: holding,
focus and menus already work as for J, K and L.

## 3. Constitution checklist

- atdd: ok
- core-puro: n/a
- adaptadores-finos: ok
- lenguaje-del-dominio: ok
- fallos-esperados-sin-excepciones: n/a
- solid: ok
- god-module: ok
- magic-address: n/a
- literal-speech-text: n/a

## 4. Risks

A player who has bound G to something in their own BizHawk would get both.

## 5. Tests

The behaviour is the core's, in `tests/features/ways.feature`. The key is checked by the end-to-end suite
still passing and by ear (criterion 10).

## 6. Steps

- [x] Bind G.
- [x] End-to-end suite green on Windows.
- [x] Criterion 10 by ear, by the user (2026-12-10: all went well).

## 7. Open questions

## 8. Decisions

- **D1** — G, the user's choice on 2026-12-10. P is BizHawk's "Quick Load" (ST-10), H says the Pokémon in
  battle (ST-23, ST-24) and I is "Quick Save".

## 9. Implementation

As designed.

## 10. Review

## 11. Retro

### Planning

- Corrections: see the core plan.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

### Delivery

See the core plan.

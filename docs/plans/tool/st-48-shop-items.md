# Plan — The tool passes N to the core (ST-48)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-48 — Hear a shop's menu and the items on sale](../../stories/st-48-shop-items.md) · **Other plans:**
[core](../core/st-48-shop-items.md), which holds the contract

## 1. Current state

`ShortcutKeys` binds the project's keys (`src/AccessiblePlatinum.Tool/ShortcutKeys.cs:31`); N is free among them. A bound
key goes no further in the window's messages (`:65`).

## 2. Design

One more binding: N is `Shortcut.Money`. The class's summary names it. Nothing else changes.

## 3. Constitution checklist

- atdd: ok — what N does is in the core's scenarios; the key is checked by ear (criterion 11)
- core-puro: n/a — in the core's plan
- solid: ok — one more entry in the table of bindings
- adaptadores-finos: ok — a key becomes a call
- lenguaje-del-dominio: ok — no new term
- fallos-esperados-sin-excepciones: n/a — nothing new can fail here
- god-module: ok — `ShortcutKeys` keeps its one reason to change
- magic-address: n/a — no game memory here
- literal-speech-text: n/a — says nothing of its own

## 4. Risks

- None known: N is bound by default to nothing in BizHawk's hotkeys or its DS controller (`config.ini`).

## 5. Tests

By ear, with the core's checks: N in the list, in the clerk's menu and walking, with no letter heard.

## 6. Steps

- [x] 1 — The binding. The tool builds.

## 7. Open questions

None.

## 8. Decisions

None.

## 9. Implementation

- As designed. The checklist lacked its `solid` line, added here (`scripts/dated-rules`).

## 10. Review

No finding on the tool; the story's are in the [core's plan](../core/st-48-shop-items.md).

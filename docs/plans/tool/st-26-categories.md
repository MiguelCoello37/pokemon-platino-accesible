# Plan — The tool passes Shift+J, Shift+K and Shift+L to the core (ST-26)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-26 — Choose what J and L go through, by category](../../stories/st-26-categories.md) · **Other plans:** [core](../core/st-26-categories.md), which holds the contract

## 1. Current state

`ShortcutKeys` binds a key with its modifiers (`src/AccessiblePlatinum.Tool/ShortcutKeys.cs:30`), and Shift+H is already one
(`:38`). With Ctrl or Alt, in another window or with BizHawk's menu open, the key passes untouched (`:50`).

## 2. Design

Three more bindings: Shift+J is `PreviousCategory`, Shift+K is `CurrentCategory`, Shift+L is `NextCategory`. The class's
summary names them. Nothing else changes.

## 3. Constitution checklist

- atdd: ok — what the keys do is in the core's scenarios; the keys are checked by ear (criterion 11)
- core-puro: n/a — in the core's plan
- adaptadores-finos: ok — a key becomes a call
- lenguaje-del-dominio: ok — no new term
- fallos-esperados-sin-excepciones: n/a — nothing new can fail here
- god-module: ok — `ShortcutKeys` keeps its one reason to change
- magic-address: n/a — no game memory here
- literal-speech-text: n/a — says nothing of its own

## 4. Risks

- **A player who binds Shift+J, K or L** to a BizHawk hotkey loses that hotkey in the game's window. Not by default.

## 5. Tests

By ear, with the user, from the launcher, with NVDA, and the save state in slot 3:

1. Shift+L: "Conexiones, 1", with no letter heard. L: "Ruta 201". Shift+L held: one category.
2. Shift+J and Shift+L all around, and Shift+K: the same category again.
3. In "Lugares", go into a house: Shift+K still says "Lugares", and L finds the exit.
4. The start menu open: Shift+K says the category, T the option. In the Bag: "Ahora no".
5. With Ctrl or Alt added, and in another program: nothing.

The end-to-end suite gets no scenario: it presses no keys. It must stay green.

## 6. Steps

- [ ] 1 — The bindings. The tool builds.
- [x] 2 — `stack.md`, "Hear the places": the checks of §5, and Shift out of its check 4. The glossary's "shortcut" names the
  three keys.
- [ ] 3 — On Windows: `dotnet format` of the tool and the launcher, the end-to-end suite green, the launcher built, and the
  checks with the user.

## 7. Open questions

None.

## 8. Decisions

None of its own.

## 9. Implementation

- As planned: three bindings in `ShortcutKeys` and its summary. The checks of §5 are 10 to 14 of "Hear the places" in
  `stack.md`.

## 10. Review

No finding of the tool's own; the contract was checked against the core plan with no mismatch. The list is in the
[core plan](../core/st-26-categories.md#10-review).

## 11. Retro

### Planning

See the [core plan](../core/st-26-categories.md#planning).

### Delivery

See the core plan.

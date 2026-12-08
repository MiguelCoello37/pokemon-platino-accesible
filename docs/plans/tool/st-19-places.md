# Plan — The tool passes J, K and L to the core (ST-19)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-19 — Go through the places of the map with J and L](../../stories/st-19-places.md) · **Other plans:** [core](../core/st-19-places.md), which holds the contract

## 1. Current state

`ShortcutKeys` binds T and C (`src/AccessiblePlatinum.Tool/ShortcutKeys.cs:29`), with the rules for the
window, the menu, the modifiers and the key repeats that criterion 15 asks for.

## 2. Design

Three more bindings: J is `PreviousPlace`, K is `SelectedPlace`, L is `NextPlace`. The class's summary
names them. Nothing else changes.

## 3. Constitution checklist

- atdd: ok — what the keys do is in the core's scenarios; the keys are checked by ear (criterion 15)
- core-puro: n/a — in the core's plan
- adaptadores-finos: ok — a key becomes a call
- lenguaje-del-dominio: ok — no new term
- fallos-esperados-sin-excepciones: n/a — nothing new can fail here
- god-module: ok — `ShortcutKeys` keeps its one reason to change
- magic-address: n/a — no game memory here
- literal-speech-text: n/a — says nothing of its own

## 4. Risks

- **A player who binds J, K or L** to a DS button or a BizHawk hotkey gets both. Not by default.

## 5. Tests

By ear, with the user, from the launcher, with NVDA, and the save state of criterion 15:

1. J, K and L: a place and its steps, with no letter heard. Held, once.
2. Walk with K until the exit is "aquí", leave, and find the rival's door the same way.
3. The start menu open: L says a place, T the option. In the Bag: "Ahora no".
4. With Shift, Ctrl and Alt, and in another program: nothing.
5. The names of criterion 13, as far as the player's game has got.
6. Once with NVDA closed (SAPI): 1.

The end-to-end suite gets no scenario: it presses no keys. It must stay green.

## 6. Steps

- [x] 1 — The bindings, with the core's step 1. The tool builds.
- [x] 2 — `stack.md`: a "Hear the places" section with the checks of §5. The glossary's "shortcut" names the three keys.
- [x] 3 — On Windows: `dotnet format` of the tool and the launcher, the end-to-end suite green, the
  launcher built, and the checks with the user.

## 7. Open questions

None.

## 8. Decisions

None of its own.

## 9. Implementation

As planned. Built and formatted on Windows; the build installed the tool into `BIZHAWK_HOME`.

## 10. Review

No finding on the tool; the story's findings are in the [core plan](../core/st-19-places.md#10-review). Only §6's steps, unticked (spec): fix.

## 11. Retro

### Planning

See the [core plan](../core/st-19-places.md#planning).

### Delivery

See the core plan.

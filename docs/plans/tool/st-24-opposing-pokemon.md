# Plan — The tool passes H to the core (ST-24)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-24 — Hear how the opposing Pokémon is in a battle](../../stories/st-24-opposing-pokemon.md) · **Other plans:** [core](../core/st-24-opposing-pokemon.md), which holds the contract

## 1. Current state

`ShortcutKeys` binds T, C, J, K and L (`src/AccessiblePlatinum.Tool/ShortcutKeys.cs:31`), with the rules for the
window, the menu, the modifiers and the key repeats that criterion 13 asks for.

## 2. Design

One more binding: H is `OpposingPokemon`. The class's summary names it. Nothing else changes; Shift+H stays
untouched until ST-23.

## 3. Constitution checklist

- atdd: ok — what the key does is in the core's scenarios; the key is checked by ear (criterion 13)
- core-puro: n/a — in the core's plan
- adaptadores-finos: ok — a key becomes a call
- lenguaje-del-dominio: ok — the glossary's "shortcut" already names H
- fallos-esperados-sin-excepciones: n/a — nothing new can fail here
- god-module: ok — `ShortcutKeys` keeps its one reason to change
- magic-address: n/a — no game memory here
- literal-speech-text: n/a — says nothing of its own

## 4. Risks

- **A player who binds H** to a DS button or a BizHawk hotkey gets both. Not by default.

## 5. Tests

By ear, with the user, from the launcher, with NVDA. BizHawk's default keys for the game: the arrows, X for A, Z for B:

1. The save state in slot 5 (F5), H: "Chimchar, nivel 5, macho, 100 por ciento", with no letter heard. Held, once.
2. A hit with X, and H in the next turn: a lower percentage.
3. H when Chimchar has fainted and left, and in the house after the battle: "Ahora no".
4. The save state in slot 6 (F6), a wild Bidoof: H, and again with the Bag and the Pokémon screen open.
5. With Shift, Ctrl and Alt, and in another program: nothing.
6. Once with NVDA closed (SAPI): 1.

The end-to-end suite gets no scenario: it presses no keys. It must stay green.

## 6. Steps

- [x] 1 — The binding, with the core's step 3. The tool builds.
- [x] 2 — `stack.md`: a "Hear the opposing Pokémon" section with the checks of §5.
- [x] 3 — On Windows: `dotnet format` of the tool, the end-to-end suite green, the launcher built, and the checks
  with the user.

## 7. Open questions

None.

## 8. Decisions

None of its own.

## 9. Implementation

As planned: H in `ShortcutKeys`, its summary, and the section in `stack.md`. The checks of §5 were all heard as they
say (the core plan's §9 tells of the Bidoof's gender).

## 10. Review

No finding of its own: the reviews found the binding as the contract says. See the [core plan](../core/st-24-opposing-pokemon.md#10-review).

## 11. Retro

### Planning

See the [core plan](../core/st-24-opposing-pokemon.md#planning).

### Delivery

See the [core plan](../core/st-24-opposing-pokemon.md#delivery).

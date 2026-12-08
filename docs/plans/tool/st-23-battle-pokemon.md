# Plan — The tool passes Shift+H to the core (ST-23)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-23 — Hear how my Pokémon is in a battle](../../stories/st-23-battle-pokemon.md) · **Other plans:** [core](../core/st-23-battle-pokemon.md), which holds the contract

## 1. Current state

It starts once ST-24 is merged, as the [core's plan](../core/st-23-battle-pokemon.md#1-current-state) says.

`ShortcutKeys` binds T, C, J, K, L and, with ST-24, H, each by its key alone. It lets any key pass when a modifier is
down: `Control.ModifierKeys != Keys.None` (`src/AccessiblePlatinum.Tool/ShortcutKeys.cs:51` on `main`). The
window, menu and key-repeat rules are those criterion 11 asks for.

## 2. Design

The bindings are keyed by the key with its modifiers: `Keys.H` is `OpposingPokemon`, and `Keys.Shift | Keys.H` is
`PlayerPokemon`. The filter looks up `key | Control.ModifierKeys`. So H with Ctrl, Alt or Ctrl+Shift finds nothing and
passes, and the other keys still pass with any modifier, as today. Windows' key repeat with Shift held passes as
held, as with the others. The class's summary names Shift+H.

Shift+H goes no further, as the others don't: NVDA doesn't echo an "H".

## 3. Constitution checklist

- atdd: ok — what the key does is in the core's scenarios; the key is checked by ear (criterion 11)
- core-puro: n/a — in the core's plan
- adaptadores-finos: ok — a key with its modifiers becomes a call
- lenguaje-del-dominio: ok — the glossary's "shortcut" already names Shift+H
- fallos-esperados-sin-excepciones: n/a — nothing new can fail here
- god-module: ok — `ShortcutKeys` keeps its one reason to change
- magic-address: n/a — no game memory here
- literal-speech-text: n/a — says nothing of its own

## 4. Risks

- **A player who binds Shift+H** to a DS button or a BizHawk hotkey gets both. It isn't bound by default.

## 5. Tests

By ear, with the user, from the launcher, with NVDA. BizHawk's default keys for the game are the arrows, X for A and
Z for B:

1. From the save state in slot 5 (F5), Shift+H says "Turtwig, nivel 5, macho, 20 de 20 PS" (the trace's HP), with no
   letter heard. Held, it is said once.
2. Fight until Chimchar hits Turtwig, then Shift+H in the next turn: the new HP. Shift+H while the bar goes down:
   numbers between the old HP and the new.
3. H still says Chimchar. Ctrl+Shift+H, Ctrl+H and Alt+H say nothing. Shift+H in another program does nothing.
4. From slot 6 (F6), Shift+H with the Bag and the Pokémon screen open. If the Bag has a Potion and Turtwig has lost
   HP, Shift+H after using it: the new HP.
5. Shift+H after the battle, in the overworld: "Ahora no".
6. Once with NVDA closed (SAPI): 1.

The end-to-end suite gets no scenario, since it presses no keys. It must stay green.

## 6. Steps

- [x] 1 — The bindings by key and modifiers, with the core's step 3. The tool builds.
- [x] 2 — `stack.md`: a "Hear your Pokémon in battle" section with the checks of §5, next to ST-24's.
- [x] 3 — On Windows: `dotnet format` of the tool, the end-to-end suite green, the launcher built, and the checks
  with the user.

## 7. Open questions

None.

## 8. Decisions

None of its own.

## 9. Implementation

As planned: the bindings keyed by key and modifiers, the summary, and the section in `stack.md`. ST-24's check 5 there
said Shift+H passed; it now points to the new section. The checks of §5 were all heard as they say.

## 10. Review

No finding of its own: the reviews found the binding as the design says. See the [core plan](../core/st-23-battle-pokemon.md#10-review).

## 11. Retro

### Planning

See the [core plan](../core/st-23-battle-pokemon.md#planning).

### Delivery

See the [core plan](../core/st-23-battle-pokemon.md#delivery).

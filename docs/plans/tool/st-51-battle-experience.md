# Plan — The tool passes Shift+E to the core (ST-51)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-51 — Hear how much experience my Pokémon has toward its next level](../../stories/st-51-battle-experience.md) · **Other plans:** [core](../core/st-51-battle-experience.md), which holds the contract

## 1. Current state

`ShortcutKeys` binds each key with its modifiers: `Keys.H` is `OpposingPokemon` and `Keys.Shift | Keys.H` is
`PlayerPokemon` (`src/AccessiblePlatinum.Tool/ShortcutKeys.cs`, line 42). The filter looks up the key with
`Control.ModifierKeys`, so E alone, with Ctrl or Alt, or in another window, finds nothing and passes. Windows' key
repeat is passed on as held. No hotkey of BizHawk 2.11.1 is Shift+E (`config.ini` of the user's install and the
launcher's).

## 2. Design

One more binding: `Keys.Shift | Keys.E` is `Shortcut.PlayerExperience`. The class's summary names it. Shift+E goes no
further, as the others don't: NVDA doesn't echo an "E".

## 3. Constitution checklist

- atdd: ok — what the key does is in the core's scenarios; the key is checked by ear (criterion 9)
- core-puro: n/a — in the core's plan
- solid: ok — the binding table gains one entry; nothing else changes
- adaptadores-finos: ok — a key with its modifiers becomes a call
- lenguaje-del-dominio: ok — the glossary's "shortcut" names Shift+E (core's step 6)
- fallos-esperados-sin-excepciones: n/a — nothing new can fail here
- god-module: ok — `ShortcutKeys` keeps its one reason to change
- magic-address: n/a — no game memory here
- literal-speech-text: n/a — says nothing of its own

## 4. Risks

- **A player who binds E with Shift** to a DS button or a BizHawk hotkey gets both. It isn't bound by default.

## 5. Tests

By ear, with the user, from the launcher, with NVDA, in the way of ST-23's checks:

1. From the save state in slot 5 (F5), Shift+E says "Turtwig, experiencia N por ciento", with N matching the bar on
   the screen, and no letter heard. Held, it is said once.
2. Win the battle and, after the game shows the new bar, Shift+E says the new percentage; while the bar moves, a value
   between the old and the new. Not before the game shows it. In a level up, while its message and stat lists are
   shown, 100 percent.
3. H and Shift+H still say what they did. E alone, Ctrl+Shift+E, Ctrl+E and Alt+E say nothing of this. Shift+E in
   another program does nothing.
4. With the Bag and the Pokémon screen open from the battle, Shift+E says the same.
5. After the battle, in the overworld: "Ahora no". Once with NVDA closed (SAPI): 1.

The end-to-end suite gets no scenario, since it presses no keys. It must stay green.

## 6. Steps

- [x] 1 — The binding, with the core's step 4. The tool builds.
- [x] 2 — `stack.md`: the checks of §5 in the "Hear your Pokémon in battle" section.
- [x] 3 — On Windows: `dotnet format` of the tool, the end-to-end suite green, the launcher built, and the checks
  with the user.

## 7. Open questions

None.

## 8. Decisions

None of its own.

## 9. Implementation

As planned.

## 10. Review

No findings on the tool; the story's are in the [core plan](../core/st-51-battle-experience.md#10-review).

## 11. Retro

### Planning

See the [core plan](../core/st-51-battle-experience.md#planning).

### Delivery

See the [core plan](../core/st-51-battle-experience.md#delivery).

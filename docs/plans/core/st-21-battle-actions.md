# Plan — The core says the selected option of the actions menu, after what is being spoken (ST-21)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-21 — Hear Fight, Bag, Pokémon and Run in a battle](../../stories/st-21-battle-actions.md) · **Other plans:** [tool](../tool/st-21-battle-actions.md)

## 1. Current state

- `MovesMenu.Find` finds the battle's subscreen, its menu number and its cursor, all private to it
  (`src/AccessiblePlatinum.Core/MovesMenu.cs:46`).
- `MovesMenuSpeech` speaks at once and interrupting; leaving the menu calls `Silence()`
  (`src/AccessiblePlatinum.Core/MovesMenuSpeech.cs:27`).
- `MoveWords` reads a text of the cartridge with a private method (`src/AccessiblePlatinum.Core/MoveWords.cs:37`).
- `ISpeech` can queue a text (`interrupt: false`), but nobody can ask whether something is being spoken. An option
  queued in the engine is lost when T interrupts, and the core can't tell whether it had been heard (criterion 7).
- T goes through `GameSpeech.Repeat`, which doesn't know the battle's menus
  (`src/AccessiblePlatinum.Core/GameSpeech.cs:62`).

### How the game keeps the actions menu

Read in `pret/pokeplatinum` (commit `79f40c4`, `src/battle/battle_subscreen.c`, `src/battle/battle_display.c`,
`include/battle/battle_subscreen.h`). It is the same `BattleSubscreen` as the moves menu's
([ST-20's plan, §1](st-20-battle-moves.md#how-the-game-keeps-the-moves-menu)):

| Field | Offset | Seen in the trace |
|---|---|---|
| `activeMenuConfigIndex`: 1 to 8 are the actions menu (5 and 6 the first battle's, only Fight); 9 and 10 Pal Park's | `0x68B` | 1, 3, 6 |
| `hasCancelButton`: 1 when the button to go back is where Run was | `0x68F` | always 0 |
| `cursor`: `isActive`, `y`, `x` | `0x6DC` | yes |
| `suppressActivationSfx`: 1 when the game will show the selection by itself; 0 when it waits for a button | `0x6E0` | yes |
| `BattleSystem`: the battle's type; bit 5 is the Safari Zone | `0x2C` | 0 and 1 |

The cursor's place gives the option: the whole row 0 is the top one; row 1 is bottom left, bottom, bottom right.

### In the user's ROM

Traced on 2026-12-08, frame by frame, on a hidden BizHawk 2.11.1, from copies of slot 5 (the first battle) and slot 6
(a wild Bidoof):

- The menu appears with its number, `isActive` 0 and `suppressActivationSfx` 1; 4 or 5 frames later `isActive` is 1.
  The same in the next turn and after going back from the moves menu, the Bag and the Pokémon screen.
- After a touch, `suppressActivationSfx` is 0, and the menu that opens shows nothing selected until a button.
- A press and its move are seen in the same frame. At an edge nothing changes. Up from bottom right leaves the
  cursor in row 0, column 2: still the top option.
- Choosing clears the cursor in the frame of the press, by button or by touch. The number changes 8 to 11 frames later.
- The Bag and the Pokémon screen take the battle out of `ScreenData`; on the way back the number is 255, 0 and then 3.
- No text printer runs while the menu opens: the turn's last one ended 110 frames or more before.

The words are in the battle's texts, bank 368, read with a script over the user's ROM, in capitals: Fight 924, Bag
925, Pokémon 926, Run 927, the button to go back 928, and the Safari Zone's Ball 931, Bait 932 and Mud 933.

## 2. Design

### The contract with the tool

`ISpeech` gets one member:

```csharp
/// Whether something is being said, or is about to be. False too when the engine can't tell.
bool IsSpeaking { get; }
```

### The menu

- `BattleSubscreen` (new, static) — out of `MovesMenu`: finds the subscreen that points back to its battle, and
  reads its menu number and cursor. `MovesMenu` and `ActionsMenu` use it. What `MovesMenu` finds doesn't change.
- `ActionsMenu` (new, static) — `Find(IMemory, AddressTable)` gives a view for the numbers 1 to 8, also with nothing
  selected. Null with another number, a cursor out of range, or memory that can't be read.
- `ActionsMenuView` (new) — the place selected (top, bottom left, bottom, bottom right) or none; whether the menu
  waits for a button to show it (`isActive` 0 and `suppressActivationSfx` 0); the Safari Zone; the button to go back.

### The words

- `BattleTexts` (new) — the battle's texts of a ROM version: the bank, `GoBackText` and the eight entries of §1.
  `RomTable` holds it in place of `BattleTextsBank` and `GoBackText`.
- `RomWords` (new) — `MoveWords`' private method: a text by bank and entry, ready to say. `MoveWords` uses it.
- `ActionWords` (new) — the word of a view. Run's place says the button to go back when the menu has it, in the
  Safari Zone too; the other three say Ball, Bait and Mud there.

### What is said

`ActionsMenuSpeech` (new) keeps the last frame's view and whether its option is waiting. After each frame:

| Before | Now | It does |
|---|---|---|
| nothing selected, waiting for a button | a place | says it, interrupting (criterion 6) |
| anything else with nothing selected, or no menu | a place | it starts waiting (criterion 1) |
| a place | another place | says it, interrupting; nothing waits (criterion 3) |
| a place | the same place | nothing new (criterion 4) |
| a place | nothing selected, or no menu | `Silence()`, and nothing waits (criterion 5, D3) |

Then, if the option is waiting and `IsSpeaking` is false, it says it without interrupting, in that same frame. So it
is the core that waits, not the engine's queue (D1), and T needs nothing: the page T says is one more thing to wait for.
Words that can't be read are `MemoryUnreadable`, in the option's place.

`GameSpeech.AfterFrame` runs it after the moves menu and before the text boxes. `Repeat()` doesn't change.

## 3. Constitution checklist

- atdd: ok — the story's twelve scenarios
- core-puro: ok — whether something is being spoken comes in through `ISpeech`
- adaptadores-finos: n/a — in the tool's plan
- lenguaje-del-dominio: ok — "actions menu" is in the glossary; the layout modules keep the game's names
- fallos-esperados-sin-excepciones: ok — unreadable words are said as `MemoryUnreadable`; unreadable memory is no menu
- god-module: ok — the subscreen, each menu, the words and what is said are separate modules
- magic-address: ok — offsets named and cited; the entries go in the version's table
- literal-speech-text: ok — only the game's words and an existing message

## 4. Risks

- **The double battle and the Safari Zone weren't traced.** `hasCancelButton` and the Safari Zone's bit come from the
  decompilation; `hasCancelButton` is four bytes after the menu's number, which was traced. Criterion 8 leaves both for when the player gets there.
- **ST-22 will say the question**, which the game draws without a text printer. If it is said after the option starts,
  ST-22 decides the order.

## 5. Tests

`tests/features/battle.feature`, ST-21's twelve scenarios:

- `FakeSpeech.IsSpeaking`, set by the steps: "is still hearing" sets it; "nothing is being spoken", "is no longer
  being spoken" and "once … ends" clear it and run a frame. `Silence()` clears it. Saying a text doesn't set it.
- `ActionsMenuGame` (new) — opens the menu as §1 says: the number, `isActive` 0 and `suppressActivationSfx` 1 for four
  frames, then the selection. What it shares with `MovesMenuGame` goes to one fake of the subscreen.
- `ActionsMenuSteps` (new). `FakeMoveWords` also writes the menu's words.
- "An action chosen before it is heard is never heard" would pass with no code at all. It counts as red only together
  with "The selected action waits for what is being spoken", which starts the same way and hears the option.

NUnit, `ActionsMenuTests`:

- Heard with each number from 1 to 8; not with 0, 9, 10, 11 or 255, nor when the subscreen doesn't point back.
- From one column of the top row to another, nothing is said.
- A button pressed while the game is about to show the selection by itself doesn't make it interrupt.
- Choosing while the option waits stops the page being spoken (D3).
- T twice while the option waits: the page each time, and then the option, once.
- With the cartridge unreadable, `MemoryUnreadable`, once.

By ear: criterion 8, in the [tool's plan](../tool/st-21-battle-actions.md#5-tests).

## 6. Steps

- [ ] 1 — `ISpeech.IsSpeaking`, with the [tool's](../tool/st-21-battle-actions.md#6-steps) steps 1 and 2.
- [ ] 2 — The fakes and the steps; ST-21's scenarios red because no action is heard.
- [ ] 3 — `BattleSubscreen` out of `MovesMenu`, `BattleTexts` and `RomWords`; everything that was green still is.
- [ ] 4 — `ActionsMenu`, `ActionsMenuView` and `ActionWords`.
- [ ] 5 — `ActionsMenuSpeech` in `GameSpeech`: the scenarios and the NUnit tests green.
- [ ] 6 — The rest of the tool's steps.

They fit the 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — The core keeps the waiting option and says it when the speech ends, instead of queueing it in the engine:
  it is the only way to know, when T is pressed, whether it had been heard.
- **D2** — With an engine that can't tell (JAWS, NVDA before 2026.3), the option goes to the engine's queue at once.
  It is still heard after the text, but T pressed meanwhile loses it (the user, 2026-12-08).
- **D3** — Choosing an option stops whatever is being spoken, also the battle's text when the option was still waiting
  (the user, 2026-12-08; the tech lead recommended letting the text go on). Leaving the moves menu does the same
  ([ST-20, D4](st-20-battle-moves.md#8-decisions)).
- **D4** — Whether the player's button showed the selection is read from `suppressActivationSfx`, not from the
  pressed buttons: a press that hurries the text can fall in the frame where the game shows it by itself.

## 9. Implementation

## 10. Review

## 11. Retro

### Planning

- Corrections: the user chose that choosing an option silences the text too (D3).
- Repeated questions: none.
- Escaped: the story was set ready without checking that the project can know when the speech ends; NVDA only tells
  since 2026.3.
- Gates: `scripts/sanchin check`.
- Friction: three runs to find out what NVDA means by "speaking"; the result is in
  [nvda-speaking.md](../../implementation/nvda-speaking.md).

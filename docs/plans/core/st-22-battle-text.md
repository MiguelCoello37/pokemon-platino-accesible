# Plan — The core says the battle's question, and in a battle only a press the game waits for cuts a text (ST-22)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-22 — Hear what happens in a battle](../../stories/st-22-battle-text.md) · **Other plans:** none; the
tool and the launcher don't change

## 1. Current state

- `TextBoxSpeech` hears only what a text printer writes (`src/AccessiblePlatinum.Core/TextBoxSpeech.cs:35`). The
  question has none, so it is never said, and T says the page before: its text box is still on screen.
- A press of A or B that finds nothing being written makes the next page interrupt
  (`src/AccessiblePlatinum.Core/TextBoxSpeech.cs:38`). In a battle that includes a press during an animation.
- `ActionsMenuSpeech` already waits for `IsSpeaking` to be false before it says the option, interrupts when the
  selection moves, and calls `Silence()` when the player chooses (`src/AccessiblePlatinum.Core/ActionsMenuSpeech.cs:30`).
  Criterion 4 needs nothing more.
- `PageOnScreen` keeps a page while its text box is drawn (`src/AccessiblePlatinum.Core/PageOnScreen.cs:28`).

### How the game shows the question

Read in `pret/pokeplatinum` (commit `79f40c4`: `src/battle/battle_display.c`, `battle_system.c`, `battle_main.c`,
`battle_script.c`, `battle_subscreen.c`, `src/text.c`, `src/render_text.c`). Each time the actions menu or the moves
menu opens, the game formats the question into the battle's own string and draws it at once
(`BattleMessage_Print` with no delay). Only then does it change the menu's number.

| Field | Offset | Seen in the trace |
|---|---|---|
| `BattleSystem.windows`: 3 windows of `0x10` bytes; the first is the text box, the second the level-up window | `0x08` | yes |
| A window's `bgConfig`: 0 when the window isn't there | `0x00` | yes, in both |
| `BattleSystem.msgBuffer`: the string of the last battle text | `0x18` | yes |
| `BattleSystem.battleCtx` | `0x30` | yes |
| `BattleSystem.seedDTO`: set when the battle starts, and never changed | `0x244C` | yes; 4 bytes further than the decompilation's `unread_2440` suggests |
| `BattleContext.totalTurns` | `0x150` | yes |

The menu's numbers 1 to 10 are the actions menu, Pal Park's included. 2 and 4 are the second Pokémon's, in a double
battle without a partner.

### In the user's ROM

Traced on 2026-12-09, frame by frame, on a hidden BizHawk 2.11.1, from copies of the states ST-24 used (the first
battle, and a wild Bidoof):

- In the next turn, the question is in the string 3 frames before the menu's number changes, and 7 or 8 before the
  selection shows. No text printer runs then.
- Going back from the moves, the number goes 11, 3; from the Bag, 255, 0, 3. The string holds the question each time,
  and the turn is the same.
- The turn goes up before the next question, also when a trainer speaks between them.
- **None of the texts traced waits for ever.** A text that ends in a stop (a Pokémon fainted, the experience, the new level, the
  move learned) puts its printer in state 2 for 100 frames and then goes on by itself; a press goes on at once. The
  other texts end their printer as soon as they are written, and the game goes on by itself.
- The level-up window does wait for ever, twice, with no text printer. Its `bgConfig` isn't 0 meanwhile.
- Choosing with A clears the cursor in the frame in which the game sees the press. `BattleSystem_MenuInput` does it for
  every menu of the touch screen, the Yes/No ones included.

## 2. Design

### Reading the battle

`BattleTexts` is taken by the cartridge's words, so the new module is `BattleTopScreen` (new): `Find(IMemory,
BattleSubscreen)` gives

- the question's characters, through `GameString.Read`; null when they can't be read;
- the address of the text box's window, and whether the text box is there;
- whether the level-up window is there;
- the battle's seed and its turn.

Windows that can't be read count as a text box that is there and no level-up window.

### The question

`BattleQuestion` (new) keeps the last frame's menu number and whether it showed the cursor, and which questions were
said: the seed, the turn, and one flag for each of the two Pokémon. A different seed or turn clears both flags.

In a frame with a number from 1 to 10, when the number has just changed or the cursor has just appeared:

1. It reads the question. Unreadable or empty: nothing is said and nothing changes, as with a text printer.
2. It gives it to `TextBoxSpeech.ShowAtOnce(text, window, say)`; `say` is whether that Pokémon's flag wasn't set.

The cursor counts too because a refused option (Run against a trainer) could open the same number again.

`TextBoxSpeech.ShowAtOnce` makes the text the page on screen, so T says it (criterion 3), and forgets any press that
was going to make the next page interrupt. If `say`, it speaks it with `interrupt: false` (criterion 1). It doesn't
speak a text that a text printer has just written and is still the page on screen: in the catching tutorial the game
writes one in the question's place. `PageOnScreen` keeps whether a printer wrote its page.

The question goes to the speech engine's queue, unlike the option (D1 of [ST-21](st-21-battle-actions.md#8-decisions)):
T says the question itself, so nothing is lost if T is pressed while it waits.

### Which presses let the next text interrupt

`BattlePresses` (new) keeps what the last frame showed, because a press is judged by what it found. `AfterFrame(pressed)`
gives one of three answers, and `TextBoxSpeech.AfterFrame` gets it with the buttons:

| In the frame before | A or B makes the next page interrupt |
|---|---|
| no battle (the Bag and the Pokémon screen too), or a battle without its text box (the Pokédex page of a Pokémon just caught) | as today: when nothing was being written |
| a battle, with the level-up window | always |
| a battle, with the cursor shown | when this frame no longer shows it: the player chose. Otherwise, as in the next row |
| a battle, anything else | only when a text printer was waiting (D1) |

`TextBoxSpeech` remembers whether a printer was waiting, next to `_previousWriting`.

### The order

`GameSpeech.AfterFrame`: the buttons, `BattlePresses`, the start menu, the moves menu, **`BattleQuestion`**, the actions
menu, and the rest as today. The question goes before the actions menu, so in the frame in which both could speak, the
option finds it being spoken, or goes after it in the queue. `Repeat()` doesn't change.

## 3. Constitution checklist

- atdd: ok — the story's seven scenarios
- core-puro: ok — only `IMemory` and `ISpeech`
- adaptadores-finos: n/a — neither the tool nor the launcher changes
- lenguaje-del-dominio: ok — "battle's question" goes into the glossary; the layout module keeps the game's names
- fallos-esperados-sin-excepciones: ok — a question that can't be read is no question, as any text box
- god-module: ok — the layout, the question and the presses are separate modules; `TextBoxSpeech` still only says pages
- solid: ok — three new modules; `GameSpeech` is the composition point; `TextBoxSpeech` grows only in what a page is and when it interrupts (decision 0004)
- magic-address: ok — offsets named and cited; no new address for the ROM version's table
- literal-speech-text: ok — only the game's text

## 4. Risks

- **The double battle, the Safari Zone, Pal Park, the catching tutorial, the Yes/No menus and the Pokédex page weren't
  traced.** They come from the decompilation. Criterion 6 leaves the double battle for when the player gets there.
- **In the catching tutorial** the waiting texts ignore A, but a press then would still let the next text interrupt.
- **Loading a save state** of the same battle and turn doesn't say the question again; T does.
- **A question a printer wrote** (the catching tutorial) still marks that Pokémon's question as said for the turn.
- **ST-26 and ST-27** also touch `GameSpeech`. Whoever merges second rebases.

## 5. Tests

`tests/features/battle.feature`, ST-22's seven scenarios. None passes on today's code: six need the question to be
heard, and in the seventh the press during the animation interrupts today.

- `BattleSubscreenGame` writes the fields of §1 that every battle has: the windows, the seed and the turn.
- `BattleQuestionGame` (new) — asks as §1 says: the string, three frames later the menu through `ActionsMenuGame`. The
  text box's cells stay drawn, also while the moves menu is open.
- "Chooses a move and the game starts the page" also adds one to the turn.
- "Presses A during an animation": the page's text printer ends, with the text box still drawn, and then A goes down.

NUnit, `BattleQuestionTests`:

- Heard with each number from 1 to 10; not with 0, 11 or 255.
- With the numbers 1 and 2 in one turn, both questions are heard, also with the same text; going back to 1, neither.
- Coming back from the Bag, only the option; T says the question.
- After a page in the same turn and the same number again, the question isn't said, and T says it.
- A new battle with the same turn and the same text: heard.
- A text that a printer wrote and is still on screen isn't said again as the question.
- An unreadable string: nothing is said, and T says the page before.
- The question doesn't interrupt after a press the game waited for.

NUnit, `BattlePressesTests`:

- With the level-up window, A lets the next page interrupt.
- A Yes/No menu (number 13): choosing with A does; B that leaves the cursor doesn't.
- A press while the page is being written doesn't; nor does one after a text whose printer ended by itself.
- Without the battle's text box, and in the Bag, the rule is today's.

By ear: criterion 6, with the player's Spanish Platinum:

1. A whole battle: every text is heard, and the question before the option in each turn.
2. T with the actions menu and with the moves menu: the question.
3. Into the moves and back, into the Bag and back: only the option; then T, the question.
4. A during an attack's animation: no text is cut.
5. A when a Pokémon has fainted, while the text is still being spoken: the next text cuts it.

## 6. Steps

- [x] 1 — The fakes and the steps; the seven scenarios red for the reasons of §5.
- [x] 2 — `BattleTopScreen`.
- [x] 3 — `BattleQuestion` and `TextBoxSpeech.ShowAtOnce`: the first five scenarios and `BattleQuestionTests` green.
- [x] 4 — `BattlePresses`: the last two scenarios and `BattlePressesTests` green; everything else still is.
- [ ] 5 — The summaries of `GameSpeech` and `TextBoxSpeech`, and the check by ear.

They fit the 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — A text that waits 100 frames for A and then goes on by itself counts as waiting for the press: A there lets
  the next text interrupt (the user, 2026-12-09). A text whose printer has ended isn't waiting, though the game may
  shorten its pause with a press (`BtlCmd_WaitButtonABTime`): it goes on by itself (criterion 5).
- **D2** — A turn is the game's own count, with the battle's seed, not "a page has been heard since": a text in the
  middle of a turn, such as that the player can't run, doesn't make the question be said again (criterion 2).
- **D3** — The question is read from the battle's string when the menu opens, not composed from the cartridge's text
  and the Pokémon's name: it is what is on screen, in every kind of battle.
- **D4** — A battle question the tool can't read is no question: nothing is said, as with a text printer (the player, 2026-12-09).

## 9. Implementation

- Built as §2 says. `BattlePresses` answers with a `PressMeaning` (as outside battles, goes on, goes on if a
  printer waited); `TextBoxSpeech` decides with its own `_previousWaiting`.
- `PageOnScreen` gets a slot of its own for a page shown at once (`NoSlot`): no slot's free frame forgets it, only
  its text box going away does.
- The question's second Pokémon is told by the menu numbers 2 and 4 only; the other numbers are the first's.
- A seed or a turn that can't be read counts as 0.
- Deviation from the order of §6: the fakes and the steps were written with the core, so the seven scenarios were
  seen red afterwards, by setting the new modules aside: all seven failed, and none passed empty.
- `BattleQuestionGame` was not created: the question's helpers are in `BattleSubscreenGame` (`WriteQuestion`,
  `NextTurn`, `NewBattle`, `EndPrinter`), `ActionsMenuGame` (`GoBack`) and `TextBoxGame`.
- `BattlePresses` answers `AsOutsideBattles` when neither A nor B went down: the meaning only matters then.
- After review, the decision of what a press meant moved from `TextBoxSpeech` into `PageInterruption`.
- The check by ear (step 5, criterion 6) is the player's and is not done.

## 10. Review

Two reviews over `main...HEAD`: standards (core) and spec. The player decided each class of finding.

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| 1 | standards-core | judgement | `BattleQuestion.cs`, `BattleTopScreen.cs` | An unreadable question, window, seed or turn becomes silence or 0, with no message | Kept, by the player: nothing is heard, as with a text printer (D4) |
| 2 | standards-core | judgement | `TextBoxSpeech.cs` | Three jobs: printer pages, what a press means, pages shown at once | Fixed: the decision and its flag moved to `PageInterruption` |
| 3 | generic-standards | judgement | `BattlePresses.cs` | Read the question, seed and turn every frame to get two flags | Fixed: `BattleTopScreen` reads them when asked |
| 4 | generic-standards | judgement | `BattleTopScreen.cs` | `IsThere` repeated `ReadInt` | Fixed: one nullable read |
| 5 | generic-standards | judgement | `BattleQuestion.cs` | Repeated `!`, unnamed size 2, unclear menu constant | Fixed |
| 6 | standards-core | judgement | `BattleTopScreen.cs` | Offsets are class constants, not in the ROM version's table | Kept: same as `BattleSubscreen`; the layout is the same in the versions found so far |
| 7 | generic-standards | hard | `GameSpeech.cs` | Summary stretched into one over-long line | Fixed |
| 8 | standards-core | judgement | plan section 9 | Scenarios written with the core, seen red afterwards | Kept: recorded in section 9; all seven failed without the new modules |
| 9 | spec | hard | `BattleQuestionTests.cs` | No test for "a new battle, same turn, same text" | Fixed: `ANewBattleWithTheSameTurnAndTextIsHeardAgain` |
| 10 | spec | hard | `BattlePressesTests.cs` | No test for no text box, or outside the battle | Fixed: two tests |
| 11 | spec | judgement | scenarios "Moving around...", "Choosing an action..." | Might pass without the change | Kept: both failed without the new code in the red run |
| 12 | spec | hard | glossary | "battle's question" not in the glossary | Not a defect: `docs/glossary/battle-question.md` came with the plan |
| 13 | spec | judgement | plan sections 2, 5, 9 | `BattleQuestionGame` was never created | Recorded in section 9: its helpers live in `BattleSubscreenGame`, `ActionsMenuGame` and `TextBoxGame` |
| 14 | spec | judgement | plan section 4 | A question a printer wrote still marks that Pokémon's question as said | Recorded in section 4 as a risk |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the story took for granted that some battle texts wait for A; in the trace they all go on by
  themselves, and the user decided what A does there (D1).
- Gates: `scripts/sanchin check`.
- Friction: one offset of the decompilation was 4 bytes off; the trace found it.

### Delivery

- Corrections: none beyond the player's choices on the review findings.
- Repeated questions: none.
- Escaped: two tests the plan promised (a new battle; no text box or outside the battle) were missing until the spec review.
- Gates: `dotnet format --verify-no-changes`, `dotnet test`, `scripts/sanchin check`.
- Friction: a fake that left part of a string unwritten made it unreadable until found.

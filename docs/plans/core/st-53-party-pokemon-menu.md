# Plan — the team screen says its menus and the change of order (ST-53)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-53 — Hear the menu of a Pokémon of the team, and change their order](../../stories/st-53-party-pokemon-menu.md)

## 1. Current state

- `TeamScreen.Find` (`src/AccessiblePlatinum.Core/TeamScreen.cs:50`) reads the screen in any state but the two of the
  fade out (`:53`), and only the members and the cursor.
- `TeamSpeech.AfterFrame` (`src/AccessiblePlatinum.Core/TeamSpeech.cs:27`) speaks when the screen appears or the cursor
  moves (`:41`): nothing of a menu, and nothing when two Pokémon change places under a still cursor.
- `Menus.Read` (`src/AccessiblePlatinum.Core/Menus.cs:21`) and `StringLists.ReadOption`
  (`src/AccessiblePlatinum.Core/StringLists.cs:23`) read a `Menu` and its options. `ListView.IsAtEdge`
  (`src/AccessiblePlatinum.Core/ListView.cs:55`) tells a press past an end, as `ListSpeech` uses it
  (`src/AccessiblePlatinum.Core/ListSpeech.cs:64`). `GameText.Speech` leaves out the format codes a field move's
  option carries.
- The messages after an action are text printers, so `TextBoxSpeech` already says them, and its `RepeatPage`
  (`src/AccessiblePlatinum.Core/TextBoxSpeech.cs:89`) keeps a finished one while its box is on screen.
- `GameSpeech.Repeat` (`src/AccessiblePlatinum.Core/GameSpeech.cs:106`) answers with the team screen whenever it is on,
  also over one of those messages.

The screen in memory, traced: [the team screen](../../implementation/party-screen.md).

## 2. Design

No change to the contract with the tool.

### Reading

- `TeamScreenView` gains its mode, from `procState`: choosing (0 and 1), menu (2 the Pokémon's, 15 the item's),
  moving (28), and anything else.
- In a menu, the view holds the question (the `String` at +0x6A4) and the menu as a `ListView`. The menu is null unless
  the `Menu` at +0x700 has the options at +0x6FC, one column, the window of its state (+0x254 for 2, +0x234 for 15) and
  a selected option that can be read (D1).
- In moving, the question is read the same way.

### What is said

- `TeamSentence`: an option with its position (`ListOption`), with or without the question before it
  (a new `MessageId.Asked`, "{0} {1}").
- `TeamSpeech.AfterFrame` takes the frame's presses and speaks by the mode (D2):

| Frame | Said, interrupting |
|---|---|
| A menu appears, or the other menu replaces it | question and selected option |
| The selection of a menu moves | the option |
| Up or down pressed past an end of a menu that doesn't wrap | the option (D3) |
| Moving starts | the question |
| The cursor moves while choosing or moving | the entry |
| Choosing comes back from any other mode | the entry |
| Anything else | nothing |

- T (D4): the option in a menu, the entry while choosing or moving. In any other mode, the page on screen
  (`TextBoxSpeech.RepeatPage`); `TeamSpeech` receives `TextBoxSpeech`, so `GameSpeech` builds it first.

## 3. Constitution checklist

- atdd: ok — the story's eight scenarios
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "team screen" and "menu of a Pokémon"
- fallos-esperados-sin-excepciones: ok — a menu that can't be read is no menu
- solid: ok — `TeamScreen`, `TeamSentence` and `TeamSpeech` are extended; `GameSpeech`, the composition point, is edited
- god-module: ok — reading, wording and timing stay in their three modules
- magic-address: ok — offsets and states named, citing the decompilation and the trace
- literal-speech-text: ok — message ids; the question and the options are the game's

## 4. Risks

- **The message's text box** is assumed to stay in its layer's tilemap after its printer ends, as other text boxes do;
  the check by ear confirms T on it.
- **The Yes/No of taking or reading mail** is drawn by the same screen in another mode: it is silent, and T says its
  question. Mail's own menu is read as the item's.
- **The summary and the Bag** leave the screen and come back to it: the entry is said again on the way back.
- **A field move not in the player's saves** beyond Rock Smash wasn't traced; all are read the same way.

## 5. Tests

ST-53's scenarios of `tests/features/party.feature`, with `TeamGame` extended: the state, the menu, its window and the
question; a change of order writes state 29, swaps the members and goes back to 1; a message is a text printer and
state 17. NUnit, `TeamTests`: no menu with freed options or the other state's window; cancelling a change of order says
the Pokémon; a press past an end of a menu of four says nothing by itself; T interrupts in a menu; T in states 3 and 23
(a field move refused, another message) says the page; the new message in English.

By ear (criterion 7): the menu of a Pokémon, a field move and its refusal, the item's menu, taking an item with T over
the message, and changing the order.

## 6. Steps

- [x] 1 — `TeamGame` and `TeamSteps`; ST-53's scenarios red because nothing is heard.
- [x] 2 — The mode, the question and the menu in `TeamScreen`; ST-52's scenarios stay green.
- [x] 3 — `MessageId.Asked`, `TeamSentence` and `TeamSpeech`: the menus and moving.
- [x] 4 — T outside choosing, menus and moving.
- [x] 5 — `TeamTests`, and the check by ear with the user.

They fit the 2 days.

## 7. Open questions

## 8. Decisions

- **D1** — A menu is open by the screen's state and then checked by its window and options: its pointer outlives it
  over freed memory, and the frames between the two menus hold the first one half freed. The game goes from one menu to
  the other, and from either back to choosing, with no state in between (`context_menu.c`, `PartyMenu_SelectItem`).
- **D2** — What is said follows the screen's mode, not only the cursor: two Pokémon change places under a still
  cursor, and a menu closes without moving it.
- **D3** — A press past an end says the option again, as in the lists and the overworld's Yes/No (the user,
  2026-12-12). A menu of four options or more wraps (`windows.c`, `loopAround`), so it has no end.
- **D4** — T says the page in every mode the tool doesn't read, not in a list of message states: the screen writes
  its messages in several (17 after taking an item, 3 after a field move is refused, 23, 25).

## 9. Implementation

- The menu of four options or more that wraps is told by `TeamScreenView.MenuWraps`; the press past an end reuses
  `ListSpeech.PressedPastAnEdge`.
- A trace with the tool on the player's save, with speech, heard the menu, a field move and its refusal, T, the change
  of order, the item's menu and the message of a Pokémon holding none.

- Criterion 7 was checked by ear by the user on 2026-12-12: it passes.

## 10. Review

No correctness finding.

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| 1 | standards-core | hard | `docs/glossary/` | "field move" had no term | Fixed: `field-move.md` |
| 2 | standards-core | judgement | `TeamGame.cs` | The fake changed state in the frame the message was loaded | Fixed: one frame later |
| 3 | generic-spec | judgement | `party.feature` | Scenarios still `@pending` | Fixed in the close commit |
| 4 | generic-standards | judgement | `TeamTests.cs` | Nothing tested T while moving | Fixed: `TWhileMovingSaysThePokemon` |
| 5 | generic-standards | judgement | `party-screen.md` | The states table left out 3, 23 and 25 | Fixed |

## 11. Retro

### Planning

- Corrections: the user asked to trace the menu of a Pokémon with a field move too.
- Repeated questions: none.
- Escaped: the story and its scenarios assumed an order of the menu that the game doesn't have; on the second
  refinement, a press past an end had no criterion and the scenario of leaving the menu passed before any code.
- Gates: `scripts/sanchin check`.
- Friction: none.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: none after the reviews.
- Gates: `scripts/check`, `scripts\windows-checks.ps1` (the focus test fails when run from the session, on `main` too).
- Friction: the story's `@pending` run also runs other pending stories' scenarios; filtering by feature avoids it.

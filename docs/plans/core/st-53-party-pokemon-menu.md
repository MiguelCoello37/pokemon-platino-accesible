# Plan — the team screen says its menus and the change of order (ST-53)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-53 — Hear the menu of a Pokémon of the team, and change their order](../../stories/st-53-party-pokemon-menu.md)

Draft: the story went back to pending with the questions of §7.

## 1. Current state

- `TeamScreen.Find` (`src/AccessiblePlatinum.Core/TeamScreen.cs:49`) reads the screen in any state but the two of the
  fade out (`:52`), and only the members and the cursor.
- `TeamSpeech.AfterFrame` (`src/AccessiblePlatinum.Core/TeamSpeech.cs:29`) speaks when the screen appears or the cursor
  moves (`:44`): nothing of a menu, and nothing when two Pokémon change places under a still cursor.
- `Menus.Read` (`src/AccessiblePlatinum.Core/Menus.cs:21`) and `StringLists.ReadOption`
  (`src/AccessiblePlatinum.Core/StringLists.cs:23`) read a `Menu` and its options; `GameText.Speech` leaves out the
  format codes a field move's option carries.
- The messages after an action are text printers, so `TextBoxSpeech` already says them.
- `GameSpeech.Repeat` (`src/AccessiblePlatinum.Core/GameSpeech.cs:102`) answers with the team screen whenever it is on,
  also over one of those messages.

The screen in memory, traced: [the team screen](../../implementation/party-screen.md).

## 2. Design

No change to the contract with the tool.

### Reading

- `TeamScreenView` gains its state: choosing (`procState` 0 and 1), menu open (2 and 15), moving (28), other.
- With a menu open, a `TeamMenuView` (new): the question (the `String` at +0x6A4), the options, their number, the
  selected one and its characters. Null unless the `Menu` at +0x700 has the options at +0x6FC, one column, a selected
  option that can be read, and the window of its state (+0x254 for 2, +0x234 for 15) (D1).
- In moving, the question is read the same way.

### What is said

- `TeamSentence`: an option with its position (`ListOption`), with or without the question before it
  (a new `MessageId.Asked`, "{0} {1}").
- `TeamSpeech`, by the state (D2):

| Frame | Said, interrupting |
|---|---|
| A menu appears, or the other menu replaces it | question and selected option |
| The selection of a menu moves | the option |
| Moving starts | the question |
| The cursor moves while choosing or moving | the entry |
| Choosing comes back from any other state | the entry |
| Any other state | nothing |

- T: the option in a menu, the entry while choosing or moving. Over a message: open (§7).

## 3. Constitution checklist

- atdd: ok — the story's scenarios; one of them waits for §7
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "team screen" and "menu of a Pokémon"
- fallos-esperados-sin-excepciones: ok — a menu that can't be read is no menu
- solid: ok — a new view; `TeamScreen`, `TeamSentence` and `TeamSpeech` are extended
- god-module: ok — reading, wording and timing stay in their three modules
- magic-address: ok — offsets and states named, citing the decompilation and the trace
- literal-speech-text: ok — message ids; the question and the options are the game's

## 4. Risks

- **The Yes/No of taking or reading mail** is drawn by the same screen in another state: it stays silent. Mail's own
  menu is read as the item's.
- **The summary and the Bag** leave the screen and come back to it: the entry is said again on the way back.
- **A field move not in the player's saves** beyond Rock Smash wasn't traced; all are read the same way.

## 5. Tests

ST-53's scenarios of `tests/features/party.feature`, with `TeamGame` extended: the state, the menu, its window and the
question; a change of order writes state 29, swaps the members and goes back to 1; a message is a text printer and
state 17. NUnit, `TeamTests`: no menu with freed options or the other state's window; cancelling a change of order says
the Pokémon; T interrupts in a menu; the new message in English.

By ear (criterion 7): the menu of a Pokémon, the field move, the item's menu, taking an item and changing the order.

## 6. Steps

- [ ] 1 — `TeamGame` and `TeamSteps`; ST-53's scenarios red because nothing is heard.
- [ ] 2 — The state and `TeamMenuView` in `TeamScreen`; ST-52's scenarios stay green.
- [ ] 3 — `MessageId.Asked`, `TeamSentence` and `TeamSpeech`: the menus and moving.
- [ ] 4 — T and the messages after an action, as §7 settles.
- [ ] 5 — `TeamTests`, and the check by ear with the user.

They fit the 2 days.

## 7. Open questions

The product owner's, marked as doubts in the story:

- **Q1** — The order of the menu and the positions in the scenarios.
- **Q2** — Whether the item's menu says its question (the design says it does).
- **Q3** — What T says over a message the screen writes.
- **Q4** — The scenario of taking an item passes on today's code.

## 8. Decisions

- **D1** — A menu is open by the screen's state and then checked by its window and options: its pointer outlives it
  over freed memory, and the frames between the two menus hold the first one half freed.
- **D2** — What is said follows the screen's state, not only the cursor: two Pokémon change places under a still
  cursor, and a menu closes without moving it.

## 9. Implementation

## 10. Review

## 11. Retro

### Planning

- Corrections: the user asked to trace the menu of a Pokémon with a field move too.
- Repeated questions: none.
- Escaped: the story and its scenarios assumed an order of the menu that the game doesn't have.
- Gates: `scripts/sanchin check`.
- Friction: none.

### Delivery

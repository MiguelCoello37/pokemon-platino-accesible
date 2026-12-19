# Plan — the PC's menu of a Pokémon, its marks, its Yes/No and its messages are heard (ST-70)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-70 — Hear the menu of a Pokémon of the team in the PC](../../stories/st-70-pc-pokemon-menu.md)

## 1. Current state

- `PcScreen.Find` (`src/AccessiblePlatinum.Core/PcScreen.cs:46`) finds the PC by its structures and gives a
  `PcTeamWindowView` while the cursor is in the team window; it returns null when the cursor is past the team and not on
  the button (`PcScreen.cs:55`), which is where the game leaves it after the last Pokémon of the window is stored or
  released ([pc-boxes.md](../../implementation/pc-boxes.md), "Store").
- `PcTeamSpeech` (`src/AccessiblePlatinum.Core/PcTeamSpeech.cs:31`) says an entry when its sentence is the same two frames
  in a row and its position isn't the one last said (`PcTeamSpeech.cs:50`). The menu doesn't move the window's cursor, so
  today the window speech stays quiet over the menu, and when the menu closes with the same position nothing is said
  again; after a store, the next Pokémon takes the same position and isn't said either.
- `GameSpeech` (`src/AccessiblePlatinum.Core/GameSpeech.cs:112`) runs `_pcTeam.AfterFrame()` after the team screen;
  `Repeat` asks the PC's window for its entry.
- The menu, the marks, the Yes/No and the messages live in the `BoxApplication` (+0x74 items, +0x94 index, +0x95 count,
  +0x96 marks, +0x97 kind, +0x10c `boxMessageID`; traced, [pc-boxes.md](../../implementation/pc-boxes.md)). Nothing reads
  them.
- **The PC's messages aren't written by a text printer that `TextBoxSpeech` sees.** `BoxMenuGraphics_ShowMessage`
  (`src/applications/pc_boxes/menu_graphics.c:117` of pret/pokeplatinum) formats the message into
  `BoxMenuGraphics.formattedString` with its template (the nickname already in it) and prints it with
  `TEXT_SPEED_NO_TRANSFER`, at once. `BoxMenuGraphics` also keeps `isMessageBoxOpen` and `isMenuOpen`
  (`include/applications/pc_boxes/menu_graphics.h:36`). It hangs from `BoxGraphics`, whose pointer is the manager's
  field right after the `BoxApplication` (`application_manager.h:372`), at +0x114, just before the session (+0x118).
- The menu's labels are entries `24 + item` of bank 18 of the ROM's texts; the marks are pictures with no word.
- `RomWords.Text(bank, entry)` reads a ROM entry; `ListOption` says "{label}, {n} de {m}".

The gap: nothing reads the menu or the messages, the window isn't said again when they close, and an empty place under
the cursor is no window at all.

## 2. Design

No change to the contract with the tool: everything is read each frame and T is already `Shortcut.RepeatPage`.

### Reading

- `PcScreen.Find` keeps its signature; `PcTeamWindowView` gains two parts, null when not on screen:
  - `Menu` (`PcMenuView`): the kind (the Pokémon's, marks, Yes/No), the items (each the game's item number), the selected
    index and the marks set (a bit each). Present while `isMenuOpen` (D2).
  - `Message` (`PcMessageView`): its id in bank 19 and its text, the game's characters of `formattedString` read with
    `GameString.Read` (null when they can't be read). Present while `isMessageBoxOpen` (D1).
- **An empty place**: a cursor on a position past the team that isn't the button gives a view with no Pokémon and
  `OnEmptyPlace` true, instead of null. The preview, which still holds the Pokémon that left, is not read there.
- Which offset of `BoxGraphics` holds the `BoxMenuGraphics`, and of it the two flags and `formattedString`, and on which
  frame the flags change against +0x94, +0x97 and +0x10c, is found by a hidden trace before any code (step 1) and added
  to [pc-boxes.md](../../implementation/pc-boxes.md). Every mode the story covers is traced: the Pokémon's menu, the
  marks with a toggle, release with No and with Yes up to "¡Adiós!", store up to the box question and the box left,
  storing the last Pokémon of the window, and the two messages that stop an action the saves can show (last Pokémon, an
  egg).

### What is said

- **Which messages are heard** (D3): an allow-list of `boxMessageID`s named after the decompilation — 1 marks, 2 release
  question, 3 released, 4 goodbye, 6 last Pokémon, 13 box full, 19 which box, 29 Ball Capsule, 30 mail, 31 egg, 32 came
  back, 33 after it. Message 0 ("{name} está seleccionado") and any other id (12 "¿Continuar operaciones?", withdraw
  mode's 5) are not spoken. The text said is the game's own, from `formattedString`, so the released Pokémon's name is
  right although the preview already holds the next one (D1).
- `PcMenuSentence` (new): an option of the Pokémon's menu or of the Yes/No is its ROM label and its position
  (`ListOption`); a mark is our name, then `PcMarkSet` or `PcMarkUnset`, then its position; "Vale" and "Salir" of the
  marks are the game's labels with their position. A label that can't be read is `MemoryUnreadable`.
- `PcMenuSpeech` (new), keeping what it last saw:

| Frame | Said |
|---|---|
| A menu appears (or its kind changes) with an allowed message | the message, then the option, in one utterance, interrupting |
| A menu appears with message 0 or no message | the option, interrupting |
| The menu's index changes | the option, interrupting |
| The selected mark's bit changes | the mark with its new state, interrupting |
| An allowed message appears, or its id or text changes, with no menu | the message, interrupting |
| Menu and message both go | `Silence()`, and the window speech is told to say its entry again |

  `Repeat()`: with a menu, the option (a mark with its state); with an allowed message and no menu, the message;
  `OnScreen` while a menu or an allowed message is up.
- `PcTeamSpeech` owns a `PcMenuSpeech` and hands it the view each frame (D4): while it is `OnScreen` the window says
  nothing; the frame it goes, the window forgets the position it said, so the two-frame rule says the entry again — the
  same Pokémon after a cancelled menu, the next one after a store or release, `PcEmptyPlace` ("Vacío", no position) on
  an empty place (D5). `Repeat` asks the menu first.
- `GameSpeech` doesn't change beyond what `PcTeamSpeech`'s constructor needs (the ROM words for the labels).

| New `MessageId` | es | en |
|---|---|---|
| `PcMarkCircle` | Círculo | Circle |
| `PcMarkTriangle` | Triángulo | Triangle |
| `PcMarkSquare` | Cuadrado | Square |
| `PcMarkHeart` | Corazón | Heart |
| `PcMarkStar` | Estrella | Star |
| `PcMarkDiamond` | Rombo | Diamond |
| `PcMarkSet` | marcado | set |
| `PcMarkUnset` | sin marcar | not set |
| `PcEmptyPlace` | Vacío | Empty |

## 3. Constitution checklist

- atdd: ok — the story's twelve scenarios, red first
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "the PC's menu", "marks", "team window" as the story says; the reading keeps the game's `Box`
- fallos-esperados-sin-excepciones: ok — a menu or message that can't be read is none; a label or text that can't is `MemoryUnreadable`
- solid: ok — new modules; `PcScreen`, the views and `PcTeamSpeech` are extended, `GameSpeech` only composes
- god-module: ok — reading, sentences, menu speech and window speech stay apart (D4)
- magic-address: ok — offsets, kinds, message ids and the bank named and cited from the trace's note
- literal-speech-text: ok — message ids; options and messages are the game's, the marks' names and "Vacío" are ours

## 4. Risks

- **The flags' timing.** If `isMenuOpen` or `isMessageBoxOpen` changes a frame away from the index, the kind or the
  message id, the first option could be said with the old message or a stale one. Step 1 traces it frame by frame; the
  two-frame rule of the window is the fallback if the menu needs it too.
- **`formattedString` kept after the box closes.** The flag decides, not the text; a message shown twice in a row (box
  full, then full again) is told by the flag going down and up.
- **Unseen messages** (mail, Ball Capsule, box full, came back) come from the decompilation only; the allow-list covers
  them by id, and the scenarios with invented text test the path.
- **Size.** Like ST-68 plus a menu: it fits the 2 days if step 1 finds the menu graphics where the decompilation puts
  them. If not, the marks and the release confirmation split off first (story's note), and the developer returns the
  story with the split rather than stretching it.

## 5. Tests

The twelve scenarios of `tests/features/pc-menu.feature`, `@pending` off at the close. `PcGame` grows the menu, the marks,
the Yes/No, the `BoxGraphics` → `BoxMenuGraphics` with its flags and formatted message, storing (the team shrinking,
the preview moving on) and an empty place; `PcMenuSteps` (new) defines the feature's steps, reusing speech, time and keys.

NUnit, `PcMenuTests`: a message not in the allow-list is silent; message 0 under the menu is silent; a mark toggled says
its new state; an unreadable label and an unreadable message are `MemoryUnreadable`; the window says its entry again
after the menu with the same Pokémon; the new messages in English.

By ear, criterion 9, from the launcher with NVDA, with the save in deposit mode: the menu, the marks with a toggle,
releasing cancelled, and storing up to the box question.

## 6. Steps

- [x] 1 — Hidden trace (`scripts/trace`) of every mode in §2 "Reading"; add the `BoxGraphics` chain, the flags,
  `formattedString` and their timing to `docs/implementation/pc-boxes.md`.
- [x] 2 — `PcGame` and `PcMenuSteps`; the twelve scenarios run and are red for the right reason (nothing of the menu
  heard; the window not said again; no "Vacío").
- [x] 3 — `PcScreen` and the views (menu, message, empty place): reading green in `PcMenuTests`.
- [x] 4 — Messages, `PcMenuSentence`, `PcMenuSpeech` and `PcTeamSpeech`: every scenario green, ST-68's still green.
- [x] 5 — The rest of `PcMenuTests`, the gates, and the check by ear with the user.

## 7. Open questions

None.

## 8. Decisions

- **D1** — A message's text is read already formatted from `BoxMenuGraphics.formattedString`, not built from bank 19
  and a name the core keeps: it is the game's exact text with the nickname in it, so "fue liberado" and "¡Adiós!" name
  the released Pokémon although the preview holds the next one, and no name has to be remembered across the action.
- **D2** — What is on screen is told by `isMenuOpen` and `isMessageBoxOpen`, not by the action's function pointer at
  +0x1ac: the pointers are code addresses of one ROM, the flags are the game's own record of what it drew, and kind
  (+0x97) and message id (+0x10c) stay set after they close.
- **D3** — Messages are heard by an allow-list of ids, the story's list: exactly what it covers, the same in every
  language, and "¿Continuar operaciones?" and withdraw mode stay silent as the story says.
- **D4** — The menu has its own speech, owned by the window's: the window must know when the menu goes to say its entry
  again (criterion 7), and the menu's states (marks, Yes/No, messages) are another thing than the window's cursor, as in
  ST-68's D3.
- **D5** — An empty place under the cursor is said "Vacío", our word, with no position (user, 2026-12-19): the game
  shows the Pokémon that left, and the team is already one shorter, so a position would read "2 de 1".
- **D6** — The marks' names, in the game's order (bits 0 to 5): Círculo, Triángulo, Cuadrado, Corazón, Estrella, Rombo
  (user, 2026-12-19).

## 9. Implementation

What changed against this plan while implementing, and why.

- **Where the flags are.** The trace (step 1) put the `BoxMenuGraphics` inside the `BoxGraphics` at **+0x65F4** (not
  found from the decompilation: other structures of the `BoxGraphics` hold the same two pointers). The flags, the message
  id, the text and their timing are in [pc-boxes.md](../../implementation/pc-boxes.md). The trace found no frame where
  the flags disagree with the index, kind or text, except one: for the box selector the message id and text change a
  frame before `isMessageBoxOpen`; the flag decides (D2), so nothing needed to change.
- **An empty place is only `posInParty` equal to the team's count.** The trace saw no other place past the team with the
  cursor, so a position beyond the count (not the button) is still no window (as ST-68's test of a cursor off the window).
- **Joining a message and an option.** The game's messages end their sentence ("Marca tu Pokémon." in the real game,
  "¿Liberas a este Pokémon?"): one that ends with `. ? ! :` is followed by the option as it is (`Asked`), one that doesn't
  gets a full stop (`Sentences`). The first version joined by menu kind and said ".." over the real text; found by feeding the
  traced dumps of the real game to the tool, frame by frame.
- **The step "{string} stops being spoken" checks the last time the text was said, not that it is the last thing said.**
  AC 7 and AC 8 share the same Given and When: the window says its entry again once the menu closes, so the option cannot
  be the last thing said, and AC 8 only asks that it was stopped. The silence falls after the option's last utterance.
- **The mode.** Menus and messages are read only in deposit mode (`BoxApplication` +0x48), the one the story covers; in
  the other modes the window is silent over its menu as before.
- `PcMenuSentence` holds the allow-list and the message-id constants; the labels' bank (18) is a constant there, as
  PcScreen's offsets are, because only the Spanish Platinum was traced.
- Not seen in the game, tested only with invented text: the messages of the mail, the Ball Capsule, the full box and the
  Pokémon that comes back (the story says so).

## 10. Review

Findings with source, kind, `file:line`, and what was done with each.

- `generic-standards`, `PcMenuSpeech.cs` `Same`: a message whose text stays unreadable was said as unreadable every frame, interrupting. Fixed (two unreadable texts of one id are the same message); test `AMessageThatStaysUnreadableIsSaidOnce`.
- `project-standards`, `PcScreen.cs` `ReadMenuItems`: the buffer was sized before the count was checked. Fixed.
- `project-standards`, `PcMenuView.cs`: `PcMessageView` shared its file. Moved to `PcMessageView.cs`.
- `generic-standards`, tests: no test of an impossible menu count. Added (0 and 9); the other-mode silence already had one.
- `generic-standards`, `PcScreen.Find` returns null for a frame when the preview can't be read, which stops and re-says an open menu. Not changed: it needs data the game doesn't hold; the unreadable-name case already says "can't read" in the window.
- `generic-spec` and `project-spec`, `PcMenuSpeech`: a message that changes under a menu of the same kind, and T over a menu saying only the option. Not changed: the trace shows message and menu change on one frame, and AC 2 says T says the option; AC 6's T is for messages with no menu, which are covered.
- `generic-standards`, `SpeechSteps.cs`: "stops being spoken" is looser for the older scenarios (the text need not be the last said, only silenced after its last time). Kept: the scenarios of AC 7 and AC 8 share Given and When, so the stricter reading can't hold for both.
- `generic-standards`, `PcMenuSentence`: the order of the marks' bits is ours, from the story's decision D6 and the trace (the circle's bit set by the first mark; the triangle's toggle seen as 0x02); the by-ear check covers the rest.
- `project-standards`, `PcScreen` reading and `PcMenuSentence` policy and sentences in one class each: accepted at this size (about 200 lines, one reason: the PC's reading; one: the PC's words); split when the boxes' story grows them.
- `project-standards`, the button and the empty place both have `Position == Count`: the cursor can't go from one to the other without moving (docs/implementation/pc-boxes.md), so the window's said-check on the position holds; noted here.

## 11. Retro

### Planning

- Corrections: the user chose "Vacío" with no position for the empty place, and the marks' names.
- Repeated questions: none.
- Escaped: the scenario "Closing the menu of the PC says the Pokémon again" would have passed on today's code (the entry
  was heard when the window opened); it now asks for the entry twice, and storing got two scenarios (the next Pokémon,
  the empty place), with the user's approval.
- Gates: `scripts/sanchin check`.
- Friction: the note said the released Pokémon's name couldn't be found in memory; the decompilation's
  `formattedString` holds it, and only the menu graphics' offset is left for the trace.

### Delivery

- Corrections: the user chose, before the trace ran, to read the menu only in deposit mode; by ear everything sounded right. The first by-ear note was a wish, not a fault: the window doesn't say a Pokémon's marks (ST-70 only covers the marks' menu); left for the product owner.
- Repeated questions: none.
- Escaped: a double full stop over the game's real message ("Marca tu Pokémon.."), caught by feeding the traced dumps of the real game to the tool before asking for the ear, not by the scenarios (they use text without a final stop). The menu graphics were first sought at the offset the decompilation's layout suggested and were elsewhere; the trace found them.
- Reviews: two, in parallel (generic, project): fifteen findings; one real bug (an unreadable message said every frame), three small fixes, the rest answered in the review section.
- Gates: `scripts/sanchin check`, `dotnet format`, `dotnet test`. The end-to-end suite was not run.
- Friction: the trace kit deletes its `out/` folder on every run, so dumps of earlier runs were gone when needed again; the traces were rerun. `python` exists only in WSL, so each edit script went through a file. One shared step ("stops being spoken") had to be loosened for two scenarios that share Given and When.

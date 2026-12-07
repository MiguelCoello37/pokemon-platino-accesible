# Plan — The core says the selected option of Rowan's lists (ST-09)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-09 — Hear the options of a list](../../stories/st-09-list-options.md) · **Other plans:** none; the tool and the launcher don't change (D5)

## 1. Current state

- `TextBoxSpeech` is the only thing that speaks after the start
  (`src/AccessiblePlatinum.Core/GameSession.cs:48`). A list's options have no text
  printer, so nothing says them.
- It reads the pressed buttons itself and keeps the last frame's
  (`src/AccessiblePlatinum.Core/TextBoxSpeech.cs:39`). Only A and B matter there.
- `RepeatPage` says the page on screen, also under a list
  (`src/AccessiblePlatinum.Core/GameSession.cs:37`).
- A `String` is only read from a text printer's pointer
  (`src/AccessiblePlatinum.Core/TextPrinters.cs:80`). `TextPrinters` and
  `TextBoxPlace` each have their own little-endian reads; ST-08's review left
  sharing them for the third reader, which comes now.

### How the game shows a list

Read in `pret/pokeplatinum` (commit `79f40c4`: `src/list_menu.c`,
`include/list_menu.h`, `include/string_list.h`, `include/system.h`, `src/system.c`,
`src/applications/rowan_intro/rowan_intro_app.c`):

- Every list of Rowan's speech is a `ListMenu`, created once the question's text
  printer has ended. It lives in the heap and **no static pointer leads to it**: only
  the screen that made it knows where it is.
- Rowan's screen gives its own structure to the system as the data of its VBlank
  callback, so `gSystem` points to it while the screen runs, and not during the
  keyboard for the name.
- `choiceBoxState` is 1 from the moment the list is complete until it has been
  chosen and freed.
- A list moves with the repeated buttons: held, up or down keeps moving it. At
  either end it stays; it never wraps. `pressedKeys` is only set when a button
  goes down.
- B does nothing in the first list and in the rival's names. In a Yes/No it
  answers No.

| Structure | Field | Offset |
|---|---|---|
| `System` (`gSystem`, `0x021BF87C`) | `vblankCallbackData`: the screen's structure | `0x04` |
| | `heldKeys`, `pressedKeys`, `pressedKeysRepeatable` (4 bytes each): up is `0x40`, down is `0x80` | `0x44`, `0x48`, `0x4C` |
| `RowanIntro` | `choiceBoxState` (4 bytes): 1 with a list open | `0x2C` |
| | `choiceBoxWindow`: the list's window, inside the structure | `0x30` |
| | `listMenu` (pointer) | `0x40` |
| | `choices` (pointer) | `0x44` |
| `ListMenu` | `choices` (pointer) | `0x00` |
| | `window` (pointer) | `0x0C` |
| | `count` (2 bytes) | `0x10` |
| | `listPos`, `cursorPos` (2 bytes each): the selected option is their sum, from 0 | `0x2C`, `0x2E` |
| `StringList` | one option, 8 bytes: its `String` (pointer), then its value | `0x00` |

The names `dummy2C` to `dummy2E` in `list_menu.h` suggest `listPos` is at `0x28`. It
isn't: the trace below found it at `0x2C`.

### In the user's ROM

Traced on 2026-12-07, frame by frame, with a Lua script on BizHawk 2.11.1 and the
Spanish Platinum, from the boot to the end of the rival's name. The script ran §2's
reading of the list in every frame:

- It found the six lists, and only them: the first one (3 options), boy or girl (2,
  answered once with B and once with A), the player's name (2), the rival's names
  (5) and the rival's name (2). Nothing was found at the boot, in the title
  screen, in the main menu or in the keyboard for the name.
- Every list opened with the first option selected, no text printer, and the
  question still on screen by `TextBoxPlace`'s check.
- **A press and the move it causes are seen in the same frame.** A press past
  either end is seen with the selection as it was.
- Held, up moved the selection 16 frames after the press and then every 8, with
  no new press seen.
- The four Yes/No lists were at the same address: an address doesn't tell one
  list from the next. Between two lists there were 197 frames or more with none.

The script can touch the screen: `joypad.setfrommnemonicstr("|  128,   96,    0,    0,.............T....|")`
places the touch and `joypad.set({ Touch = true })`, in the same frame, presses it.
`joypad.setanalog` doesn't move it. That opens the Poké Ball, and a save state made
then is how the agent leaves the player just after it (criterion 6).

## 2. Design

### The contract with the tool

No signature changes. `GameSession.RepeatPage()` now says the page on screen,
interrupting, and then the selected option of the list on screen, without
interrupting. An option that can't be spoken changes `WindowText` to
`SpeechUnavailable`, as a page does.

### Modules

- `LittleEndian` (new) — `UInt16` and `UInt32` from a byte array at an offset.
  `TextPrinters` and `TextBoxPlace` use it instead of their own.
  `TextPrinters.ReadPointer` moves to `MainRam.TryReadPointer`.
- `GameString` (new) — the layout of a `String`, out of `TextPrinters`:
  `static ushort[]? Read(IMemory, uint address)`, null without the integrity
  value or with a length over 1,024. `TextPrinters` uses it once it has found
  where its text starts.
- `NewPresses` (new) — reads `AddressTable.PressedButtons` once per frame and
  returns the buttons that went down since the frame before. `Buttons` (new, a
  flags enum): A, B, Up, Down, citing their source. `TextBoxSpeech.AfterFrame`
  gets the new presses as a parameter; its rules don't change.
- `AddressTable` gets `ScreenData` (`gSystem.vblankCallbackData`): `0x021BF880` in
  the Spanish Platinum, with §1's origin beside it.
- `ListMenus` (new) — the layout of a `ListMenu`.
  `static ListView? Read(IMemory, uint address)` gives its window's and options'
  addresses, the number of options, the selected one and its text
  (`GameText.Speech` over its `String`). Null when a pointer is outside main RAM,
  there are no options, the selected one is past the last, or its text can't be
  read.
- `RowanLists` (new) — where Rowan's screen keeps its list.
  `static ListView? Find(IMemory, AddressTable)`: follows `ScreenData`, checks that
  `choiceBoxState` is 1, reads the list, and accepts it only if its window is the
  one inside that same structure and its options are the ones the structure
  points to (D2).
- `ListSpeech` (new) — what is said of a list and when, with the state between
  frames.
- `GameSpeech` (new) — everything said in a supported game, in order. It owns
  `NewPresses`, `TextBoxSpeech` and `ListSpeech`. `AfterFrame()` runs the text
  boxes and then the list, so a question goes before its option; `Repeat()` does
  the same. `GameSession` holds it instead of `TextBoxSpeech`.
- `MessageId.ListOption`, with three arguments: "{0}, {1} de {2}" and
  "{0}, {1} of {2}", in the session's language.

### What is said of a list, after each frame

`RowanLists.Find` gives the list, or none. What would be said is its selected option
as `ListOption`.

1. **No list:** forget the one before. Say nothing.
2. **None in the frame before:** the list has appeared. Say the option, without
   interrupting.
3. **The option isn't the one of the frame before:** the selection moved, with a
   new press or with the button held. Say it, interrupting.
4. **The same option, and a new press** of up on the first or of down on the last:
   say it again, interrupting.

Choosing needs nothing new: no text box is being written under a list, so A or B
already counts as going on (ST-07), and the next page interrupts. `ListSpeech`
doesn't touch that.

## 3. Constitution checklist

- atdd: ok — the story's ten scenarios, plus three written first (§5)
- core-puro: ok — memory and speech through interfaces; frames arrive as calls
- adaptadores-finos: n/a — no adapter changes
- lenguaje-del-dominio: ok — "list" enters the glossary in step 1, as a kind of menu; "window" and "callback" stay inside the layout modules
- fallos-esperados-sin-excepciones: ok — a list that can't be read is no list, as for text boxes; speech that fails shows `SpeechUnavailable`
- god-module: ok — the layout of any list, where Rowan keeps his, and what is said are three modules; the buttons leave `TextBoxSpeech`
- magic-address: ok — one entry in the address table, with its origin; offsets named in their layout module, citing the decompilation and, for `listPos`, the trace
- literal-speech-text: ok — the position is `MessageId.ListOption`; the rest is the game's text

## 4. Risks

- **NVDA cuts the speech while a key is held.** It stops its speech at every key
  down, Windows' repeats included (`keyboardHandler.py`, `inputCore.py`). A player
  who holds an arrow down hears the option cut, also the last one. Tapping is
  fine, and so is a gamepad. Same cause as ST-07's D1. The user chose to leave it
  so, over saying the option again on release; T says it again.
- **The refactor under ST-07 and ST-08** (`LittleEndian`, `GameString`,
  `NewPresses`): their scenarios must stay green at each step, with no change in
  what they assert.
- **A save state loaded with another list on screen** and no frame without a list
  in between: its option interrupts instead of waiting. Accepted.
- **Cost:** two small reads more per frame; about five with a list open.

## 5. Tests

`tests/features/menus.feature`: the story's ten scenarios. Three more in the same
file, written in step 1 and added to the story's scenario delta:

```gherkin
  # ST-09: AC 1
  # Core plan D2.
  @pending
  Scenario: Another screen isn't heard as a list
    Given a list appears with the options "Vale" and "Paso", with "Vale" selected
    When the player chooses "Vale" and the game goes to a screen with no list
    Then the player has heard "Vale, 1 de 2" 1 time

  # ST-09: AC 2
  # Core plan D3.
  @pending
  Scenario: Holding the key says the option the game moves to
    Given the player is holding down
    And a list appears with the options "Vale" and "Paso", with "Vale" selected
    When the game moves the selection to "Paso" because down is still held
    Then "Paso, 2 de 2" interrupts "Vale, 1 de 2"

  # ST-09: AC 1
  # Core plan §2: the contract with the tool.
  @pending
  Scenario: An option that can't be spoken shows that speech is unavailable
    Given the speech can't speak
    When a list appears with the options "Vale" and "Paso", with "Vale" selected
    Then the tool's window shows "No puedo hablar: falta la voz"
```

### The steps

- `ListGame` (new, beside `TextBoxGame`) writes `gSystem`'s pointer, Rowan's
  structure, the list, its options and their texts, with plain numbers as for the
  rest. The other fields aren't zero, so a wrong offset doesn't pass by chance.
  It makes no frames of its own: `TextBoxGame` exposes its frame and its buttons.
- "A list appears" first ends the text printer, if there is one, and leaves the
  page on screen (`KeepPageOnScreenUnderAMenu`), as the game does. Then it updates
  the tool's window text, as the T step does.
- A press past the end, or that moves: first a frame with the buttons released,
  then the selection changes, then one frame with the button pressed. The move and
  the press are seen together, as in the trace.
- Holding: `pressedKeys` (`0x48`) goes back to 0 after the press, while `heldKeys`
  (`0x44`) stays and `pressedKeysRepeatable` (`0x4C`) comes and goes. An
  implementation that reads the wrong one fails.
- "A screen with no list": the list closes, then `gSystem` points to another
  structure with a 1 in the same place and a pointer to the old list, still in
  memory.
- "T doesn't say an option once its list has closed" starts with no text box:
  choosing closes the list and then opens one with the new page.

### Two existing steps change

Both are too weak, or too strict, for "T repeats the question and then the selected
option". ST-07's and ST-08's scenarios keep passing with them:

- "the repetition of X interrupts what was being spoken"
  (`tests/AccessiblePlatinum.Core.Acceptance/TextBoxSteps.cs:162`) asks for X to be the
  last thing said, and now the option follows. It becomes: X was said at least
  twice, and the last time interrupted.
- "the player hears X after Y"
  (`tests/AccessiblePlatinum.Core.Acceptance/TextBoxSteps.cs:170`) looks after the
  *first* Y and ignores interrupting, so saying the option before the question, or
  cutting it, would pass. It becomes: X was said after the last Y, without
  interrupting.

### Others

- `MessagesTests` passes two arguments, "the most any message takes": it passes
  three now.
- The end-to-end suite gets no scenario: it presses no keys. It must stay green.

### By ear (criterion 6)

With the user, the Spanish Platinum and the launcher built with this change:

1. A new game, with NVDA. At the first list: the question, then "Info. controles, 1
   de 3". Down twice, down once more, up to the first, up once more: each press
   says its option once, at once.
2. T there: the question and then the option.
3. B there says nothing and does nothing. Choose the third option with A: the next
   page interrupts.
4. The agent opens the Poké Ball (§1) and leaves the player just after it. The
   Yes/No of boy or girl, answered No with B and then Sí; the one of the name; the
   rival's five names; the one of the rival's name.
5. In the rival's names, an arrow held down: the list moves; with NVDA the speech
   is cut until the key is released (§4).
6. Once with NVDA closed (SAPI), the first list.

## 6. Steps

- [x] 1 — The three scenarios of §5 and their lines in the story's delta; the
  "list" glossary entry; the steps, `ListGame` and the two changed steps. With
  `ACCESSIBLE_PLATINUM_RUN_PENDING=1` the thirteen are red because no option is
  heard, and ST-07's and ST-08's are green.
- [x] 2 — `LittleEndian`, `MainRam.TryReadPointer`, `GameString`, `NewPresses` and
  `GameSpeech`, with no change in what is said: everything that was green stays
  green.
- [x] 3 — `ScreenData`, `ListMenus`, `RowanLists`, `ListOption`, and `ListSpeech`
  with rules 1 and 2.
- [x] 4 — Rules 3 and 4, and the option in `Repeat`: all green. `dotnet test` and
  `dotnet format --verify-no-changes` clean.
- [x] 5 — `stack.md`: the lists in "Hear a new game", with the checks by ear; item 2
  of ST-08's checks there says T now adds the option.
- [x] 6 — On Windows: build the launcher, the end-to-end suite green, and the
  checks by ear with the user.

## 7. Open questions

## 8. Decisions

The user approved D1, and leaving NVDA's cut with a held key as it is (§4), on
2026-12-07. The rest is the tech lead's.

- **D1** — Only Rowan's lists are read, from his screen. The alternative was to
  search the heap for any list in every frame: it would also speak lists no story
  has looked at (the bag, shops), with headers and scrolling nobody has decided
  on. `ListMenus` and `ListSpeech` serve any list; a later story adds where its
  screen keeps it.
- **D2** — The screen is recognised because its structure and its list point to each
  other, not by the address of its code. It is one address less per ROM version,
  and the trace found no false list.
- **D3** — A move is told by the selection, not by the buttons: held, the game moves
  with no new press. The buttons only tell a press past the end.
- **D4** — T with a list and no page says the option alone, without interrupting. It
  falls out of the design, the new game has no such list, and ST-13 decides it.
- **D5** — One plan: the tool already passes frames and T to the core.

## 9. Implementation

As designed, with these differences:

- **Steps 3 and 4 landed in one commit**: the four rules are a dozen lines of
  `ListSpeech`, with no reason to keep rules 3 and 4 apart.
- **`Buttons` has a file of its own**, beside `NewPresses`; `NewPresses` returns
  every button that went down, and each caller looks at those it uses (review 19).
- **`ListView` holds the option's characters**, in a file of its own, and
  `ListSpeech` decodes them, as `TextBoxSpeech` does for pages (reviews 5, 17).
- **`GameSession.RepeatPage` is `GameSession.Repeat`** now, and the tool calls it
  so: the user chose to rename it in this story (review 3). It is the one change
  in the tool, against D5; the tool built and the end-to-end suite passed.
- **The fakes write numbers through `FakeMemory.WriteUInt16/32`**, and the tool's
  window text is copied by the step that makes a list appear (reviews 6, 20).
- **The trace confirms the fake's selection**: in the user's ROM Rowan's lists
  move `cursorPos` (0x2E) and keep `listPos` (0x2C) at 0, which is what
  `ListGame` writes (review 10).
- **Reading `heldKeys` passes every scenario**, contrary to §5 ("an implementation
  that reads the wrong one fails"): new presses are the buttons that went down
  since the frame before, and a button goes down in `heldKeys` in the same frame
  as in `pressedKeys`. Reading `pressedKeysRepeatable` does fail ("Holding the key
  at the end of the list doesn't repeat the option"), and so does dropping D2's
  window check ("Another screen isn't heard as a list"): both tried on purpose.
- **The reviews ran before step 6**, so the user listened once, to the code after
  the fixes.
- **Criterion 6, the Poké Ball**: a script on a hidden, silent BizHawk loaded a
  state at the Poké Ball, touched it (§1) and saved 10 frames later in slot 2 of
  the launcher's BizHawk; the user loaded it with F2. `stack.md` still mentions the
  mouse: the user kept it (review 9).
- **Checked by ear** on 2026-12-07, with NVDA and with SAPI: the six checks of §5
  as `stack.md` lists them. Once, at the first list, the arrows read "Listo": the
  focus was in the tool's window, and two Alt+Tab fixed it. No focus code changed
  in this story; it is left for the bug lane (§11).

## 10. Review

Over `ce33444...` (steps 1 to 5; step 6 ran after). The user decided each finding on 2026-12-07; the purely internal ones (10, 14, 17 to 21) were left to the developer. Outcome after the source, kind and place.

| # | Source | Kind | Finding | Where | Outcome |
|---|---|---|---|---|---|
| 1 | generic-standards | hard | The "list" entry avoids "list menu, choice box, cursor", and code names use them. | `ListMenus.cs`, `RowanLists.cs`, `docs/glossary/list.md` | fixed: the entry says the modules that read memory keep the game's own names, to check each read against the decompilation |
| 2 | generic-standards | hard | A list that can't be read is silent, with no message. | `ListSpeech.cs:32` | justified: §3, "a list that can't be read is no list, as for text boxes" |
| 3 | generic-standards | judgement | `GameSession.RepeatPage` also says the option now. | `GameSession.cs:38` | fixed: `GameSession.Repeat`, and the tool calls it so (a rename in the tool: §9) |
| 4 | generic-standards | judgement | `TextPrinters.PointerSize` repeats `MainRam`'s. | `TextPrinters.cs:49` | justified: it is the slots' stride, not a pointer read |
| 5 | generic-standards | judgement | `ListView` lives in `ListMenus.cs`. | `ListView.cs` | fixed: a file of its own |
| 6 | generic-standards | judgement | `WriteUInt16/32` and the button masks repeated in `ListGame` and `TextBoxGame`. | `FakeMemory.cs` | fixed the writers (in `FakeMemory` now); justified the masks: plain numbers on purpose, as for every fake |
| 7 | generic-standards | judgement | Buttons are `ushort` in the tests while the core has `Buttons`. | `ListSteps.cs`, `TextBoxGame.SetButtons` | justified: the fakes never share the core's constants |
| 8 | generic-standards | judgement | `GivenThePlayerIsHoldingDown` drives `TextBoxGame` itself. | `ListSteps.cs`, `ListGame.HoldDown` | fixed: `ListGame.HoldDown` |
| 9 | generic-spec | hard | `stack.md` sends the player to open the Poké Ball with the mouse; criterion 6 gives it to the agent. | `docs/stack.md` | kept, the user's choice; for this check the agent left a save state in slot 2 (§9) |
| 10 | generic-spec | judgement | The fake never moves `listPos`: reading `cursorPos` alone passes. | `ListGame.cs` `WriteList` | justified: the trace shows Rowan's lists move `cursorPos` (0x2E) with `listPos` at 0; no list in scope scrolls |
| 11 | generic-spec | judgement | D2's check of the options is never what rejects a list. | `RowanLists.cs` (reshaped in ST-10) | justified: the case met (another screen) differs by window; the options check stays, as D2 asks |
| 12 | generic-spec | judgement | Reading `heldKeys` instead of `pressedKeys` passes. | `NewPresses.cs:25` | justified: new presses are the buttons that went down since the frame before, the same for both (§9) |
| 13 | generic-spec | judgement | No scenario for B doing nothing on an open list. | `menus.feature` | justified: not a criterion; only up and down repeat (`ListSpeech.cs:50`); by ear, check 3 |
| 14 | generic-spec | judgement | `GameString.Read` allocates before checking the length. | `GameString.cs:28` | fixed: the length is checked first |
| 15 | standards-core | hard | "Screen" (what the game is running) is used as a term and isn't in the glossary. | `menus.feature`, `AddressTable.ScreenData` | fixed: `docs/glossary/screen.md` |
| 16 | standards-core | hard | `NewPresses` takes memory it can't read as no press, silently. | `NewPresses.cs:25` | justified: ST-07's rule, moved unchanged; memory that can't be read is said at the start |
| 17 | standards-core | judgement | `ListMenus` reads the layout and also decodes the text for speech. | `ListView.cs`, `ListSpeech.cs:60` | fixed: `ListView` holds the characters; `ListSpeech` decodes them |
| 18 | standards-core | judgement | `ListSpeech` calls `RowanLists.Find`: a new screen with lists would change it. | `ListSpeech.cs` | justified: D1, the later story that reads another screen adds the finder it needs |
| 19 | standards-core | judgement | `NewPresses.Listened` holds what its callers need. | `NewPresses.cs` | fixed: no mask; each caller looks at the buttons it uses |
| 20 | standards-core | judgement | `ListGame` copies the tool's window text, as only steps do. | `ListSteps.cs` | fixed: the step does it |
| 21 | standards-core | judgement | `ListPosOffset` is called the same in every version on one trace of the Spanish ROM. | `ListMenus.cs` | fixed: the comment says only that ROM version was traced |

The project spec review found nothing beyond these.

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: NVDA cutting the speech at a key, after ST-07's D1, this time
  with a key held down.
- Escaped: the story's scenarios move the selection only with a new press, so an
  option reached by holding the key could have stayed silent; and "hears X after Y"
  would have passed with the option said before the question, or cutting it. Both
  are in §5.
- Gates: `scripts/sanchin check`.
- Friction: the decompilation's field names gave a wrong offset for the selected
  option, and only the trace showed it. Touching the screen from the script, which
  ST-08 couldn't do, took an experiment of its own; §1 keeps how.

### Delivery

- Corrections: the user asked to see the 21 review findings one by one, and
  chose two outcomes other than the recommended one (rename `RepeatPage` now;
  keep `stack.md`'s mouse). A finding put in code terms (`listPos`) wasn't
  understood: the internal ones were then left to the developer.
- Repeated questions: none.
- Escaped: the keyboard focus was found in the tool's window at the first list,
  with arrows reading "Listo" (§9); ISSUE-01's hand-over is the suspect, and no
  log could show it. Within the story, §5's claim that reading the wrong buttons
  fails held only for `pressedKeysRepeatable`.
- Gates: `dotnet test`, `dotnet format`, `scripts/sanchin check`; on Windows the
  tool, launcher and end-to-end formats and the end-to-end suite (12 of 12).
  `check` caught review line numbers that came from the diff, not the files.
- Friction: an e2e.local.json copied with a path rewrite got doubled separators
  (it still worked); the hidden run's slot save landed in `BIZHAWK_HOME`'s
  `NDS\State`, not its own folder, and was moved to the launcher's.

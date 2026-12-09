# Plan — The core says the selected option of a conversation's option list, by row and column or by position (ST-42)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-42 — Hear the option lists of conversations, in columns or longer than the screen](../../stories/st-42-conversation-lists.md) · **Other plans:** none: the tool gets no new key, and `ISpeech` already speaks and stops

## 1. Current state

- `ListSpeech` follows criteria 1 to 6 for Rowan's lists and the overworld's Yes/No, given where its list is
  (`src/AccessiblePlatinum.Core/ListSpeech.cs:18`). It always says "option, n de m"
  (`src/AccessiblePlatinum.Core/ListSpeech.cs:74`), and repeats an option only for up on the first and down on the
  last (`src/AccessiblePlatinum.Core/ListSpeech.cs:63-64`): it knows no columns and no left or right.
- `ListView` holds a count and the selected index, not rows or columns
  (`src/AccessiblePlatinum.Core/ListView.cs:6`).
- `OverworldYesNo.Find` reads the script's `ScriptManager` through `OverworldTask` and checks its `Menu`
  (`src/AccessiblePlatinum.Core/OverworldYesNo.cs:30`). `Menus` reads a `Menu`'s options, window, `ySize` and
  `cursorPos`, not its `xSize` (`src/AccessiblePlatinum.Core/Menus.cs:13-17`). `ListMenus.Read` reads a `ListMenu`
  and its true selection, traced in ST-09 (`src/AccessiblePlatinum.Core/ListMenus.cs:24`).
- `GameSpeech` runs two `ListSpeech`, Rowan's and the Yes/No; only the Yes/No stops when it closes, before the text
  boxes (`src/AccessiblePlatinum.Core/GameSpeech.cs:68-71`), and T says the page, then each list
  (`src/AccessiblePlatinum.Core/GameSpeech.cs:96-98`).

### How the game shows a conversation's option list

Read in `pret/pokeplatinum` (commit `79f40c4`: `src/scrcmd.c:1805-2010`, `src/overlay005/field_menu.c`,
`include/overlay005/field_menu.h`, `src/menu.c:225-290`, `include/script_manager.h:110`):

- A script builds a `FieldMenuManager` (`InitGlobalTextMenu` and kin) and keeps it in the `ScriptManager`'s
  `fieldMenuMan`. It then shows it one of three ways, all in the manager's own `menuWindow`:
  - `ShowMenu`: a `Menu` in one column (`xSize` 1, `ySize` the options). With 4 options or more it wraps around.
    34 maps use it.
  - `ShowMenuMultiColumn n`: a `Menu` in `n` columns. Only the Trainers' School's blackboard uses it (2 columns,
    6 options). It doesn't wrap (the manager is zeroed when made).
  - `ShowListMenu` and kin: a `ListMenu`, 8 options on screen at most, scrolling; left and right turn a page. The
    common PC menu and 10 maps use it; the longest a conversation reaches early is Veilstone Store B1F's (11).
- A `Menu` in columns numbers its options **by column**: row = `cursorPos % ySize`, column = `cursorPos / ySize`
  (`CalcCursorDrawCoords`, `TryMovingCursor`). The blackboard is Envenenado, Paralizado, Dormido in column 1 and
  Quemado, Congelado, Salir in column 2: "Envenenado" and "Quemado" side by side, as the story says.
- Choosing, or leaving with B where allowed, removes the window and frees the whole manager; `fieldMenuMan` keeps
  pointing at the freed memory, as `ctrlUI` does for the Yes/No.

| Structure | Field | Offset (from the decompilation's types) |
|---|---|---|
| `ScriptManager` | `fieldMenuMan` (pointer) | `0x10` |
| `FieldMenuManager` | `fieldSystem` (pointer) | `0x00` |
| | `menuWindow` (a `Window`, its `bgConfig` first) | `0x08` |
| | `optionsCount` (1 byte) | `0x9B` |
| | `menu` (pointer): the `Menu`, when shown as one | `0xB8` |
| | `listMenu` (pointer): the `ListMenu`, when shown as one | `0x1BC` |
| `Menu` | `template.xSize` (1 byte): the columns | `0x09` |

The `listMenu` offset follows a `ListMenuTemplate` of `0x20` bytes; ST-09's trace found the `ListMenu`'s own fields
4 bytes later than the decompilation says, so this one is the offset most likely to differ.

Traced on 2026-12-09 from the blackboard's save state (step 1, [implementation note](../../implementation/conversation-option-lists.md)):
every offset above held except `listMenu`, which the blackboard doesn't use and stays the decompilation's. Two
facts the plan had wrong or loose: the `Menu`'s byte at `0x0A` is the rows of a column (3), not the options (6;
that is `optionsCount`), and the window is told open or closed by its `bgConfig` going to 0 in the frame of the
press, as D1 says.

## 2. Design

### Modules

- `ConversationOptionList` (new, static) — `static ListView? Find(IMemory, AddressTable)`. Through
  `OverworldTask`, as `OverworldYesNo`: the task's data starts with the `ScriptManager`'s magic, and its
  `fieldMenuMan` is a manager whose `fieldSystem` is the overworld's and whose `menuWindow.bgConfig` is the
  overworld's `BgConfig` (open, not freed: D1). Then the manager's `menu`, if its template's window is the manager's
  `menuWindow`, read with `Menus`; else its `listMenu`, the same check, read with `ListMenus`. Null otherwise, or when
  anything can't be read. The two show-functions never leave both pointers set (D2).
- `Menus` — also reads `xSize`, into `MenuView.Columns`.
- `ListView` — gains `Columns` (1 for every list so far), `Rows` and `Pages` (whether left and right turn a page), and the edges the player can press towards:
  `IsAtEdge(Direction)`. One column: up on the first, down on the last, and also left on the first and right on the
  last when the list turns pages (D3); in columns, each of the four on its row or column's end. The constructor's
  current callers keep one column and `Pages: false`.
- `ListSpeech` — says `MessageId.OptionInColumns` ("{0}, fila {1}, columna {2}") when `Columns > 1`, else
  `ListOption` as now. The edge test becomes "a direction pressed, the selection unmoved, and the list at its edge
  in that direction" through `ListView.IsAtEdge`. Rowan's lists and the Yes/No keep what they do: one column, no
  pages, so left and right stay silent there.
- `GameSpeech` — a third `ListSpeech` over `ConversationOptionList.Find`; its `StopIfClosed()` beside the Yes/No's,
  before the text boxes; its `AfterFrame` after the Yes/No's; T after the Yes/No.

### Why this shape

The three ways the game shows these lists share one manager and one closing; finding the list is one module, and
how it is said stays in `ListSpeech`, which only learns columns and pages. A position "n de m" for a list in
columns was the product owner's proposal and the user chose row and column (story's retro), so the message is
new rather than a variant of `ListOption`.

## 3. Constitution checklist

- atdd: ok — `conversation-lists.feature`'s ten scenarios go red first, each because nothing is heard (step 2)
- core-puro: ok — only `IMemory` and `ISpeech`
- adaptadores-finos: n/a — the tool doesn't change
- lenguaje-del-dominio: ok — "option list" is the glossary's term; the new module says `ConversationOptionList`,
  never list menu or multichoice; the layout modules keep the game's names (`Menu`, `ListMenu`)
- fallos-esperados-sin-excepciones: ok — a list that can't be read is none, as for the Yes/No; T then says the page
  alone (ISSUE-02 already covers lists)
- god-module: ok — finding the list is `ConversationOptionList`; saying it stays in `ListSpeech`; the edges are the
  list's own knowledge, in `ListView`
- solid: ok — a third `ListSpeech` instance; `ListSpeech` doesn't branch on which list it has, only on what the
  `ListView` says (columns, pages)
- magic-address: ok — no new address; the offsets, magic and the 4-option wrap are named constants citing the
  decompilation and step 1's trace
- literal-speech-text: ok — "fila" and "columna" go in `MessageId.OptionInColumns`, in both languages

## 4. Risks

- **The offsets aren't traced**, above all `listMenu` (§1). Step 1 traces them before any code; a difference is
  written in §1's table and in `docs/implementation/`.
- **The freed manager is reused** by the next allocation. D1's checks (the overworld's `fieldSystem`, the open
  window, the `Menu` or `ListMenu` pointing back at the manager's window) make garbage unlikely to pass; step 1
  watches the frames after choosing.
- **The PC's first menu and other script lists are heard too** (Depositar, Sacar…): they are this same
  `ListMenu`. The story's out of scope means the PC's own boxes screen, which isn't a script's menu. Checked by ear
  if the user meets it.
- **A list in columns with an empty slot** (an odd count) would end on a slot with no text; no map does it today.
  `StringLists.ReadOption` finds no text there and the list reads as none.
- **The long list's ear check needs a save state near Veilstone Store B1F**: the user will play up to it (grill).
- **ST-18's Yes/No** shares `ListSpeech` and `GameSpeech`: its nine scenarios must stay green.

## 5. Tests

`tests/features/conversation-lists.feature`: the story's ten scenarios, `@pending` until step 2 removes the tag.

### The steps

- `ConversationListGame` (new, beside `OverworldYesNoGame`, implementing `IMenuGame`) writes §1's structures. In
  columns it places the scenario's options by column, so "Pan, Queso, Uvas, Nada" in 2 columns read as rows hold
  `cursorPos` 0 Pan, 1 Uvas, 2 Queso, 3 Nada. A long list writes a `ListMenu` with `listPos` and `cursorPos` whose
  sum is the selected one, and a scroll moves `listPos`.
- Closing: as the Yes/No's fake, the window's `bgConfig` goes to 0 in the frame of the press, and a page follows or
  not.
- "a conversation's option list appears in N columns with the options …", "… in 1 column with N options, of which
  the screen shows M, with X, the Nth, selected", and "the list scrolls to X, the Nth" are new; the rest reuse
  `ListSteps`, `MenuSteps` and `SpeechSteps`.

### Units

`ListViewTests` (new): `IsAtEdge` for one column, one column with pages, and 2×3 columns, every direction, as pure
logic.

## 6. Steps

- [x] Step 1 — Trace §1's offsets in the user's ROM on a hidden BizHawk, from slot 7 (the blackboard): the
  manager, its `Menu` and `xSize`, moving through both columns, choosing and coming back; then the frames after
  choosing. Write what was found in §1 and in `docs/implementation/`. The `ListMenu` offset is traced when the
  user's Veilstone save state exists; until then it stays the decompilation's.
- [x] Step 2 — Run the scenarios with `@pending`, still on; the ten scenarios (17 cases) fail because nothing is heard.
- [x] Step 3 — `ListView` columns, rows, pages and `IsAtEdge`; `Menus` reads `xSize`. All green, nothing heard changes.
- [x] Step 4 — `MessageId.OptionInColumns`; `ListSpeech` says it and uses `IsAtEdge`. Rowan's and the Yes/No's
  scenarios stay green.
- [x] Step 5 — `ConversationOptionList` and its place in `GameSpeech`; `ConversationListGame` and the new steps.
  The ten scenarios green.
- [x] Step 6 — End-to-end suite green (`dotnet test tests\AccessiblePlatinum.EndToEnd` on Windows); the user's ear
  check of criterion 7: the blackboard from slot 7, and the long list from the Veilstone save state.
  Done 2026-12-10: 21 end-to-end tests green; by ear, the blackboard and the colosseum. The long list is left to
  watch when the user reaches Veilstone (user's choice).

## 7. Open questions

None.

## 8. Decisions

- **D1** — Open is told by the manager's own window: its `bgConfig` is the overworld's while shown and 0 once
  removed, as the Yes/No's window (ST-18). The manager's `fieldSystem` and the list pointing back at its window
  guard against the freed memory being reused.
- **D2** — Which of the three ways is told by which pointer leads to a list drawn in the manager's window: the
  `menu` (one column or columns, by `xSize`) or the `listMenu`. A list in one `Menu` column and a `ListMenu` are both
  "one column" to the player: both say "n de m".
- **D3** — In a list that turns pages, left on the first option and right on the last repeat it, as up and down do;
  in lists that don't turn pages (one-column `Menu`s, Rowan's lists, the Yes/No) left and right say nothing, as the
  game does nothing (user, in the grill).
- **D4** — The long list for the ear check is Veilstone Store B1F's, 11 options; the user plays up to it and saves
  a state there (user, in the grill).

## 9. Implementation

- **Step 1 (trace, 2026-12-09).** Hidden, silent BizHawk from the blackboard's save state; see
  [conversation-option-lists](../../implementation/conversation-option-lists.md). Offsets held; `listMenu` is not
  traced. The `Menu`'s `0x0A` byte is rows, so the option count is rows × `xSize`.
- **Step 2.** `@pending` stays on `conversation-lists.feature` until the close commit (delivery.md §3.2); the
  scenarios run with `ACCESSIBLE_PLATINUM_RUN_PENDING=1`. The first run was red for the right reason: nothing but the
  tool's start-up message was heard (17 cases failed). The step "`"X" interrupts what was being spoken`" was missing and
  went into `SpeechSteps`.
- **Steps 3 to 5.** `ListViewTests` was not written: the acceptance project can't see the core's internal types and
  `IsAtEdge` is internal, so the edges are covered through the scenarios (the four edges of a list in columns, up and
  down of the others). Left and right on the first and last option of a list that turns pages (D3) have no scenario.
  `ListView` has `Columns`, `TurnsPages`, `Rows`, `Row`, `Column` and `IsAtEdge`; `MenuView` has `Columns`;
  `ListMenus.Read` takes `turnsPages`; `Buttons` gains `Left` and `Right` (the pad's `0x20` and `0x10`).
  `ConversationOptionList.Find` tries the `Menu` first and then the `ListMenu`, each only if it is drawn in the
  manager's own window.
- **Deviations.** `MenuView.Count` is the rows of a column (the option count is rows × `Columns`); `ListView.Pages`
  of the design is `TurnsPages`, set by `ListView.TurningPages()`, and only for a `ListMenu` of more than 8 options.
- **Ear check, slot 8 (2026-12-09).** The coliseum's list read "2 de 8" for its first option. Traced: its `ListMenu` has 8
  entries, two of them headings ("COMBATES PARA DOS", "COMBATES PARA CUATRO", value `0xFFFFFFFD`) that the cursor skips,
  so there are 6 options. Headings aren't counted nor positioned (`StringLists.IsHeading`, `ConversationOptionList`); two
  scenarios and a line in AC 2 were added, with the fix written before the scenarios were seen red. `ListView.TurningPages` went:
  `ConversationOptionList` builds the paged view itself. Not traced: whether headings are said when the cursor passes them.
- Gates: `scripts/check --no-pending` green (1194 passed; the skipped are other stories' `@pending` scenarios and this
  one's), format ok, sanchin ok.

## 10. Review

Two reviews over the diff from `main`, each by a sub-agent (spec and standards). No hard findings. The user chose to
decide the internal ones to the developer (2026-12-09).

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| 1 | spec | judgement | `ConversationOptionList.ReadListMenu` | Every `ListMenu` turned pages, so left and right repeated the option in a list that fits the screen, where the game does nothing. | Fixed, user's choice: only a list of more than 8 options (the game's most shown) turns pages; `ListMenus.Read` no longer knows it, `ListView.TurningPages()` does. The number shown is not traced. |
| 2 | standards | judgement | `ListView.Rows` | Division by zero with `Columns` 0 or `Count` below `Columns`. | Fixed: `Rows` is at least 1. |
| 3 | standards | judgement | `ListMenus.Read(turnsPages)` | The memory reader knew a navigation rule. | Fixed with 1. |
| 4 | spec | judgement | AC 4, D3 | No scenario for left on the first and right on the last option of a long list. | Recorded: scenarios are the product owner's; the behaviour is in `ListView.IsAtEdge`, unchecked by a test. |
| 5 | spec | judgement | plan §9 | `MenuView.Count` now means rows per column; `ListView.Pages` became `TurnsPages`. | Recorded in §9. |
| 6 | spec | judgement | story AC 3 | No scenario moves the selection while the question is still being spoken. | Accepted: same interrupting path. |
| 7 | spec | judgement | `ConversationListGame` | `shown` only places `listPos`; the long-list scenarios rest on the untraced `listMenu` offset. | Kept; the ear check of AC 7 covers it. |
| 8 | standards | judgement | `ListView.IsAtEdge`, `ListSpeech.Say` | `ListView` depends on `Buttons`; the edge rule and the message choice branch on `Columns`. | Left: a new layout would be the next story's to generalise. |
| 9 | standards | judgement | `ConversationOptionList.Find` | The script manager preamble repeats `OverworldYesNo.Find`. | Left for a later cleanup. |
| 10 | standards | judgement | `ConversationOptionList.ReadMenu` | Maps a `Menu` to a `ListView` itself. | Left. |
| 11 | standards | judgement | `ConversationListGame/Steps` names; writers repeated from `OverworldYesNoGame` | The glossary says "option list", not "list"; 246 lines. | Left. |
| 12 | standards | judgement | `Find` | A freed manager reused without being zeroed could show a stale `Menu` before a real `ListMenu`. | Not settled: needs a trace of a shop. Recorded as a risk to watch by ear. |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the plans of ST-24, 25, 26, 29 and 30 still cited `PlaceSpeech.cs`, which ST-35 deleted; the pre-push
  gate blocked the claim until they were fixed.
- Gates: `scripts/sanchin check`.
- Friction: the long list of the ear check is far beyond the user's game; the user will play up to it.

### Delivery

- Corrections: the user chose to close with the ear check of the blackboard and the colosseum only, leaving the long list of Veilstone to watch when they reach it.
- Repeated questions: none.
- Escaped: none after the reviews.
- Gates: `dotnet test`, `dotnet format --verify-no-changes`, `scripts/sanchin check`, the end-to-end suite (21 green).
- Friction: the launcher was rebuilt from `main` while the story was in progress, which replaced the player's build from the worktree and silenced the lists until it was rebuilt from there; build the launcher from the worktree of the story being checked by ear.

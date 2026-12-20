# Plan — the core says the battle Bag's three screens (ST-72)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-72 — Hear the Bag in a battle and choose an item](../../stories/st-72-battle-bag.md)

## 1. Current state

- Nothing reads the battle Bag. While it is open the battle's subscreen pointer points to it, not to a
  `BattleSubscreen`, so `BattleSubscreen.Find` (`src/AccessiblePlatinum.Core/BattleSubscreen.cs:57`) is null and the
  actions menu says nothing (traced).
- The screen in memory, traced on 2026-12-20: [the battle's Bag](../../implementation/battle-bag-screen.md). It is
  found through the battle (`BattleSystem` +0x19C) and its context pointing back to it; `BattlePartyTask`
  (`src/AccessiblePlatinum.Core/BattlePartyTask.cs:38`) finds the switch screen through the task list instead.
- `BattleSwitchSpeech` (ST-69) is the closest model: a screen of buttons with a cursor, a message that
  `TextBoxSpeech` says, `Silence()` once on closing. `BagSentence` (`src/AccessiblePlatinum.Core/BagSentence.cs:22`)
  says the Bag's pocket with its count and an entry with its quantity and position (`BagItemsCount`, `BagOneItem`,
  `BagUnits`, `BagOneUnit`, `ListOption`). `ItemWords` (`src/AccessiblePlatinum.Core/ItemWords.cs:19`) reads an
  item's name and description from the ROM; `MoveWords.GoBack` (`src/AccessiblePlatinum.Core/MoveWords.cs:51`) is the
  arrow's word.
- The message of an item that can't be used is a text printer at the battle's speed in the Bag's own box, as the
  switch screen's is; `TextBoxSpeech` (`src/AccessiblePlatinum.Core/TextBoxSpeech.cs:89`) says that one and holds
  its page.

**The tool doesn't change**: T is already `Shortcut.RepeatPage`.

## 2. Design

### Finding and reading the screen

- `BattleBagScreen.Find` (new, static) returns a `BattleBagView`, or null: the pointer at `BattleSystem` +0x19C
  whose +0x00 is a context whose +0x00 is the battle on screen, with a state in the table below.
  - **What is shown**, from the state (+0x114A) and the screen (+0x114C): the first screen (1, 0); a pocket (2, 1);
    an item's sheet (3, 2); a message over the sheet (9 and 10); neither (0, 4 to 8, 11, 12: setting up, changing,
    a button being pressed, the catching tutorial); closing (13, 14). Another pair is no view.
  - **The cursor**, through the pointer at +0x34: whether it shows (+0x08) and its position (+0x09). A position out
    of the screen's range is no view.
  - **The pocket** (+0x114D, 0 to 3), its item count (+0x114F + pocket) and last page (+0x1154 + pocket); its page
    (context +0x2C + pocket); the six items of the page from +0x3C (pocket × 36 + page × 6 + place, 4 bytes:
    number, quantity), and on a sheet the item at the context's place (+0x27 + pocket).
  - **The item used last**: context +0x20, 0 none.
- The view holds plain numbers; the words come in the sentence.

### What is said

- `BattleBagWords` (new; `BattleBagTexts` in `RomTable`): bank 2 — "Usar" (entry 31) and the label of the item used
  last (entry 8). Names and descriptions through `ItemWords`, the arrow through `MoveWords.GoBack`.
- `BattleBagSentence` (new), from the messages:

| New `MessageId` | es | en |
|---|---|---|
| `BattlePocketRecoverHpPp` | Restaurar PS y PP | HP and PP restore |
| `BattlePocketRecoverStatus` | Curación estados | Status healers |
| `BattlePocketPokeBalls` | Poké Balls | Poké Balls |
| `BattlePocketBattleItems` | Objetos de combate | Battle items |
| `LastUsedItemNone` | ninguno | none |
| `PreviousPage`, `NextPage` | Página anterior, Página siguiente | Previous page, Next page |
| `Unavailable` | {0}, no disponible | {0}, unavailable |
| `PageOfPages` | Página {0} de {1} | Page {0} of {1} |
| `BattleBagEmptyPlace` | Vacío | Empty |

  The pocket's heading is `BagItemsCount` or `BagOneItem` (0 is plural, "0 objetos"); an entry is the name, `BagUnits`
  or `BagOneUnit`, and its place in the whole pocket (`ListOption`, page × 6 + place + 1 of the count); an empty
  place is `BattleBagEmptyPlace` with no position; the sheet is the name and quantity, the description, then the
  selected button. The last-used button joins the game's label and the name, or `LastUsedItemNone`. The pocket names
  are the project's words, said whole (as ST-27's, and the story's criterion 2).
- `BattleBagSpeech` (new), keeping the view of the last frame shown:

| Frame | Said, interrupting |
|---|---|
| The first screen appears (after no Bag) | its selected button |
| The first screen comes back from a pocket | its selected button |
| A pocket appears from the first screen | the heading, then the selected entry, as one sentence |
| A pocket comes back from a sheet opened in it | the selected entry |
| A pocket appears from the sheet of the item used last | the heading, then the selected entry (D4) |
| The same pocket on another page | "Página n de m" only (the cursor stays on the page button) |
| A sheet appears | name, quantity, description and button |
| A sheet comes back from a message | its selected button |
| The cursor moves on any screen | the new button or entry |
| A message | nothing: `TextBoxSpeech` says it |
| Closing, or the Bag gone | `Silence()` once; nothing is kept |

  The speech keeps whether the sheet on screen was opened from the first screen (the button of the item used last)
  or from a pocket, to tell the two ways back apart. "Neither" frames keep the last view, so a press's animation
  (state 11) and a page being changed (state 7) don't count as a change. A press that
  doesn't move the cursor changes nothing, so nothing is said. With the cursor hidden (the Bag opened by touch, out
  of scope) the screen is said without its selection, and the key that shows it says the selection, as ST-69's D3.
  `Repeat()`: the selected button or entry; over a message, the page; nothing when closing or gone.
- `GameSpeech`: `BattleBagSpeech.AfterFrame` beside the switch screen, before the text boxes; `Repeat` asks it
  before the actions menu.

## 3. Constitution checklist

- atdd: ok — the story's scenarios
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "battle Bag", "pocket" and "touch screen" are in the glossary; the reading keeps the
  game's `BattleBag`
- fallos-esperados-sin-excepciones: ok — a screen that can't be read is no screen; a word that can't is
  `MemoryUnreadable`
- solid: ok — new modules; `GameSpeech`, the composition point, and `RomVersions` are edited
- god-module: ok — reading, words, sentences and what is said are apart
- magic-address: ok — offsets, states and positions named and cited from the implementation note
- literal-speech-text: ok — message ids; item names, descriptions, "Usar", the label and the arrow are the game's

## 4. Risks

- **Not traced: the item used last, the message, closing by using an item.** They come from the decompilation; the
  layout around each was traced. The check by ear in slot 3 covers all three.
- **Freed memory reused.** Closing frees the Bag and, eight frames later, a `BattleSubscreen` is at the same address
  (traced). `Find` tells them apart by the context pointing back to the battle, and checks the state and every
  index, as ST-69's; `BattleSubscreen.Find` already fails on the Bag.
- **A double battle**: one Bag at a time, for the Pokémon choosing; the item used last is the bag cursor's, shared.
  Traced only on its first screen, its empty pocket and its pages.
- **The label of the item used last** is read from the ROM; its Spanish words are checked in step 3 against the
  story's "Último objeto usado".

## 5. Tests

The scenarios of `tests/features/battle-bag.feature` (`@pending` off at close), with:

- `BattleBagGame` — the battle with its subscreen pointer on a `BattleBag`, its context, the four pockets' items,
  counts and pages, the cursor, the states, the item used last, and a message printer in the Bag's box; the other
  bytes not zero.
- `BattleBagSteps` — reusing the steps of speech, keys and text boxes.

NUnit, `BattleBagTests`: no screen with another battle, a state or a cursor out of range; a press's animation says
nothing; a page being changed (state 7) says nothing until the page is shown; a hidden cursor; going round; a pocket
from a sheet opened in it says only the entry; a `BattleSubscreen` at the Bag's address is no Bag; closing silences
once; an unreadable item name says `MemoryUnreadable`; the new messages in English.

By ear, criterion 13, with the user's slot 3 (check what it holds first): the double battle against trainers, as the
criterion lists it. "Curación estados" holds 7 items there (traced), so its pages can be heard too.

## 6. Steps

- [x] 1 — `BattleBagGame` and `BattleBagSteps`; the scenarios run and are red because nothing is said.
- [x] 2 — `BattleBagScreen` and `BattleBagView`: the states, the cursor, the pockets, the page, the item used last.
- [x] 3 — `BattleBagTexts`, `BattleBagWords`, the messages and `BattleBagSentence`.
- [x] 4 — `BattleBagSpeech` and `GameSpeech`: every scenario green (the `@pending` tag comes off at the close).
- [x] 5 — `BattleBagTests`, the implementation note's untraced rows, and the check by ear with the user.

They fit the 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — The Bag is found through the battle's subscreen pointer, not the task list: it points to the Bag while
  it is open (traced), and needs no walk.
- **D2** — The pocket names are message ids, said whole; "Usar", the label of the item used last, item names and
  descriptions are the game's.
- **D3** — Opening the Bag interrupts what was being spoken, as choosing a pocket or an item does: what it replaces is
  the actions menu's option.
- **D4** — The pocket reached from the sheet of the item used last is said as a chosen pocket, heading and entry
  (the story's criterion 11, as the product owner settled it after the first planning); a pocket reached from a sheet
  opened in it says only the entry.

## 9. Implementation

Built as planned, with these deviations:

- The pocket "Poké Balls" reuses `PocketPokeBalls` (same words); only the three other pockets got new messages.
- `BattleBagGame.AppearPocket` opens on place 0 and moves to a page button with a press, as the game does: a
  scenario that starts on a page button would otherwise say the heading with it, which the game never does.
- The step "the player chooses it and the game writes …" is now one binding in `BattleMessageSteps`, shared by the
  switch screen and the Bag (two bindings of one text are ambiguous).
- The fake text printer learned the hyphen (0x01BE) for "Leche Mu-mu"; `GameText` already read it.
- Traced per frame on 2026-12-20 (docs/implementation/battle-bag-screen.md): closing by using an item goes straight
  to state 14 and the Bag is gone thirteen frames later. Neither the item used last nor the can't-use message could
  be reached in slot 3: a ball thrown at a trainer's Pokémon sets no item used last, and no item there can be refused.
- `RomTable`'s constructor gained `battleBagTexts`. A frame whose state or screen is outside the table is `Neither`, one
  with a pocket or cursor out of range is `Unreadable`; neither forgets the screen, as ST-69's.

## 10. Review

Four reviews over the first commit: the generic one (standards, spec) and the project's (standards-core, spec). Every finding
was internal, none changes what the player hears; the user asked me to decide them (2026-12-20).

- **generic-spec** — the first frame of a new screen could carry the old screen's cursor. *Traced, not a defect*: per
  frame, from the pocket to the sheet and back the cursor is already the new one when the state shows the screen
  (docs/implementation/battle-bag-screen.md).
- **generic-spec** — the message of an item that can't be used was never traced. *Kept for the ear*: slot 3 holds no
  item the game refuses (§9).
- **generic-spec** — hidden-cursor branches aren't in the story. *Justified*: decision D3 of ST-69, the same here; a Bag
  opened by touch shows no cursor.
- **generic-spec** — `_sheetFromLastUsed` after `Forget()`, a reopened pocket landing on another page, T over the frames
  between screens, and a message's speech when closing from it. *Justified*: the Bag starts from no previous view on
  its first screen, so the flag is always set again; T between screens is ST-69's; the message's speech is
  `TextBoxSpeech`'s and goes to the ear.
- **generic-standards** — `PocketName` maps any other number to the battle items. *Justified*: `BattleBagScreen` rejects a
  pocket of 4 or more before any sentence sees it.
- **generic-standards** — `EndsASentence` duplicates `PcMenuSentence`'s. *Justified*: they differ on purpose (the PC's
  also takes ":" because it ends a question about a menu).
- **generic-standards** — `BattleBagView` takes ten arguments and its cursor means three things by screen; the speech
  holds three screens' rules; `BattleBagWords` mostly delegates; `RomTable` grew to fifteen. *Not changed*: the same
  shape as ST-69's, a trend for a later architecture story rather than this story's defect.
- **standards-core (hard, interfaces)** — `BattleBagSentence` took the whole view for one or two of its fields.
  *Fixed*: `FirstButton`, `Page`, `Sheet`, `Heading`, `LastUsed` and `PageButton` take what they use; `PocketEntry` and
  `Opening` keep the view, as they use four fields.
- **standards-core (hard, open/closed)** — `BattleMessageSteps` branches on which screen is on. *Justified*: two screens
  share the step; a third becomes a list when it exists.
- **standards-core (magic-address)** — loose literals in `BattleBagScreen`. *Fixed*: named (state index, cursor
  bytes, quantity offset, the last-used item's length).
- **standards-core** — the glossary didn't say "first screen". *Fixed*; the pockets' order there is the screen's reading
  order, kept.
- **standards-core (judgement)** — `TheNewMessagesAreSaidInEnglishToo` pins table text; `BattleBagGame` has three reasons
  to change. *Justified*: the message test is the project's way of checking a language's table, and the fake keeps its
  own plain numbers like every fake.
- **spec** — the previous page button on a one-page pocket has no scenario of its own; "Objetos de combate, 4 objetos"
  isn't shown as heard. *Justified*: the same code path as the next page button and the pocket heading, covered by the
  scenarios of criteria 6 and 4.
- **spec** — "An item that can't be used says why" holds its first Then without the change (the text boxes say it); only
  the sheet coming back is new. *Justified*: the scenario is the story's; the second Then guards the Bag.
- **spec** — step 4's text said "without `@pending`" and the tag stays until the close. *Fixed*: the step says so.
- **spec** — deviations not recorded: `RomTable`'s constructor gained `battleBagTexts`; a frame outside the table is
  `Neither` and one out of range is `Unreadable`, neither forgets the screen. *Fixed*: recorded in §9.

## 11. Retro

### Planning

- Corrections: the story said going back from the sheet of the item used last leads to the first screen; the game
  leads to the pocket. The check by ear named slot 3, which has no pocket of two pages, no empty pocket and no item
  that can't be used; and the entry after a page change can't happen with the keys. Sent back to the product owner
  (the user chose it), who settled all three; the open question closed from the corrected criterion 11, with no
  further question to the user.
- Repeated questions: none.
- Escaped: the story was refined from the decompilation's pages and item used last, but the sheet's way back was
  not read.
- Gates: `scripts/sanchin check`.
- Friction: the trace kit answered everything the save holds in one run; the Write tool refuses the scratchpad on
  this share, so scripts there go through a heredoc.

### Delivery

- Corrections: none from the user. The review found only internal points, decided by the developer and recorded in §10.
- Repeated questions: none.
- Escaped: the fake printer had no hyphen ("Leche Mu-mu"), found only when the scenario ran; the shared "game writes"
  step was bound twice. Both surfaced at the first green run.
- Check by ear (criterion 13), 2026-12-20, slot 3: the user heard the first screen, the pockets, the pages, the sheets
  and the way back, and answered "Todo bien". Not heard: the can't-use message (slot 3 holds no item the game
  refuses); the item used last was checked with a status healer the player still held several of.
- Gates: `scripts/sanchin check`, `dotnet format --verify-no-changes`, `dotnet test`.
- Friction: three hidden traces settled the stale-cursor and closing questions before the ear check; the Write tool
  refuses scratchpad paths on drive letters, so temporary files went inside the worktree.

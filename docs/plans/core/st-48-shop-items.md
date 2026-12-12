# Plan — The core says the clerk's menu and the items on sale (ST-48)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-48 — Hear a shop's menu and the items on sale](../../stories/st-48-shop-items.md) · **Other plans:**
[tool](../tool/st-48-shop-items.md), which binds N

## 1. Current state

- A shop is silent but for the clerk's messages, which the text boxes say. Its menu is the shop's own, not a
  conversation's option list: `ConversationOptionList.Find` (`src/AccessiblePlatinum.Core/ConversationOptionList.cs:32`)
  asks the running task's data for a script's manager, and in a shop that data is the `ShopMenu`.
- `OverworldTask.TryFind` (`src/AccessiblePlatinum.Core/OverworldTask.cs:25`) already gives that data.
- `Menus.Read` (`src/AccessiblePlatinum.Core/Menus.cs:21`) and `ListMenus.Read`
  (`src/AccessiblePlatinum.Core/ListMenus.cs:24`) read the shop's menu and list as they are.
- `ListSpeech` (`src/AccessiblePlatinum.Core/ListSpeech.cs:42`) says an option and its position, again past an end, and
  `StopIfClosed` stops it; `GameSpeech.AfterFrame` uses it for the Yes/No (`src/AccessiblePlatinum.Core/GameSpeech.cs:74`).
- `GameSpeech.Repeat` (`src/AccessiblePlatinum.Core/GameSpeech.cs:91`) knows nothing of a shop.
- `ItemWords` (`src/AccessiblePlatinum.Core/ItemWords.cs:19`) reads a description only for a `BagList`. Nothing reads an
  item's price or the player's money.
- `Shortcut` (`src/AccessiblePlatinum.Core/Shortcut.cs`) has no key for the money.

The shop's memory, its states and the ROM's prices:
[the shop in memory and in the ROM](../../implementation/shop-menu.md).

## 2. Design

### The shop

- `ShopScreen` (new, static) — the layout of the note. `Find(IMemory, AddressTable)` gives a `ShopView` when the running
  task's data has the overworld's BgConfig, `martType` 0, a state up to 20 and a trainer in main RAM; null otherwise.
- `ShopView` (new) — the money, the state, and, from them:
  - `ClerkMenu`, a `ListView` or null: only in state 1, when `choiceMenu` is drawn in `windows[0]` and has 3 rows.
  - `OnSale`, a `ShopList` or null: only in state 4, when `listMenu` is drawn in `windows[0]` and has the items plus one.
    It holds the `ListView` and the selected entry's item number, null for the entry that leaves.
- The three checks (the task's data, the window and the state) stand for the missing magic number.

### The words

- `ItemPrices` (new) — the price of an item from the cartridge, by `RomArchive`: file 377 (new in `RomTable`, as
  `itemDataFile`), and the member of the note's rule.
- `ItemWords` — takes the item's number: `Description(int item)`. The Bag's entry that closes keeps its own method.
- `ShopSentence` (new) — from the messages, with `Sentences` and `ListOption` for the rest:

| Message | Spanish | English |
|---|---|---|
| `Money` | "Tienes {0} pokédólares" | "You have {0} Pokédollars" |
| `ItemOnSale` | "{0}, {1} pokédólares" | "{0}, {1} Pokédollars" |

  A TM is "MT38 Llamarada", with the Bag's `BagTm` and the same first TM, 328, which moves where both use it. The entry
  that leaves is the list's own text, with no price. A price that can't be read is said as `MemoryUnreadable`.

### What is said

- `ShopSpeech` (new) — keeps the view of the last frame, as `BagSpeech` does.
  - The list, where there was none, and not coming from buying (states 5 to 11): the money and the entry. Coming from
    buying: the entry (D2).
  - Another entry selected, or up on the first or down on the last: the entry.
  - No list, and one in the frame before: `Silence()`.
  - Everything of a selection or a press interrupts; the list's first sentence too.
  - `Repeat()`: the selected item's description, interrupting; nothing on the entry that leaves; `MemoryUnreadable` when
    it can't be read.
  - `Money()`: with the list on screen, the money, interrupting; otherwise nothing.
- The clerk's menu is a `ListSpeech` over `ShopScreen.Find(...)?.ClerkMenu`, as the Yes/No: it doesn't interrupt on
  appearing, and `StopIfClosed` stops it (D1).
- `GameSpeech`: both run before the text boxes, so a stop never cuts the clerk's next message. `Repeat` gives the
  description with the list on screen, and otherwise adds the clerk's menu after the page, as for the other lists.
- `Shortcut.Money` (new) — `GameSession.Press` passes it to `GameSpeech.Money`; its summary says it. The contract with the
  tool is this value alone.

## 3. Constitution checklist

- atdd: ok — the story's twelve scenarios
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`
- adaptadores-finos: n/a — in the tool's plan
- lenguaje-del-dominio: ok — "shop" and "clerk" go to the glossary; the layout module keeps the game's names
- fallos-esperados-sin-excepciones: ok — a shop that can't be read is no shop; a price or a description that can't is said as `MemoryUnreadable`
- god-module: ok — where the shop is, its sentences, its prices and when it speaks are separate modules
- solid: ok — new modules and a new shortcut; `GameSpeech` and `GameSession`, the composition points, are edited
- magic-address: ok — offsets and states named and cited; the NARC's file in the version's table
- literal-speech-text: ok — message ids; names, descriptions and the entry that leaves are the game's text

## 4. Risks

- **No magic number.** Another screen's data could pass the first check; the window and state checks make a false
  list or menu unlikely.
- **Another ROM version** has its own file numbers and may move the `ShopMenu`'s fields: only the Spanish one was traced.
- **The Veilstone counters and the herb shop** weren't traced; they start the same shop (`src/scrcmd_shop.c`).
- **Buying and selling** are silent but for the messages until ST-49 and ST-50.

## 5. Tests

The twelve ST-48 scenarios of `tests/features/shop.feature`, with two new files:

- `ShopGame` (an `IMenuGame`) — the shop's task, its `ShopMenu`, menu, list and trainer, with the numbers plain as in the
  others; `FakeRom` gets the item data archive and the descriptions.
- `ShopSteps` — reusing the steps of speech and of the keys.

NUnit, `ShopTests`: no shop with another `martType`, state, window or BgConfig; no price with an unreadable ROM, said as
`MemoryUnreadable`; the member of an item before 113 and after 134; the new messages in English. What no scenario
reaches: T says nothing on the entry that leaves (criterion 7); N interrupts (criterion 8) and says nothing walking
(criterion 9); T says nothing of the list once it closed (criterion 10).

By ear, criterion 11, from the launcher with NVDA, from the save state in slot 1 (a Poké Mart's counter, in the game of
2026-12-11):

1. The greeting, then "Comprar, 1 de 3"; down and up through the menu.
2. Buy: the money and the first entry. Down to the end and once more, up to the top and once more.
3. T on an item and on the entry that leaves. N: the money.
4. Z: silence, the clerk's message and the menu. N: nothing. Leave.

## 6. Steps

- [x] 1 — `ShopGame` and `ShopSteps`; ST-48's scenarios run and are red because nothing of the shop is heard.
- [x] 2 — `ShopScreen`, `ShopView`, `ShopList` and the clerk's menu in `GameSpeech`: its three scenarios green.
- [x] 3 — `ItemPrices`, the messages, `ShopSentence` and `ShopSpeech`: the list's scenarios green.
- [x] 4 — T, `Shortcut.Money` and N: every scenario green.
- [x] 5 — The glossary, `stack.md` (the checks of §5), and the tool's plan. On Windows: the tool and the launcher built,
  the end-to-end suite green, and the checks with the user.

They fit the 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — The clerk's menu is one more `ListSpeech`: it behaves as the Yes/No does, and criteria 1 and 2 ask for the same.
- **D2** — The money is said when the list is opened from the clerk's menu, not on the way back from buying, which
  ST-49 asks to say without it.
- **D3** — Prices come from the cartridge: the game keeps in memory only the selected item's, once chosen.
- **D4** — The member of an item's data is a rule (`n`, or `n - 22` from 135), not the game's table in memory: the rule
  needs no new address and was checked against the prices on screen.

## 9. Implementation

As designed, with these additions:

- `ShopList` has its own file, and the TMs' and HMs' first items moved to `ItemNumbers`, used by `BagSentence` and
  `ShopSentence`.
- `ItemWords` has `Description(int item)` and, for the Bag's entry that closes, `CloseBagDescription()`.
- `ShopGame` is registered in the suite's menus as "clerk's menu", so the shared menu steps act on it.
- `SpeechSteps` also takes "the player has not heard", the words of criterion 10's scenario.

## 10. Review

Generic review (Standards and Spec, by sub-agents) and then the project's, over the branch against `main`.

| Source | Kind | Finding | Outcome |
|---|---|---|---|
| generic-standards | judgement | No test of the way back from buying (D2) | fixed: `ShopTests` |
| generic-spec | judgement | No test of a list drawn in another window (§5) | fixed: `ShopTests` |
| generic-spec | judgement | No test that items 113 to 134 have no price (§5) | fixed: `ShopTests`; before and after the gap are the scenarios' items |
| generic-standards | judgement | `GameSession`'s summary of T didn't name the shop's list | fixed |
| generic-standards | judgement | The TM label is written in `BagSentence` and `ShopSentence` | kept: the Bag's also tells HMs apart, which shops don't sell |
| generic-standards | judgement | The shop is read twice a frame, for the list and for the clerk's menu | kept: the `ListSpeech` seam, as the Yes/No (D1) |
| generic-spec | judgement | The way back from buying assumes states not traced | left to ST-49, which traces them |

The project's review (`core`, `tool` and spec) added no finding.

## 11. Retro

### Planning

- Corrections: the user changed the money key from M to N, as M is the DS microphone in BizHawk.
- Repeated questions: none.
- Escaped: criteria 7 to 10 have parts no scenario reaches; the plan covers them with unit tests.
- Gates: `scripts/sanchin check`.
- Friction: none; the save state in front of a clerk and dumps of Main RAM settled the layout in one trace.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: none; the by-ear check on the real game found nothing wrong.
- Gates: `scripts/check` runs the `@pending` scenarios of other stories by default, so it fails on them; `scripts/check --no-pending` is the run that matches the pre-push one.
- Friction: the story's scenarios passed on the first green run; the review found only missing tests, not behaviour.

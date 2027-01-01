# Plan — The core says the quantity, the total and the Yes or No of a purchase (ST-49)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-49 — Buy in a shop, hearing how many and for how much](../../stories/st-49-shop-buy.md) · **Other
plans:** none; T and N are already bound by the tool

## 1. Current state

- `ShopScreen.Find` (`src/AccessiblePlatinum.Core/Items/ShopScreen.cs:37`) reads the clerk's menu in state 1 and the list in
  state 4. Nothing reads the quantity, the Bag or the shop's Yes or No. `ShopView.IsBuying`
  (`src/AccessiblePlatinum.Core/Items/ShopView.cs:22`) covers states 5 to 11.
- `ShopSpeech` already stops the list when it goes and, coming back from buying, says the entry without the money
  (`src/AccessiblePlatinum.Core/Items/ShopSpeech.cs:33`). N needs the list on screen (`:66`), and so does T (`:62`).
- The clerk's messages of a purchase are written by text printers (`src/overlay007/shop_menu.c`): the text boxes say
  them, and T repeats the page (`src/AccessiblePlatinum.Core/GameSpeech.cs`). The quantity, the total and what is
  in the Bag are drawn with no printer slot.
- The clerk's menu is a `ListSpeech` over the shop (`src/AccessiblePlatinum.Core/GameSpeech.cs`).

The shop's memory: [the shop in memory and in the ROM](../../implementation/shop-menu.md). From the decompilation:

- State 5 writes the question; state 6 draws the quantity screen and takes input. With no money for one, or (from 6)
  no room, the clerk answers and the state goes to 10.
- `sub_0208C15C` (`src/unk_0208C098.c`): up and down change `itemAmount` by one and go round between 1 and
  `itemAmountMax`; left and right by ten and stop at the ends.
- State 7 writes the confirmation; state 8 is a Yes or No in `choiceMenu`, in its own window on the overworld's
  BgConfig, with no going round.
- State 9 writes the thanks and then charges; state 10 waits for A or B; state 11 is the free Premier Ball.

## 2. Design

### The shop

- `ShopScreen` also reads:
  - In state 6, a `ShopQuantity`: from `ShopMenu` `0x246`, the item, the amount, the most (2 bytes each) and, at
    `0x24C`, the price (4). The total is amount × price (D1). Null when the amount or the most is out of 1 to 99, or
    the amount over the most.
  - How many are in the Bag: `destInventory` (`0x210`, a pointer) is the `Bag`, `0x770` bytes of item and quantity
    pairs (`include/bag.h`); each item is in one pocket only, so the whole block is searched (D2). Not found is 0; a
    Bag that can't be read leaves the count null.
  - In state 8, the Yes or No: a `Menu` with 2 options whose window is drawn on the overworld's BgConfig, as
    `OverworldYesNo` checks.
- `ShopView` — `ClerkMenu` becomes `Menu`, the menu the shop has open: the clerk's or the Yes or No; the states keep
  them apart. New: `Quantity`.

### The words

| Message | Spanish | English |
|---|---|---|
| `InBag` | "En la mochila: {0}" | "In Bag: {0}" |
| `QuantityTotal` | "{0}, {1} pokédólares" | "{0}, {1} Pokédollars" |

`ShopSentence.Quantity` is the second; `ShopSentence.QuantityOpening` joins both with `Sentences`. A count that can't be
read makes the opening `MemoryUnreadable`.

### What is said

- `ShopSpeech.AfterFrame`:
  - A quantity where there was none: the opening, without interrupting, after the question.
  - Another amount: the quantity and total, interrupting.
  - A new press that can't change it (up or down with the most at 1, left at 1, right at the most): the same,
    interrupting (D3). `PressPastAnEnd` tells it from the ends the amount is at.
- `ShopSpeech.OnScreen` — with the list on screen or while buying: the keys ask the screen shown
  ([ST-96](st-96-screens-by-registering.md)), so N, `Amount()`, says the money in both. What
  is given to `StopWhenGone` stays the list alone, or choosing an item would no longer stop its description.
- `ShopSpeech.Repeat()` — `ShopSpeech` takes the text boxes. With the quantity on screen it says the page, which gives
  the question, and then the opening, without interrupting. In the Yes or No, and with a message of the clerk's, it
  answers null, and the page and the option lists are said. The list's stays as it is.
- The Yes or No is the clerk menu's `ListSpeech`, over `Menu`: no interrupting on appearing, pressing past an end says
  the answer again, and it stops when it closes (D4).

## 3. Constitution checklist

- atdd: ok — the story's nine scenarios
- core-puro: ok — only `IMemory` and `ISpeech`
- adaptadores-finos: n/a — the tool doesn't change
- lenguaje-del-dominio: ok — "quantity" and "clerk"; the layout module keeps the game's names
- fallos-esperados-sin-excepciones: ok — a quantity out of range is no quantity; a Bag that can't be read is said as
  `MemoryUnreadable`
- god-module: ok — reading, sentences and timing stay in their modules
- solid: ok — `ShopQuantity` is new; the shop's modules are edited, and in `GameSpeech`, the composition point, only what
  the shop is built with
- magic-address: ok — offsets named and cited
- literal-speech-text: ok — message ids

## 4. Risks

- **States 5 to 11 are not traced.** The offsets fit between traced fields, and the `Bag`'s size matches the one
  `BagScreen` traced, but the first step traces them in the real game.
- **The question as a page.** T gives it only while its message box is seen on screen (`PageOnScreen`); checked by ear.
- **A press that lands a frame after its change** would say the quantity twice, as the lists' edge rule would.

## 5. Tests

The nine ST-49 scenarios of `tests/features/shop.feature`. `ShopGame` gains the states 5 to 11, the quantity fields,
the Yes or No and a Bag.

Three of them are expected green as soon as the fake can show them, with no new code: the clerk's endings, back in the
list without the money, and T repeating the answer. They stay as guards. The N after buying likewise.

NUnit, `ShopTests`: the three edges of D3, and no repeat on a press that changes it; an amount out of range says
nothing; an unreadable Bag; no Yes or No with a window off the overworld's BgConfig; N in the quantity screen and in
the Yes or No; the new messages in English. And what no scenario reaches: back in the list after No and after buying,
without the money (criterion 5); T while confirming, the question and the selected answer (criterion 7).

By ear, criterion 8, from the launcher with NVDA, at a Poké Mart's counter:

1. Buy an item: the question, "En la mochila…"; up, down, left, right, and past the ends.
2. T and N on the quantity; A; T and N on the Yes or No; down and up.
3. Yes: the thanks. T. A: the entry without money. N: what is left.
4. Refuse with No; cancel the quantity with B; choose an item too dear.

## 6. Steps

- [ ] 1 — A hidden BizHawk trace of states 5 to 11 from a counter's save state; correct the note.
- [ ] 2 — `ShopGame` and `ShopSteps`; the scenarios run, red where §5 expects it.
- [ ] 3 — `ShopQuantity`, the Bag's count, the messages and what is said of the quantity: AC 1, 2 and 7 green.
- [ ] 4 — The Yes or No, and N while buying: every scenario green, and `ShopTests`.
- [ ] 5 — `stack.md` if a check changed; on Windows, the tool built, the end-to-end suite and the checks by ear.

They fit the 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — The price is the one the shop keeps in memory, not the ROM's: it is what the game multiplies and charges.
- **D2** — The Bag is searched whole, with no table of pockets per item.
- **D3** — "The game leaves it as it was" is told from the amount and the most, as the lists tell their ends, not by
  comparing frames after a press.
- **D4** — One `ListSpeech` for both of the shop's menus: they behave the same and are never open at once.

## 9. Implementation

## 10. Review

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: criteria 5 and 7 have parts no scenario reaches, covered by unit tests; three scenarios pass with no new code.
- Gates: `scripts/sanchin check`.
- Friction: another session was writing stories in the same checkout.

### Delivery

- Corrections:
- Repeated questions:
- Escaped:
- Gates:
- Friction:

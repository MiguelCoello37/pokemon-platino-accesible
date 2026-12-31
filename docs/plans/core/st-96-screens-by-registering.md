# Plan — The screens are one ordered list, and T and the keys ask it (ST-96)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-96 — A new screen is heard by being added to one list](../../stories/st-96-screens-by-registering.md) ·
**Other plans:** none (the tool and the launcher don't change)

**Built only once [ST-95](st-95-maps-with-rules-of-their-own.md) is merged**: both edit `GameSpeech`'s fields and
constructor. This plan was written against `main` with ST-95's plan in view, which changes only the wiring of the ways, the
points and the hints: none of what is changed here.

## 1. Current state

- **After a frame**, `GameSpeech.AfterFrame` (`src/AccessiblePlatinum.Core/GameSpeech.cs:112`) calls 15 screens one by one,
  with the battle's question and the party gauges among them (`src/AccessiblePlatinum.Core/GameSpeech.cs:142`), then the text
  boxes, then four option lists. Three of the lists stop before the text boxes
  (`src/AccessiblePlatinum.Core/GameSpeech.cs:149`); Rowan's doesn't.
- **T** is another chain in another order: 12 `if (x.OnScreen) return x.Repeat()`, and then the page, the four lists and the
  prompt. The team screen's also repeats the Yes/No; the PC's asks first whether a Bag is open over it. The moves menu, the
  actions menu and the forget-move screen aren't in it, so with them T says the page.
- **J, K and L** ask the Pokémon's data, the page to choose a move and the forget-move sheet, and then the places. **N** asks
  the shop and the Bag. **G, Shift+G and the categories** ask no screen: ST-76 would add the region map to each.
- **Five screens or menus take the pressed buttons** (the main menu, the team, the Bag, the shop and the option lists); the rest don't.
- **Stopping what was being said when the screen goes** is written in 17 modules. In 13 it stops if the thing was *shown*;
  in `PokemonDataSpeech`, `ForgetMoveSpeech`, `BattleSwitchSpeech` and `BattleBagSpeech`, only if something of it was *said*.
- **"Pressed past an end"** is written four times: `src/AccessiblePlatinum.Core/ListSpeech.cs:64`, which the team's menu uses
  too, `src/AccessiblePlatinum.Core/BagSpeech.cs:71`, `src/AccessiblePlatinum.Core/ShopSpeech.cs:53` and
  `src/AccessiblePlatinum.Core/MainMenuSpeech.cs:48`. They differ in where the end is and in whether left and right count.

## 2. Design

### What a screen answers

Each interface in its file; a screen implements only the keys it has an answer for.

| Interface | Member | Implemented by |
|---|---|---|
| `IHeardAfterFrame` | `bool AfterFrame()`: false when something couldn't be spoken | the battle's question and the party gauges, which aren't screens |
| `IScreenSpeech : IHeardAfterFrame` | `bool OnScreen` | the 15 screens of the table below |
| `ISaysAgain : IScreenSpeech` | `bool? Repeat()`: T | all but the moves menu, the actions menu and the forget-move screen |
| `IGoesThrough : IScreenSpeech` | `bool? Press(Direction)`: J, K, L | the Pokémon's data, the page to choose a move, the forget-move screen |
| `ISaysAmount : IScreenSpeech` | `bool? Amount()`: N | the shop, the Bag |
| `ILeadsTheWay : IScreenSpeech` | `bool? Way()`, `bool? Walk()`: G and Shift+G | none until ST-76 |
| `IHasCategories : IScreenSpeech` | `bool? Category(Direction)` | none until ST-76 |

**A key's answer is null when the screen has none at that moment**, and the key goes on to the next: the forget-move screen off
a sheet, the Bag with no list (T) or with no Poffins on screen (N). True and false keep today's meaning, and a screen that takes
the key and says nothing answers true, as the shop's T on the entry that leaves.

**`AfterFrame` takes nothing.** `NewPresses` keeps what went down in the frame in `Latest`, and the five that need it take
`NewPresses` in their constructor (D3). The text boxes keep their two arguments: they aren't in the list.

### The list

`ScreensInOrder` (new) holds the ordered `IHeardAfterFrame`s and names none:

```csharp
public bool AfterFrame()                                 // all, in order, whatever each returns
public bool? Ask<T>(Func<T, bool?> key) where T : class, IScreenSpeech
    // the first T that is on screen and whose answer isn't null; null when there is none
```

`GameSpeech`, the composition point, writes it once, with the reasons:

| Order | Why there |
|---|---|
| title screen, main menu | First: under them the other readers would look at something else; stopping them cuts nothing that follows. |
| Pokémon's data, page to choose a move, region map | Before the team screen, which comes back when they go. |
| team screen, PC's team window | Before the start menu, whose option follows when they close. |
| start menu, moves menu, forget-move screen | Before the text boxes: stopping an option never cuts the page. |
| switch screen, battle's Bag | Before the text boxes, which say their messages, and before the actions menu, whose option they replace. |
| *battle's question*, *party gauges* | Before the actions menu: the question goes before its option, and a gauge before the text it appears with. |
| actions menu, Bag, shop | Last of those that speak before the text boxes. |

Then `AfterFrame` is: the end of the Poké Ball's wait, the presses, the list, `StopIfClosed` of the option lists, the text boxes,
`AfterFrame` of the option lists, the overworld and the prompt. The keys:

```csharp
public bool Repeat() => _screens.Ask<ISaysAgain>(screen => screen.Repeat()) ?? RepeatText();
public bool Place(Direction d) => _screens.Ask<IGoesThrough>(screen => screen.Press(d)) ?? _places.Press(d);
public bool Money() => _screens.Ask<ISaysAmount>(screen => screen.Amount()) ?? true;
public bool Way() => _screens.Ask<ILeadsTheWay>(screen => screen.Way()) ?? _places.PressWay();
public bool Walk() => _screens.Ask<ILeadsTheWay>(screen => screen.Walk()) ?? (_walking.UnderWay ? _walking.Stop() : _places.PressWalk());
public bool Category(Direction d) => _screens.Ask<IHasCategories>(screen => screen.Category(d)) ?? _places.PressCategory(d);
```

`RepeatText` is today's end of `Repeat`: the page, every option list and the prompt. C, V, H, Shift+H and Shift+E stay as they are:
no screen has an answer of its own to them. The comments of `GameSpeech.Repeat`, `Place` and `GameSession.Press` stop listing
screens: each module says what its keys do.

### The options under a page

Rowan's lists, the Yes/No, the conversation's option list and the clerk's menu are all `ListSpeech`, and are heard after the page
they belong to, after a frame and with T. They are an array of their own, `_optionLists`, next to the screens. A new menu of
that kind is one line there. Rowan's says when it is built that it doesn't stop when it closes, since the next page interrupts it.

So a new screen is one line in one of the two: in the screens when what it says stands alone, or in the options when it goes
after a page.

### One order is enough for the frame and for T

T's order differs today from the frame's in four places. In each, the two can't be on screen at once, so the order between
them decides nothing. `OnScreen` is worked out for all of them from the memory of the same frame.

| Pair that changes places for T | Why both can't be on screen |
|---|---|
| Region map, after the Pokémon's data and the page to choose a move | All three are the running screen, each with structures of its own. The first two are the same screen in two modes. |
| Switch screen and battle's Bag, after the team screen, the PC and the start menu | They belong to the battle that is the running screen's data. The team's data would have to be that same data, the start menu needs the overworld there, and the PC has to be what the overworld runs. |
| Bag, after the start menu | The start menu needs the overworld to be the running screen's data; the Bag needs its own there. |
| Shop, after the start menu | Both are the data of the overworld's only running task. |

**The one real overlap is the Bag over the PC's team window**, which goes on being read under it (plan core/st-86, D4). The Bag
can't go before the PC in the list, as the window would then speak over it. So `PcTeamSpeech` takes a
`Func<bool> isCovered`, wired to the Bag's `OnScreen`, and isn't on screen under it. The Bag's `OnScreen` becomes today's
`IsOpen`, with its list or not.

**The team screen's T** also says the Yes/No: `TeamSpeech` takes that `ListSpeech`, as it already takes the text boxes, and repeats
it after its own.

### What is shared

Two small modules that know no screen, instead of a base class (D4):

- **`StopWhenGone`**: `See(bool there)` stops the speech when what was there the last time no longer is. Each module says what
  "there" means, and that line is its rule. The 13 give it whether the thing is shown: the list for the Bag and the shop, the
  selected option for the actions menu, the menu or message for the PC's menu. The other four give it true when they say something
  and false when they close. The region map keeps its own stop on a square with no name. `ListSpeech` calls it from `StopIfClosed`.
- **`PressPastAnEnd.In(pressed, up, down, left = false, right = false)`**: whether one of the presses is towards an end the caller
  says the selection is at. The option lists and the team's menu give the four, from `ListView.IsAtEdge`; the shop and the main menu,
  up and down; the Bag, up on its first entry and down on the one that closes it. The team's menu goes on asking first whether it goes round.

The start menu, the moves menu and the others where a press at an end says nothing don't call it, and their comments already say why.

### Criterion 2, shown with [ST-76](st-76-region-map-places.md)

| File | Change |
|---|---|
| `RegionMapPlacesSpeech`, `CursorWay`, `RegionMapBlocks`, `RegionMapNames`, `RegionMapPlace`, `RegionMapCategory` | New: its modules. |
| `RegionMapSpeech` | Also implements `IGoesThrough`, `ILeadsTheWay` and `IHasCategories`, and hands them to `RegionMapPlacesSpeech`. |
| `RegionMapScreen`, `RegionMapView`, `FlyDestinations` | Its readers. |
| `GameSpeech` | One place: what the region map's entry is built with (the pad and the words). |
| The messages and the version's `AddressTable` | Wording and `MapHeaders`. |

`Place`, `Way`, `Walk` and `Category` don't change. [ST-77](../../stories/st-77-region-map-descriptions.md) stays inside the region map's
modules. [ST-80](../../stories/st-80-battle-pokemon-one-by-one.md) is a new entry after the forget-move screen that implements
`IGoesThrough`: on a sheet that screen answers first, and off it J, K and L go on to the battle's Pokémon.

### The plans that are waiting

Whichever is built second adapts. If this one is first, step 7 edits these two plans, unless they have started:

| Plan | What changes in it |
|---|---|
| ST-76 | "Where it plugs in": the table above instead of `Place`, `Way`, `Walk` and `Category` of `GameSpeech`. Its citation of `GameSpeech` at line 256 loses the line. |
| ST-49 | No `RepeatQuantity` nor call in `GameSpeech.Repeat`. `ShopSpeech` takes the text boxes; with the quantity on screen its `Repeat` says the page and then the opening, without interrupting; in the Yes or No it answers null, and the page and the options are said. Its `OnScreen` covers buying, for N. The edges of its D3 use `PressPastAnEnd`. |

If one of them is first, this plan stands: step 5 takes the region map's branches of the four keys to its interfaces, or the shop's
quantity to `ShopSpeech.Repeat` as above.

## 3. Constitution checklist

- atdd: ok — nothing the player hears changes; the existing scenarios are the proof, and step 1 adds the units missing
- core-puro: ok — `IMemory` and `ISpeech`, through what exists
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "screen" and "option list" are in the glossary
- fallos-esperados-sin-excepciones: ok — a text that couldn't be spoken stays false, apart from null, "not mine"
- solid: ok — a new screen plugs in at `GameSpeech`; one narrow interface for each group of keys
- god-module: ok — `GameSpeech` keeps one reason to change, what is heard and in which order; `ScreensInOrder` only goes through it
- magic-address: ok — no address changes
- literal-speech-text: ok — no message changes

## 4. Risks

- **A pair believed impossible that isn't.** Then T would answer with another screen than today. The reasons above come from the
  readers' code; step 6 compares the real game, and step 1 pins the overlap that exists.
- **A silence more or less.** Between "shown" and "said" the difference is heard only when a screen closes before saying anything: step 1
  covers it on both kinds.
- **`ILeadsTheWay` and `IHasCategories` have no one yet** (D5). If ST-76 were dropped, they go with it.
- **[ISSUE-02](../../issues/issue-02-lists-unreadable-memory.md)** stays as it is: unreadable memory still counts as a closed screen.
- **Lines cited by other plans**: section 6.

## 5. Tests

- The whole suite, with no expectation changed. A step that needs one changed is wrong.
- **New units, in step 1**, green on today's code and through the public surface, as the core's types are internal. Each only if no
  test has it already:
  - Closing before anything was said: the team screen that opens writing something stops the speech; the Pokémon's data, before their page
    is said, don't.
  - T with an item's menu open in the Bag over the PC's team window doesn't say the window's Pokémon.
  - T on the team screen with its Yes/No: its page and then the answer, in that order.
  - Left and right on the first and last item on sale, and in the Bag and the main menu, say nothing.
  - J on the list of the forget-move screen says "Ahora no", and N in the item's menu of the Bag for Poffins says them.
  - G, Shift+G and Shift+L with the region map on screen say "Ahora no".
- **Criterion 3** is checked by a search in the review: `Repeat`, `Place`, `Money`, `Way`, `Walk` and `Category` of `GameSpeech` name no screen.
- **In the real game**, step 6.

## 6. Steps

Each step ends with `scripts/check` green, and is a commit.

- [x] 1 — The units of section 5, on today's code.
- [x] 2 — `PressPastAnEnd` and `StopWhenGone`, module by module.
- [x] 3 — `NewPresses.Latest`; `IHeardAfterFrame`, `IScreenSpeech` and `ScreensInOrder`: the frame goes through the list, in today's order.
- [x] 4 — `_optionLists`, and Rowan's own rule.
- [x] 5 — `ISaysAgain`, with the PC under the Bag and the team's Yes/No; then the interfaces of the other keys. The chains go, and the comments
  that listed screens.
- [x] 6 — `scripts/check --no-pending`; the search of criterion 3; and [the trace kit](../../implementation/trace-kit.md) with `-Tool`, hidden and
  silent, on copies of the player's save states (D7): the same keys with the build before this story and with this one, and what is said
  compared line by line. Look first at what each slot holds. To go through, as far as the slots allow: the title screen and the main menu; the start menu,
  the team, its menu and a Pokémon's data; the Bag; the PC with the Bag over it; the region map; a shop; and in a battle the actions, the
  moves, the switch screen and the Bag. T, J, G and N on each. What no slot reaches is written down.
- [x] 7 — The plans of ST-76 and ST-49, as section 2 says.

They fit the 2 days, with no need to split: many files, but each with a few lines moved, and no fact of the game to find.

**The lines cited by other documents.** `scripts/check` runs Sanchin's check, which fails on a line past the end of its file. On 2026-12-31:

| File | Lines now | Highest line cited |
|---|---|---|
| `GameSpeech` | 297 | 256 (ST-76), 241 (ST-86), 152 (ST-54) |
| `GameSession` | 111 | 96 |
| `ListSpeech` | 81 | 74 |
| `PokemonDataSpeech` | 79 | 73 |
| `TeamSpeech` | 100 | 66 |
| `PcTeamSpeech` | 74 | 50 |

`GameSpeech` should end near 200 lines, so the first two break. As in ST-95's plan, the citation keeps its file and drops its line, in the
commit that shortens the file; it isn't pointed at another line, no code is kept or padded for it, and no plan goes to `legacy`.

## 7. Open questions

## 8. Decisions

- **D1** — One order for the frame and for T, the frame's: it is the one that matters to the ear, and T's differences are between screens
  that can't meet.
- **D2** — A common interface that `GameSpeech` goes through in order, which [decision 0004](../../architecture/decisions/0004-solid.md) had set
  aside because the screens depend on each other's order. The order stays in `GameSpeech`, and its three examples are kept: the Poké Ball's
  wait and the stop of the Yes/No stay outside the list, and the start menu still answers T alone. The user chose to note it in 0004 (2026-12-31).
- **D3** — The presses reach who needs them by the constructor. As an argument, 11 screens would take something they don't use.
- **D4** — Two helpers that each module calls, not a base class: a base would end up with a switch for each screen's rule.
- **D5** — The interfaces of G, Shift+G and the categories are made now, with no screen behind them: without them ST-76 would edit those
  keys in `GameSpeech`, which criterion 2 rules out.
- **D6** — T is a key like the others: the moves menu, the actions menu and the forget-move screen don't mention it, and what they
  leave to be repeated is the page, as today. It is how criterion 1 is read for them.
- **D7** — The real game is checked by comparing both builds, hidden and silent, with no check by ear: the user's choice (2026-12-31).

## 9. Implementation

As designed, with these differences:

- `PressPastAnEnd` has a second overload for a `ListView`, which the option lists and the team's menu use.
- `StopWhenGone` also tells whether the thing was there (`WasThere`): the forget-move screen decides with it whether to interrupt.
- ST-86's plan went to `plans.legacy` (user, 2026-12-31). Section 6 said that no plan would: Sanchin fails on a cited line past the
  end of the file and also on an edited plan of an implemented story, so dropping the line wasn't enough. ST-95's precedent was an open plan.

**The pairs of section 2, looked at in the code.** None can be open at once, but two reasons there weren't exact:

| Pair | What tells them apart |
|---|---|
| Region map and Pokémon's data | The running screen's data, which holds the pointer to its arguments at another offset in each (`0x2C`, `0x24C`). |
| Region map and page to choose a move | The page is told by the function that draws the screen, not by its data; the map sets a function of its own. |
| Switch screen and battle's Bag, and the team, the PC and the start menu | The running screen's data is the battle, and the battle is the overworld's only child, so neither the team nor the PC can be it. |
| Bag and start menu | The running screen's data. |
| Shop and start menu | The same task's data, but each draws its list in its own window, and the readers check it. |

`ScreensThatCantMeetTests` opens one after the other in the same memory and shows that the reader of the first no longer finds it. Under a
battle, the team and the start menu can still be reached through the overworld; in the others the second replaces the pointers the first
hung from, as the game does. They prove that the pairs exclude each other, not the order of the list. The PC under a battle rests on the code.

**Criterion 3**: in `GameSpeech`, `Repeat`, `Place`, `Money`, `Way`, `Walk` and `Category` name no screen; they ask by interface.

**The real game (D7)**, 2026-12-31, hidden and silent, on copies of save states: `compare.ps1` with `main` (8c04429) and this branch says the
same in the six tours there were and in six new ones, `scripts/trace/tours/screens-*.txt`, that ask for T, J, L, G, N and Shift+L after each
step. They go through the title screen and the main menu; the start menu, the team, its menu and a Pokémon's data; choosing a Pokémon, teaching a move
and giving one up, with their Yes or No; the Bag, also over the PC and its team; the region map; a conversation's lists; a shop, buying too;
and in battle the actions, the moves, the switch screen and the Bag.

Not compared, as no save state reaches them: Rowan's lists and the Poké Ball, and the forget-move screen of a battle. Nor can this trace
hear what depends on a text still being said, as its speech is never busy. The suite covers both.

## 10. Review

Over the merge-base `8c04429`, in two passes each of two sub-agents, 2026-12-31. No finding changes what is heard, so the developer
decided them all.

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| 1 | generic-standards | judgement | `.claude/sanchin.yaml` | Listing ST-86's plan in `plans.legacy` goes against decision 0004's reasoning. | Kept: the user chose it (section 9) |
| 2 | generic-standards | judgement | `GameSpeech.cs` | Two comments said what the code does. | Fixed the one of the last screens, which gives its reason; the option lists' says why they are apart |
| 3 | generic-standards | judgement | `ForgetMoveSpeech.cs` | `OnScreen` stays true through frames that show neither the list nor a sheet, unlike the battle's. | Fixed: its comment says so |
| 4 | generic-standards | judgement | the keys' interfaces | `bool?` carries three outcomes. | Kept: section 2, and `ISaysAgain` says them |
| 5 | generic-standards | judgement | `StopWhenGone.cs`, `ScreensInOrder.cs` | `See` and `WasThere` read poorly where they mean "something said"; the list also holds two that aren't screens. | Names kept; `ScreensInOrder`'s comment fixed, and see 6 |
| 6 | generic-spec | judgement | `BattleSwitchSpeech`, `BattleBagSpeech`, `ForgetMoveSpeech`, `PokemonDataSpeech` | They stop only what they said, and no longer stated it (criterion 5). | Fixed: each says its rule |
| 7 | standards-core | judgement | `TeamSpeech.cs` | It takes a whole `ListSpeech` and only repeats it (solid, I). | Kept: section 2, as it takes the text boxes |
| 8 | standards-core | judgement | the five that take the presses | They take `NewPresses` and only read `Latest` (solid, I). | Kept: D3; an interface with one property and one implementer adds nothing yet |
| 9 | spec | judgement | `ScreensThatCantMeetTests.cs`, section 9 | In some pairs the first screen can't be reached any more, so "left in memory, whole" said too much. | Fixed: both say what is shown |
| 10 | spec | judgement | ST-49's plan | Widening `OnScreen` to buying would also stop silencing the list's description. | Fixed: the plan keeps the stop on the list |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: the one on decision 0004 had to be explained again in plainer words.
- Escaped: the story didn't mention that decision 0004 had set this design aside.
- Gates: `scripts/sanchin check` and `scripts/dated-rules`.
- Friction: none.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: none in this story. The tours found, in `main` too, a battle Bag that says nothing (`battle-ninja-boy-torterra`): left as a follow-up.
- Gates: `sanchin check` failed once, on ST-86's plan: a plan that says a closed document only loses a line number has to look first
  at whether the validator lets it be edited.
- Friction: no save state had a shop; walking to one with the tool's own Shift+G gave it. A shell command whose `cd` failed left an
  empty file in the primary checkout, which `scripts/check` caught.

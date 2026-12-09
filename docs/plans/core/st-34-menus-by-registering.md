# Plan — The suite's menu steps act on any registered menu, the battle's two included (ST-34)

[Docs](../../index.md) · [Plans](index.md)

**Story:** [ST-34 — A new menu uses the suite's menu steps by being registered](../../stories/st-34-menus-by-registering.md)

## 1. Current state

Only the acceptance suite changes; `src/` doesn't.

- **The generic steps exist for moving only.** `ListSteps` holds the menus that
  share them in an array built in its constructor
  (`tests/AccessiblePlatinum.Core.Acceptance/ListSteps.cs:16-22`) and acts on the
  one on screen (`ListSteps.cs:25`), for two steps: moving the selection and
  staying put at an edge (`ListSteps.cs:43-50`). A new menu edits that
  constructor and the array: registering is spread over a step class.
- **`IMenuGame` covers moving only** (`IMenuGame.cs:7-18`): `IsOnScreen`,
  `Selected`, `IndexOf`, `Press(button, int)`. Appearing and closing are each
  menu's own steps (`StartMenuSteps.cs:22-29,52-54`, `BagSteps.cs`).
- **The battle's menus don't implement it.** `ActionsMenuGame` and
  `MovesMenuGame` are plain classes; each has its own step class repeating the
  four things for itself: appearing (`ActionsMenuSteps.cs`,
  `MovesMenuSteps.cs`), moving and the press that makes the game show an
  option (`ActionsMenuSteps.cs`, `MovesMenuSteps.cs`), staying put
  (`ActionsMenuSteps.cs`, `MovesMenuSteps.cs`) and closing
  (`ActionsMenuSteps.cs`, `MovesMenuSteps.cs`). A third copy of
  moving lives in `BattleTextSteps.cs`.
- **Their option types differ.** The actions menu names its options by place
  (`ActionsMenuGame.cs:36`, a `string`); the moves menu by number
  (`MovesMenuGame.cs:30`, `int?`), translated from the scenario's name by
  `MovesMenuGame.Option` (`MovesMenuGame.cs:41`). Its NUnit tests drive the
  numbers (`MovesMenuTests.cs:27,34`).
- **Neither knows whether it is on screen**, so the steps without "in the …
  menu" (`battle.feature:106`) can't find it the way `ListSteps` does.

The gap: a new menu needs new steps for all four things, and the battle's
two menus have their own (criteria 1 and 2).

## 2. Design

**`IMenuGame` grows to the four things**, in the scenario's words: an option is
the name the scenario says (`"Mochila"`, `"top"`, `"top left"`), and each fake
translates it to what it writes.

- `bool IsOnScreen`, `string? Selected` (null when nothing is selected).
- `Appear(string? selected, bool keepPage)` — the menu appears with that
  option, or none, over the page or not, with the options set up before.
- `Press(ushort button, string selected)` — a press that selects that option
  in the same frame, or leaves it where it was.
- `Close(ushort button)` — the press that closes the menu, choosing with A or
  leaving with another button.
- `IndexOf` leaves the interface: only the list-like fakes use it, inside.

A fake whose game can't do a variant says so with `ArgumentException`, as
`ActionsMenuGame.Cursor` already does (`ActionsMenuGame.cs:119`): the lists never
appear over a page or with nothing selected, and a scenario that asks is wrong.
That is the game's behaviour, not a narrower contract (substitution).

**`Menus`, the one registry.** A new class, created by Reqnroll's container
like the fakes, holding a table from the name the scenarios use to the fake:
`"start menu"`, `"overworld's Yes/No"`, `"Bag"`, `"list"`, `"actions menu"`,
`"moves menu"`. It gives `Named(name)` and `OnScreen` (the first on screen, else
the list, as `ListSteps.cs:25` does today). Registering a menu is one entry in
that table and its name in the parameter type's pattern, both in `Menus.cs`
(D2); nothing else is edited.

**`MenuSteps`, the generic steps**, with a `{menu}` parameter type that turns the
name into the registered fake. They keep the scenarios' wording exactly:

| Thing | Step |
|---|---|
| appearing | `the {menu} appears with {string} selected` · `… selected and the page still on screen` · `the {menu} appears with nothing selected` |
| moving | `the player presses {word} and {string} is selected` (on screen) · `… is selected in the {menu}` · `the player presses a button and the game shows {string} selected` (on screen) · `… selected in the {menu}` · `the player moves down and the game selects {string} in the {menu}` |
| staying put | `the player presses {word} and the selection doesn't move` (on screen) · `… doesn't move in the {menu}` |
| closing | `the player presses {word} and the {menu} closes` · `the player chooses the option/move and the {menu} closes` |

The two press-and-move steps leave `ListSteps`, which keeps the list's own
steps (holding a key, choosing a named option, time passing).

**The battle's fakes implement `IMenuGame`.** `ActionsMenuGame` already takes
places as strings; it gains `IsOnScreen` (true from `Open`, false after
`Choose`) and `Close(button)` (A is its `Choose`). `MovesMenuGame` implements the
interface explicitly, translating names with `Option`, so its `int` members and
the NUnit tests that use them stay as they are; it gains `IsOnScreen` (true
from `Appear`, false after `Close`).

**What stays in the battle's step classes** is setting up data — the words
(`the actions menu has these options:`, `shows {string} in {string}`), the
moves, the button to go back — and one exception, kept with the user (D1):
`the moves menu appears with {string} selected and {int} PP left` sets the PP
and then calls the same `Appear` the generic step calls. The flows between two
screens in `BattleTextSteps` (the question then the actions menu, the actions
menu then the moves menu, going back) stay there as flows, and reach the menus
through `Menus` and `IMenuGame`.

**The other menus' combined steps stay** (`the start menu appears with the
options …`, the Bag's pockets, the Yes/No's answer and page): they set up data
and appear in one sentence, and the story's criterion 2 names only the battle's
menus. They implement `Appear` with the options set last (the start menu
defaulting to the four `StartMenuSteps.cs:29` uses), so a scenario may use the
generic step with them too.

*Why not a broad `{menu}` pattern:* a pattern that takes any words would also
match `the player presses A and the text box closes`, and Reqnroll stops on an
ambiguous step (D2).

## 3. Constitution checklist

- atdd: ok — no behaviour of the player's changes; criterion 3 is every
  scenario and NUnit test run unchanged; criteria 1 and 2 are structure,
  checked by the review and by `grep` (section 5)
- core-puro: n/a — the core doesn't change
- adaptadores-finos: n/a — no adapter changes
- lenguaje-del-dominio: ok — `Menus`, `MenuSteps`, `Appear`, `Press`, `Close`
  name what the game does; options are named as the scenarios say them; no
  step's wording changes
- fallos-esperados-sin-excepciones: n/a — no failure the core expects is
  handled here; the `ArgumentException` of a fake is a wrong scenario
- god-module: ok — `MenuSteps` has one reason, how any menu is driven;
  `ListSteps` keeps only the list's own; the battle's step classes keep only
  their data
- solid: ok — a new menu is a new `IMenuGame` and an entry in `Menus`, the
  composition point of the suite's menus (open/closed, decision 0004 point 3);
  the fakes keep the game's behaviour behind the wider interface
  (substitution); interface segregation is exempt for fakes
- magic-address: n/a — no address changes
- literal-speech-text: n/a — no speech text changes

## 4. Risks

- **The parameter type.** Reqnroll 3 (`Directory.Packages.props:11`) takes a
  custom Cucumber-expression type from `[StepArgumentTransformation(regex,
  Name = "menu")]`. If it doesn't for this version, the fallback is regular
  expressions with the same alternation on the generic steps; record which in
  the Implementation section.
- **`OnScreen` with two menus up.** The actions menu must leave the screen when
  chosen, or the moves menu's unsuffixed step (`battle.feature:106`) acts on the
  actions menu. `Choose` and `Close` clear `IsOnScreen`; the first scenario that
  fails says which.
- **Ambiguous steps.** Each step moved to `MenuSteps` is removed from its old
  class in the same step; the build of the feature files fails on a duplicate.

## 5. Tests

No new scenario: criterion 3 is every scenario and NUnit test, run unchanged
(`dotnet test`, and `git diff --stat tests/features` empty). New NUnit test:
every name in `Menus`' table matches the parameter type's pattern and every
alternative of the pattern is in the table, so the two lines of a registration
can't drift. Criteria 1 and 2 checked with `grep`: no `appears`, `is selected`,
`doesn't move` or `closes` step in `ActionsMenuSteps.cs` or `MovesMenuSteps.cs`
except the PP one (D1).

## 6. Steps

- [x] Step 1 — `IMenuGame` with the four things; the four menus that implement
  it today follow (`Press` by name, `Appear`, `Close`); `ListSteps` unchanged in
  behaviour. Green.
- [x] Step 2 — `Menus` with the table, the `{menu}` parameter type and its NUnit
  test; `MenuSteps` takes the two moving and staying-put steps from `ListSteps`.
  Green.
- [x] Step 3 — `ActionsMenuGame` implements `IMenuGame` and registers; its
  appearing, moving, staying-put and closing steps go, and `BattleTextSteps`'
  moving step goes. Green.
- [x] Step 4 — `MovesMenuGame` implements it explicitly and registers; its
  steps go except the PP one, which calls `Appear`. Green.
- [x] Step 5 — the start menu's and the Bag's closing steps go to the generic
  one. Green, `git diff --stat tests/features` empty, `grep` of section 5.

## 7. Open questions

None.

## 8. Decisions

- **D1** — The moves menu's `appears with {string} selected and {int} PP left`
  stays, as the one exception to criterion 2: it sets the PP and calls the
  generic `Appear`. Splitting it in two sentences would change two scenarios'
  text, which criterion 3 rules out (user, 2026-12-09).
- **D2** — The `{menu}` type's pattern lists the registered names, next to the
  table in `Menus.cs`, with an NUnit test keeping them equal; a broad pattern
  would make the text box's closing step ambiguous (tech lead).
- **D3** — Options are named as the scenarios say them; `MovesMenuGame` keeps
  its numbered members for its NUnit tests and implements the interface
  explicitly (tech lead).
- **D4** — Flows between two screens stay in `BattleTextSteps`; they are not a
  menu's own step (tech lead).

## 9. Implementation

Followed as planned, with these deviations:

- **The parameter type** works with `[StepArgumentTransformation(Menus.Pattern, Name = "menu")]`, no fallback needed.
  Its pattern is one capturing group (`(a|b|…)`): Reqnroll passes the transformation the group's text, and with
  no group the call fails with a parameter-count mismatch.
- **The five steps landed together**, not one by one: the build was red until `ListSteps` lost the two moving steps
  and the interface lost `IndexOf`, so the commit holds steps 1-5.
- **Lists, the Yes/No and the Bag** implement `Appear(string?, bool)` re-appearing with the options they already
  hold, and refuse (`ArgumentException`) a page kept on screen or nothing selected. The Yes/No's `Close` is its
  answer with no more text; the list's is `Choose`.
- **The start menu's** over-the-page appearing step went to the generic one (its fake defaults to the four options).
  Its appearing step with the options named stays (it sets data).
- **`ActionsMenuGame.Close`** accepts only A (choosing), the one thing that closes it.
- **Outside `tests/`**: the line citations of this plan and of ST-31's (in `ListSteps.cs`) went, because the
  validator checks citations against the files and this story moved those lines; ST-31 is in the adapter's
  `stories.legacy` so its plan may be edited after it was implemented (user, 2026-12-09).
- `Menus.OnScreen` is the first registered menu on screen, in table order, then the list.

## 10. Review

Generic review not run separately; the two project briefs below were. Outcomes: findings 1, 3, 5, 6 and 11 fixed (user delegated the decision, 2026-12-09); 2, 4, 7-10, 12 and 13 justified as proposed.

| # | Source | Kind | Where | Finding | Proposed action |
|---|---|---|---|---|---|
| 1 | standards-core | judgement | `Menus.cs`, `IMenuGame.cs`, `ActionsMenuGame.cs`, `MovesMenuGame.cs`, `StartMenuGame.cs` | New doc comments say what the code does, not why | fix: drop them or say why |
| 2 | standards-core | judgement | `Menus.cs` | A new menu edits the pattern, the constructor and the table, not "one entry and its name" | justify in the plan: the constructor is the composition point and `MenusTests` guards the drift |
| 3 | standards-core | judgement | `MovesMenuGame.cs` (`Names`, `Option`) | Two tables for the same names can drift | fix: derive `Option` from `Names` |
| 4 | standards-core | judgement | `MenuSteps.cs` | "presses a button" always presses down | justify: the scenario wording stays (criterion 3) |
| 5 | standards-core | judgement | `Appear` of the lists, the Yes/No, the Bag | The refusal guard is copied three times; the start menu ignores the page, the battle's menus accept it; the interface comment covers only refusing | fix: say it in `IMenuGame`'s comment; share the guard if it stays three |
| 6 | standards-core | judgement | `MenuSteps.cs` (`Selected!`) | "doesn't move" on a menu with nothing selected throws a raw null error | fix: a scenario message |
| 7 | standards-core | judgement | `Menus.cs` (`OnScreen`) | Falls back to the list when no menu is on screen | justify: the old `ListSteps` did the same |
| 8 | standards-core | judgement | `ActionsMenuGame.cs`, `MovesMenuGame.cs` | `Choose` duplicates `Close(Pad.A)`; a second public surface (`Appear(int?)`, `Press(ushort, int)`) | justify: the flows in `BattleTextSteps` and the NUnit tests use it (D3, D4) |
| 9 | standards-core | judgement | `MovesMenuGame.cs` | Three reasons to change; unnamed offsets 0x1C/0x24/0x28 | justify: pre-existing, not grown by this story; open an issue if wanted |
| 10 | spec | judgement | plan section 5 | Criteria 1 and 2 are checked by `grep` only; nothing fails if a menu-specific step returns | justify: the plan accepts it |
| 11 | spec | hard | `.claude/sanchin.yaml`, `st-31` plan | The ST-31 legacy entry and the removed line citations are not in Implementation | fix: record them in section 9. Fixed. |
| 12 | spec | judgement | `StartMenuSteps.cs`, `BagSteps.cs`, `OverworldYesNoSteps.cs`, `ListSteps.cs` | Item-specific moving, appearing and closing steps remain; criterion 1 holds for the generic phrasings only | justify: criterion 2 names only the battle's menus; those steps set data |
| 13 | spec | judgement | `StartMenuGame.cs` | `Appear` hardcodes the four options instead of "options set before" | justify: already in section 9 |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: criteria 2 and 3 pulled apart on one step that sets data and
  appears in a sentence; settled by the user as an exception (D1).

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: `scripts/sanchin check` failed on line citations the change moved in two plans; found at the first check, not by the reviews.
- Gates: `dotnet format`, `dotnet test`, `scripts/sanchin check`.
- Friction: Reqnroll's regex transformation passes the captured group, so the pattern needs one capturing group (a non-capturing or group-less pattern fails with a parameter-count mismatch); and the five plan steps could not land one by one, because the interface lost `IndexOf` and broke the build until the steps moved.

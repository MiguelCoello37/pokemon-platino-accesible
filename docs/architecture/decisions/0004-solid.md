# 0004 — SOLID as a standard, and the debt it finds

[Docs](../../index.md) · [Architecture](../index.md) · [Decisions](index.md)

**Status:** accepted · **Date:** 2026-12-09 · **Adds to:** [0002](0002-design-standards.md)

## Context

The user asked to apply the SOLID principles to the repository's standards.
[Decision 0002](0002-design-standards.md) already covers two of them under
other names: single responsibility is the [god-module](../smells/god-module.md)
smell, and dependency inversion is [core-puro](../standards/core-puro.md)
(the core reaches the outside only through `IMemory`, `IRom`, `ISpeech`,
`ITouchScreen`, `IEmulator` and `IRomChooser`). Open/closed, substitution
and interface segregation have no rule.

Every story adds a screen, a menu, a shortcut or a kind of place, so the
cost of adding one is the cost of the roadmap. A review of `src/` and of
the acceptance suite against the five principles (2026-12-09) found:

- **O:** a new shortcut edits four places (the `Shortcut` enum, the tool's
  bindings, `GameSession.Press`'s switch and a pass-through in
  `GameSpeech`); a new kind of place edits four (`PlaceKind`, `Category`,
  `PlaceSentence`, `PlaceSpeech`). `GameSpeech` is edited by every new
  screen, but it exists to own the order of speech.
- **I:** `PlaceSpeech.Press` and `PressCategory` take the whole `Shortcut`
  enum and handle three values each; any other silently means "current".
- **S:** `PlaceSpeech` both works out which places a map has and speaks
  them.
- **L:** none in `src/`; in the suite, `FakeSpeech` records a text as said
  when speech failed, and never reports speaking by itself — scenarios set
  it by hand.
- **The suite's structure:** no one owns the fake memory (addresses picked
  by hand, three pairs reused by two fakes), the battle structure is written
  by two fakes at two addresses, the ROM's text file 379 is rebuilt by
  whichever fake writes last, speech steps are spread over four step
  classes, and NUnit fixtures wire the session by hand.
- **D:** none in `src/`.

## Decision

1. **One standard, [solid](../standards/solid.md)**, for the three
   principles without a rule, pointing to god-module and core-puro for the
   other two. It applies to `src/` and to the acceptance suite; the suite's
   fakes are exempt from interface segregation and the end-to-end suite
   from dependency inversion.
2. **`GameSpeech` and the tool's key bindings are composition points**: a
   new screen or shortcut edits them by design.
3. **The debt found becomes five technical stories**, pending for the
   product owner to place: [ST-28](../../stories/st-28-honest-fake-speech.md),
   [ST-29](../../stories/st-29-shortcuts-as-intents.md),
   [ST-30](../../stories/st-30-places-of-a-map.md),
   [ST-31](../../stories/st-31-fake-memory-owner.md) and
   [ST-32](../../stories/st-32-one-way-to-start-a-scenario.md).
4. **A rule can carry a start date, checked by this repository.**
   A rule in the constitution's globs is a line every checked plan must
   answer, including the frozen plans of stories implemented before it
   existed, which can't be edited. The user wants those plans still checked
   against the rules they were written under, without changing Sanchin.
   So `solid` says `**Since:** 2026-12-09`; the adapter lists the other
   standards by name instead of `standards/*.md`, and `scripts/dated-rules`,
   run by `scripts/check` after Sanchin's check, demands a dated rule in
   the plans of stories planned, in progress or implemented since its date.
   If Sanchin learns to date a rule, the script goes.

## Alternatives considered

- **One standard per principle (three files).** Each is reviewed on its
  own, but costs three lines per plan, and the substitution line would be
  `n/a` almost always: the code has almost no inheritance.
- **Widening god-module, core-puro and adaptadores-finos instead.** No new
  line per plan, but SOLID is spread over three rules and the open/closed
  principle fits none of them.
- **Applying the rule only to new code.** Cheaper, but leaves the four-edit
  shortcut and place kinds in the way of the next stories; the user chose
  to review the whole code now.
- **A common interface for every screen's speech, iterated in order by
  `GameSpeech`.** It would close `GameSpeech` to new screens, but the
  screens depend on each other's order (the Poké Ball wait lets the next
  page go on; the Yes/No stops before the text boxes; the start menu wins a
  repeat), and that order is what `GameSpeech` is for.
  *Adopted since, in [ST-96](../../stories/st-96-screens-by-registering.md)
  (user, 2026-12-31):* the list and its order are written in `GameSpeech`,
  which stays the composition point; the Poké Ball's wait and the stop of the
  Yes/No stay outside the list, and the screens whose order differs for T
  can't be open at once ([its plan](../../plans/core/st-96-screens-by-registering.md),
  section 2). Points 1 and 2 of the decision don't change.
- **Per-version constants out of the readers** (`SavedGame`, `StartMenu`,
  `RowanBall`, `MovesMenu`, `ActionsMenu`) into the address table. Only one
  version is supported; done when a second one differs.
- **Moving `plans.rules_since` to today**, or **listing the twenty
  implemented plans in `plans.legacy`.** Both make the validator stop
  checking the closed plans against every rule, not only the new one; the
  user rejected it.
- **Copying each closed plan with the new line.** Two plans per story, the
  story still linking the old one, and a copy claiming a rule nobody
  checked when the story was built.

## Consequences

- Every plan from now on has a nine-line constitution checklist.
- A new standard file isn't picked up by Sanchin by itself: it is added to
  the adapter's list, or given a `**Since:**` date for `scripts/dated-rules`.
- `scripts/dated-rules` runs only in `scripts/check`, not in Sanchin's own
  hooks.
- The plans of ST-22 and ST-27, planned before this rule and not started,
  answer `solid` with a line added by this cycle: both `ok`.
- A partial translation still throws instead of falling back to English per
  text; the user chose not to track it.
- Nothing here changes what the player hears.

## Retro

- Corrections: the user rejected moving `plans.rules_since` (closed plans
  must stay checked). They chose one standard over three and the whole code
  over new code only.
- Repeated questions: none.
- Escaped: adding a constitution file makes every checked plan answer it.
  The first answer, moving `plans.rules_since`, stopped checking the closed
  plans; the user rejected it. Answering it by convention left it unchecked;
  the user asked for a check of this repository's own, point 4.
- Gates: none; no code.
- Friction: reviewing the whole code took two sub-agents; the claims kept
  were checked against the code first.

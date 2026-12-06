# 0002 — Design standards: ATDD, a pure core, thin adapters, and three smells

[Docs](../../index.md) · [Architecture](../index.md) · [Decisions](index.md)

**Status:** accepted · **Date:** 2026-12-06

## Context

[Decision 0001](0001-stack.md) chose the stack and left the constitution
empty ("None yet"). ST-01 is implemented, so the next plans have code to
follow and no written rules. The constitution matters here more than usual:
the project's central risks are not visible to a compiler — a decision
leaking into an adapter that only BizHawk can test, a game address nobody can
trace, a message the player hears that can't be translated — and every
story is written and reviewed by an agent that has only these documents.

How rules are checked: each file under `standards/` and `smells/` is a line
that **every plan answers** (`ok`, `n/a` or `exception → D-n`), so each rule
costs a line in every future plan. The user asked for code standards, "for
example ATDD", not only architecture rules.

## Decision

Five standards and three smells, one file each, listed in
[the constitution](../index.md#rules-in-force):

1. **[atdd](../standards/atdd.md)** — player-visible behaviour is specified
   first by a Gherkin scenario in domain language, against the core's public
   surface. Unit tests are allowed for pure logic with many cases (the user's
   choice: "scenario first, unit tests only as support") and never replace a
   scenario.
2. **[core-puro](../standards/core-puro.md)** — decision 0001, point 7, as a
   checkable rule.
3. **[adaptadores-finos](../standards/adaptadores-finos.md)** — the tool and
   the launcher translate and don't decide.
4. **[lenguaje-del-dominio](../standards/lenguaje-del-dominio.md)** —
   scenarios and names follow the glossary.
5. **[fallos-esperados-sin-excepciones](../standards/fallos-esperados-sin-excepciones.md)**
   — expected failures are results that end in a message the player hears.
6. **[god-module](../smells/god-module.md)**, 7.
   **[magic-address](../smells/magic-address.md)**, 8.
   **[literal-speech-text](../smells/literal-speech-text.md)**.

The plan of ST-01, implemented before these rules, goes in `plans.legacy`
and is not edited: a plan is frozen once its story is implemented.

## Alternatives considered

- **Messages by id and addresses in tables as standards.** Both protect real
  principles (5 and the ROM versions of decision 0001, point 6), but they are
  already covered by two smells (literal-speech-text, magic-address) that
  catch the violation instead of prescribing the shape. Two standards for the
  same thing would be two lines per plan.
- **Standards from the vision: parity with the screen, brief and
  interruptible speech, no game data in the repository.** They are product
  principles the reviewer checks against the vision; "parity" in particular
  is a judgement no checklist line decides. Not rules for a checklist.
- **Immutable core.** Useful for testing with synthetic memory, but nothing
  in the code yet needs it; revisit when state that lasts between frames
  appears.
- **No constitution until a problem shows up.** The cost of the checklist is
  low now and a rule written after the first violation comes with the code
  already built on it.
- **Rewriting the frozen ST-01 plan or moving `rules_since`.** The first
  breaks "a plan is never updated after its story is implemented"; the
  second still leaves ST-01's plan to be listed.

## Consequences

- Every plan from ST-05 onwards has an eight-line constitution checklist.
  Most lines will be `n/a`; that is the price of knowing each rule was
  looked at.
- No technical stories follow: the rules need no code or gate. A gate for any
  of them (for example banning a Windows reference in the core by an
  analyzer) is a technical story if a violation ever escapes.
- A rule that turns out to cost more than it protects is retired by a new
  record that supersedes this one, not by deleting its file.
- The reviewer's standards brief now has real documents to check against
  instead of only the smell baseline.

## Retro

- Corrections: the user redirected the first question — they wanted code
  and development standards, "for example ATDD", not only architecture
  rules — and declined the architecture rules offered except core-puro and
  adaptadores-finos.
- Repeated questions: none.
- Escaped: the validator makes every constitution file a line in every plan,
  frozen implemented plans included; found by reading the validator before
  asking, and settled with `plans.legacy`.
- Gates: none; no code.
- Friction: the first round assumed "design standards" meant architecture;
  asking what kind of standards would have taken one question.

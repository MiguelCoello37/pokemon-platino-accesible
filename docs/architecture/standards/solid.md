# SOLID

[Docs](../../index.md) · [Architecture](../index.md)

**When it applies:** any plan that creates or changes a module, in `src/`
or in the acceptance suite's code. **Since:** 2026-12-09

## The rule

The five principles, as this project reads them. Two are already rules of
their own and are answered there; this line answers the other three.

- **S — single responsibility:** answered by [god-module](../smells/god-module.md).
- **O — open/closed:** a new screen, menu, shortcut, kind of place or ROM
  version is a new module or a new entry in a table. The only existing code
  it edits is a composition point: `GameSpeech`, which wires the screens and
  orders what they say, and the tool's key bindings. A switch or `if` on a
  kind that a new case would have to edit elsewhere is a violation.
- **L — substitution:** an implementation of a core interface keeps its
  contract as the interface's comment states it — a `Try…` returns false
  instead of throwing, speech that failed reports it. A **fake** in the
  acceptance suite substitutes a real adapter, so it keeps the same
  contract: a scenario that passes against a fake must not pass for a
  reason the real adapter wouldn't give.
- **I — interface segregation:** a core interface carries only what its
  callers use, and a core member takes the narrowest type it handles — not
  a whole enum or view for one or two of its values or fields. The
  version's `AddressTable` is the exception: it is the readers' shared
  context, passed whole.
- **D — dependency inversion:** answered by [core-puro](core-puro.md);
  in the suite, a step or fake gets the game session it drives from one
  place, not by wiring the core itself.

Exempt: interface segregation in the acceptance suite's fakes, which are
concrete classes used in one process; and the end-to-end suite, whose
point is to drive real BizHawk, from dependency inversion.

## Why

[Decision 0004](../decisions/0004-solid.md): every story adds a screen, a
shortcut or a kind of place. When adding one means editing several modules
that didn't change their reason, each story costs more than the last; and
a fake that is easier to satisfy than the real adapter lets a scenario
pass while a blind player hears nothing.

## In a plan

`solid: ok` when what the plan adds plugs in at a composition point, keeps
its interfaces' contracts and takes no wider type than it handles; `n/a`
when the plan creates or changes no module. Plans of stories closed before
its date don't answer it; `scripts/dated-rules` checks the rest
([decision 0004](../decisions/0004-solid.md), point 4).

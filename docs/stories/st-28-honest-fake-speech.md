---
id: ST-28
state: implemented
date: 2026-12-09
kind: technical
plan: docs/plans/core/st-28-honest-fake-speech.md
---
# ST-28 — The acceptance suite's speech behaves like the real one

[Docs](../index.md) · [Stories](index.md)

**Plan:** [core](../plans/core/st-28-honest-fake-speech.md)

Implements [decision 0004](../architecture/decisions/0004-solid.md), point 3:
the substitution principle of the [solid](../architecture/standards/solid.md)
standard, in the suite's fake speech.

Today the fake records every text as said even when it returns false, and its
`IsSpeaking` is set by hand from the steps. The real adapters
(`ISpeech`'s contract: a text that couldn't be spoken returns false and isn't
being said) do neither, so a scenario can pass where a blind player would hear
nothing.

## Acceptance criteria

1. A text the fake speech fails to say is not recorded as heard: when the
   fake can't speak, a step that checks what the player hears does not find
   that text, and the scenario fails.
2. The fake speech reports that it is speaking from the moment a text is
   said until a step lets the speech end or something silences it; a failed
   text never makes it speak, and no step or test sets it by hand (the
   fake has no way to).
3. Every scenario that passed before passes, or its change is listed in
   the plan with why it was passing for the wrong reason.

## Out of scope

- The real speech adapters, which already keep the contract.
- Changing what any screen says or when.

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

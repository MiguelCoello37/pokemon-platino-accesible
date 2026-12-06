# Expected failures are results, not exceptions

[Docs](../../index.md) · [Architecture](../index.md)

**When it applies:** any plan that reads memory, decodes text, detects a ROM
or loads anything from outside the core.

## The rule

What can fail in normal use (memory that can't be read, an unsupported ROM
version, text that doesn't decode) is a **result** the caller must look at
(`TryReadByte`, a result type). Exceptions are for programmer errors. Every
expected failure ends in a message the player hears; it is never swallowed
or logged only.

## Why

The player can't see an error dialog. [Vision principle 4](../../vision.md#design-principles)
asks for brief speech under the player's control, and a silent failure
leaves a blind player with a game that seems frozen. BizHawk issue #3329
shows a read failure is expected, not exceptional.

## In a plan

`fallos-esperados-sin-excepciones: ok` when each failure the plan can meet
is a result with its message; `n/a` when nothing can fail.

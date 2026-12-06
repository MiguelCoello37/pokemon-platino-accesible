# Core is pure

[Docs](../../index.md) · [Architecture](../index.md)

**When it applies:** any plan that touches `AccessiblePlatinum.Core`.

## The rule

The core references neither BizHawk, Tolk, Windows APIs nor any I/O
library, and doesn't read the disk, the clock or the environment. Memory
bytes come in through an interface (`IMemory`); speech events go out. Time
and anything else from outside arrive as a parameter.

## Why

[Decision 0001](../decisions/0001-stack.md#decision), point 7: only a pure
core runs its acceptance suite in WSL and in CI, without an emulator or a
ROM.

## In a plan

`core-puro: ok` when the core's references and `using`s stay free of the
above; `n/a` when the plan leaves the core alone.

---
id: ST-02
state: pending
holder: po
kind: technical
---
# ST-02 — Walking skeleton: the launcher opens the game with the tool, which speaks

[Docs](../index.md) · [Stories](index.md)

Implements [decision 0001](../architecture/decisions/0001-stack.md), points
3, 4 and 5, and settles its risk about BizHawk issue #3329.

## Acceptance criteria

1. A BizHawk external tool project builds on Windows against BizHawk
   2.11.1, targeting the framework its external tools require; that
   framework is written in [stack.md](../stack.md).
2. The launcher starts BizHawk 2.11.1 with a ROM path and the tool loaded,
   with no window interaction.
3. Once loaded, the tool reads one byte from a memory domain without an
   exception. If issue #3329 still fails on 2.11.1, the launcher uses a
   working alternative, and decision 0001 gets a dated revision saying
   which.
4. With NVDA running, the tool says that it is ready through NVDA; with no
   screen reader running, it says it through SAPI.
5. Speech goes through an `ISpeech` interface that can interrupt the
   current utterance.
6. [stack.md](../stack.md) says how the player installs BizHawk and runs the
   launcher.

## Out of scope

- Reading any game text or state.
- An installer.

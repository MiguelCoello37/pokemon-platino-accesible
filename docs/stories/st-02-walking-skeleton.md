---
id: ST-02
state: implemented
date: 2026-12-06
kind: technical
plan: docs/plans/core/st-02-walking-skeleton.md, docs/plans/tool/st-02-walking-skeleton.md
---
# ST-02 — The tool, opened in BizHawk, reads memory and says it is ready

[Docs](../index.md) · [Stories](index.md)

Implements [decision 0001](../architecture/decisions/0001-stack.md), points
3 and 4. Depends on ST-01.

**Plans:** [core](../plans/core/st-02-walking-skeleton.md) · [tool](../plans/tool/st-02-walking-skeleton.md)

## Acceptance criteria

1. A BizHawk external tool project builds on Windows against BizHawk
   2.11.1, targeting the framework its external tools require; that
   framework is written in [stack.md](../stack/index.md).
2. Opened by hand from BizHawk's External Tools menu with a ROM running,
   the tool reads one byte from a memory domain and, only if the read
   succeeds, says that it is ready.
3. If the read fails, the tool says that it can't read the game's memory,
   instead of saying it is ready.
4. With NVDA running, the speech goes through NVDA; with no screen reader
   running, it goes through SAPI.
5. All speech goes through an `ISpeech` interface; a new utterance can
   interrupt the one being spoken.
6. The tool's own messages come from a localizable string table, in the
   Windows display language when a translation exists, otherwise in
   English; Spanish and English are provided.
7. [stack.md](../stack/index.md) says how a developer installs BizHawk 2.11.1 and
   opens the tool in it.

## Out of scope

- The launcher and BizHawk issue #3329 (ST-06).
- Following the ROM's language (ST-03).
- Reading any game text or state.
- An installer.

## Retro

- Corrections: split from the original walking skeleton; the launcher and
  issue #3329 went to ST-06 so each fits the increment and works alone.
- Repeated questions: none.
- Escaped: the language of the project's own messages was undecided; the
  user extended vision principle 5 to cover it.
- Gates: none yet.
- Friction: none.

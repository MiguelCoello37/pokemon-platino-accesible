---
id: ST-06
state: implemented
date: 2026-12-06
kind: technical
plan: docs/plans/core/st-06-launcher.md, docs/plans/tool/st-06-launcher.md, docs/plans/launcher/st-06-launcher.md
---
# ST-06 — The launcher opens the player's ROM in BizHawk with the tool loaded

[Docs](../index.md) · [Stories](index.md)

Implements [decision 0001](../architecture/decisions/0001-stack.md), point
5, and settles its risk about BizHawk issue
[#3329](https://github.com/TASEmulators/BizHawk/issues/3329). Depends on
ST-02.

**Plans:** [core](../plans/core/st-06-launcher.md) · [tool](../plans/tool/st-06-launcher.md) · [launcher](../plans/launcher/st-06-launcher.md)

## Acceptance criteria

1. The launcher looks for BizHawk in a fixed folder next to it. If BizHawk
   isn't there, it says so by speech, naming the folder where BizHawk
   2.11.1 must go, and exits.
2. If the BizHawk found is not version 2.11.1, the launcher says which
   version it found and which one it needs, and exits without starting it.
3. On every start, the launcher opens the standard Windows open-file dialog
   for the player to choose the ROM. If the player cancels, it says that
   no ROM was chosen and exits.
4. With a ROM chosen, BizHawk 2.11.1 starts with that ROM and the tool
   loaded, with no interaction with BizHawk's windows, and the player hears
   that the tool is ready (ST-02).
5. If issue #3329 still fails on 2.11.1, the launcher uses a working
   alternative, and decision 0001 gets a dated revision saying which.
6. The launcher's messages follow the same language rule as the tool's
   (ST-02, criterion 6).
7. [stack.md](../stack/index.md) says where the player puts BizHawk and how to
   run the launcher.

## Out of scope

- Remembering the ROM between starts.
- Downloading or installing BizHawk for the player.
- An installer.

## Retro

- Corrections: the user chose the file dialog on every start over
  remembering the ROM; BizHawk's location is a fixed folder next to the
  launcher.
- Repeated questions: none.
- Escaped: the original story didn't say how the player picks the ROM or
  finds BizHawk, nor what happens with another BizHawk version.
- Gates: none yet.
- Friction: none.

---
id: ST-16
state: implemented
date: 2026-12-07
kind: technical
plan: docs/plans/launcher/st-16-game-volume-and-screens.md
---
# ST-16 — BizHawk always starts at half volume and with the screens side by side

[Docs](../index.md) · [Stories](index.md)

Implements [decision 0001](../architecture/decisions/0001-stack.md), points 5
and 8. Depends on ST-04 and ST-06.

**Plan:** [launcher](../plans/launcher/st-16-game-volume-and-screens.md)

For now the launcher is a development one: it always starts BizHawk with the
same volume and screens, as the end-to-end suite does.

## Acceptance criteria

1. The end-to-end suite starts BizHawk with the game's volume at 50% and the
   two screens side by side: the top screen on the left, the touch screen on
   the right. This replaces BizHawk's default volume, chosen in
   [ST-04's plan](../plans/tool/st-04-end-to-end-suite.md), D7.
2. The launcher starts BizHawk the same way every time, both with a BizHawk
   just extracted and with one already used. A change made to either setting
   in BizHawk lasts until the next start.
3. The launcher keeps BizHawk's other settings.
4. Only the game sounds lower: the speech is heard as loud as before, through
   NVDA and through SAPI.
5. [stack.md](../stack/index.md) says how BizHawk starts, in the suite and in the
   launcher.

## Out of scope

- The launcher players will get: whether it keeps their own volume and screens
  is decided when the project goes to production.
- A BizHawk opened by hand, without the launcher or the suite.

## Retro

- Corrections: asked whether the launcher keeps a player's own volume and
  screens, the user answered that it is a development launcher for now and
  always starts the same.
- Repeated questions: none.
- Escaped: ST-04 and ST-06 didn't say how loud the game starts or how its
  screens are placed.
- Gates: none.
- Friction: none.

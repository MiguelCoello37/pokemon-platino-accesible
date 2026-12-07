---
id: ST-10
state: implemented
date: 2026-12-07
scenarios: tests/features/touch-screen.feature
plan: docs/plans/core/st-10-touch-key.md, docs/plans/tool/st-10-touch-key.md
---
# ST-10 — Open Rowan's Poké Ball with a key

[Docs](../index.md) · [Stories](index.md)

As a player, I want a key that touches the Poké Ball for me when Rowan asks
for it, so that I can go on with the new game without using the touch
screen.

Depends on ST-07 and ST-08.

The game doesn't accept a button here: it only checks for a touch on the
ball, and any button makes it ask for the touch again (`rowan_intro_app.c`
in `pret/pokeplatinum`).

The key is C and not P because P alone is BizHawk's "Quick Load": it would load a
save state, and the player could lose what they had played since.

## Gherkin

- [tests/features/touch-screen.feature](../../tests/features/touch-screen.feature)

## Acceptance criteria

1. When the game starts waiting for that touch, the player hears "Pulsa C
   para tocar la Poké Ball" ("Press C to touch the Poké Ball") after the text
   being spoken, without cutting it. It is heard once while the game waits.
2. While the game waits, C touches the Poké Ball: it opens and the game goes
   on. The next page interrupts whatever is being spoken. Holding C counts as
   one press.
3. If the player presses another of the game's buttons, the game asks for the
   touch again: its page interrupts the prompt of criterion 1, and the prompt is
   heard again after it.
4. While the game waits, T repeats the page on screen and then the prompt. Once
   the Poké Ball has been touched, T no longer says the prompt.
5. At any other time, C says "Nada que tocar" ("Nothing to touch"),
   interrupting what is being spoken, and doesn't touch the screen. With a
   ROM version that isn't supported, C says nothing.
6. The tool never touches the screen unless the player presses C.
7. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA)
   With the player's Spanish Platinum and the game's window in front, C alone
   opens the Poké Ball, with no "c" heard from NVDA. C with Shift, Ctrl or
   Alt, or pressed in another program, does nothing of this.
8. (no scenario: a document) Decision 0001, point 10, leaves the game's
   controls to BizHawk; it gets a dated note saying that the user accepted
   one exception: the tool may touch the screen, only when the player presses
   the key for it.

"Pulsa C…" in criterion 1 is a [prompt](../glossary/prompt.md), not one of the
tool's own messages, which T still never repeats (ST-08, criterion 2).

## Scenario delta

- + tests/features/touch-screen.feature: The key is heard after the text when the game waits for the touch
- + tests/features/touch-screen.feature: The key is heard once while the game waits
- + tests/features/touch-screen.feature: C touches the Poké Ball and the game goes on
- + tests/features/touch-screen.feature: Holding C touches the Poké Ball once
- + tests/features/touch-screen.feature: Another button makes the game ask again, and the key is heard again
- + tests/features/touch-screen.feature: A button that isn't A or B also makes the game ask again
- + tests/features/touch-screen.feature: T repeats the text and then the key
- + tests/features/touch-screen.feature: T doesn't say the key once the Poké Ball has been touched
- + tests/features/touch-screen.feature: C says there is nothing to touch while a page is being spoken
- + tests/features/touch-screen.feature: C says there is nothing to touch once the Poké Ball has opened
- + tests/features/touch-screen.feature: C says the memory can't be read
- + tests/features/touch-screen.feature: C says nothing with a ROM version that isn't supported
- + tests/features/touch-screen.feature: The tool touches the screen only when the player presses C

## Out of scope

- The Yes/No after the control information, which also answers only to the
  touch screen ([ST-15](st-15-touch-yes-no.md)). Until then C says "Nada que
  tocar" there.
- The other uses of the touch screen: the Pokétch, battles, the Underground.
- Touching from the gamepad.
- Configuring the key: a later story, as in ST-08.

## Retro

- Corrections: the product owner recommended silence when P is pressed with
  nothing to touch; the user chose a short message. Same correction as in
  ST-09: the user prefers to hear that a key did something.
- Repeated questions: none.
- Escaped: the draft didn't say what happens when the player presses another
  button, nor what T repeats while the game waits. After closing, the product
  owner had recorded the prompt as an exception to ST-08; the user pointed out
  that "Listo" is about the program and "Pulsa P" about the game.
  The key was first P, with nobody checking that BizHawk already used it; the tech
  lead found it while planning, and the user chose C (2026-12-07).
- Gates: `scripts/sanchin check`.
- Friction: none.

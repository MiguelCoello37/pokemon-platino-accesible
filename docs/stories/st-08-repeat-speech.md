---
id: ST-08
state: implemented
date: 2026-12-07
scenarios: tests/features/text-boxes.feature
plan: docs/plans/core/st-08-repeat-speech.md, docs/plans/tool/st-08-repeat-speech.md
---
# ST-08 — Repeat what was just said with one key

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the page on screen again by pressing T, so that
I don't lose a sentence I didn't catch, since the game can't go back.

Depends on ST-07.

## Gherkin

- [tests/features/text-boxes.feature](../../tests/features/text-boxes.feature)

## Acceptance criteria

1. With a text box on screen, T says its current page again, with the same
   words the player heard the first time: the whole page even while the game
   is still writing it, and without a line kept from the previous page.
2. With no text box on screen, T says nothing, even if one has just closed.
   The tool's own messages, such as "Listo", are never repeated.
3. The repetition interrupts whatever is being spoken, an earlier repetition
   included, and starts from the beginning of the page. Going on with A
   interrupts the repetition, as it does the page.
4. When the text went on by itself and the previous page is still being
   spoken, T repeats the page on screen, not the previous one.
5. (no scenario: checked by ear, it depends on Windows, BizHawk and NVDA)
   With the game's window in front, T alone repeats the page, heard whole
   with NVDA, and the game doesn't react. T with Shift, Ctrl or Alt, or
   pressed in another program, repeats nothing.
6. (no scenario: a document) Decision 0001, point 10, asks for "a modifier
   plus a key", configurable; it gets a dated note saying that the user chose
   a single key for repeating, and that configuring shortcuts is left for a
   later story.

## Scenario delta

- + tests/features/text-boxes.feature: T repeats the page on screen
- + tests/features/text-boxes.feature: T repeats the whole page while the game is still writing it
- + tests/features/text-boxes.feature: T doesn't repeat a line kept from the previous page
- + tests/features/text-boxes.feature: T says nothing once the text box has closed
- + tests/features/text-boxes.feature: T doesn't repeat the tool's own messages
- + tests/features/text-boxes.feature: T interrupts what is being spoken
- + tests/features/text-boxes.feature: T pressed again starts the page over
- + tests/features/text-boxes.feature: Going on interrupts the repetition
- + tests/features/text-boxes.feature: T repeats the page on screen when the text went on by itself
- + tests/features/text-boxes.feature: T repeats a question while its menu is on screen
- + tests/features/text-boxes.feature: T says nothing once the game has gone to another screen
- + tests/features/text-boxes.feature: T says nothing on a page with only a symbol
- + tests/features/text-boxes.feature: T doesn't bring back a page when an empty text box opens
- + tests/features/text-boxes.feature: T between going on and the next page doesn't stop it interrupting
- + tests/features/text-boxes.feature: A repetition that can't be spoken shows that speech is unavailable

## Out of scope

- Repeating from the gamepad.
- Going back further than the page on screen.
- Configuring the shortcut: a later story, once there are several.

## Retro

- Corrections: the product owner recommended that T always repeat the last
  thing said, the tool's messages included, and the whole text box; the user
  chose only the page on screen, only the game's text, and the same words
  heard the first time.
- Repeated questions: the user had to explain again what T says while the
  text is still appearing; the summary hadn't named that case.
- Escaped: the draft didn't say what T does outside the game's window, nor
  with a modifier (Shift+T opens BizHawk's tool box).
- Gates: none.
- Friction: `sanchin claim` needs `--as` from the main checkout, and exits
  with no claim otherwise.

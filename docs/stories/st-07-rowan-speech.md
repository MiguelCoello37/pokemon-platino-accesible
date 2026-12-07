---
id: ST-07
state: implemented
date: 2026-12-07
scenarios: tests/features/text-boxes.feature
plan: docs/plans/core/st-07-rowan-speech.md, docs/plans/tool/st-07-rowan-speech.md
---
# ST-07 — Hear Professor Rowan's speech as it appears

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear each page of Professor Rowan's speech as soon as
it appears, so that I can follow the start of a new game without seeing the
screen.

A [page](../glossary/page.md) is the text a text box adds between one stop
and the next. [ISSUE-01](../issues/issue-01-game-keyboard-focus.md) goes
first, so that the player can press A without switching windows.

Plans: [core](../plans/core/st-07-rowan-speech.md),
[tool](../plans/tool/st-07-rowan-speech.md).

## Gherkin

- [tests/features/text-boxes.feature](../../tests/features/text-boxes.feature)

## Acceptance criteria

1. As soon as the game starts writing a page, the player hears the whole
   page, without waiting for the game to finish writing it.
2. The tool says each page once: not again while the game finishes writing
   it or waits for A, nor when the player presses A to hurry the writing,
   and the tool doesn't cut it then either. The same text on a later page is
   heard again.
3. When a line of the previous page stays on screen, the player hears only
   the text the new page adds.
4. When the player presses A to go on while a page is still being spoken,
   the next page interrupts it.
5. When the text goes on by itself, without the player pressing A, the next
   page is heard after the one being spoken, which isn't cut.
6. A page is heard as continuous text: a line break is a space, the
   letters and punctuation of Spanish are kept, and a symbol that speech
   can't say is left out without losing the rest.
7. (no scenario: checked by ear, the game's text can't enter the repository)
   With the player's Spanish Platinum, started from the launcher, a new game
   is heard from Rowan's first page to the first list of options.

## Scenario delta

- + tests/features/text-boxes.feature: A page is heard whole as soon as it starts to appear
- + tests/features/text-boxes.feature: A page is heard once
- + tests/features/text-boxes.feature: Hurrying the writing neither cuts nor repeats the page
- + tests/features/text-boxes.feature: The same text on a later page is heard again
- + tests/features/text-boxes.feature: A line that stays on screen isn't heard again
- + tests/features/text-boxes.feature: Going on interrupts the page being spoken
- + tests/features/text-boxes.feature: Text that goes on by itself doesn't interrupt
- + tests/features/text-boxes.feature: A page is heard as continuous text
- + tests/features/text-boxes.feature: A symbol that speech can't say is left out

## Out of scope

- The options of a list (ST-09) and repeating a page (ST-08).
- Conversations and signs in the overworld, and battle messages: if they
  are heard already, a later story checks them.
- Full-screen texts with no text box, such as the control information
  (ST-14).
- A text box already on screen when the tool starts.
- What the voice does when a text box closes with nothing after it.
- NVDA's own silence at every key press: hurrying the writing with the
  keyboard cuts the page being spoken, and it can't be repeated until ST-08.
  With a gamepad, or without NVDA, it isn't cut. The user chose on 2026-12-06
  to leave NVDA's settings as they are, and not to say the page again.

## Retro

- Corrections: the product owner proposed three ready stories; the user
  chose to close only this one and refine the rest after hearing it. The
  user also declined any work on BizHawk's own shortcuts (F pauses, Ctrl+R
  reboots, P and F1 to F10 load a state): they stay as they are.
- Repeated questions: none.
- Escaped: nothing in the vision or decision 0001 foresaw that the new game
  can't go on without the touch screen; found by reading the decompilation
  before splitting the stories (ST-10). Criterion 2 promised
  that hurrying never cuts the page, without checking what NVDA does at a
  key press; the tech lead found it and the story came back once.
- Gates: the validator reads only the first line of a criterion, so
  "(no scenario: …)" has to be there; the first draft had it at the end.
- Friction: ST-04 was being delivered in the main checkout meanwhile, so
  this was written in a worktree.

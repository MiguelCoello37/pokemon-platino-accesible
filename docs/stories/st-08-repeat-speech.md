---
id: ST-08
state: pending
holder: po-st-08
---
# ST-08 — Repeat what was just said with one key

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear again what was just said by pressing T, so that
I don't lose a sentence I didn't catch, since the game can't go back.

Depends on ST-07.

## Acceptance criteria

1. With a text box on screen, T alone repeats its current page, whole.
2. With no text box on screen, T repeats the last thing said.
   [DOUBT: for how long after a text box closes should T still repeat it?]
3. T interrupts whatever is being spoken, and the game doesn't react to it.
4. (no scenario: a document) Decision 0001, point 10, asks for "a modifier
   plus a key"; it gets a dated note saying that the user chose a single key.
   [DOUBT: the same point says shortcuts are configurable: in this story or
   in a later one?]

## Out of scope

- Repeating from the gamepad.
- Going back further than the last thing said.

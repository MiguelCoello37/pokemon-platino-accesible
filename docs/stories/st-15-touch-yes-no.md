---
id: ST-15
state: pending
---
# ST-15 — Answer the touch-screen Yes/No

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear and answer the Yes/No that follows the control
information, so that choosing that information doesn't leave me stuck.

Depends on ST-09 and ST-10.

The game answers only to a touch on Yes or No here; any button makes it ask
for the touch. "No" shows the control information again
(`rowan_intro_app.c` in `pret/pokeplatinum`).

## Acceptance criteria

1. When the game waits for that answer, the player hears that it is a Yes/No
   and how to answer it, after the text being spoken.
2. The player can answer Yes or No without the touch screen, and the game
   goes on.

[DOUBT: how is it answered? One key for each answer, or choosing between them
and confirming with C?]

[DOUBT: what do T and C do while the game waits here?]

## Out of scope

- The text of the control information (ST-14).
- The other touch-screen Yes/No questions of the game.

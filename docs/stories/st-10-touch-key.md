---
id: ST-10
state: pending
holder: po-st-10
---
# ST-10 — Open Rowan's Poké Ball with a key

[Docs](../index.md) · [Stories](index.md)

As a player, I want a key that touches the Poké Ball for me when Rowan asks
for it, so that I can go on with the new game without using the touch
screen.

The game doesn't accept a button here: it only checks for a touch on the
ball (`rowan_intro_app.c` in `pret/pokeplatinum`).

## Acceptance criteria

1. When the game waits for that touch, the player hears which key touches
   the Poké Ball, after the text being spoken.
2. Pressing the key opens the Poké Ball and the game goes on.
3. The tool never touches the screen unless the player presses the key.

[DOUBT: the Yes/No after the control information also answers only to the touch
screen, and any button only makes the game ask for a touch (`rowan_intro_app.c`);
the player needs a way to hear it and answer it. Here, or in a story of its own?]

[DOUBT: which key? T is taken by ST-08.]

[DOUBT: what does the key do when the game isn't asking for a touch?]

[DOUBT: for the architect — decision 0001, point 10, leaves the game's
controls to BizHawk; is a tool that sends a touch within it?]

## Out of scope

- The other uses of the touch screen: the Pokétch, battles, the Underground.

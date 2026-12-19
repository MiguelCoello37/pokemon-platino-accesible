# Reading a screen of the game

[Docs](../index.md) · [Stack](index.md)

What the plan of a story that reads a new screen of the game from memory, and its delivery, do before the by-ear check.
Learned on ST-68 (the PC's team window, 2026-12-19), where both were missed; the retros of its story and plan hold the
account, and the [coach](../process-log.md) promotes this to a standard if it happens again.

## The plan traces the screen, in every mode, before it is closed

A plan names the screen's modes and what the player does in each, as the real game runs them, found with a hidden trace
([hidden traces](../implementation/index.md)): the story and the plan of ST-68 assumed the window closes with B, and in
the deposit mode, the one the player's save is in, it doesn't. The trace is step 1 of the plan, and its note goes to
`docs/implementation/` with the plan, not after it. A mode the story leaves out is said in the story's first lines, not
only in "Out of scope".

## A risk that a trace can settle is traced before it is left for the ear

The by-ear check is for what only an ear can judge (the word, the order, the rhythm); not for a fact the game's memory
holds. When a review, or the developer, names a risk of that kind — a value that may lag the cursor, a byte never seen
— it is settled with a frame-by-frame trace before the check, and the finding's outcome says what was traced.

For a screen that fills its data after the cursor moves (the PC's preview does, in two steps), trace from the frame the
key goes down, one dump per frame, and read each field in each frame; a trace that only compares before and after
misses the frames in between. `PcGame.PreviewLag` and `PcTeamSpeech` show how a fake reproduces it and how the speech
waits for it.

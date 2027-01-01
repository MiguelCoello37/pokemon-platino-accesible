# BizHawk's input in a frame

[Docs](../index.md) · [Implementation notes](index.md)

How BizHawk 2.11.1 builds the input of a frame, as an external tool sees it. Read in its source
(`MainForm.StepRunLoop_Core`, `InputManager.RunControllerChain`, `OverrideAdapter`) while planning ST-63,
2026-12-13; not run.

1. Each loop, `ActiveController` takes the player's keys and gamepad afresh (`LatchFromPhysical`, plus the
   virtual pad), and at the end of the chain whatever is still in `ButtonOverrideAdapter` is laid on top.
2. Then, for a frame that runs: `ButtonOverrideAdapter` is cleared, the tools' `UpdateBefore` runs, and the
   frame is emulated.

So an override set in `UpdateBefore` (and applied with `ActiveController.Overrides`) reaches that frame and is
laid on the next loop's `ActiveController` too. A tool that needs to read the player's own input in
`UpdateBefore` takes its overrides out (`UnSet`) in `UpdateAfter`.

A Lua script that goes on after `emu.yield()` does it between 1 and 2, so what it presses with `joypad.set` is cleared before the
frame. With the game paused, it presses, yields once more and only then unpauses: the next loop's step 1 lays it on top
(`MainForm.ProgramRunLoop`, run with the trace kit's [live games](trace-kit.md#playing-live), 2027-01-01).

To walk the real game unattended (ST-63, 2026-12-13): a copy of the tool, built against a copy of BizHawk,
whose speech goes to a file and which presses the shortcuts from a script after each frame, run on a hidden
desktop with `--load-state` and `--open-ext-tool-dll`. The config needs the copy's DLL in `TrustedExtTools`.

Lua's `joypad.set` holds buttons for the next frame and moves the character in a hidden BizHawk; it goes
through the same adapter, so it can't stand for the player's own key when trying the above.

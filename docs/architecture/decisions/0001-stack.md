# 0001 — Stack: a C# BizHawk external tool reading game RAM, speaking through Tolk

[Docs](../../index.md) · [Architecture](../index.md) · [Decisions](index.md)

**Status:** accepted · **Date:** 2026-12-06

## Context

The project needs a stack before its first story can be planned
([stack.md](../../stack/index.md)). The constraints come from the
[vision](../../vision.md#design-principles):

- *"The original ROM stays intact. The project never modifies or
  distributes the game"* (principle 3) — we can only observe a running
  game, never patch it, and no game data may enter the repository or CI.
- *"The player hears the text in the language of the ROM they load"*
  (principle 5) — reading text can't depend on one language.
- *"Speech is short, can be interrupted and repeated, and the player
  chooses how verbose it is"* (principle 4).
- The incremental path ends in **exploration** (step 2): the stack must
  expose the map, people and doors, not only the text on screen.
- The players are blind: launching and configuring the game must not need
  sight, and the emulator's own interface is not accessible.

## Decision

1. **Platform: Windows only, at first.** Most blind players use Windows
   with NVDA or JAWS. Speech sits behind an interface so another platform
   can be added by a later decision.
2. **Information source: the game's RAM**, read while it runs. Text is
   decoded from the generation-4 character encoding; menus, battle state
   and overworld state come from their structures in memory. No OCR.

   *Revised, 2026-12-08 ([0003](0003-read-the-rom.md)):* the loaded ROM is a
   second source, read only, for the words of what the game is showing.
3. **Emulator: BizHawk, pinned at 2.11.1** (its NDS core is melonDS). The
   project is a **BizHawk external tool written in C#**: a .NET assembly
   BizHawk loads, with access to memory, input and a per-frame callback.
   Moving to another BizHawk version is a technical story, because the
   external-tool API changes between versions.
4. **Speech: Tolk**, which speaks through the running screen reader (NVDA,
   JAWS and others) and falls back to SAPI, behind a project interface
   (`ISpeech`) that supports interrupting.
5. **Launch: a small accessible launcher** starts BizHawk with the
   player's ROM and the tool already loaded (EmuHawk's
   `--open-ext-tool-dll`). The player configures the project (verbosity,
   hotkeys) through the tool, by speech, never through BizHawk's windows.
6. **Supported ROMs: one address table per ROM version**, chosen by the
   game code in the ROM header. The first version supported is Spanish
   Platinum; each further version is a technical story. An unknown version
   is announced by speech, not guessed.
7. **Code layout:**
   - a **core** library targeting `netstandard2.0` — pure logic, RAM
     bytes in, speech events out; it knows neither BizHawk nor Tolk;
   - the **BizHawk tool** — targets the framework BizHawk 2.11.1's
     external tools require, adapts BizHawk's memory and input to the
     core and the core's speech to Tolk;
   - the **launcher**.
8. **Tests: NUnit + Reqnroll** (Gherkin), on two levels:
   - **acceptance on the core**, with synthetic memory built by the tests
     — runs everywhere, WSL and CI included;
   - **end-to-end, local only and on Windows**: headless BizHawk with the
     player's own ROM and save states, which git ignores. Tagged so the
     default run and CI skip it.

   Scenarios tagged `@pending` are skipped by a Reqnroll hook that calls
   `Assert.Ignore`.

   *Note, 2026-12-06 (ST-04):* "headless" became "with no interaction with
   any window": BizHawk runs in sight and speaks through the screen reader,
   and the tool records what it said (plan tool/st-04, D1).
9. **Development: the core and its tests build and run in WSL** with the
   .NET SDK; the BizHawk tool, the launcher and the end-to-end suite build
   and run on Windows, from the same repository.
10. **Project hotkeys:** the tool reads its own shortcuts (a modifier plus a
    key, configurable, announced by speech) for things like repeating the
    last speech and changing verbosity. The game's controls, keyboard or
    gamepad, stay BizHawk's.

    *Note, 2026-12-07 (ST-08):* the user chose a single key, T alone in the
    game's window, to repeat the page on screen; configuring shortcuts is
    left for a later story, once there are several.

    *Note, 2026-12-07 (ST-10):* the user accepted one exception to "the
    game's controls stay BizHawk's": the tool may touch the screen, only when
    the player presses the key for it, C alone in the game's window, where the
    game accepts only a touch. The touch goes through BizHawk's own input, and
    the tool still writes nothing to the game.
    With two shortcuts now, the user asked for a story to configure them.

## Alternatives considered

- **Windows and Linux (Orca) from the start; or all three platforms.**
  Reaches more players, but doubles the speech layer and narrows the
  emulator choice before the first step is playable.
- **OCR of the screen.** Independent of memory layouts, but imprecise with
  the DS's pixel font, slow, language-fragile, and useless for
  exploration, which needs the map rather than pixels.
- **Lua script in BizHawk or DeSmuME.** Quickest to start, but Lua can't
  reach the screen reader without a bridge DLL or a second process, and
  exploration logic in Lua is hard to test and keep.
- **A melonDS fork in C++.** Most control and a single executable, but
  maintaining an emulator fork and writing all the logic in C++.
- **An external process reading the emulator's memory.** Breaks with every
  emulator build and trips antivirus heuristics.
- **NVDA's controller API alone, or SAPI alone.** The first leaves JAWS
  users out; the second ignores the voice and rate the player already set.
- **End-to-end tests only, or core tests only.** The first leaves CI
  checking nothing and is slow; the second never proves the memory
  addresses are right.

## Consequences

- The player installs BizHawk 2.11.1 themselves and brings their own ROM;
  the project ships the tool, the launcher and Tolk.
- Every game-reading feature depends on knowing where things live in RAM.
  The community disassembly (`pret/pokeplatinum`) is the main reference,
  and addresses are per ROM version.
- CI can only run the core's acceptance suite. Whether the addresses are
  right is proven only by the local end-to-end suite, run on Windows by
  someone with a ROM.
- Linux and macOS players are out until a later decision.
- **Risk:** BizHawk issue
  [#3329](https://github.com/TASEmulators/BizHawk/issues/3329) reports
  that a tool using `MemoryDomains` throws `NullReferenceException` when
  loaded with `--open-ext-tool-dll`. The first technical story checks it
  on 2.11.1. If it still fails, the launcher needs another way to open
  the tool, and this record gets a dated revision.
  **2026-12-06 (ST-06):** it doesn't fail on 2.11.1; the launcher uses
  `--open-ext-tool-dll` with the ROM, and the tool reads memory.
- `.claude/sanchin.yaml` gets its components (core, BizHawk tool,
  launcher), scenario globs, acceptance command and gates once the
  solution exists.

## Retro

- Corrections: none; the user accepted every recommendation of the grill.
- Repeated questions: none.
- Escaped: the target framework of BizHawk 2.11.1 external tools, and
  whether `--open-ext-tool-dll` works with `MemoryDomains` (issue #3329),
  weren't confirmed from primary sources; both go to the first technical
  stories.
- Gates: none yet; there was no code.
- Friction: the user asked to see the whole question tree at once rather
  than round by round; with a tree this shallow, one round with
  conditional recommendations would have been faster.

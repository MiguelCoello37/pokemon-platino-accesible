# Plan — The tool gives the core the loaded ROM (ST-20)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-20 — Hear the moves in a battle](../../stories/st-20-battle-moves.md) · **Other plans:** [core](../core/st-20-battle-moves.md), which holds the contract

## 1. Current state

- `BizHawkMemory` reads one domain, `ARM9 System Bus`. It checks first that the domain exists, because BizHawk reads
  the current one when it doesn't, and turns exceptions into failed reads (`src/AccessiblePlatinum.Tool/BizHawkMemory.cs:10`).
- BizHawk lists the cartridge as the domain `ROM`, read so far only from Lua
  ([bizhawk-memory.md](../../implementation/bizhawk-memory.md)).
- `AccessiblePlatinumTool.Restart` starts a session with each game
  (`src/AccessiblePlatinum.Tool/AccessiblePlatinumTool.cs:58`).

## 2. Design

- `BizHawkDomain` (new) — one memory domain by its name: the check and the two reads `BizHawkMemory` has today,
  moved as they are.
- `BizHawkMemory : IMemory` — over the domain `ARM9 System Bus`. Nothing it does changes.
- `BizHawkRom : IRom` (new) — over the domain `ROM`.
- `Restart` passes a `BizHawkRom` to `GameSession.Start`.

## 3. Constitution checklist

- atdd: ok — what is said is in the core's scenarios; that BizHawk gives the ROM is checked by ear (criterion 9)
- core-puro: n/a — in the core's plan
- adaptadores-finos: ok — it only passes bytes
- lenguaje-del-dominio: ok — no new term
- fallos-esperados-sin-excepciones: ok — a read that fails is false, and the core says it
- god-module: ok — how BizHawk is read is in one class, which domain in each adapter
- magic-address: ok — no address here; the domain's name is named and cited
- literal-speech-text: n/a — says nothing of its own

## 4. Risks

- **The `ROM` domain hasn't been read from the tool.** Step 2 checks it before anything is built on it.

## 5. Tests

By ear, with the user, from the launcher, with NVDA, and the save state in slot 5 (F5): the first battle, with the
moves menu open. BizHawk's default keys for the game: the arrows, X for A, and Z for B:

1. F5: the selected move, with its type and its PP.
2. The arrows, all around: Turtwig's two moves, "Vacío" twice and "Salir", each at once. At an edge, silence.
3. T: never the move.
4. Z, and the menu again with X: the move again.
5. X on a move: nothing about the menu closing. In the next turn the move is heard with one PP less.
6. Back with Z, the menu opened by touching the screen with the mouse: silence until an arrow is pressed, and then the move.
7. Once with NVDA closed (SAPI): 1, and Z in the middle of the move cuts it.

The end-to-end suite gets no scenario: it presses no keys. It must stay green.

## 6. Steps

- [x] 1 — `BizHawkDomain`, `BizHawkMemory` over it, and `BizHawkRom`. The tool builds.
- [x] 2 — The check of §4, on a hidden BizHawk with the user's ROM: a temporary line in the tool writes to a file the
  game code at `0x0C` of the ROM, and it is `CPUS`. The line goes; the result goes in `bizhawk-memory.md`.
- [x] 3 — `stack.md`: a "Hear the moves in a battle" section with the checks of §5.
- [x] 4 — On Windows: `dotnet format` of the tool, the end-to-end suite green, the launcher built, and the checks
  with the user.

## 7. Open questions

None.

## 8. Decisions

None of its own: core plan, D2.

## 9. Implementation

- **Step 2, without a temporary line.** With the core done, the hidden BizHawk ran the tool as it is, recording what
  it said through `ACCESSIBLE_PLATINUM_SPEECH_FILE`, as the end-to-end suite does, from a copy of the save state in
  slot 5. It said "Listo. Platino, español" and the first battle's move with its name, its type in capitals (D1) and
  its PP: the `ROM` domain answers from the tool. Nothing temporary entered the code; the result is in
  [bizhawk-memory.md](../../implementation/bizhawk-memory.md).
- **ST-02's findings T7 and T9** cited lines of `BizHawkMemory.cs` whose code moved to `BizHawkDomain.cs`; `check`
  failed on them, and they now cite the lines where that code is.
- **Step 4.** The end-to-end suite passed 19 of 21: `TheGameHasTheFocusOnceItIsReady` and
  `TheToolsWindowDoesntCoverTheGameOnceItIsReady` failed, the tool's window keeping the focus. They failed the same
  on `main` without this story, run from the same session, so they were taken as Windows refusing the focus to a
  window started from a background process, not as this change. The user checked the seven points of §5 by ear.

## 10. Review

None of its own: the reviews' findings are in the [core plan](../core/st-20-battle-moves.md#10-review).

## 11. Retro

### Planning

See the [core plan](../core/st-20-battle-moves.md#planning).

### Delivery

See the [core plan](../core/st-20-battle-moves.md#delivery).

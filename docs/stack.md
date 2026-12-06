# Stack

[Docs](index.md)

**Not decided yet.** The architect closes it with a decision record in
[architecture/decisions/](architecture/decisions/index.md) before the first
story is planned. Then this page lists what was chosen and
`.claude/sanchin.yaml` is updated (components, scenario globs, acceptance
command, gates).

## To decide

- **How the game runs and is read** — a script inside an emulator (for
  example Lua in melonDS, BizHawk or DeSmuME), an external process reading
  the emulator's memory, or something else. Bounded by
  [vision principle 3](vision.md#design-principles): the ROM stays intact.
- **Speech output** — the player's screen reader (NVDA, JAWS, Orca), the
  OS text-to-speech, or both.
- **Platforms** — which operating systems blind players will use.
- **Language and test runner** — including how acceptance scenarios
  (Gherkin) run against the game, and how the runner skips `@pending`.

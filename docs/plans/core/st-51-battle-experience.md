# Plan — The core says the experience bar of the player's Pokémon (ST-51)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-51 — Hear how much experience my Pokémon has toward its next level](../../stories/st-51-battle-experience.md) · **Other plans:** [tool](../tool/st-51-battle-experience.md)

## 1. Current state

- `BattlePokemon.TryRead(…, BattleSide.Player, …)` already finds the player's box (types 0, 2, 4), checks that it points
  back and is in battle, and reads its 0x50 bytes, with the name from the `BattleMon`
  (`src/AccessiblePlatinum.Core/BattlePokemon.cs`, lines 69 to 135). It reads no experience: the box's bytes
  0x38 to 0x47 are not looked at.
- `BattlePokemonView` has the name, level, gender, HP bar's pixels, HP in numbers, condition and caught mark
  (`BattlePokemonView.cs`). No experience.
- `BattlePokemonSpeech` says one side's Pokémon with H or Shift+H (`BattlePokemonSpeech.cs`, line 31), with "can't
  read", "Not now" and a name that says nothing as "can't read". `GameSpeech` has one per key
  (`GameSpeech.cs`, lines 123 and 126), `GameSession.Press` maps each `Shortcut` to it (`GameSession.cs`, line 80) and
  ignores a key held (line 72).
- `HpBar.FilledPixels` holds the game's rule for a gauge's pixels (a bar moving, 256ths under the bar's length, never
  empty while it goes to more than 0), written for 48 pixels (`HpBar.cs`, line 28). `BattlePokemonSentence.Percent`
  rounds pixels to a percentage, half up, out of 48 (`BattlePokemonSentence.cs`, line 51).
- The fake `BattlePokemonGame` writes the player's box with a stale hit and no experience
  (`tests/AccessiblePlatinum.Core.Acceptance/BattlePokemonGame.cs`, line 224). `BattlePokemonSteps` has the battle's
  steps and Shift+H's (`BattlePokemonSteps.cs`, lines 20 to 113), among them "the player has opened the Bag from the
  battle" and "…the screen to change Pokémon from the battle", whose text is what the scenario outline gives.

### The experience bar in the game

Read in `pret/pokeplatinum` (commit `79f40c4`: `include/battle/healthbox.h`, `src/battle/healthbox.c`,
`battle_display.c`, `battle_controller.c`).

| What | Where |
|---|---|
| The `HealthBox` has, after `hpTemp` (0x34): `curExp` (0x38), `maxExp` (0x3C), `expReward` (0x40), `expTemp` (0x44), then `level` (0x48). All inside the 0x50 bytes the core already reads; the trace of ST-23 found `level` at 0x48, so these four are where the struct's alignment puts them. | `healthbox.h:73` |
| `curExp` is the experience from the level's start, `maxExp` what the level takes: both are differences of the species' experience at two levels. | `battle_controller.c:549`, `:1447` |
| The bar is 12 cells of 8 pixels: 96 steps. Never drawn on the opposing side, and not in a double battle. | `healthbox.c:62`, `:636`, `:644` |
| At level 100, the cells are cleared before drawing, whatever `curExp` says. | `DrawGauge`, `healthbox.c:1448` |
| The steps drawn are `expTemp * 96 / maxExp`, or the same shifted 8 bits when `maxExp` is under 96 (`expTemp` in 256ths). With 0 steps and something to reach, the first cell is drawn. The same rule as the HP bar's `FillCells`. | `FillCells`, `healthbox.c:1550` |
| At rest the game draws the box with `HealthBox_CalcExp(…, 0)`: `expTemp` is `S32_MIN` for the call, becomes `curExp` (in 256ths if `maxExp` is under 96) and is drawn; then `expTemp` is 0. So at rest the bar is `curExp`'s. | `healthbox.c:694`, `:901`, `UpdateGauge` `:1482`, `HealthBox_DrawGauge` `:1394` |
| A gain sets `curExp` and `maxExp`, and `expReward`, then `CalcExp` makes `expReward` the negative of what is left to gain and `expTemp` `S32_MIN`. `expTemp` moves from `curExp` to `curExp - expReward` and, when it gets there, `curExp` becomes that and `expTemp` 0. `expReward` stays after it (stale, as `damage` does). A level up draws the bar again from 0 with the next level's `maxExp`. | `battle_display.c:1108`, `healthbox.c:901`, `:924`, `:1394` |

### In the user's ROM

Traced on 2026-12-12 ([notes](../../implementation/battle-health-box.md)): the fields are where the table says, and
the steps at rest and while filling follow the rule above. **Except in a level up:** while the message, the stat
lists and a new move's questions are shown, the box already holds the new level's `curExp` and `maxExp` (25 of 57 in
the trace), and the bar on screen is still the full one.

### A level up

The refresh writes `command` 38 (`BATTLE_COMMAND_REFRESH_HP_GAUGE`) in the box, and the bar's next draw writes 25
(`BATTLE_COMMAND_UPDATE_EXP_GAUGE`). 38 alone doesn't say the bar is behind: the game sends the same refresh to the
active Pokémon's box when one that isn't out levels up (`SEQ_GET_EXP_WAIT_LEVEL_UP_EFFECT`, `battle_script.c`), and
there the bar is current. The game's experience task tells them apart. `BattleContext.taskData` points to it while it
runs and is 0 afterwards; it holds its step (`seqNum`) and the party slot it is giving experience to
(`tmpData[GET_EXP_PARTY_SLOT]`), and the box holds its own slot (`selectedPartySlot`, 0x26). After a level up's
moves, the task always draws the gauge again (`SEQ_GET_EXP_CHECK_LEARN_MOVE`), even with nothing left over.

Traced on 2026-12-12: `taskData` at context+0x178, `seqNum` at task+0x28, the slot at task+0x48. The level up is
steps 7 to 15 and then 3 and 4 (`SEQ_GET_EXP_GAUGE`, `SEQ_GET_EXP_WAIT_GAUGE`) with `command` still 38, and the
screen shows the full bar.

## 2. Design

### The contract with the tool

`Shortcut.PlayerExperience` (new): say the experience bar of the player's Pokémon. `GameSession.Press` takes it like
the others. The tool binds Shift+E to it.

### Reading

- `ExperienceBar` (new, public static, like `HpBar`): `Steps = 96`, and
  `FilledSteps(int curExp, int maxExp, int reward, int expTemp)`:
  - moving when `reward` isn't 0 and `expTemp` is neither 0 nor `int.MinValue`; then the steps are the game's from
    `expTemp` (256ths when `maxExp` is under 96) and it goes to `curExp - reward`, kept between 0 and `maxExp`;
  - otherwise the steps are `curExp`'s, in the same way, with the same minimum of 1 while it isn't 0;
  - a maximum of 0 or less is 0 steps.

  The game's rule for the pixels is shared with `HpBar` (D1).
- **A level up** (`BattlePokemon`): the bar is full (96 steps), whatever the box's experience says, when all of
  these hold: the box's `command` is 38; `taskData` isn't 0; the task's `seqNum` is 3 or more; and the task's party
  slot is the box's `selectedPartySlot`. An unreadable task is `MemoryUnreadable`.
- `BattlePokemonView` gains `ExperienceSteps`: `int?`, null where the game shows no bar: on the opposing side and in a
  double battle (a box of type 2 or 4). `BattlePokemon.TryRead` fills it from bytes 0x38 to 0x47 of the player's box
  of type 0, with `ExperienceBar.FilledSteps`. The level is the view's `Level`, as the game's own check uses.

### What is said

- `ExperienceSpeech` (new): `Press()` reads the player's side (`BattlePokemon.TryRead`) and gives, always interrupting:
  - "can't read" when the memory can't, or the name says nothing;
  - "Not now" with no Pokémon of the player's in battle, or when the first one has no bar (a double battle, the Safari
    Zone's box 6);
  - the name and "maximum level" at level 100; otherwise the name and "experience N percent".
- `BattlePokemonSentence` gains `NameOf(view)`: the name as the game shows it (D2). `ExperienceSpeech` joins the name
  and the rest with `Joined`, as H does.
- The percentage is the bar's steps out of 96, rounded to the nearest, half up (`Gauge.Percent`, D1).
- `GameSpeech.PlayerExperience()` passes Shift+E on.

| New `MessageId` | es | en |
|---|---|---|
| `ExperiencePercent` | experiencia {0} por ciento | experience {0} percent |
| `MaximumLevel` | nivel máximo | maximum level |

## 3. Constitution checklist

- atdd: ok — the story's scenarios first, red for the right reason; `ExperienceBarTests` are pure logic with many cases
- core-puro: ok — only `IMemory`
- solid: ok — the bar's rule and the boxes each have one reason to change
- adaptadores-finos: n/a — in the tool's plan
- lenguaje-del-dominio: ok — "player", "shortcut" and "experience bar" use the glossary's words; the entry for
  "shortcut" names Shift+E (step 6)
- fallos-esperados-sin-excepciones: ok — memory that can't be read is `MemoryUnreadable`, as in ST-24 and ST-23
- god-module: ok — the bar's rule has its own module; `BattlePokemon` keeps one reason to change (where the boxes are)
- magic-address: ok — the box's and the task's offsets, the refresh command, the task's step and the level 100 are
  named and cite the source
- literal-speech-text: ok — two new message ids; the name is the game's text

## 4. Risks

- **Three frames can be wrong** (not heard in practice): when a Pokémon that isn't out levels up before the active
  one gets its experience, the box holds 38 and the task is at the gauge step for the active slot just before the bar
  moves, and Shift+E would say 100 percent.
- **Not traced:** a level up of a Pokémon that isn't out, and a new move's questions. They come from the source.
- **A level up** draws the bar again from 0 with another `maxExp`, in the game's own order. If the trace shows the
  level byte and the maximum out of step for some frames, "maximum level" and the percentage may be of two different
  frames. The percentage is still a bar the screen shows at some instant of the animation.
- **Level 100 is not reachable** in the emulator with the save states there are. It is the source's, and the scenario.
- A Nidoran's name carries the gender symbol, and `GameText.Speech` decides what it says (D2).
- **A ball thrown after a benched level up** (from the review, not traced): the box can still hold 38 and the catch task
  uses the same pointer, so Shift+E might say 100 percent during the throw. The user chose to leave it until heard.

## 5. Tests

`tests/features/battle-experience.feature`, ST-51's thirteen scenarios. ST-23's `BattlePokemonGame` and
`BattlePokemonSteps` are extended, in plain numbers: the maximum is 96, so the steps are `curExp`.

- The player's box gets `curExp`, `maxExp` 96, a stale `expReward` of −7 and `expTemp` 0, as at rest.
- "the game has worked out an experience that will leave the bar filled 72, and still shows 48": `expReward` −24 and
  `expTemp` `int.MinValue`, the frame the game sets before the first draw.
- "the game shows the bar filled 72": `curExp` 72, `expReward` stale, `expTemp` 0.
- "at level 100 and shows its bar empty": level 100, `curExp` 0, `maxExp` 0.
- A double battle: the boxes of types 2 and 4, as in ST-23.
- At rest `command` is 25 and `taskData` 0.
- The steps for Shift+E, pressed and held, with the same shape as Shift+H's. The Bag and the Pokémon screen use the
  existing steps, which the outline's text matches.

NUnit:

- `ExperienceBarTests`: at rest; a bar moving (`expTemp` between `curExp` and where it goes), with a maximum of 96 or
  more and under it (256ths); the minimum of 1 step; `expTemp` `int.MinValue` and 0 at rest with a stale reward; a
  maximum of 0.
- `BattlePokemonTests`: the opposing side and a box of type 2 have no experience; a box of type 0 has it. A level up
  (criterion 3): 96 steps with `command` 38, the task at step 7 or 3 and its slot the box's; the box's own experience
  with another slot (a Pokémon that isn't out), with the task at step 1 (before the active one gets its experience),
  with no task and with `command` 25.
- `MessagesTests`: the two new messages in English.

By ear: criterion 9, in the [tool's plan](../tool/st-51-battle-experience.md#5-tests).

## 6. Steps

- [x] 1 — Trace the box in the user's ROM (hidden BizHawk, slot 5): bytes 0x38 to 0x47 at rest, and while the bar
  moves after the first win. If they aren't where §1 says, stop and fix this plan.
- [x] 2 — `Shortcut.PlayerExperience`, the two messages, the fake's experience, the steps for Shift+E. The scenarios
  are red because Shift+E says nothing.
- [x] 3 — The shared gauge rule (`Gauge`) out of `HpBar`, which keeps its tests green; `ExperienceBar` with its tests.
- [x] 4 — The view's `ExperienceSteps` with the level up's rule, `BattlePokemonSentence.NameOf`, `ExperienceSpeech` and `GameSpeech`. The
  scenarios are green, and ST-23's and ST-24's still are.
- [x] 5 — The [tool's steps](../tool/st-51-battle-experience.md#6-steps).
- [x] 6 — The glossary's "shortcut" says Shift+E.

They fit the 2 days.

## 7. Open questions

None. The level up's window (developer, 2026-12-12) is settled in §2 and D3.

## 8. Decisions

- **D1** — The game's rule for a gauge's pixels is one module, shared by `HpBar` (48) and `ExperienceBar` (96), and so
  is the percentage. *Why:* the rule is the game's own, one function for both gauges (`FillCells`); copied, a fix to
  one would miss the other.
- **D2** — The name is the whole text the game shows, nickname included, with no gender symbol removed, since this
  sentence has no gender. *Why:* the story asks for "the name the game shows"; H splits the symbol out only because it
  then says the gender.

- **D3** — A level up is told by the experience task, not by the box alone. *Why:* the box holds the same values when
  a Pokémon that isn't out levels up, where the bar is current, and reading the drawn tiles would need the video
  memory, which the tool doesn't read. The user chose that Shift+E says what the screen shows.

## 9. Implementation

- The bar the screen shows is in its own module, `ShownExperience`, with the level up's and level 100's rules, so
  `BattlePokemon` keeps one reason to change.
- At level 100 the steps are 0 and `ExperienceSpeech` says "maximum level" only with an empty bar: while the level up to
  100 is shown, the full bar is said (the user's choice at review).
- One scenario more than planned, "The full bar is heard while a level up is shown" (atdd).
- `HpBarTests` unchanged. No test of the opposing side's missing bar: nothing reads it, so it can't be observed; the box
  of type 2 is the double battle's scenario.

## 10. Review

| Source | Kind | Finding | Outcome |
|---|---|---|---|
| generic-spec | hard | The feature is still `@pending` | No change: the close commit drops the tag |
| generic-spec | judgement | No unit test of the views without a bar | Justified in Implementation |
| generic-spec | judgement | Level up tests always use party slot 0, and no step 2 | Fixed: tests for both |
| generic-spec | judgement | A catch task after a benched level up may read as a level up | Risk in §4 (user) |
| generic-spec | judgement | Reaching level 100 says "maximum level" with a full bar on screen | Fixed: 100 percent (user) |
| generic-standards | hard | The level up's full bar has no scenario (atdd) | Fixed: scenario added (user) |
| generic-standards | hard | `NameOf` takes the whole view for its name (solid I) | Fixed: takes the name |
| generic-standards | hard | `GameSession.Press` grows its switch (solid O) | Justified: the switch is how every shortcut is taken, as before |
| generic-standards | judgement | `ExperienceSpeech.Press` shares its checks with `BattlePokemonSpeech` | Justified: three lines of rules with different endings |
| generic-standards | judgement | `BattlePokemon` had a second reason to change | Fixed: `ShownExperience` |
| generic-standards | judgement | Word buffers sized as pointers | Fixed |
| generic-standards | judgement | "experience bar" not in the glossary | Fixed |
| generic-standards | judgement | `Gauge.Filled` takes six values | Justified: the game's own function's inputs, two callers |
| generic-standards | judgement | Comments that say what; `HpBar`'s comment out of place | Fixed |

The project review was made in the same two passes, which read the standards, the story and the plans; it found nothing
further.

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none; every choice of the player's was in the story, and the technical ones were decided here.
- Escaped: that Shift+E is free in BizHawk's default hotkeys, which the story left to the tech lead: it is: no
  hotkey in the `config.ini` of BizHawk 2.11.1 (the user's install and the launcher's copy) is Shift+E.
- Gates: `scripts/sanchin check`.
- Friction: the experience fields were not traced in the user's ROM while planning, to save time; step 1 did it and
  found the level up's window, which came back to planning. It was traced here before closing.

### Delivery

- Corrections: none; the user chose at review what Shift+E says on reaching level 100 and checked criterion 9 by ear.
- Repeated questions: none.
- Escaped: the plan didn't see the level up to 100, and left the level up's full bar with no scenario; the review found
  both.
- Gates: `scripts/check --no-pending`, the story's scenarios with `@pending` run on their own, and
  `scripts\windows-checks.ps1` (end-to-end 21 of 21).
- Friction: `scripts/check` with its default runs every story's `@pending` scenarios, so other stories' unbuilt ones show
  as failures.

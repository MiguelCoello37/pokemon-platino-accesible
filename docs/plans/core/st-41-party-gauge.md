# Plan — The core says the party gauge when the game shows it (ST-41)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-41 — Hear how many Pokémon the trainer has, and how many are still standing](../../stories/st-41-party-gauge.md) · **Other plans:** none; the tool and the launcher don't change (no key)

## 1. Current state

- Nothing in the core knows the gauge. `GameSpeech.AfterFrame` has no module that looks at it
  (`src/AccessiblePlatinum.Core/GameSpeech.cs:55`).
- A battle text is spoken without interrupting, and only a press the game waits for cuts it (ST-22,
  `src/AccessiblePlatinum.Core/BattlePresses.cs`): a gauge spoken with `interrupt: false` waits for a text, and a
  text that starts with no press waits for the gauge. Criterion 5 needs nothing more.
- `BattleSubscreen.Find` finds the battle through its touch screen (`src/AccessiblePlatinum.Core/BattleSubscreen.cs:57`),
  which the game frees when the Bag or the Pokémon screen opens. `BattlePokemon` reads `AddressTable.ScreenData` itself
  (`src/AccessiblePlatinum.Core/BattlePokemon.cs:68`), as this plan must.
- The fake's `BattleSystem` is 0x2450 bytes long and writes only the type and the ties between its blocks
  (`tests/AccessiblePlatinum.Core.Acceptance/BattleSystem.cs:36`): the gauges' pointers at 0x1A0 fit.

### How the game keeps the gauge

Read in `pret/pokeplatinum` (commit `79f40c4`: `include/battle/party_gauge.h`, `src/battle/party_gauge.c`,
`src/battle/battle_display.c` `Task_ShowPartyGauge` and `Task_HidePartyGauge`, `src/battle/battle_controller.c`
`PartyGaugeData_Fill`, `include/struct_defs/battle_system.h`, `include/sprite.h`). **No new address is needed**:
`AddressTable.ScreenData` leads to the `BattleSystem`.

- The balls' state is not a field of the gauge: the game builds `PartyGaugeData` (one `PartyStockStatus` for each
  Pokémon that is not an egg or empty), gives it to `PartyGauge_Show`, and keeps only the sprites. Each of the six
  balls is a sprite whose animation says what it shows (`PokeballsAnimationFrame`).
- `PartyGauge_Show` makes the arrow and all six balls in one call, each ball already with its animation, and then
  `BattleSystem_SetPartyGauge` stores the pointer. `Task_HidePartyGauge` frees the gauge and sets the pointer to
  null in the same call. A new gauge needs a later task, so there is a frame with no gauge between two.
- After a delay each ball switches to its mirrored animation (`flipAnimation`, `FlippedAnimationFrame`): the same
  state, the other side's look. So the animation says the state by its remainder of 3, not by its number.

| Structure | Field | Offset |
|---|---|---|
| `BattleSystem` | `partyGauges[2]`: pointers, 0 when the side shows none; index 0 is ours, 1 is theirs (`PartyGaugeSide`) | `0x1A0` |
| `PartyGauge` | `arrow` (`PartyGaugeArrow`, `0x1C` bytes) | `0x00` |
| | `pokeballs[6]`, `0x30` bytes each | `0x1C` |
| ball (`PartyGaugePokeballs`) | `managedSprite` (pointer) | `0x00` |
| | `side` (4 bytes) | `0x08` |
| | `ballSlot` (1 byte) | `0x2D` |
| `ManagedSprite` | `sprite` (pointer) | `0x00` |
| `Sprite` | `activeAnimID` (2 bytes) | `0xF0` |

| Animation (`PartyGaugeAnimIndex`) | Ball |
|---|---|
| 0, 1, 2 | healthy, with a status condition, fainted — as the opposing side draws them |
| 3, 4, 5 | the same, as the player's side draws them |
| 6 | empty slot |

`PartyGaugeData_Fill` makes a ball "with a status condition" when the Pokémon has HP and a status, "healthy" when it
has HP and none, "fainted" without HP, in the party's order for that battler. In a battle with partners
(`BATTLE_TYPE_TAG`, 2vs2) one gauge holds the balls of both partners.

### In the user's ROM

Traced on 2026-12-09 on a hidden BizHawk 2.11.1, from a copy of the save state in slot 4: a battle against a
trainer ("Chica Nati saca a BIDOOF") with the player's row on screen.

- `partyGauges[0]` was the gauge on screen and `partyGauges[1]` was 0, at the offsets above. All six balls had `side`
  0, `ballSlot` 0 to 5, a sprite, and the animation at `0xF0`: 0, 0, 6, 6, 6, 6 for a player with two Pokémon — the
  mirrored healthy animation, as the delay says, and empty slots.
- The hide ended with both pointers 0 two frames later, the arrow's task first and the balls' state 100.
- Only the healthy and the empty animations were seen. The statused and fainted ones, the opposing side's gauge, the
  gauge at the very start of a battle and the one in the middle of it come from the decompilation (see §4).

## 2. Design

### Reading

- `PartyGauges` (new, static) — the layout of §1. `TryRead(IMemory, AddressTable, out PartyGaugeView? ours, out
  PartyGaugeView? theirs)`: false when the memory can't be read. A side with no gauge is null. A gauge counts only if
  its pointer is in main RAM and all six of its balls say so: `side` is the side's index, `ballSlot` is the ball's
  place, the sprite is readable and its animation is 6 or less. Anything else is no gauge: another screen's structure
  at the same offsets is not told by its type but by this signature, as `BattlePokemon` tells a box by its back
  pointer.
- `PartyGaugeView` (new) — the gauge's address, and the count of Pokémon, of standing ones and of ones with a status
  condition. A ball is empty with animation 6; otherwise its state is the animation's remainder of 3 (0 healthy, 1
  with a status condition, 2 fainted). The address is how the speech tells a new gauge from the same one.

### What is said

- `PartyGaugeSentence` (new) — one view as a sentence, with the side's message and the parts joined with
  `MessageId.Joined`. "En pie" counts the healthy and those with a status condition and is always said; "con estado"
  is left out when its count is 0 (criterion 3, D2).
- `PartyGaugeSpeech` (new) — `AfterFrame()`: reads the gauges, and for each side whose address is not the one seen
  in the last frame, says its sentence once. The trainer's first, then the player's, whichever the frame found. Always
  `interrupt: false`. A side that shows no gauge forgets its address, so the next gauge counts as new; a read that
  fails changes nothing and says nothing, as an unreadable question does (D1). False when something couldn't be spoken.
- `GameSpeech.AfterFrame` calls it after the battle's question and before the actions menu (D3). Nothing is said by a
  key, and `Repeat()` doesn't change.

| New `MessageId` | es | en |
|---|---|---|
| `PartyGaugeTheirs` | Rival: {0} | Rival: {0} |
| `PartyGaugeOurs` | Tu equipo: {0} | Your team: {0} |
| `PartyGaugePokemon` | {0} Pokémon | {0} Pokémon |
| `PartyGaugeStanding` | {0} en pie | {0} standing |
| `PartyGaugeWithCondition` | {0} con estado | {0} with a status condition |

## 3. Constitution checklist

- atdd: ok — the story's seven scenarios go red first, for the right reason: nothing is said (step 1)
- core-puro: ok — only `IMemory` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "party gauge" and "status condition" are in the glossary; the code says `PartyGauge`, never
  party balls, ball counter or party indicator; "ball" is the glossary's own word
- fallos-esperados-sin-excepciones: ok — a read that fails is false from `PartyGauges.TryRead` and the speech says
  nothing (D1)
- god-module: ok — the layout, the counting, the wording and the moment of saying are four modules; `GameSpeech` gains a line
- solid: ok — nothing here is a family to extend; `PartyGaugeSpeech` has one reason to change, and `BattleSide` stays as it is
- magic-address: ok — offsets named and cited, and the trace says which were seen
- literal-speech-text: ok — the five phrases are `MessageId`s

## 4. Risks

- **Not traced:** the statused and fainted animations, the opposing side's gauge, a gauge at the very start of a battle
  and one in the middle of it, a gauge in a double battle or with a partner. They come from the decompilation, whose
  offsets were all right here, as in ST-24. If the opposing gauge was at another place, criterion 1 would fail by
  ear (step 4).
- **The order inside one frame.** If the game shows both gauges in the same frame, the trainer's goes first by this
  plan's rule. If it shows them in different frames, they come in the game's order, which the story's criterion 2 says too.
- **A gauge the tool meets half shown** (a save state loaded in the middle of it) is said once, as a new one. The tool
  starts in the middle of nothing else.
- **Another screen's structure** at `0x1A0` could look like a gauge: the signature of `side` and `ballSlot` in six balls
  and a readable sprite makes it very unlikely, and the unit test `AnotherScreensStructureIsNoGauge` guards it.
- **By ear, criterion 7:** the user's states don't hold the start of a battle against a trainer: slot 4 is already past
  the trainer's gauge (the player's row is on screen) and slot 5 is past both. It needs a save made before the first
  battle against Barry, or the player walking to it.

## 5. Tests

`tests/features/party-gauge.feature`, the seven scenarios, with new files; plain numbers, as in the other fakes:

- `PartyGaugeGame` (new) — the gauges as the game keeps them: a block for each gauge, six ball blocks with their
  sprites, and the two pointers in the `BattleSystem` the scenarios' battle already has. What isn't given is filler, not 0:
  the sprites carry other numbers in the fields around the animation, and a gauge's arrow is made too. So the
  scenarios can't pass by another way:
  - the player's balls carry the animations traced (the mirrored ones), the trainer's the ones the game gives at
    the start, so reading by the number alone would fail one of them;
  - showing a side that already has a gauge frees it, with a frame with no gauge, and makes another at another address,
    as the game does between two gauges; the facts of the other side stay;
  - the balls follow the table: healthy, then with a status condition, then fainted, then empty.
- `PartyGaugeSteps` (new) — "a battle against a trainer has started" (the battle's type and its screen, through
  `BattleSystem`), "the game shows the party gauges:" and "the game has shown the party gauges:" (the table; a frame
  after, through `GameFrames`). The other steps exist (`SpeechSteps`, `TextBoxSteps`).

NUnit, `PartyGaugeTests`, through the session:

- the trainer's animations are read by the remainder of 3 as well (mirrored ones, with a status condition and fainted);
- a gauge seen in several frames is said once, and the same side's next gauge at another address is said again;
- a gauge of six empty balls says "Rival: 0 Pokémon, 0 en pie" (D2);
- a battle against a wild Pokémon says nothing, and no battle says nothing (criterion 6);
- `AnotherScreensStructureIsNoGauge`: junk at the offsets of the structure says nothing;
- memory that can't be read says nothing and doesn't mark the gauge as seen;
- `MessagesTests`: one whole sentence's messages in English.

By ear, criterion 7, with the user, from the launcher, with NVDA: a save made before the first battle against Barry,
or walking to it from the first save of the game:

1. The two rows come with no key pressed: "Rival: 1 Pokémon, 1 en pie", then "Tu equipo: 1 Pokémon, 1 en pie".
2. No battle text is cut while they are said, and the text after them is heard whole.
3. In the battle against Chica Nati (a trainer with several Pokémon), when she sends the next Pokémon, her row is
   heard again with the Pokémon left.
4. A wild Pokémon: nothing of this.
5. Once with NVDA closed (SAPI): 1.

## 6. Steps

- [x] 1 — `PartyGaugeGame`, `PartyGaugeSteps` and the messages' ids; the seven scenarios red because nothing is said.
- [x] 2 — `PartyGauges`, `PartyGaugeView` and `PartyGaugeSentence`, with their NUnit tests.
- [x] 3 — `PartyGaugeSpeech` in `GameSpeech`: the scenarios green, and the other NUnit tests.
- [x] 4 — On Windows: `dotnet format`, the end-to-end suite green, and the checks of §5 with the user.

They fit the 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — A read that fails says nothing and doesn't mark the gauge as seen: the next frame tries again. It is not
  `MemoryUnreadable`: there is no key that asked, and the game shows the gauge for a moment, as with the battle's question
  (ST-22).
- **D2** — A gauge of six empty balls is heard too: "Rival: 0 Pokémon, 0 en pie". The story only leaves out "con estado"
  when it is 0; the game shows the gauge, and the player hears what it shows.
- **D3** — The gauge goes after the question and before the actions menu and the text boxes: in a frame in which a
  gauge and a text begin, the gauge is heard first (criterion 5 keeps the rest in order).
- **D4** — A gauge is told by its address, not by its content: the game frees one and makes another, with a frame between,
  and the second gauge of a trainer with the same balls is heard again (criteria 1 and 4).

## 9. Implementation

- **Step 1.** The seven scenarios were red for the right reason: only the tool's start-up message was heard.
- **Steps 2 and 3.** As designed, with two changes from the review (§10): `PartyGaugeSentence.Of` takes the
  `BattleSide`, and `PartyGaugeSpeech` tells `TextBoxSpeech.WaitForWhatIsSaid()` before it speaks, so a page started
  after a press made before the gauge doesn't cut it.
- **Deviations.** `MessagesTests` checks the five messages one by one, not a whole sentence: the acceptance project
  can't see the core's internal types and no supported ROM is in English.
- **Step 4 (2026-12-10).** End-to-end suite: 21 passed. The first run failed 3 tests with BizHawk's "Initialization
  Error", with no audio output connected; see [BizHawk window](../../implementation/bizhawk-window.md).
- **Ear check.** The user heard it from the launcher and answered that it sounds right. Which battle it was, SAPI and
  a wild Pokémon (§5, points 3 to 5) weren't reported.

## 10. Review

Two reviews over the diff from `main`, each by a sub-agent (spec and standards). The user chose to fix finding 1 and to
leave the internal ones to the developer.

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| 1 | generic-spec, generic-standards | hard | `PartyGaugeSpeech` | A press before the gauge stayed pending, so the next page cut it (AC 5). | Fixed, with a unit test seen red without the fix. |
| 2 | generic-standards | judgement | `PartyGauges.TryRead` | Reading the screen data as a `BattleSystem` repeats `BattlePokemon.TryRead`. | Left: two short reads that check different lengths. |
| 3 | generic-standards | judgement | `PartyGaugeGame.AddressOf` | It repeats the fake's pointer read. | Fixed. |
| 4 | generic-standards | judgement | `PartyGauges.TryReadAnimation` | No test with a sprite that can't be read. | Fixed: test added. Unreadable screen data stays untested. |
| 5 | standards-core | hard | `PartyGaugeSentence.Of` | It took any `MessageId` and handled two. | Fixed: it takes the `BattleSide`. |
| 6 | spec | judgement | plan §5 | No whole sentence in English. | Left: see §9. |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none. The criteria left no question for the player.
- Escaped: none known.
- Gates: `scripts/sanchin check`.
- Friction: the party's state is not a field of the gauge: it was found by tracing the ball sprites. Slots 6 and 7 no
  longer hold a battle, and no slot holds the start of one against a trainer.

### Delivery

- Corrections: after the checks on Windows the user asked for the launcher to be updated before the ear check.
- Repeated questions: none.
- Escaped: the plan missed that a press before the gauge made the next page cut it; the review found it.
- Gates: `scripts/check --no-pending` green (1245 passed; the skipped are other stories' `@pending` scenarios),
  format ok, sanchin ok; end-to-end 21 passed.
- Friction: without an audio output BizHawk opens an error dialog, and the end-to-end suite only says the tool said
  nothing.

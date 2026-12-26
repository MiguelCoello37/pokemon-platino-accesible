# Plan — V says which button to step on next in the Pastoria Gym (ST-79)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-79 — Ask for a hint in the Pastoria Gym](../../stories/st-79-pastoria-gym-hint.md) · **Other plans:** none
(V already reaches the core, [tool plan of ST-74](../tool/st-74-veilstone-gym-hint.md))

It is built on [ST-78's plan](st-78-pastoria-gym-buttons.md) and starts once ST-78 is on `main`: what this plan calls
"ST-78's" is designed there, and its names may have changed on the way.

## 1. Current state

- **V serves one gym.** `HintSpeech` answers "Ahora no" on any map but the Veilstone Gym's
  (`src/AccessiblePlatinum.Core/HintSpeech.cs:38`), and the rest of its sentence is that gym's: the hit under way, the
  bags, the search (`:43` to `:74`). Its messages are too: the hint has a place for the way of the hit, and "El camino
  a la líder está abierto" speaks of a woman (`src/AccessiblePlatinum.Core/Messages.cs:381`, `:386`).
- **The search of Veilstone**, `GymWay`, is over bags and tyres and a floor of one bit a tile. Nothing in it fits here:
  this gym is two lands high, and a tile of a crossing is walked at two heights.
- **The floor the player can walk** is read by `WayOfMap.TryReadFloor` (`src/AccessiblePlatinum.Core/WayOfMap.cs:59`),
  once, as the gym is now. It counts tiles, not tiles at a height.
- **ST-78 gives** the buttons with their numbers and colours, the water's level, `PastoriaGround` for any level, the
  buttons that would move the water, and `WaterSpeech`, which knows from the change of level to the end of the game's
  task that the water is moving. It keeps that to itself.
- **The suite's steps** for V, and the one that follows each hint, belong to the steps of the Veilstone Gym
  (`tests/AccessiblePlatinum.Core.Acceptance/VeilstoneGymSteps.cs:111`, `:115`).

### What a throwaway search showed

- Over the real gym, refining ST-78 ([the gym's note](../../implementation/pastoria-gym.md#the-puzzle)): 6 buttons from
  coming in, each the only best one, and no state without a way.
- Over the made-up floor of [ST-78's plan](st-78-pastoria-gym-buttons.md#5-tests), 2026-12-26: the seven hints of the
  scenarios and the one from 3,33 are each the only best button, following them opens the way in 6, and from 3,6 with
  the water up the Leader is in reach. None of it needs a step onto a wall.
- That floor gives ST-78's ways only if `0x59` shuts a tile when **the water gives it its height**, not whenever the
  tile is as high as the water: the game asks for the source of the height (`src/terrain_collision_manager.c:321`,
  commit 79f40c4), and on a tie the source is the ground.

## 2. Design

**`HintSpeech`** keeps what is common to every gym: the overworld that can't be read, "Ahora no" outside the gyms with
a hint, and speaking. It takes a list of **`IGymHint`** (new, internal): `Map`, and `Say(view)`, the sentence for the gym
as it is. `GameSpeech` makes the list. Another gym will be one more entry.

**`VeilstoneHint : IGymHint`** (new): what `HintSpeech` does today from the map on, moved as it is. `GymWay` and its
result become `VeilstoneWay` and `NextHit`, and the message `GymHint` becomes `BagHint`: with two gyms, the old names
say nothing. Nothing heard in that gym changes.

**`PastoriaHint : IGymHint`** (new), in order:

1. The level can't be read (`PastoriaGym.WaterOf`): the message of the unreadable memory, as here in any later point.
2. The water is moving: "Ahora no". It is when `WaterSpeech.Moving` says so, or when the player is on a button that would
   move the water at this level: the game takes 15 frames from the step to the task, and the level is still the old one.
3. `PastoriaWay.Next`: the way open, "El camino al líder está abierto"; a button, "Pista: …" with the name and the number
   `GymButton` gives it; none, "Ahora no", as in Veilstone. Without people in the way, there is always one.

**`WaterSpeech.Moving`** (new): whether it is waiting for the end of the water. The wait is ST-78's, unchanged.

**`PastoriaWay`** (new, static): the search. `Next(pool, level)` gives `NextButton(Open, Button)`.

- Breadth first, counted in buttons. A state is a level and where the player stands. After the first button, that is the
  button itself, for its colour is the level: with the start, 11 states at most, so nothing has to be packed in bits.
- From a state, the part of the floor that can be walked without moving the water. If the Leader is in reach from it,
  that state ends the search; if not, each button at its edge is a next state, at that button's level.
- Ties: the buttons in the order of ST-78's table, and the first way found stays. The same gym always gives the same
  hint. In the real gym there are none.

**`PoolFloor`** (new): the floor of the gym at any level, as the people stand now. `WayOfMap.TryReadPool(view, out
pool)` makes it, false when the map's memory can't be read. It holds the terrain and the heights, read once for the whole
search, the tiles shut by people, doors and accesses, and the player's `Spot`.

- `PartFrom(spot, level)`: a walk over ST-78's `PastoriaGround` at that level. It gives the spot each button that would
  move the water is stepped on at, and whether the Leader is in reach.
- A button is entered by a step like any other, not by the looser last step of a way, so G has a way to every button a
  hint names. The Leader is in reach when `CanEnd` allows the last step onto (13,4), as G to him. His tile is a constant
  of `PastoriaGym`, as in Veilstone, and nobody walks through it.
- A new state starts at `Start(button, height the button was stepped on at)` with the new level, as G does after the
  water stops: the character's height doesn't change with the water.
- `Unreadable`: a land that couldn't be read on the way. `PastoriaHint` looks at it after the search.

**The walk over a floor** is written once: `WayOfMap.TryReadFloor` and `PartFrom` share it. It marks spots, not tiles: a
crossing walked over isn't walked under. In the Veilstone Gym, with no bridges, it is the same.

**Texts** (`MessageId`): `ButtonHint` ("Pista: {0}" / "Hint: {0}") and `MaleLeaderInReach` ("El camino al líder está
abierto" / "The way to the Leader is open").

The summaries that name only the Veilstone Gym (`Shortcut.Hint`, `GameSession.Press`, `GameSpeech.Hint` and the tool's
`ShortcutKeys`) name both.

Why this shape: the two puzzles share the question and nothing of the answer. One search for both would need a state
that fits bags and water, and each gym would carry the other's.

## 3. Constitution checklist

- atdd: ok — the story's scenarios, red before any code
- core-puro: ok — `IMemory`, `IRom` and `ISpeech` only, through what exists
- adaptadores-finos: n/a — only a comment of the tool changes
- lenguaje-del-dominio: ok — hint, gym button and water level are in the glossary
- fallos-esperados-sin-excepciones: ok — memory or cartridge unreadable ends in its message; no way ends in "Ahora no"
- solid: ok — a gym's hint is an entry in a list wired in `GameSpeech`; `HintSpeech` no longer changes with each gym
- god-module: ok — the gym's facts, its floor, the search and what V says are apart
- magic-address: ok — the Leader's tile named and cited (events.json of the gym); no new address
- literal-speech-text: ok — message ids, in both languages

## 4. Risks

- **ST-78 ends up different from its plan.** Step 1 starts by reading its section 9 and its code. If there is no ground
  for a level other than today's, or no wait for the water to ask, stop and come back.
- **V in the frames between the step and the task.** Point 2 covers them. A scenario alone wouldn't show the gap: the
  units press V frame by frame.
- **A task that isn't the water's**, with the player on a button already pressed (the start menu, a talk): it doesn't
  silence the hint, for `Moving` begins only with a change of level.
- **A saved state loaded while the water moves**, with nothing seen before: V gives the hint for the level the water is
  going to, which is the right one a moment later.
- **The time of a press.** At most 11 walks over some 1,000 tiles, with their heights, on .NET Framework, and the game
  waits meanwhile. Step 6 measures it: over half a second, it stops and comes back as an open question.
- **Decision 0003**: the suite can't have the gym's real floor. Step 6 looks at the real one.

## 5. Tests

- `tests/features/pastoria-gym.feature`, the scenarios of ST-79, with `ACCESSIBLE_PLATINUM_RUN_PENDING=1` and a filter
  on them, over the floor of ST-78's plan. Those of ST-74 stay green throughout.
- **The steps of V** ("the player presses V", "has pressed V", "follows each hint until…") move from
  `VeilstoneGymSteps` to a class of their own, for both gyms. Following one hint is each gym fake's: the loop ends when
  "El camino a la líder está abierto" or "El camino al líder está abierto" is heard, and fails after 30.
- **Following a hint here**: read the button from what was heard; with a fill over the fake's own rule of a step, not
  the core's, check that the player can walk to a tile beside it; put them there, at the height of that fill; step onto
  the button, and let the water stop. "The player has stepped on 6 buttons" counts those.
- **Units**, through the tool:
  - V at each frame from the step onto a button to the end of the water says "Ahora no", and the hint right after.
  - The start menu open with the player on a button already pressed: the hint is said.
  - A trainer in the only corridor to the button leaves "Ahora no"; out of it, the hint comes back.
  - On a small floor where a corridor crosses over another, the button beyond the lower one isn't the hint of who
    walks the upper.
  - On a small floor with two buttons as good, the hint is always the same.
  - The saved game with another map's features, the objects and the cartridge unreadable: the message of the memory.
  - The Leader away changes nothing.
  - The wording in English.

## 6. Steps

- [x] 1 — ST-78 read as it was built. The steps of V in their own class, and the fake that follows a hint; the
  scenarios of ST-79 red for the right reason (V says "Ahora no"). `@pending` stays until the close.
- [x] 2 — `IGymHint` and `VeilstoneHint`, with the renames: nothing heard changes, the whole suite green.
- [x] 3 — `PastoriaHint` up to point 2, with `WaterSpeech.Moving` and the texts: the units of the water moving green.
- [x] 4 — The walk over a floor shared, with ST-74's scenarios still green; `PoolFloor` and its crossing.
- [x] 5 — `PastoriaWay` and the rest of `PastoriaHint`: every scenario of ST-79 and the units green.
- [x] 6 — With the player's permission, a hidden and silent BizHawk over a copy of their slot in the gym: the core run
  over dumps of the game's memory at the three levels gives the hints of the gym's note, and a press is timed. ST-78's
  dumps serve if they were kept.
- [x] 7 — The player's guide in both languages (the line of V), `scripts/check` green, the build installed
  (`scripts/install-tool.ps1`) and criterion 7 by ear.

They fit the 2 days.

## 7. Open questions

## 8. Decisions

- **D1** — The hint is searched for at each press, in the key's own call, as in Veilstone (ST-74, D1 and D2).
- **D2** — One search per gym behind a common `IGymHint`, not one search for all.
- **D3** — "While the water is moving" begins at the step onto the button, not at the change of level: for the player it
  is one thing, and a hint in between would name the button they are on.
- **D4** — People stand in the way where they are now; the search doesn't guess where they may walk (ST-74, D4).
- **D5** — No player-facing choice was open after the story; the technical ones were the tech-lead's, as the player
  asked.

## 9. Implementation

- Following one hint is in each gym's steps (`IHintFollower`), not in the gym fakes: it needs the pad and the frames.
  The Pastoria fake's rule of a step is `internal` for it.
- Built in parallel with ST-78, on its branch before it merged; it reached `main` with no code changed since.
- `PoolFloor` also shuts the Leader's tile, and `FloorWalk` is the walk it shares with `WayOfMap.TryReadFloor`.
- A hint is "Ahora no" from the frame the location reaches the button: until then the player isn't on it yet.
- Step 6 took one dump, not one a level: V answers for the water and the tile of the dump, so the other levels were
  searched from it.
- Step 6, on a dump of the player's slot 1 with the core on .NET Framework: V gave the hint of the water as saved, and
  the search from each button of the gym's note gave its six buttons and then the way open; 86 ms the first press, 11 after.

## 10. Review

| # | Source | Kind | Finding | Outcome |
|---|---|---|---|---|
| 1 | generic-standards | hard | HintSteps: the gym is picked by an if on the map, and its open sentences are listed | fixed |
| 2 | generic-standards | judgement | WayOfMap.TryReadPool picks the gym ground a second time | fixed |
| 3 | generic-standards | judgement | PoolFloor repeats ButtonsThatMove; TryReadPool repeats the floor reading | fixed |
| 4 | generic-standards | judgement | Names: IGymHint.Say, Press/Presses, LeaderInReach beside MaleLeaderInReach | fixed |
| 5 | generic-standards | judgement | Names: Pool is not a glossary term | justify: the story calls the gym a pool |
| 6 | generic-standards | judgement | PoolFloor.Unreadable must be remembered after the search | fixed |
| 7 | generic-standards | judgement | MessageId.ButtonHint has no Arguments comment | fixed |
| 8 | standards-core | judgement | WaterSpeech has two reasons to change | justify: section 2 puts the wait there |
| 9 | generic-spec | judgement | Step 6 used one dump, the other levels computed from it | fixed |
| 10 | spec | judgement | No test that G has a way to the hinted button (criterion 2) | fixed |
| 11 | spec | judgement | No test that V leaves G and Shift+G (criterion 6) | fixed |
| 12 | spec | hard | The crossing unit passes without marking spots | fixed |
| 13 | spec | judgement | ST-74 scenario wording: a map that is not the Veilstone Gym | justify: its map has no hint |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: ST-78's plan says that `0x59` can't be walked "at the water's height"; read to the letter, its own scenarios
  fail. Found by running its floor through a model written from its text; section 1 has the exact rule.
- Gates: `scripts/sanchin check`, `scripts/dated-rules`.
- Friction: none.

### Delivery

- Corrections: none; criterion 7 passed by ear on 2026-12-26.
- Repeated questions: none.
- Escaped: the unit of the crossing passed without marking spots; the spec review found it, and the new one was
  seen to fail with tiles marked.
- Gates: `scripts/check --no-pending`, `scripts/sanchin check`.
- Friction: built beside ST-78 while it was under review, so the edits to its files waited as a patch. As in ST-78,
  `scripts/install-tool.ps1` records no commit for a worktree under `\\wsl.localhost`.

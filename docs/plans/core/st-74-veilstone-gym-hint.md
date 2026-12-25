# Plan — V says which punching bag to hit next in the Veilstone Gym, and which way (ST-74)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-74 — Ask for a hint in the Veilstone Gym](../../stories/st-74-veilstone-gym-hint.md) · **Other plans:**
[tool](../tool/st-74-veilstone-gym-hint.md)

## 1. Current state

- **The gym's rules are in the core**: the rails, how far a hit sends a bag (`Reach`), the tyres and the hit under way
  (`src/AccessiblePlatinum.Core/VeilstoneGym.cs:96`, `:136`). Nothing chains hits.
- **A bag's name and number** come from `VeilstoneGym.Thing` and the visit's numbers, as `BagHitSpeech` says them
  (`src/AccessiblePlatinum.Core/BagHitSpeech.cs:80`).
- **What the player can step on** is known one way at a time: `WayOfMap` finds the way to one point, with every object
  and door in the way (`src/AccessiblePlatinum.Core/WayOfMap.cs:37`, `:98`), over `Terrain.Step`. Nothing gives the
  whole floor.
- **Keys**: `GameSession` turns a `Shortcut` into a call of `GameSpeech` (`src/AccessiblePlatinum.Core/GameSession.cs:77`).
  "Ahora no" and the unreadable memory are messages already.
- **The suite** draws made-up floors (`DrawnMap`) and moves bags by what each scenario says of its rail; the gym "as it
  is on coming in" has no floor drawn.

### What a throwaway search over the real gym showed

Over the player's ROM and the rails of `VeilstoneGym`, 2026-12-25 (kept in
[the gym's note](../../implementation/veilstone-gym.md#the-puzzle-as-a-search)):

- From coming in, 12 hits, after looking at 7,326 states; every state that can be reached is 23,377, at 13 hits at
  most, and none is without a way. In .NET 8, 30 ms, and about 200 ms the first time.
- Every answer of the scenarios is the only best one, with the trainers where they start or where they walked to.
- Along the 12 hits, 5 choices have more than one best hit: the order that breaks the tie has to be fixed.

## 2. Design

**`Shortcut.Hint`** (contract with the tool): "Say which punching bag of the Veilstone Gym to hit next, and which way".
`GameSession` passes it to `GameSpeech.Hint()`, which calls `HintSpeech.Press()`.

**`HintSpeech`** (new): what V says, interrupting, as every key. It keeps nothing between presses and has no access to
the selection. In order:

1. The memory can't be read, here or in any later point: the message of the unreadable memory.
2. No overworld, or another map: "Ahora no".
3. A hit that moves a bag is under way (`VeilstoneGym.TryReadHit`, with a `Reach` above 0 from the hit's tile): "Ahora
   no", until the game's task ends, when the tyres are gone too. A hit that doesn't move the bag changes nothing, so
   the hint is said.
4. `GymWay.FirstHit`: the way open, the sentence of the Leader; a hit, "Pista: …" with the bag's name and number; no way
   (none is known to exist, section 1), "Ahora no".

**`GymWay`** (new, static, pure): the search. `FirstHit(floor, bags, tyres, player)` gives open, a `BagHit` or none.

- Breadth first over the states: where the bags stand, which tyres are left, and which part of the floor the player can
  walk. Bags are alike, so their tiles are kept in order; the part of the floor is known by its first tile. A hit needs
  the tile opposite its heading to be in the player's part; it leaves the player there, moves the bag by
  `VeilstoneGym.Reach` and takes away the tyres that stop it.
- Open is a side of the Leader's tile (12,4) in the player's part, looked at as each state is made. The tile is a
  constant: she is away for a part of the game, and the camera's object of a hit has her `localID`.
- Ties: bags from left to right and then from top to bottom by where they stand, each in the order of `Heading`; the
  first state found stays. The same gym always gives the same hint.
- A state is one value: 9 rail tiles of 7 bits, 11 bits of tyres and the first tile of the part. The floor is 32 rows of
  32 bits, filled by shifting rows. With sets of `Tile`, thousands of states would take seconds.

**`VeilstoneGym`** gains the Leader's tile, whether a hit under way moves its bag, and an overload of `Reach` that takes
the tyres as a test on a tile, so the search doesn't build a set for each state. The rule stays written once.

**`WayOfMap.TryReadFloor(view, out floor)`** (new): the tiles that can be walked to from the player's, their own
included, through the gym's bags and tyres but not through anyone standing, a door or an access. It uses `Terrain.Step`,
so walls, water and ledges stay in one place. `Blocked` is split so both share who stands in the way.

**Texts** (`MessageId`): `GymHint` ("Pista: {0}, golpéalo {1}" / "Hint: {0}, hit it {1}"), `TowardsLeft`,
`TowardsRight`, `TowardsUp`, `TowardsDown` ("hacia la izquierda" / "left"…), `LeaderInReach` ("El camino a la líder está
abierto" / "The way to the Leader is open").

## 3. Constitution checklist

- atdd: ok — the story's scenarios, red before any code
- core-puro: ok — `IMemory`, `IRom` and `ISpeech` only, through what exists; the search takes plain values
- adaptadores-finos: n/a — in the tool's plan
- lenguaje-del-dominio: ok — hint, punching bag and tyres are in the glossary
- fallos-esperados-sin-excepciones: ok — memory or cartridge unreadable ends in its message; no way ends in "Ahora no"
- solid: ok — two new modules, wired in `GameSpeech` and `GameSession`; `WayOfMap` gains a reading, its contract stays
- god-module: ok — the gym's facts, the search and what V says are apart
- magic-address: ok — the Leader's tile named and cited (events.json of the gym); no new address
- literal-speech-text: ok — message ids, in both languages

## 4. Risks

- **The time of the first press.** BizHawk runs the core on .NET Framework, slower than the 200 ms measured, and the game
  waits meanwhile. Step 5 measures it there: over half a second, it stops and comes back as an open question.
- **netstandard2.0** has no `BitOperations`: the first tile of a part is found by hand.
- **A trainer who comes up to the player** stays where they stop, and closes that tile. The floor is read at each press,
  so the next hint counts them. Every single move and 135 of the 300 combinations were tried from every state: none
  closes the gym.
- **Decision 0003**: nothing read from the ROM enters the tests, so the suite can't have the gym's real walls. Its floor
  is made up (section 5); the real one is checked in step 5.

## 5. Tests

- `tests/features/veilstone-gym.feature`, the scenarios of ST-74, with `ACCESSIBLE_PLATINUM_RUN_PENDING=1` and a filter
  on the feature.
- **The floor of the scenarios**, columns 0 to 25 and rows 0 to 30, everything else wall. It was made from the rails of
  the decompilation and corridors carved at random until it gave every answer of the scenarios, each the only best one,
  and 12 hits from coming in. It isn't the gym's:

  ```
  ##########################
  ##########################
  ##########################
  ##########################
  ##########################
  ########.##..####.########
  #######.####.#############
  #######...............####
  #######.########.#.#####.#
  ##..###..###.#####.#######
  ##..####............##.###
  #.#..#.#.#..######....#.##
  ###........#######.#....##
  ##...##...####.###.#..#.##
  ##......##########.#.##.##
  ####..#########.#.##.##.##
  ###..############.##..#.##
  ###.......##########..#.##
  ###..##...#####...##..#.##
  ###..###.#######.####...##
  ###......############.#.##
  ###..##....#...######.#.##
  ###..#####...###.####.#.##
  ###..######..#.######.#.##
  #######..#####.######.#.##
  #####.############....#..#
  ##.###########......###.##
  #######.####.##########.##
  ########.#..########.#####
  #####.################.###
  ##########################
  ```

- **Fakes**: the table of reaches moves from `VeilstoneGymTests` to a file of its own, and `VeilstoneGymGame` can send
  every bag by it, cut short by tyres, so the suite doesn't ask the core where a bag goes. The gym on coming in gets the
  floor; "half cleared" puts each bag on its first tile and then moves it, so its number is the one of its first tile.
- **Following the hints**: the step reads the bag and the way from what was heard, checks with a fill of its own that the
  player can walk to the side to hit from, puts them there and pushes the D-pad. It stops at 30 hits.
- "The player hits the bag by walking right" takes the heading as a parameter; "up" is new.
- Units through the tool: a hit that doesn't move the bag lets the hint be said; a hit whose tyres haven't gone yet says
  "Ahora no"; a person in the only corridor changes the hint or leaves "Ahora no"; objects or the cartridge unreadable
  say so; the Leader away changes nothing; the same gym gives the same hint twice; the player on the exit's own tile;
  the wording in English.

## 6. Steps

- [x] 1 — The fakes, the floor and the steps; the scenarios of ST-74 red for the right reason (V says nothing).
  `@pending` stays until the close.
- [x] 2 — `Shortcut.Hint`, the texts and `HintSpeech` up to point 3: no hint outside the gym nor while a bag moves.
- [x] 3 — `WayOfMap.TryReadFloor`, with the ways' suite still green.
- [x] 4 — `GymWay` and the rest of `HintSpeech`: every scenario of ST-74 green, and the units.
- [x] 5 — With the [tool's plan](../tool/st-74-veilstone-gym-hint.md) done: a hidden and silent BizHawk over a copy of the
  player's slot in the gym, asking them first. The hint is the one the search gave, following the hints opens the way,
  and the first press is timed.
- [x] 6 — The player's guide in both languages, `scripts/check` green, the build installed
  (`scripts/install-tool.ps1`) and criterion 7 by ear.

They fit the 2 days.

## 7. Open questions

## 8. Decisions

- **D1** — The hint is searched for at each press, not read from a list of the known solution: the player can be anywhere
  in the puzzle.
- **D2** — In the key's own call, not in the background: it is short, and an answer that arrives later could speak of a
  gym that has changed.
- **D3** — "While a bag is moving" is read as written: a hit that leaves the bag where it is doesn't silence the hint.
- **D4** — Trainers stand in the way where they are now; the search doesn't guess where they may walk.
- **D5** — No player-facing choice was open after the story; the technical ones were the tech-lead's.

## 9. Implementation

- Step 5, 2026-12-25, over the player's slot 1 (half cleared): the six hints were the scenarios' answers and opened
  the way, moving the player behind each bag; from 58 to 90 ms the first press of each run, on .NET Framework.
  The core was run over dumps of the game's memory, not inside BizHawk.

- `GymWay` gives `GymHint(Open, Hit)`. A bag is 10 bits of a state (its tile), not 7 (its place on the rails): the
  search needs no table of the rails of its own.
- "A hint leaves the selection as it was" passed in red, V saying nothing: the step "the player presses the keys … one
  after another" now asks every key to say something.

## 10. Review

| Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|
| generic-standards | judgement | HintSpeech.cs | naming and numbering a bag repeated | fixed: VeilstoneGym.Named and Number |
| generic-standards | judgement | HintSpeech.cs | one more switch from a heading to a text | kept: other texts ("hacia …") |
| generic-standards | judgement | WayOfMap.cs | it now reads the floor for the gym | kept: section 2 decided it |
| generic-standards | judgement | WayOfMap.cs | the player's bridge read twice | fixed |
| generic-standards | judgement | WayOfMap.cs | Blocked and Closed read alike | fixed: TilesShutBy |
| generic-standards | judgement | GymWay.cs | the gym's side written twice | fixed |
| generic-standards | judgement | GymWay.cs | GymHint holds three outcomes in two fields | kept: one reader |
| generic-standards | judgement | VeilstoneGym.cs | the Leader's tile isn't in the address table | kept: a tile of the map, not an address |
| generic-standards | judgement | acceptance suite | showing the whole gym written twice | fixed: VeilstoneGymGame.ShowAsOnComingIn |
| generic-standards | judgement | VeilstoneGymTests.cs | unit tests of what the player hears | kept: section 5 asks for them |
| generic-standards | judgement | GymWay.cs | a comment said what | fixed |
| generic-spec | hard | HintSpeech.cs | section 2 puts "a hit moves its bag" in VeilstoneGym | fixed: MovesItsBag |
| generic-spec | judgement | GymWay.cs | more limits than section 2, and one-way terrain is lost in the floor's bits | kept: the game has 9 bags and 11 stacks; the hints opened the way on the real gym |

The project's review added none.

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: none found in the cross-check. The scenarios ask for the gym on coming in, whose real walls can't be in the
  suite (decision 0003): solved with a made-up floor, without touching them.
- Gates: `scripts/sanchin check`, `scripts/dated-rules`.
- Friction: the search for a made-up floor took longer than the rest of the design.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: none; criterion 7 passed by ear on 2026-12-26.
- Gates: `scripts/check`, `scripts/sanchin git-hook pre-push`.
- Friction: a fill that moved diagonally was found by the scenarios at once; a hit isn't over for some seconds after
  the bag has stopped moving on screen, which looked like a bug in the trace.

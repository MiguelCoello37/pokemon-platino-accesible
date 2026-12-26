# Plan — From land, the way and the walk start surfing where that is shortest (ST-84)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-84 — From land, G and Shift+G start surfing where that is shortest](../../stories/st-84-surf-from-land.md) ·
**Other plans:** [tool](../tool/st-84-surf-from-land.md) (the A button)

It is built after [ST-83](st-83-surf-to-selected.md) and on its design: `Spot.OnWater`, `WaterGround`, `MoveKind`,
`lastStep` and the busy frames of a walk. What that plan defines isn't repeated here.

## 1. Current state

Of today's code, before ST-83:

- Water is a wall for whoever walks (`src/AccessiblePlatinum.Core/Terrain.cs:148`), so a way from land goes round it or is
  none. ST-83 lifts it only for a player who already surfs: its `WaterGround` keeps water a wall from land.
- `SavedGame` finds a page of the saved game by its number (`src/AccessiblePlatinum.Core/SavedGame.cs:82`) and reads only
  the player's and the misc one. Nothing reads the badges, the flags or, outside a screen, the team.
- `PartyPokemonBlocks.Decrypt` gives a Pokémon's blocks from its bytes (`src/AccessiblePlatinum.Core/PartyPokemonBlocks.cs:48`);
  `PokemonBlocks` has neither its moves nor whether it is an egg (`src/AccessiblePlatinum.Core/PokemonBlocks.cs:50`).
- `IPad` holds a direction together with B, or nothing (`src/AccessiblePlatinum.Core/IPad.cs:13`). It has no A.
- A walk ends on a busy overworld (`src/AccessiblePlatinum.Core/Walking.cs:128`); ST-83 adds `Landing` there, for the task
  that going ashore causes, and leaves room for another beside it.
- `OverworldYesNo.Find` gives the Yes/No of a script and its selected answer
  (`src/AccessiblePlatinum.Core/OverworldYesNo.cs:30`), and holds the magic number of a `ScriptManager`;
  `TextPrinters.Read` tells a text that waits for A (`src/AccessiblePlatinum.Core/TextPrinters.cs:55`).
- The text boxes read the buttons the game saw (`src/AccessiblePlatinum.Core/NewPresses.cs:22`), so they take an A of the
  walk as one of the player's.

### What the game does

Traced and read in the decompilation; the addresses, the frames and the sources are in
[starting to surf](../../implementation/starting-to-surf.md). What the design rests on:

- The badge, a move of the team and a flag are all in the saved game.
- The task of A at the shore is a script with a number of its own, 10004, from its first busy frame. Then the task of the
  surf itself, which isn't a script, and the script again. 238 frames in all; on the first free one the avatar surfs.
- B answers No to the question.
- In the player's ROM, of the 2661 places inside a land where an open tile of land is next to open water, none has a
  one-way tile between them, and only two have a change of height of 20 or more, both on a raised bike bridge. The game
  checks neither when it lets the player surf, so ST-83's own rules for a step onto water give the same places as the
  game's (scanned 2026-12-26; the edges between two lands weren't).

## 2. Design

### Whether the player can surf: `SurfRule`

- `SavedGame` gains `ReadHasBadge(int badge)`, `ReadFlag(int flag)` and `ReadTeam()`, each null when it can't be read. A
  Pokémon whose checksum doesn't add up is left out of the team, as the game takes it for an egg.
- `PokemonBlocks` gains `IsEgg` and `Knows(int move)`.
- **`SurfRule`** (new, static): `bool? Read(SavedGame)`. The Fen Badge, then nobody travelling with the player, then a
  Pokémon that isn't an egg and knows Surf; it stops at the first that fails. HP doesn't count.
- `WayOfMap.TryFind` reads it on every search, so a badge, a move or a companion gained or lost counts at the next G and
  at the next step of a walk. Null is an unreadable map, as today.

### Into the water: `WaterGround` for a player on land

- `WayOfMap.TryReadGround` picks `WaterGround` when the avatar surfs **or** the player can surf, and gives it
  `canStart`. The Pastoria Gym keeps its own ground.
- `Step` from land, in this order: the terrain's step; else, with `canStart`, not up on a bridge (`!from.OnBridge`), the
  step `Terrain.Float` allows, on the player's map, at the level → a spot on the water. *At the level* takes, for a
  walker on land, the closest pair of a height of their tile and one of the water's; the spot keeps that one. Without
  `canStart` it is ST-83's table as it is.
- `Spot.OnBridge` is true on the bridge's end too, so the way comes down to the ground before it goes into the water
  (criterion 4). On a landing stage and under a bridge it is false, and the way can start there, as in the game.
- ST-83's "a step into a cell of another map is none" holds only for steps from or onto the water. A step from land to
  land is the terrain's, so a way that never touches the water is the same whether the player can surf or not.
- `Jump` and `CanEnd` don't change.

### `MoveKind.Surf`

- `WayOfMap.MoveOf`: from land to the water is `Surf`. As any kind but `Step`, it is a stretch of its own and one step.
- `lastStep`, from land onto an end whose tile is water and isn't faced (a connection over the sea): `Surf` if the
  player can surf and `Terrain.Float` allows it, not from up on a bridge; it doesn't look at whose map the tile is. If
  they can't, the plain step it is today (kept by the user in ST-43).
- New ids `SurfLeft`, `SurfRight`, `SurfUp`, `SurfDown`: "surfea a la izquierda", "surfea a la derecha", "surfea arriba",
  "surfea abajo"; "surf left", "surf right", "surf up", "surf down". One more entry in `WaySentence`'s table of kinds.

### The pad: `IPad.HoldA`

```csharp
/// From the next frame on, until the next call: A held, and neither a direction nor B, whatever the player presses.
void HoldA();
```

### The walk: `StartingToSurf`

**`RunningScript`** (new, static) gives the number of the script the overworld runs, or that its task isn't a script, or
that it can't be read. The `ScriptManager`'s magic moves there from `OverworldYesNo`, which uses it.

**`StartingToSurf`** (new) is what the walk asks while it is at it; it knows the question's script, the Yes/No and the
text printers, and answers what the pad must do. `Walking` keeps it beside `Landing?`, set in `Push` when the stretch to
push is `Surf` and null for any other.

At the shore, overworld free:

1. Not facing the stretch's heading: the pad holds it, as for any stretch. The water stops the character, who only turns.
2. Facing it: A, held 4 frames and let go for 4, again and again. The 60 frames without moving or turning still end the
   walk with "No hay camino", for a game that doesn't answer.

On a busy frame, asked where ST-83 asks `Landing`:

1. The player holds a direction: "Parado", as ever; the pad holds nothing until they let go. Shift+G stops it too. The
   question stays for the player to answer.
2. The first busy frame isn't script 10004: it isn't the walk's. It ends, silent, as today.
3. Script 10004 with its Yes/No open on Yes, or with a text that waits for A: A, 4 frames and 4. With anything else on
   screen: nothing held.
4. After it, a task that isn't a script is the surf itself: nothing held. A script with another number ends the walk.
5. The Yes/No open on No, which only the player can do: the walk ends, silent.

On the first free frame after it: the avatar surfs → the walk goes on, with the way worked out again from the water; when
that was the last step, it has arrived, by the rule that already holds for a goal on the next map. It doesn't surf (the
player answered No with B) → the walk ends, silent, instead of asking again. The busy frames don't count towards the 60.

Nothing is said by the walk itself. The game's texts are said by whoever says them today, and each A makes the next one
interrupt, as a player's own quick A does (D3).

### Why this shape

The rule, the ground and the task are three reasons to change, so three modules; `Walking` keeps only the order of the
frame. The script's number tells the question of Surf from any other thing A could have opened, which no text or
position does.

## 3. Constitution checklist

- atdd: ok
- core-puro: ok
- adaptadores-finos: n/a
- lenguaje-del-dominio: ok
- fallos-esperados-sin-excepciones: ok
- solid: ok
- god-module: ok
- magic-address: ok
- literal-speech-text: ok

## 4. Risks

- Once the player can surf, the search goes over the sea too, and a walk searches again each time someone moves. The last
  step measures it on the player's game; ST-83 has the same load only while surfing.
- `WaterGround` reads heights where a way touches the water: a cartridge whose heights can't be read makes G say so there.
- The first A may find the character still ending a step. The game answered it in the traces, and if it doesn't, the
  next one comes 8 frames later.
- Right at the water, the game's question cuts "Caminando hasta …": it is what D3 asks.
- A wild battle or an event between the script and the first free frame, with no script of its own, is taken for the surf
  until the overworld goes: the pad holds nothing meanwhile, and the walk ends when it does.
- Not traced: starting under a bridge, and real company (the flag was set by hand).
- On the bike G says these ways too; Shift+G still answers "Ahora no" ([ST-65](../../stories/st-65-walk-on-the-bike.md)).

## 5. Tests

- `tests/features/ways.feature` and `tests/features/walk.feature`, the story's delta. "Once ashore, the way goes on by land"
  changes with it: the player can use Surf and hears "a tierra arriba, surfea arriba, a tierra arriba".
- The fakes:
  - `SaveData` gains the pages of the team and of the flags, and the badges. By default no badge, nobody travelling, a team
    that doesn't know Surf: every scenario already written keeps its ways. The team is written with `EncryptedPokemon`.
  - `FakePad` tells when A is held. The step "the walk has not pressed A" (`tests/features/walk.feature:84`), true by itself
    until now, asserts it.
  - `WalkingGame` answers A at the shore as traced: script 10004 busy at once, the question, the Yes/No, the message that waits,
    the surf's own task, and free with the avatar's state 2, one tile on. B at the Yes/No answers No. It uses the places'
    own overworld, whose task, `ScriptManager` and `Menu` it writes.
- `WayTests`: a team where only an egg knows Surf, and where a fainted Pokémon does; each of the three that can't be read;
  into the water from a landing stage and from under a bridge; not from up on one next to the water; a rock in the sea and a
  waterfall aren't gone into; a connection that is water from land, surfing and not able to; a player on the water who
  can't use Surf (criterion 4 of ST-83, which this story leaves only for them); a way by land through another map's cell is
  the same able to surf or not.
- `WalkTests`: the question, "Sí" and the message are said, each interrupting; a direction and Shift+G during the question,
  the message and the surf itself; the player's B ends it in silence; another script at the first busy frame; a game that
  doesn't answer A ends in "No hay camino"; B is never held once the question is there; no A is held on the first free
  frame; twice into the water in one walk; the last step into a water connection arrives.

## 6. Steps

- [x] `SavedGame`'s badge, flag and team, `PokemonBlocks.Knows` and `IsEgg`, `SurfRule`; the fakes' pages and the steps
  "the player can use Surf" and "but for".
- [x] The way: `MoveKind.Surf`, `WaterGround` from land, `lastStep`, the messages; the scenarios of `ways.feature` and
  `WayTests`.
- [x] `IPad.HoldA`, with the [tool's plan](../tool/st-84-surf-from-land.md); `FakePad`, and "has not pressed A" for real.
- [x] `RunningScript`; `WalkingGame`'s shore.
- [x] `StartingToSurf` in `Walking`; the scenarios of `walk.feature` and `WalkTests`.
- [x] `docs/user-guide.md` and `docs/user-guide.es.md`: ways that go into the water, "surfea", and that Shift+G answers the
  question by itself.
- [x] On the player's game, hidden (`surf.State`, [the trace kit](../../implementation/trace-kit.md)): from the landing stage
  the core surfs and goes on, and how long a search over Route 218's sea takes. Then by ear, criterion 7.

## 7. Open questions

## 8. Decisions

- **D1** — Whether the player can surf is read on each search, not kept: the scenarios change it between two presses of G.
- **D2** — The question of Surf is told by its script's number, not by its text (which depends on the ROM's language) nor by
  having pressed A: A at the shore could open something else first.
- **D3** — The game's question, "Sí" and "… ha usado Surf" come faster than they can be read, and each new one cuts the one
  before, as when the player presses A quickly (the user, 2026-12-26). So the walk's A counts as a press for the text
  boxes, and nothing changes there.
- **D4** — The walk doesn't press A before the question or its message asks for it: an A too many would reach whatever the
  game shows next.
- **D5** — An answer of No ends the walk, silent: the player took the character back, as with any conversation of ST-63.
- **D6** — The way goes into the water only where ST-83's rules for a step onto it hold (no wall, no one-way tile, the same
  level), stricter than the game's, which looks at the tile's behaviour alone. In this ROM both give the same places, and
  a rock in the sea, which the game would accept, isn't one the player could be left on.

## 9. Implementation

- `RunningScript.Read` answers a number or null: a task that isn't a script and one that can't be read ask the same of
  the walk (wait once the question has run, end before it), so they aren't told apart.
- The question and the message interrupt; "Sí, 1 de 2" doesn't, as any Yes/No the game opens with no press before it.
  The message cuts it, which is what D3 asks.
- The fake's answer at the shore is its own class, `SurfShore`, beside `WalkingGame`.
- `PartyPokemonBlocks.TryRead` tells a team that can't be read from a Pokémon whose checksum doesn't add up.
- Section 4, the search over the sea: on Route 218, from the landing stage, the first search took 55 to 135 ms with the
  land still to read, and each one after it under 10 ms.
- Hidden BizHawk, 2026-12-26, `shore.State` (on the landing stage, the player on foot), a throwaway copy of the tool
  that pressed the shortcuts itself: G to the Poké Ball said "surfea arriba, 2 arriba, 12 a la derecha, a tierra a la
  derecha, 1 a la derecha"; Shift+G turned, pressed A, the game's question, "Sí" and "¡BUIZEL va a usar Surf!" were
  said, and the walk surfed, went ashore and ended with "Has llegado". Shift+G during the question said "Parado" and left
  it open. A wild Pokémon on the water and the sailor's challenge on the shore ended a walk in silence.
- Not seen on the real game: a way that goes into the water twice, the last step into a connection over water, and
  starting from under a bridge.
- Criterion 7 (the user, 2026-12-26): checked by ear on their game, all well.
- After the reviews, the player's B reaches the game while the walk holds no direction, so it answers No as section 2
  says (the user, 2026-12-26): see the tool's plan.

## 10. Review

| Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|
| generic-spec | hard | BizHawkPad.cs | the player's B never reached the game, so it couldn't answer No | fixed: B is theirs while no direction is held (the user) |
| generic-standards | hard | RunningScript.cs | "not a script" and "can't be read" are one null | justified: section 9 |
| generic-standards | judgement | SurfRule.cs, StartingToSurf.cs | numbers not in the address table | kept: the game's own numbers, named in their reader as `SavedGame` does |
| generic-standards | judgement | WayOfMap.LastStepOf | asks whether the ground is a `WaterGround` | kept: only that ground can start surfing |
| generic-standards | judgement | WaterGround.cs, SaveData.cs | comments saying what | fixed in `WaterGround`; the fake's says where the blocks keep them |
| generic-standards | judgement | ConversationOptionList.cs | the `ScriptManager` magic twice | fixed |
| generic-standards | judgement | SavedGame.cs | the team's size twice | kept: each reader of its own layout |
| generic-standards | judgement | PartyPokemonBlocks.cs | `TryRead` repeats `Read` | fixed |
| generic-standards | judgement | SurfShore.cs | writes what `OverworldYesNoGame` writes | kept: that fake owns the running screen, this one the places' overworld |
| generic-standards | judgement | WaySentence.cs | a fourth switch on the heading | kept: one message per heading and kind |
| generic-standards | judgement | BizHawkPad.cs, Walking.cs | names `_a` and `Answer` | fixed |
| generic-standards | judgement | Walking.cs | one more reason to change | kept: the logic is `StartingToSurf`'s; `Walking` keeps the frame's order, as the plan has it |
| generic-spec | judgement | Walking.cs | no time limit while the question is up | kept: a direction or Shift+G always stops it |
| generic-spec | judgement | WayTests | nothing from under a bridge | fixed |
| generic-spec | judgement | WalkTests | unreadable memory while starting to surf isn't tested | kept: the reads are those a walk already answers for |
| generic-spec | judgement | section 5 | no evidence of the search's time or the run on the real game | section 9 |
| standards-core | judgement | Walking.Push, WaySentence | a new kind of move edits several places | kept: each asks its own question of the kind (ST-83) |
| standards-core | judgement | StartingToSurf.cs | an unreadable Yes/No or printer looks like "not asking yet" | kept: a direction or Shift+G stops the walk |
| standards-core | judgement | SavedGame.cs | its summary named only the places | fixed |
| standards-core | judgement | WayOfMap.cs | picks the ground and classifies moves | kept: one story's growth of the plan's two seams |
| spec | judgement | walk.feature, ways.feature | twice into the water, the texts and Shift+G only in unit tests; the direction scenario stops on land | kept: `WalkTests` covers each phase; the scenarios are the product owner's |
| spec | judgement | ways.feature | the changed scenario keeps ST-83's trace; no scenario for a surfer who can't use Surf | kept: it carries ST-84's trace too; `WayTests` covers the other |
| spec | judgement | plans, section 6 | steps unchecked | fixed |

## 11. Retro

### Planning

- Corrections: the tech lead recommended hearing the three texts whole; the user prefers the new one to cut the old.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: the trace kit again needed a copy with a per-frame `watch`, and `poke` and `pulse` this time: the third story
  that writes it in the scratchpad.

### Delivery

- Corrections: none from the user; asked after the reviews, they chose that B answers No.
- Repeated questions: none.
- Escaped: the adapter took the player's B away, so the No of section 2 couldn't happen; the test passed because the
  fake game answered it without the pad. Found by the generic spec review.
- Gates: `dotnet test`, `dotnet format`, `scripts/sanchin check`, `scripts\windows-checks.ps1`, the generic review and the
  project review.
- Friction: the walk on the real game needed the throwaway tool of ST-83, taken from that session's scratchpad, and a
  repel written into its memory, as wild Pokémon ended every walk over the water.

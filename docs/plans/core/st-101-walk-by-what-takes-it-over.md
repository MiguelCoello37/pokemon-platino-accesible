# Plan — The walk asks one list of takeovers, each in its own module (ST-101)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-101 — What takes the character over during a walk is added in one place](../../stories/st-101-walk-by-what-takes-it-over.md) ·
**Other plans:** none (the tool and the launcher don't change)

A **takeover** is the game having the character for a while during a walk, or being about to.

## 1. Current state

`Walking` (537 lines) keeps five fields for the four takeovers: `_entering`, `_landing`, `_usingAMove`, `_boarding` and `_ride`
(`src/AccessiblePlatinum.Core/Walking.cs:57`). It asks about them in `AfterFrame` (`src/AccessiblePlatinum.Core/Walking.cs:124`),
`Rides` (`src/AccessiblePlatinum.Core/Walking.cs:240`), `Go` (`src/AccessiblePlatinum.Core/Walking.cs:342`) and `Push`
(`src/AccessiblePlatinum.Core/Walking.cs:401`), and lets them go in `Start` (`src/AccessiblePlatinum.Core/Walking.cs:90`).
`MoveFor` chooses the move's class by the kind of stretch (`src/AccessiblePlatinum.Core/Walking.cs`).

### Today's behaviour, which must not change

"Taken" is a frame with the overworld busy, or with no overworld at all. "Not mine" goes on to the next one asked.

| | Landing | Move of the team's | Lift | Door or warp |
|---|---|---|---|---|
| **How it is expected** | Each push whose stretch is `Ashore` | Each push whose stretch is `Surf`, `Cut` or `Break`; the same one is kept while the kind and the tile are the same | Not by the push: each free frame keeps where the lifts are | Each push that is the last step into a point gone `Through`, or that leaves a warp |
| **Instead of the push** | Nothing: it pushes | Facing it, A four frames down and four up | Standing where a lift rests, having stepped there: nothing held, up to the walk's 60 still frames, then "No hay camino" | Nothing: it pushes |
| **Taken: is it mine?** | 4 busy frames whatever the tile; then on the shore's tile, up to 60 | Always, until its script says otherwise | The lift that moved with the character on its line; or up to 4 busy frames on a resting lift | Any task, and no overworld too |
| **The pad meanwhile** | As the last push left it | Nothing, or A where the question or its message asks | Nothing | Given back to the player |
| **Said as it begins** | Nothing | Nothing | "Ascensor sube" and the like, without interrupting | Nothing |
| **A direction of the player's** | "Parado", if the frame is mine | "Parado", before asking whose task it is | "Parado", if the frame is mine; after the announcement | Theirs: no walk is under way |
| **Shift+G** | "Parado" | "Parado" | "Parado" | "Ahora no" |
| **Not mine any more** | Asks the next | Ends in silence: another script, or the cursor on No | Asks the next | — |
| **Objects unreadable while taken** | Says so, before the direction | Not looked at | In a ride, says so; before it, not mine | Not looked at |
| **Free again** | The walk goes on | Worked: goes on, way looked for again. Didn't: ends in silence, also with a direction held. Unreadable: says so | After a ride, way looked for again. After a wait, goes on | On the same map, ends in silence. Another map, busy or not: "Has llegado" |

And in all of them:

- Memory that can't be read (`readable` false) ends the walk saying so, before anything else.
- With no overworld, only the door is asked.
- The first free frame asks in this order: whether the move worked; whether it is another map or a jump of more than one tile;
  whether the lifts can be read; the player's direction; the map's objects.
- While a ride lasts the location is followed, so its jump isn't another place. In the other takeovers it isn't.
- Once the door has the character, only the door is asked: not the landing, which would take a first frame again.

**The order today**: landing, move, lift, door. Landing and door do meet: a door straight from the water is an `Ashore` stretch that
also goes `Through`, so the landing has 4 frames before the door. No other pair can: a push expects a landing or a move, never both, and
no map has a lift and water or obstacles.

### What a walk leaves to the next one

`Start` resets everything but `_tile`, `_facing` and `_way`. The last two decide nothing. `_tile` does, for one frame: a walk that
starts on the tile the last one ended on counts its first frame as standing still, and any other walk doesn't. It is only seen in the
24 frames waited before turning to a punching bag or a bookshelf (D5).

## 2. Design

### Do they share one shape?

Three questions are the same for all, and each has its own way to be **expected**: two by the push, one by watching, the door by both the
push and the end of the way. So the shape is not one method but one small class whose only obligatory answer is the common one, and the
rest say "nothing" unless a module has something to say:

```csharp
/// The game having the character for a while during a walk, or being about to. One of each for a walk.
internal abstract class Takeover
{
    /// The walk is about to push: what was expected of the last push is let go. What to do instead of pushing; null, push.
    public virtual WalkFrame? OnPush(WalkPush push) => null;

    /// A free frame of the walk, before it looks for its way; null, nothing to say of it.
    public virtual WalkFrame? OnFree(OverworldView view) => null;

    /// The game has the character; `view` is null with no overworld. Null when the frame isn't, or can no longer be, this one's.
    public abstract WalkFrame? OnTaken(OverworldView? view);

    /// The character is the player's again, and this one had them in the last frame; null, the walk goes on as it was.
    public virtual WalkFrame? OnGivenBack(OverworldView view) => null;
}
```

`WalkPush` is a value: the tile pushed from, where the character looks, the heading, the stretch's `MoveKind`, and whether it goes
through the goal. `WalkFrame`, another value, is what the walk does with a frame, and what it says first, if anything:

| `WalkFrame` | The walk | Used by |
|---|---|---|
| `KeepPushing` | Leaves the pad as the last push left it | landing |
| `HoldNothing` | Holds the D-pad empty | move, lift |
| `PressA` | Holds A | move |
| `Carried` | Holds the D-pad empty and follows the location | lift |
| `LookAgain` | Goes on, and looks for the way again | move, lift |
| `GoThrough` | Gives the pad back: the walk has gone through its goal | door |
| `End` | Ends in silence | move |
| `Unreadable` | Ends saying so | landing, move, lift |

It replaces `MoveFrame`. It is the walk's own vocabulary, not a list of the takeovers: a new one uses these words.

**The door fits only half way, and the plan doesn't force the rest.** Which push goes into it is its module's; what follows is how the walk
ends, which criterion 2 leaves to the walk: "Has llegado" when the map changes, silence when a locked door gives the character back. So
`GoThrough` takes the walk to the phase it has today, `Passing`, where nobody in the list is asked any more. That phase speaks of
the goal, not of doors.

### The modules

| Module | Keeps | Answers |
|---|---|---|
| `Landing` | The shore's tile and the frames, anew each push | `OnPush`, `OnTaken` |
| `UsingAMove` (base), `StartingToSurf`, `ClearingTheWay` | The target, the kind, whether the script has run, A's turns | `OnPush` (A when facing it), `OnTaken`, `OnGivenBack` (today's `Worked`). Each says which kinds of stretch are its own, so `MoveFor` goes |
| `LiftWatch`, with `LiftRide` as it is | Where the lifts are, the ride, the tile last seen and whether the character is boarding | `OnFree` (reads the lifts, boarding), `OnTaken` (wait and ride), `OnGivenBack` |
| `GoingThrough` (new) | Whether the last push goes through the goal | `OnPush`, `OnTaken` |

Three details that keep today's frames:

- `UsingAMove.OnPush` starts afresh when the target or the kind changes, and forgets them on a push of another kind: today's rule for a new
  one. It answers `OnTaken` always when it expects something.
- `LiftWatch` takes a first free frame as "not boarding" when it has no last tile: at the start of a walk and after a ride. It is what
  `_point is not null` says today. With the objects unreadable, `OnFree` says nothing and the walk itself says so.
- Boarding is `HoldNothing` on a free frame, and the walk's 60 still frames count under it, as under any push.

### The list

`GameSpeech`, the composition point, gives `Walking` how to make them, in order and with the reasons:

```csharp
_walking = new Walking(pad, ways, takeovers: () => new Takeover[]
{
    // First: until its fourth frame nothing tells it from another task, and a door straight from the water is expected with it.
    new Landing(),
    // A push expects one of these or the landing, never two, and no map has them and a lift: their place decides nothing.
    new StartingToSurf(memory, addresses), new ClearingTheWay(memory, addresses),
    // Knows its ride by the lift that moved, whatever the push was.
    new LiftWatch(maps, language),
    // Last: it takes any task for its own.
    new GoingThrough(),
}, speech, language);
```

`Start` makes them again. That is criterion 5: no takeover has a "forget", because none outlives its walk.

### The walk

`Walking` keeps where it goes, the way, the next push, the bike's brake, the still frames, the player's direction and the sentences of the end. A frame of it:

1. No walk, letting go, unreadable and `Passing`: as today.
2. **Taken**: asks `OnTaken` in order. The first answer is applied and its module kept as the one that had the character. With none, it ends in silence.
3. **Free**: `OnGivenBack` of that one, if any; the map and the jump of tiles; `OnFree` of all; the player's direction; the way; the push.
4. **Push**: `OnPush` of all, always, since each lets go there of what it expected; then the rest before turning, the still frames, and what one
   asked for instead of the push, or the push.

**The player's direction** comes in at another point for each question, as today:

- `OnTaken`: what is said, `Unreadable` and `GoThrough` go first; then a direction stops the walk; then the rest. So `End` with a direction held
  says "Parado". A landing or a lift that no longer claims the frame doesn't: it answers null.
- `OnGivenBack`: never. A No answered with a direction already held ends in silence.
- `OnFree`: `Unreadable` goes first; then a direction; then the rest. By `OnPush` it has been looked at.

### Criterion 3, shown with [ST-97](../../stories/st-97-snowpoint-gym-ice.md)

A slide runs **no task**: the overworld is free all along, so today's walk would push again on every tile. It is the lift's boarding, longer.

| In the walk | Change |
|---|---|
| `Sliding.cs` | New: `OnPush` keeps a push on the ice; `OnFree` answers `HoldNothing` while the character slides and `LookAgain` when they stop; `OnTaken` answers null, so a trainer ends the walk. |
| `GameSpeech.cs` | One line in the list. |

`Walking` and the other takeovers don't change. "Parado" during a slide, the end next to someone and the exit are what the walk
does already. Outside the walk, ST-97 touches the way that leads to it (`MoveKind`, `WayFinder`, the gym's own map and ground),
`WaySentence` and the messages, the glossary, and `PointSpeech` for "Ahora no" to a key pressed while sliding. When a slide has
stopped is for ST-97's plan to settle.

- [ST-94](../../stories/st-94-way-that-pushes-rocks.md): using Strength would be another `UsingAMove` with its own script, one file and one line. Pushing the
  rock isn't traced: if it runs a task, that is a module more; if not, it is a push, and the rock that moves already makes the walk look again.
- [ST-93](../../stories/st-93-pokemon-league-lifts.md): nothing in the walk. Its lifts are another map of `IMapWithLifts`.

## 3. Constitution checklist

- atdd: ok — nothing the player hears changes; the existing scenarios are the proof, and step 1 adds the units missing
- core-puro: ok — `IMemory`, `IPad` and `ISpeech`, through what exists
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "takeover" enters the glossary, and the types are named after it
- fallos-esperados-sin-excepciones: ok — an unreadable memory is an answer, `Unreadable`, which ends in a message
- solid: ok — a new takeover plugs in at `GameSpeech`; the walk asks every member of `Takeover`, and takes no wider type
- god-module: ok — `Walking` keeps one reason to change, how a way is walked; each takeover's module has its own
- magic-address: ok — no address changes
- literal-speech-text: ok — no message changes

## 4. Risks

- **A frame of difference that no test sees.** The recording of section 5 compares pad and speech on every frame of the suite.
- **A task on the map's exit where there are lifts**: its objects may be unreadable, and the lift must answer null, not `Unreadable`, unless a
  ride is under way. Step 1 pins it.
- **The still frames under `HoldNothing` of a free frame**: a slide of ST-97 changes tile, so 60 are enough for it.
- **Two answers in one frame**: `OnFree` and `OnPush` are asked of all, and the first answer in the list counts. Today only one can have one.
- **Lines cited by closed plans**: section 6.
- **ST-97 edits the same files**: this story goes first, and ST-97 is planned on what it leaves.

## 5. Tests

- The whole suite, with no expectation changed: `walk`, `canalave-gym`, `iron-island`, the gyms, `WalkTests`, `CanalaveGymTests` and
  `IronIslandTests`. A step that needs one changed is wrong. `OverworldReadsTests` stays as it is, one read a frame.
- **New units, in step 1**, green on today's code and through the public surface. Each only if no test has it already, and each shown to
  fail with the mutation it is for:
  - Going ashore, the D-pad stays held towards the shore on every busy frame.
  - The map's objects unreadable while going ashore: the walk ends saying so.
  - The avatar's state unreadable on the first free frame after the surf: the walk ends saying so.
  - A direction held on the frame another script answers A at the shore: "Parado". Held on the frame the character is free again after a
    No: silence.
  - A map with lifts left through its exit with the objects unreadable: "Has llegado", without a word about the memory.
  - No overworld right after the push into a door: "Has llegado" on the new map. And memory unreadable while the door opens: it says so.
  - A short task on a lift's tile, begun and ended before the lift moves: the walk goes on.
  - In a lift's ride, the direction that stops it is heard after "Ascensor sube".
- **One unit that is red until step 5**: a second walk to a bookshelf from the tile where the last ended waits as many frames as
  the first before turning (criterion 5, D5).
- **The recording** (criterion 7, throwaway, not committed): a patch to the suite's fakes that writes, for each test and frame, what the pad holds and
  what is said. It is run on `main` with step 1's tests and on each step, and the files compared. Only D5's frame may differ.
- **In the real game**, `scripts/trace/compare.ps1`, with the tours there are and two new ones. It compares what is said, so each walk ends
  with K, which says from where the character is, and with a `probe`.

| Takeover | Tour | Save state |
|---|---|---|
| Door | `hearthome-gym`, and the city's in the new `walk-doors-and-rocks` | `hearthome-gym-room-1`, `hearthome-city-pokecenter-door` |
| Broken rock | `walk-doors-and-rocks` | `mt-coronet-b1f-rocks`, `mt-coronet-b1f-rock-ahead` |
| Going ashore | `walk-water` (new) | `route-218-surfing` |
| Starting to surf | `walk-water` | `route-218-pier` |
| Lift | `canalave-gym`, `iron-island` | those they have |

A tour counts only if its log shows the takeover: the question of Surf or Rock Smash, or a `probe` on land after starting on the water. Wild Pokémon
may end a walk over the sea; then it is made shorter, not repeated until it passes.

**With no save state**: a real tree to cut (ST-45 traced a rock turned into one by hand, and the module is the rock's), a door straight from the
water, a connection entered by surfing, and a locked door. The suite covers them.

## 6. Steps

Each step ends with `scripts/check` green and the recording compared, and is a commit.

- [x] 1 — The units of section 5, the two tours, and the recording and the tours run on `main`.
- [x] 2 — `Takeover`, `WalkFrame`, `WalkPush` and the list, asked before today's code; `Landing` moves to it.
- [x] 3 — `StartingToSurf` and `ClearingTheWay`; `MoveFrame` and `MoveFor` go.
- [x] 4 — `LiftWatch`, with the boarding and the ride; `Rides` goes.
- [x] 5 — `GoingThrough`; the list is made in `GameSpeech` for each walk, and `Start` keeps nothing of the last one.
- [x] 6 — The glossary's "takeover"; a search that no takeover is named in `Walking`, in code or in comments; `scripts/check --no-pending`; and
  `compare.ps1` against `main`, hidden and silent. Ask the player before running it.

The takeovers move in the list's order, so in every step the list is asked before what is left of today's code, and the order holds.

It fits the 2 days, with no need to split: four small moves of code that exists, and no fact of the game to find. If it had to be cut,
steps 1 to 3 and steps 4 to 6 each leave `main` working, but only the second half meets criterion 2.

**The lines cited by closed plans.** Sanchin's check fails on a line past the end of its file. On 2026-12-31:

| File | Lines now | Highest line cited |
|---|---|---|
| `Walking` | 537 | 498 (ST-45), 366 (ST-65), 331 (ST-65) |
| `LiftWatch` | 69 | 7 |
| `GameSpeech` | 193 | none past its end: it grows |

`Walking` should end between 400 and 450 lines, so ST-45's citation breaks. ST-45's plan then goes to `plans.legacy` in the adapter, as ST-86's did in ST-96,
in the commit that shortens the file (D6). No code is kept or padded for a citation.

## 7. Open questions

## 8. Decisions

- **D1** — An abstract class with one obligatory answer, not four interfaces as the screens have (ST-96): the walk asks everyone everything, so four
  interfaces would only add casts. It holds no state and no rule, which is what ST-96's D4 kept away from a base class.
- **D2** — The door is in the list to say which push is its own; what comes after is the walk's end, with no module (section 2).
- **D3** — `OnGivenBack` and `OnFree` are apart, though both are free frames: the first comes before the map is looked at, the second after. Together, a save state
  loaded during a move's question or on a map with lifts would end the walk with other words than today.
- **D4** — New takeovers for each walk instead of a method that forgets: nothing can be left out of it.
- **D5** — Criteria 5 and 7 disagree in one frame: today a walk from the tile where the last ended waits 23 frames, not 24, before turning to a punching
  bag or a bookshelf. Criterion 5 wins, and every walk waits what a first one does: a 60th of a second, silent, and on the safe side (the user, 2026-12-31).
- **D6** — ST-45's plan goes to `plans.legacy` if its cited line goes; its story is still checked (the user, 2026-12-31).
- **D7** — The real game is checked by comparing both builds, with no check by ear, as in ST-95 and ST-96: nothing new is heard.

## 9. Implementation

Built in the order of section 6. Against the plan:

- **The list is given to `Walking` from step 2**, not from step 5: with it injected from the first takeover, no step had to move it.
- **`WalkFrame` carries a `WalkAction`**, the words of section 2's table, with the text to say first, if any. The lift's announcement is the
  only one today.
- **A takeover is told its script by the kind of the push** (`ScriptFor`), so `UsingAMove` holds no kind of its own. `LiftRide` didn't change.
- **The tour through a rock uses only `mt-coronet-b1f-rocks`**: from `mt-coronet-b1f-rock-ahead` every way through a rock is over 70 steps, in a
  cave with wild Pokémon.
- **The walk into the water is stopped 260 frames after it starts**, once the character moves over it: a wild Pokémon came up later in every run.
- **`PlacesGame.ObjectsReadable`** and a hook between the game's frame and the tool's look: no step of a test came between the two.
- **ST-45's plan** lost the number of the line it cited and went to `plans.legacy`, as ST-86's did. This plan lost one of its own.
- `Walking` ends with 461 lines, a little over the 400 to 450 expected.

**What was checked:**

- Each new unit was green on `main`'s code and failed with its own mutation (11 mutations). The one of D5 was red until step 5: 25 frames against 26.
- The recording: 1894 tests and 51132 frames, the same pad and speech in steps 2 to 4. From step 5, and again after the review's changes,
  the only difference is D5's one frame, in its own test.
- `OverworldReadsTests` wasn't touched and passes.
- The real game, hidden and silent, on copies of the save states: the fourteen tours say the same as `main`'s, on step 5's code, and the eight
  that walk again on the final one. Their logs show the city's door, the rock broken, the surf, going ashore, and lifts that go up and down in
  the gym and the cave. The walk of `hearthome-gym` ends at a mark, not at a door, so the door is only the city's.
- Not compared there: a platform that slides, which no tour rides; and, with no save state, a real tree to cut, a door straight from the
  water, a connection entered by surfing and a locked door. The suite covers them.

## 10. Review

Fixed point: `4ff8b4e`. Neither review found a difference in what is heard or held, other than D5's frame.

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| 1 | generic-standards | judgement | `Landing.cs`, `LiftWatch.cs` | Both find the player's map object, or that it can't be read, by themselves. | Fixed: `OverworldView.ReadPlayerObject` |
| 2 | generic-standards | judgement | `Walking.cs`, `Go` | No takeover answers `LookAgain` to a free frame yet. | Kept: it is the design's answer for the slides of ST-97 (section 2) |
| 3 | generic-standards | judgement | `Walking.cs` | `Ask` also changes what each one keeps, and `_holder` doesn't say of what. | Fixed: `AskAll`, `_hadTheCharacter` |
| 4 | generic-standards | judgement | `WalkTests.cs`, `CanalaveGymTests.cs` | The hook before the tool looks is written twice. | Fixed: `GameFrames.BeforeTheToolLooks` |
| 5 | standards-core | judgement | `Walking.cs`, `LiftWatch.cs` | Three comments say what, not why. | Fixed |
| 6 | standards-core | judgement | `LiftWatch.cs` | It watches the lifts and has the ride announced. | Kept: criterion 1 asks each to say what is said as it begins; the words stay in `WaySentence` |
| 7 | generic-spec | judgement | `Walking.cs`, `Pass` | What follows a door is in the walk, not in its module, against the letter of criterion 1. | Kept: D2 |
| 8 | spec | judgement | `UsingAMove.cs`, `OnPush` | The turns of A would advance during the rest before turning. | Kept: that rest is only before a bag or a bookshelf, where no move is used |
| 9 | spec | judgement | `GameSpeech.cs` | No new test fails if the takeovers were kept from one walk to the next. | Fixed: a unit on the turns of A; with that mutation it fails, and so does an older one of the lifts |
| 10 | spec | judgement | `WalkTests.Takeovers.cs` | With the avatar unreadable, a null taken as "worked" passes the test. | Kept: the push of that same frame reads the avatar and says the same, so nothing tells them apart; a null taken as "No" fails it |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the story's criteria 5 and 7 disagree in one frame, which only reading `Start` field by field showed (D5).
- Gates: `scripts/sanchin check` and `scripts/dated-rules`.
- Friction: scripts with quotes sent straight through `wsl.exe` failed again; files worked.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: the plan expected `plans.legacy` to be enough for ST-45's citation; the line number had to go too, as in ST-96.
- Gates: `scripts/sanchin check` failed twice on a cited line past the end of `Walking.cs`: ST-45's plan and this one.
- Friction: a test couldn't act between the game's frame and the tool's look, which four of the new units needed.

# Plan — The core and its tests in folders, and closed plans free of today's code (ST-103)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-103 — The core and its tests are in folders by what they are about](../../stories/st-103-core-in-folders.md) ·
**Other plans:** none (the tool and the launcher don't change)

## 1. Current state

- `src/AccessiblePlatinum.Core` holds 325 files and `tests/AccessiblePlatinum.Core.Acceptance` 189, each in one folder and one namespace.
- **What checks the citations.** Sanchin's validator, with `docs.code_reference_globs` of `.claude/sanchin.yaml`: every backticked
  `path.cs` followed by a line, in any document under `docs/`, must name a file, by its path's suffix, that has that line. It runs in
  `scripts/check`, in the `pre-push` hook and, where Claude Code's plugin has Python, when a document is edited. CI has never run it.
- **What the citations are today.** 287, all in plans. Only ten are in open ones, of [ST-49](st-49-shop-buy.md) and
  [ST-76](st-76-region-map-places.md): nine name a file that moves and one names `IPad.cs`, which doesn't.
- **What else names a path of these files:**

| Where | What | What it needs |
|---|---|---|
| The `.csproj` files and the solution | Projects, never files of the core; the SDK takes every `.cs` under the project | nothing |
| `AccessiblePlatinum.EndToEnd.csproj` | `TagHooks.cs` and `TagPolicy.cs` of the acceptance suite, linked | nothing: both stay outside |
| `scripts/run-tests`, `class_weights` | `TESTS.glob("*Tests*.cs")`, one folder only | look in the folders too (step 2) |
| `docs/issues/issue-02-lists-unreadable-memory.md` | Three files of the core, with no line, so nothing checks them | the new paths (step 3) |
| `scripts/trace`, CI, `release.ps1`, `windows-checks.ps1` | Only the tool's files, or whole projects | nothing |
| `InternalsVisibleTo`, reflection by namespace, `CallerFilePath` | None in the repository | nothing |

`run-tests` would not fail: the classes it doesn't see go to its last group, so the tests would only be slower, silently.

## 2. Design

### Closed plans stop being checked

`code_reference_globs` becomes `[]`, with a comment that says why, and **`scripts/citations`**, in Python like `scripts/dated-rules`,
checks what the validator checked, except closed plans:

- It reads every `.md` under `docs/`. A document is **closed** when it is a plan, `docs/plans/<component>/<name>.md`, and the story of its
  same name, `docs/stories/<name>.md`, says `state: implemented`. This holds for `core`, `tool` and `launcher` alike. A plan whose story
  isn't there is open. Stories, issues, decisions and the rest are always checked.
- The state is the checkout's own: a story's plan closes in the same commit as its story, and the branch that builds it has it checked
  until then.
- The rule is the validator's: a backticked `.cs` path and a line or a range; whole path segments, so `Walking.cs` doesn't name
  `BikeWalking.cs`; the last line must exist in one of the files that match. It looks in `src/` and `tests/`, leaving out `bin/` and `obj/`.
- Each failure is a line, `docs/plans/core/st-49-shop-buy.md:10: path not found: …` or `line 900 out of range for …`, and the exit code is 1.
  With none it prints `citations: N in open documents OK`.
- It takes a root folder as an optional argument, which is only for its tests.

Everything else Sanchin checks of closed plans and stories stays as it is: none of it depends on `code_reference_globs`.

| Where it runs | Today | After |
|---|---|---|
| `scripts/check`, and through it `scripts/merge-story` | the validator | a gate of its own, `citations`, beside `dated_rules` |
| The `pre-push` hook | the validator | a gate of the adapter: `{name: citations, glob: '*', run: 'scripts/citations', level: pre-push}` |
| On editing a document | the validator, where the plugin has Python | **not run** (D4) |
| CI | nothing | nothing |

### The folders

One level, 14 folders, the same names in the core and in the suite. A file goes where its subject is, not where it is most used:
`MoveWords` is about a move, so it is in `Pokemon/` though the battle reads it more.

| Folder | What goes in it |
|---|---|
| (outside) | What the tool and the launcher call or implement (the seven ports, `GameSession`, `Shortcut`, `Launch`, `Startup`), `GameSpeech`, which wires every screen, and `IsExternalInit`, which is the compiler's |
| `Battle/` | What is heard only in a battle: its menus, its Bag, the switch and forget-move screens, the battle boxes, the gauges and the battle's question |
| `GameStart/` | From the title screen until the player is in the overworld: the title, the main menu and Rowan's speech |
| `Items/` | The items the player has or buys: the Bag, the shops, and the items' names, numbers and prices |
| `Map/` | The overworld's map and what stands on it: its tiles and heights, the people, the map items, the obstacles and the things to interact with, and the list J, K and L go through |
| `MapsWithRules/` | The maps with rules of their own: the gyms and Iron Island's cave, their lifts, hints and what they ask of any map |
| `Memory/` | How the game's memory is read, whatever the screen: the address table, the running application and task, the buttons, the saved game |
| `Menus/` | The game's menus and option lists that any screen may use, and those of the overworld: the start menu, its Yes/No and the lists of a conversation |
| `Places/` | The places and connections of a map: doors, where they lead, and their names |
| `Pokemon/` | A Pokémon, its species and its moves, and the screens about them out of a battle: the team, the Pokémon data, the PC, learning a move and the evolution |
| `RegionMap/` | The region map and where Fly can go |
| `Rom/` | How the cartridge is read, and the ROM versions supported |
| `Speech/` | How the project speaks, whatever the screen: its messages and prompts, what a screen has to answer to be heard, and the keys that go through data |
| `TextBoxes/` | The game's text: its characters, and the text boxes it is written in, page by page |
| `Walk/` | The way to what is selected and the walk along it: the search, the stretches, the bike, surfing and the takeovers |

When two could fit:

- A screen's whole family goes together: its memory, its view, its words, its sentence and its speech. So `BattleBagTexts` is in
  `Battle/`, not in `Rom/`, and `TeamYesNo` in `Pokemon/`, not in `Menus/`.
- What is only on a map with rules of its own goes in `MapsWithRules/`, even when it is a place or an obstacle: `GymButton`, `PunchingBag`.
- `Memory/`, `Rom/`, `Speech/` and `Menus/` are only for what doesn't belong to one screen or one thing of the game.
- A new subject that fits no rule gets a folder, and its row in the docs. Nothing is left outside because it fits nowhere.

What each holds, without `.cs`:

| Folder | Files | `src/AccessiblePlatinum.Core` |
|---|---|---|
| (outside) | 13 | GameSession, GameSpeech, IEmulator, IMemory, IPad, IRom, IRomChooser, IsExternalInit, ISpeech, ITouchScreen, Launch, Shortcut, Startup |
| `Battle/` | 46 | ActionPlace, ActionsMenu, ActionsMenuSpeech, ActionsMenuView, ActionWords, BattleBagScreen, BattleBagSentence, BattleBagSpeech, BattleBagTexts, BattleBagView, BattleBagWords, BattlePartyTask, BattlePokemon, BattlePokemonSentence, BattlePokemonSpeech, BattlePokemonView, BattlePresses, BattleQuestion, BattleSubscreen, BattleSwitchScreen, BattleSwitchSentence, BattleSwitchSpeech, BattleSwitchTexts, BattleSwitchView, BattleSwitchWords, BattleTexts, BattleTopScreen, ExperienceBar, ExperienceSpeech, ForgetMoveScreen, ForgetMoveSentence, ForgetMoveSpeech, ForgetMoveTexts, ForgetMoveView, ForgetMoveWords, Gauge, HpBar, HpNumber, MovesMenu, MovesMenuSpeech, MovesMenuView, PartyGauges, PartyGaugeSentence, PartyGaugeSpeech, PartyGaugeView, ShownExperience |
| `GameStart/` | 14 | ContinueData, MainMenuScreen, MainMenuSentence, MainMenuSpeech, MainMenuTexts, MainMenuView, NewGameWarning, PokeBallWait, RowanBall, RowanLists, RowanScreen, SeenPokemon, TitleScreen, TitleScreenSpeech |
| `Items/` | 15 | BagList, BagScreen, BagSentence, BagSpeech, BagView, ItemNumbers, ItemPrices, ItemTexts, ItemWords, Pocket, ShopList, ShopScreen, ShopSentence, ShopSpeech, ShopView |
| `Map/` | 37 | BgEvent, BikeMotion, Category, ExaminedBlocks, ExaminedEvents, ExaminedObjects, ExaminedOfMap, ExaminedThing, FurnishingEvents, FurnishingKinds, Heading, IPointOfInterest, LandData, LandHeights, Looks, MapItemsOfMap, MapObjectRecord, MapObjects, NamedPeople, NumberedThing, ObjectLooks, ObstaclesOfMap, Overworld, OverworldView, PeopleOfMap, Person, PersonLooks, PersonNameId, PersonNames, PersonSentence, PointsOfMap, PointSpeech, Steps, Terrain, Tile, VisitNumbers, VisitThing |
| `MapsWithRules/` | 39 | BagHitSpeech, BlueTile, BlueTileSpeech, CanalaveGround, CanalaveGym, FloorTile, GymButton, GymFloors, GymMark, HearthomeGym, HintSpeech, IGymHint, IMapWithDoorNames, IMapWithGround, IMapWithLifts, IMapWithPoints, IMapWithRules, IMapWithStanding, IronIslandLifts, Lift, LiftRide, LiftSet, LiftWatch, MapsWithRules, PastoriaGround, PastoriaGym, PastoriaHint, PastoriaWay, PoolFloor, PunchingBag, Ride, RoomLift, RoomLiftGround, RoomLifts, VeilstoneGym, VeilstoneHint, VeilstoneWay, WaterLevel, WaterSpeech |
| `Memory/` | 13 | AddressTable, Buttons, DrawnScreen, GameApplication, LittleEndian, MainRam, MainTasks, NewPresses, OverworldApplication, OverworldTask, RunningApplication, RunningScript, SavedGame |
| `Menus/` | 13 | ConversationOptionList, ListMenus, ListSpeech, ListView, Menus, MenuView, OverworldYesNo, PressPastAnEnd, StartMenu, StartMenuSpeech, StartMenuView, StringLists, YesNoMenus |
| `Places/` | 22 | Access, ClosedDoors, ConnectionNames, Connections, Door, DoorName, DoorNames, DoorPlaces, HiddenPaths, KnownMap, LockedDoors, MapConnections, MapKind, MapKinds, OutdoorMaps, Place, PlaceNameId, PlaceNames, PlaceSentence, PlacesOfMap, ReviewedGates, ReviewedPlaces |
| `Pokemon/` | 49 | Characteristic, EvolutionYesNo, KnownMove, LearnMoveScreen, LearnMoveSentence, LearnMoveSpeech, LearnMoveView, MetLocations, MetOrigin, MetTexts, MetWords, MoveData, MoveSelection, MoveSentence, MovesPageReader, MovesPageSentence, MoveWords, PanelWords, PartyPokemonBlocks, PcMenuSentence, PcMenuSpeech, PcMenuView, PcMessageView, PcScreen, PcTeamSentence, PcTeamSpeech, PcTeamWindowView, PlayerTrainer, PokemonBlocks, PokemonDataScreen, PokemonDataSentence, PokemonDataSpeech, PokemonDataTexts, PokemonDataView, PokemonDataWords, PokemonGender, PokemonHeading, SheetSentence, SinnohNumbers, SkillsTexts, SpeciesData, SpeciesWords, TeamScreen, TeamScreenView, TeamSentence, TeamSpeech, TeamTexts, TeamYesNo, WordedPanel |
| `RegionMap/` | 8 | FlyDestination, FlyDestinations, RegionMapScreen, RegionMapSentence, RegionMapSpeech, RegionMapSquare, RegionMapTexts, RegionMapView |
| `Rom/` | 7 | RomArchive, RomHeader, RomTable, RomText, RomVersion, RomVersions, RomWords |
| `Speech/` | 17 | DataCursor, Direction, IGoesThrough, IHasCategories, IHeardAfterFrame, ILeadsTheWay, ISaysAgain, ISaysAmount, IScreenSpeech, MessageId, MessageLanguage, Messages, Prompts, ScreensInOrder, Spoken, StopWhenGone, Translations |
| `TextBoxes/` | 10 | CharCodes, GamePage, GameString, GameTemplate, GameText, PageInterruption, PageOnScreen, TextBoxPlace, TextBoxSpeech, TextPrinters |
| `Walk/` | 22 | BikeBrake, BikeTiles, ClearingTheWay, FloorWalk, FoundWay, GoingThrough, IGround, Landing, ObstacleMove, StandingMap, StartingToSurf, SurfRule, Takeover, UsingAMove, WalkFrame, Walking, WalkPush, WaterGround, WayAsked, WayFinder, WayOfMap, WaySentence |

In the suite, a test, its steps and its fake go with what they test or stand for: `PlacesGame` is in `Map/` because it writes the memory
`Overworld` reads. Outside stay the fakes of the ports, the session, the game's frames, the tags, and the tests of what is outside in the core.

| Folder | Files | `tests/AccessiblePlatinum.Core.Acceptance` |
|---|---|---|
| (outside) | 19 | AnnouncementSteps, DisplayLanguage, FakeEmulator, FakeMemory, FakeMemoryTests, FakePad, FakeRom, FakeRomChooser, FakeSpeech, FakeSpeechTests, FakeTouchScreen, GameFrames, GameFramesTests, LaunchSteps, ScreensThatCantMeetTests, TagHooks, TagPolicy, TagPolicyTests, ToolSession |
| `Battle/` | 32 | ActionsMenuGame, ActionsMenuSteps, ActionsMenuTests, BattleBagGame, BattleBagSteps, BattleBagTests, BattleMessageSteps, BattlePokemonGame, BattlePokemonSteps, BattlePokemonTests, BattlePressesTests, BattleQuestionTests, BattleScreenTasks, BattleSubscreenGame, BattleSwitchGame, BattleSwitchSteps, BattleSwitchTests, BattleSystem, BattleSystemTests, BattleTextSteps, ExperienceBarTests, ForgetMoveGame, ForgetMoveSteps, ForgetMoveTests, HpBarTests, HpNumberTests, MovesMenuGame, MovesMenuSteps, MovesMenuTests, PartyGaugeGame, PartyGaugeSteps, PartyGaugeTests |
| `GameStart/` | 11 | ListGame, ListSteps, MainMenuGame, MainMenuSteps, MainMenuTests, NewGameWarningTests, SeenPokemonTests, TitleScreenGame, TitleScreenSteps, TouchGame, TouchSteps |
| `Items/` | 7 | BagFromOtherScreensSteps, BagGame, BagSteps, BagTests, ShopGame, ShopSteps, ShopTests |
| `Map/` | 15 | CategoriesTests, DrawnMap, ExaminedTests, FurnishingSteps, FurnishingTests, GameBgEvent, LandBdhc, MapItemSteps, MapItemTests, ObstacleSteps, ObstacleTests, OverworldReadsTests, PeopleSteps, PeopleTests, PlacesGame |
| `MapsWithRules/` | 23 | CanalaveGymFloors, CanalaveGymGame, CanalaveGymSteps, CanalaveGymTests, HearthomeGymSteps, HearthomeGymTests, HintSteps, IHintFollower, IronIslandGame, IronIslandSteps, IronIslandTests, IWalkingGym, PastoriaGymFloor, PastoriaGymGame, PastoriaGymSteps, PastoriaGymTests, PastoriaHintSteps, PastoriaHintTests, VeilstoneGymFloor, VeilstoneGymGame, VeilstoneGymRails, VeilstoneGymSteps, VeilstoneGymTests |
| `Memory/` | 6 | ApplicationManager, FieldSystem, Pad, RunningScreen, SaveData, SaveDataTests |
| `Menus/` | 11 | ConversationListGame, ConversationListSteps, FakeOptions, IMenuGame, Menus, MenuSteps, MenusTests, OverworldYesNoGame, OverworldYesNoSteps, StartMenuGame, StartMenuSteps |
| `Places/` | 6 | ConnectionsSteps, ConnectionsTests, GameDoors, HiddenPathsTests, PlacesSteps, PlacesTests |
| `Pokemon/` | 29 | ChoosePokemonSteps, ChoosePokemonTests, EncryptedPokemon, EvolutionYesNoGame, EvolutionYesNoSteps, FakeMoveWords, FakeSpeciesData, LearnMoveGame, LearnMoveSteps, LearnMoveTests, PcGame, PcMenuSteps, PcMenuTests, PcTeamSteps, PcTeamTests, PokemonDataGame, PokemonDataMetTests, PokemonDataMovesGame, PokemonDataMovesSteps, PokemonDataMovesTests, PokemonDataNotesTests, PokemonDataStatsTests, PokemonDataSteps, PokemonDataTests, TeamGame, TeamSteps, TeamTests, TeamUse, TeamYesNoGame |
| `RegionMap/` | 3 | RegionMapGame, RegionMapSteps, RegionMapTests |
| `Rom/` | 5 | MemoryCheckSteps, RomHeaderTests, RomTextTests, RomVersionSteps, RomVersionsTests |
| `Speech/` | 4 | MessageLanguageTests, MessagesTests, PromptsTests, SpeechSteps |
| `TextBoxes/` | 5 | FakeStrings, GamePageTests, GameTextTests, TextBoxGame, TextBoxSteps |
| `Walk/` | 13 | FieldObstacles, FieldQuestion, RiddenBike, SurfShore, WalkingGame, WalkSteps, WalkTests, WalkTests.Obstacles, WalkTests.OnTheBike, WalkTests.Takeovers, WaySteps, WayTests, WayTests.Obstacles |

`tests/features/` doesn't change: it is already organized by capability.

**In the docs**, `docs/stack/core-folders.md`, a new page, holds the first table and the four rules under it, without the lists of files,
which the folders themselves tell. `docs/stack/index.md` lists it, and the two rows of `docs/stack/overview.md` link to it.

### One namespace

`AccessiblePlatinum.Core` and `AccessiblePlatinum.Core.Acceptance` stay as they are. One per folder would edit nearly every file, and the
folders use each other both ways (`Map` and `MapsWithRules`, `Walk` and `Map`), so it would add `using` lines and separate nothing. No analyzer
asks for it: the rule that would, IDE0130, isn't on in `.editorconfig`, and the format gate passes with the files moved.

### Tried

In a throwaway clone of `077ed71`, on 2027-01-01, with a draft of the script, `code_reference_globs` empty and every file where the tables say:

- 482 files moved, all `R100` in git, 0 insertions and 0 deletions.
- `scripts/check --no-pending`: 3532 tests passed and 184 skipped, before and after; format, Sanchin and the dated rules OK.
- The types and members of both built assemblies, public and not, with the size of each method's code, are the same list.
- The draft found the nine citations of ST-49 and ST-76 and nothing else.

## 3. Constitution checklist

- atdd: n/a — nothing the player hears or does changes
- core-puro: ok — the core gains no dependency; its ports stay together, outside the folders
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — the folders are named with the glossary's words: battle, map, place, walk, menu, text box, region map, speech
- fallos-esperados-sin-excepciones: n/a — no reading changes
- solid: n/a — no module of `src/` or the suite is created or changed
- god-module: ok — `scripts/citations` has one reason to change; no module of the core grows
- magic-address: n/a — no address changes
- literal-speech-text: n/a — no message changes

## 4. Risks

- **The check is lost without anyone noticing.** Step 1 goes first and alone, with its tests, while the files are still where they were; the
  count it prints shows that it looks at something.
- **A move mixed with an edit**, and git losing a file's history. The commits of steps 3 and 4 that move do nothing else.
- **Work in flight on the core**: every branch would have to be rebased over the moves. It is built with nothing else open.
- **A file missed or added since this plan**: if the count isn't 325 and 189 when it is built, the new files are placed by the rules.
- **The commit that moves the core has the open plans' citations broken** until the next one. Both are made before running the gates.

## 5. Tests

No scenario: it is a technical story, and the existing ones are the proof that nothing heard changes.

**The script**, in `scripts/tests/test_citations.py`, with Python's own `unittest`, run by `scripts/check` in the `citations` gate before the
check itself. Each test writes a small repository in a temporary folder and runs the script on it as a command:

| Case | Expected |
|---|---|
| An open plan (`planned`, and `in progress`) cites a file that doesn't exist | 1, with the document, its line and the citation |
| It cites a line past the end, alone or as the end of a range | 1, the same |
| The same two, in a plan of an `implemented` story, in `core` and in `tool` | 0 |
| The same two, in an implemented story, in an issue and in a plan with no story | 1 |
| A citation by the file's name alone, with the file in a folder | 0 |
| `Walking.cs:1` with only `BikeWalking.cs` there | 1 |
| A file only under `obj/` | 1 |

**The moves:**

| What | How |
|---|---|
| Only places change | `git diff -M100% --name-status` of each commit that moves gives only `R100`, and `--shortstat` 0 insertions and 0 deletions |
| The history follows | `git log --follow` of one file of each folder reaches the commits before the move |
| The same tests pass | `scripts/check --no-pending` before and after, the same number passed and skipped; `scripts/check` has no new failure |
| The same program | the list of types and members of both assemblies, by reflection, in a program outside the repository: no difference |
| Windows | `scripts\windows-checks.ps1`: the tool, the launcher and the end-to-end suite build and pass |

Nothing is checked by ear: the assembly is the same.

## 6. Steps

- [x] Step 1 — `scripts/citations` and its tests, red first; the gate in `scripts/check` and the `pre-push` one in the adapter;
  `code_reference_globs: []` with its comment; `docs/stack/build-and-test.md` says what `scripts/check` runs now. One commit, with no file moved.
  Shown by hand: a broken citation in ST-49's plan turns `scripts/check` red, and one in a closed plan doesn't (neither is committed).
- [x] Step 2 — `scripts/run-tests` looks for the test classes in the folders too, leaving out `bin/` and `obj/`. It finds the same classes as
  before, and after step 4 the same again.
- [x] Step 3 — The core's files moved with `git mv`, in a commit of its own. Then, in another: the paths in the plans of ST-49 and ST-76,
  ISSUE-02's three, and any citation of this plan.
- [x] Step 4 — The suite's files moved, in a commit of its own.
- [x] Step 5 — `docs/stack/core-folders.md` and its links.
- [x] Step 6 — The proof of section 5, both reviews and the close.

It fits the 2-day limit: the trial moved everything and passed the gates in minutes, and the only new code is a script of some 60 lines.

## 7. Open questions

None.

## 8. Decisions

- **D1** — The folders are those of section 2, one level, with the same names in the suite (user, 2027-01-01).
- **D2** — One namespace for the core and one for the suite (section 2).
- **D3** — Closed is a plan whose story is `implemented`, told by its name, and nothing else: the story's criterion 1 frees no other document.
- **D4** — The check isn't run on editing a document. A gate of level `edit` asks the user to approve the list of gates again
  (`scripts/sanchin trust`) each time it changes, for a mistake that `scripts/check` and the push stop all the same.
- **D5** — The script repeats some lines of the validator instead of calling it: the validator has no way to check some documents and not
  others. If Sanchin learns to free closed plans, the script goes, as decision 0004 says of `scripts/dated-rules`.
- **D6** — The exceptions in the adapter's `legacy` lists stay (the story leaves them out).

## 9. Implementation

Built in the order of section 6, with the 325 and 189 files the tables name: none was missing or new. Against the plan:

- **`scripts/citations` asks for the frontmatter** before it reads a story's state, so a text that only says `state: implemented` closes no plan.
  Three cases were added to section 5's: that one, two files of the same name of which one has the line, and a state said out of the frontmatter.
- **`CONTRIBUTING.md`** says that `scripts/check` also runs the repository's own checks.
- **The Windows checks ran on a copy of BizHawk**, the one `scripts/trace/build-tool.ps1` makes, with `LauncherDir` in a temporary folder too:
  `windows-checks.ps1` alone would have installed the tool in the player's own.

**What was checked:**

- The commits that move: 312 files of the core and 170 of the suite, all `R100`, 0 insertions and 0 deletions.
- `git log --follow` of one file of each folder, 28 in all, reaches every commit it had before, and the move.
- `scripts/check --no-pending`: 3532 passed and 184 skipped, before and after. With the pending ones, 3532 passed, no new failure and the
  same 171 expected.
- The types and members of both built assemblies, with the size of each method's code: 7214 and 24577 lines, no difference.
- `scripts/run-tests` finds the same 106 classes with the files in one folder and in folders.
- By hand: a broken citation at the end of ST-49's plan turned `scripts/check` red, naming the plan, its line and the citation; one in ST-01's
  plan, closed, didn't.
- Windows: the tool, the launcher and the trace kit's own build of the tool, and the end-to-end suite, 21 of 21. No file of the player's
  BizHawk or install changed.

## 10. Review

Fixed point: `ac0425a`. Neither review found a hard fault.

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| 1 | generic-standards | judgement | `scripts/citations`, `is_closed_plan` | With no frontmatter the whole story is searched, and its plan may be left out. | Fixed, with its test, red first |
| 2 | generic-standards | judgement | `scripts/citations`, `is_closed_plan` | A state in quotes or with a comment reads as open. | Kept: no story writes it so, and the plan would only be checked |
| 3 | generic-standards | judgement | `scripts/tests/test_citations.py` | No test has two files of one name, nor a path that starts with `./`. | Fixed: one test with both |
| 4 | generic-standards | judgement | `scripts/citations`, `main` | A file that isn't UTF-8 stops it without naming the file. | Kept: it fails, as the validator does |
| 5 | generic-standards | judgement | `scripts/citations`, `scripts/run-tests` | Both leave out `bin/` and `obj/`. | Kept: one line, in two scripts that share nothing else |
| 6 | spec | judgement | `CONTRIBUTING.md` | It names what `scripts/check` runs, without this check. | Fixed |
| 7 | spec | judgement | `Map/BikeMotion.cs` | The docs put the bike in `Walk/`. | Kept: the plan's table, which the user approved, has it in `Map/`; `OverworldView` reads it with the character's state |
| 8 | standards-core | judgement | `.claude/sanchin.yaml` | The gate's comment says what it does, not why. | Fixed: taken off |
## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the story's notes didn't know that `scripts/run-tests` looks for the test classes in one folder; reading every script that names the
  suite showed it.
- Gates: `scripts/sanchin check` and `scripts/dated-rules`.
- Friction: scripts with quotes sent straight through `wsl.exe` failed again; files worked.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: the plan didn't say that `windows-checks.ps1` installs the tool and the launcher into the player's folders, `BIZHAWK_HOME` and
  `LauncherDir`.
- Gates: none failed but the one broken by hand.
- Friction: a command with quotes sent through `wsl.exe` failed once more; files worked.

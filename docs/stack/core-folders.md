# The folders of the core and its suite

[Docs](../index.md) · [Stack](index.md)

`src/AccessiblePlatinum.Core/` and `tests/AccessiblePlatinum.Core.Acceptance/`
have the same folders, one level deep, named by what their files are about
([ST-103](../stories/st-103-core-in-folders.md)). A file goes where its subject
is, not where it is most used: `MoveWords` is about a move, so it is in
`Pokemon/` though the battle reads it more.

The namespace is one for the whole core and one for the whole suite, whatever
the folder.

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

In the suite, a test, its steps and its fake go with what they test or stand
for. Outside its folders stay the fakes of the ports, the session, the game's
frames, the tags, and the tests of what is outside in the core.

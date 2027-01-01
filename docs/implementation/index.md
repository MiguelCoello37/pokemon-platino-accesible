# Implementation notes

[Docs](../index.md)

When to consult: before looking something up in BizHawk again — its source,
its files, its windows. Facts found while building, each with where it came
from; plans cite them instead of repeating them. A note that turns out wrong
is corrected here, with the date.

| Note | What it holds |
|---|---|
| [battle-switch-screen.md](battle-switch-screen.md) | The battle's screen to choose whom to send out: how to find it, its states, cursor, and what it shows. |
| [battle-bag-screen.md](battle-bag-screen.md) | The Bag opened in a battle: how to find it, its states, cursor, pockets and pages, and the item used last. |
| [hearthome-gym.md](hearthome-gym.md) | The Hearthome Gym's trainer rooms: the saved game's features where the blue tile and the right door are kept, the fixed doors and marks, and a trace of the real game. |
| [veilstone-gym.md](veilstone-gym.md) | The Veilstone Gym's punching bags and tyres: how they are among the map objects, where the rails are, what a hit does, and traces of the real game. |
| [pastoria-gym.md](pastoria-gym.md) | The Pastoria Gym's buttons and water: where they are, where the saved game keeps the level, how the ground's heights decide what can be walked, and the puzzle. |
| [canalave-gym.md](canalave-gym.md) | The Canalave Gym's four floors and 24 lifts: where the walls and the lifts' places are, a ride frame by frame, and the ways walked in the real game. |
| [snowpoint-gym.md](snowpoint-gym.md) | The Snowpoint Gym's ice: how a slide goes tile by tile, its slopes and speed, when a snowball breaks, the puzzle, and the slides traced in the real game. |
| [iron-island-lifts.md](iron-island-lifts.md) | The lifts of Iron Island's cave: the rooms' two heights, where the saved game keeps the lift, and the rides traced in the real game, on foot and by bike. |
| [main-menu.md](main-menu.md) | The title screen, the main menu and the warning of New Game: which application runs, their states, the options and the saved game's data. |
| [bizhawk-config.md](bizhawk-config.md) | BizHawk 2.11.1's `config.ini`: how BizHawk reads and writes it, and the settings the project writes. |
| [battle-health-box.md](battle-health-box.md) | The battle box's experience fields, when memory runs ahead of the bar on screen, and when a box comes and goes. |
| [bag-screen.md](bag-screen.md) | The Bag: where it is in memory from each screen that opens it, its modes and states, and the Poffins of the saved game. |
| [bizhawk-input.md](bizhawk-input.md) | How a frame's input is built, and how a tool tells the player's buttons from its own. |
| [bizhawk-memory.md](bizhawk-memory.md) | The memory domains BizHawk gives for a DS game, the cartridge among them. |
| [bizhawk-window.md](bizhawk-window.md) | BizHawk's main window: its size with each layout, its menus and dialogs, and how a script sees them, drives them or runs BizHawk hidden. |
| [conversation-option-lists.md](conversation-option-lists.md) | A conversation's option lists in memory: the field menu manager, its `Menu` in columns, and how it closes. |
| [decompilation.md](decompilation.md) | The local copy of pret/pokeplatinum: where it is and where to find each kind of data in it. |
| [forget-move-screen.md](forget-move-screen.md) | The screen that asks which move to forget: the game's task list that leads to it, its states, cursor, words and the moves' data. |
| [map-objects.md](map-objects.md) | The map objects manager: where each person and thing is in memory, and its record. |
| [shop-menu.md](shop-menu.md) | The shop that sells items for money: where it is in memory, its states, its list, and the items' prices in the ROM. |
| [pokemon-data-screen.md](pokemon-data-screen.md) | The pages of a Pokémon's data: where they are in memory, their fields, states and words. |
| [trace-kit.md](trace-kit.md) | `scripts/trace/`: running the player's game hidden and silent with a list of actions, hearing what the tool would say on it, and reading its RAM dumps. Also logging fields in every frame, waiting for what happens, holding a repel, and playing live, one command after another. |
| [pc-boxes.md](pc-boxes.md) | The PC's box screen: where it is in memory (not the running screen's data), its cursor, and the Pokémon its team window shows. |
| [party-screen.md](party-screen.md) | The team screen: where it is in memory, its states, its cursor and each member's data. |
| [nvda-speaking.md](nvda-speaking.md) | When NVDA says it is speaking, measured against what is heard. |
| [furnishings.md](furnishings.md) | What A examines: the map's bg events in RAM and the tiles' behaviours in the ROM, and the PC traced in Solaceon Town's Pokémon Center. |
| [region-map.md](region-map.md) | The region map of Fly, the Bag and the wall: where it is in memory, its cursor, names, descriptions and fly destinations, and traces of the real game. |
| [surfing.md](surfing.md) | How the player goes over the water, ashore and into it: the state, the tasks, the question of Surf and its conditions, traced on Route 218. |
| [starting-to-surf.md](starting-to-surf.md) | What lets the player surf and where the saved game keeps it, and each frame from A at the shore to the water. |
| [breaking-obstacles.md](breaking-obstacles.md) | What the game asks for to cut a tree or break a rock, its scripts, and a rock broken in the real game. |
| [riding-the-bike.md](riding-the-bike.md) | The bike: where its speed and gear are, how each gear stops, how to brake on a tile, where it can't go, and traces of the real game. |

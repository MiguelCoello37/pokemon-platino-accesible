# Glossary

[Docs](../index.md)

**When to consult:** when naming anything in a story, plan, scenario or
code, and before inventing a word for something the project may already
name.

Domain terms and the synonyms to avoid, one term per file; to add one,
create its file and add its row here.

| Term | Meaning | Avoid |
|---|---|---|
| [player](player.md) | The person playing, blind, the product's user. | user (ambiguous with the game's characters), trainer |
| [ROM](rom.md) | The player's own copy of Pokémon Platinum, never modified or shipped. | game file, image |
| [speech](speech.md) | What the project makes the player hear, through a screen reader or text-to-speech. | voice, audio (audio is also the game's own sound) |
| [verbosity](verbosity.md) | How much speech a given event produces, chosen by the player. | detail level |
| [text box](text-box.md) | A window where the game shows dialogue or a sign's text. | dialog, popup |
| [page](page.md) | The text a text box adds between one stop and the next, where the game waits for A or goes on by itself; a line kept from before isn't part of it. | paragraph, chunk, screen |
| [text printer](text-printer.md) | The game's side of a text box: what holds the text being written letter by letter and where it has got to. | renderer, writer |
| [menu](menu.md) | A list of options on screen with one selected; includes battle menus. | panel |
| [option list](option-list.md) | A menu whose options are texts, one under another or in columns, with one selected that moves with the arrows; heard as the option and its position. | list (alone), list menu, choice box, cursor |
| [start menu](start-menu.md) | The menu that X opens in the overworld; heard as the selected option's name, without its position. | X menu, pause menu; not the main menu |
| [title screen](title-screen.md) | The screen that asks for Start, at start and after the opening; heard as "Pulsa Start". | start screen, press-start screen |
| [main menu](main-menu.md) | The menu after the title screen, only with a saved game: Continue, New Game and settings; heard as the selected option with its position. | title menu, start menu (the one X opens) |
| [actions menu](actions-menu.md) | The first battle menu of each turn: Fight, Bag, Pokémon and Run; heard as the option's own word. | battle menu, main menu, command menu |
| [moves menu](moves-menu.md) | The battle menu where the player chooses a move: four slots and the button to go back; a move is heard with its type and its PP. | attack menu, fight menu |
| [forget-move screen](forget-move-screen.md) | The battle screen to choose which move to forget: the list of five moves and each move's sheet. | learn-move screen |
| [switch screen](switch-screen.md) | The battle screen to choose which Pokémon to send out, and the menu a chosen one opens. | party screen, battle party |
| [battle Bag](battle-bag.md) | The Bag a battle opens: four battle pockets with their items in pages, the item used last, and the sheet of a chosen item with "Usar". | battle items; not the Bag of the start menu |
| [opposing Pokémon](opposing-pokemon.md) | A Pokémon fighting against the player in a battle, wild or a trainer's; its HP are shown as a bar, never in numbers. | rival's Pokémon, enemy, foe |
| [player's side](players-side.md) | The Pokémon fighting for the player in a battle: the player's own, and in some double battles a partner's; their HP are shown in numbers. | ally, team, our side |
| [battle box](battle-box.md) | The box next to each Pokémon in battle on the top screen: name, level, gender, HP, status condition, caught mark. | healthbox, HUD, panel |
| [status condition](status-condition.md) | Asleep, poisoned, burned, frozen or paralyzed, as a battle box or the team screen shows it; there, fainted too. | status effect, ailment |
| [experience bar](experience-bar.md) | The bar under the player's Pokémon's HP in a single battle: how much experience it has toward its next level, without numbers. | experience gauge, XP bar |
| [party gauge](party-gauge.md) | The row of six Poké Balls shown for a side in a battle against a trainer: empty, standing, with a status condition or fainted. | party balls, ball counter, party indicator |
| [trainer card](trainer-card.md) | The card with the player's data, a start menu option the game shows only as the player's name; heard as "Lucas, ficha de entrenador". | player card, ID card, profile |
| [screen](screen.md) | What the game is running at a moment, with its own way of showing things and taking keys: Rowan's speech, the keyboard for the name. Not a page. | scene, mode, state |
| [navigation aid](navigation-aid.md) | Speech that helps move around the overworld without sight, pointing only at what is on screen and at the places, connections, people and visible objects of the current map. | cheat, hint |
| [place](place.md) | Something on the map the player can enter or leave by walking into it: a building, a cave, a gate and, indoors, the exit, the stairs or the lift. | warp, location |
| [map](map.md) | One area of the overworld the game loads at a time: a town, a route, a floor, a cave's level. | location, zone, level (alone) |
| [region map](region-map.md) | The game's map of the whole of Sinnoh, a grid of squares with a cursor, opened with Fly, the Map of the Bag or a map on a wall. | Town Map, world map, map (alone) |
| [door](door.md) | A tile that takes the player to another map: a building's door, a cave's mouth, the stairs, a lift; a place has one or several. | warp, entrance, exit (a place's name) |
| [connection](connection.md) | Where the player walks or surfs from one map into the next with no door; heard in the same list as the places. | exit, border, warp |
| [access](access.md) | One gap through which a connection is crossed; separate ones are numbered. | entrance, gap, opening |
| [battle's question](battle-question.md) | The text with which the game asks, in each turn, what a Pokémon or the player should do. | prompt, command message |
| [Poffin](poffin.md) | The food cooked from berries, "pokocho" in the game's Spanish; up to 100. | pokocho (outside what is heard), berry |
| [pocket](pocket.md) | One of the eight parts of the Bag, each with its own items and a last entry that closes the Bag. | category, section, tab |
| [category](category.md) | The part of the map's list that J, K and L go through: everything, only the connections, only the places or only the people. | filter, group, type |
| [blue tile](blue-tile.md) | The tile of a Hearthome Gym trainer room that shows a mark; a place of the room, heard as "Baldosa azul", with its mark only on stepping on it. | switch, pressure plate, clue |
| [map with rules of its own](map-with-rules.md) | A map where what can be walked on, ridden or found, or what a door is called, follows rules no other map has: four gyms and three rooms of Iron Island's cave. | special map, puzzle map |
| [map item](map-item.md) | A Poké Ball the game shows on the ground of the map, with an item inside; heard as "Poké Ball". | object, item ball, hidden item |
| [obstacle](obstacle.md) | A tree to cut, a rock to break or push, or a punching bag or stack of tyres of the Veilstone Gym, that the game shows on the map. | barrier, block, HM obstacle |
| [punching bag](punching-bag.md) | Each bag hanging from rails in the Veilstone Gym, which slides when hit and knocks down the stacks of tyres it runs into. | sandbag, sack |
| [hint](hint.md) | What V says in the Veilstone Gym, which punching bag to hit next and which way, and in the Pastoria Gym, which button to step on next; only when asked. | solution, tip, help |
| [gym button](gym-button.md) | Each orange, green or blue button on the floor of the Pastoria Gym, which moves the water; a place of the gym. | switch, valve, yellow button |
| [gym lift](gym-lift.md) | Each plate of the Canalave Gym that takes the player to its other end when stepped on: up or down a floor, or across a gap. | elevator, moving floor |
| [slide](slide.md) | What the character does on the ice of the Snowpoint Gym after a push, until something stops them. | skid, glide, ice step |
| [snowball](snowball.md) | Each ball of snow on the ice of the Snowpoint Gym, which breaks when slid into with speed; an obstacle of the gym. | snow boulder, ice ball |
| [room lift](room-lift.md) | The plate of a room of Iron Island's cave that takes the player between its high part and its low one when stepped on. | elevator, moving floor |
| [water level](water-level.md) | How high the water of the Pastoria Gym is: down, at the middle or up; it decides which walkways can be walked. | tide, water height |
| [sign](sign.md) | A board the game shows on the map, with a text read with A; heard as "Cartel". | board, notice, poster |
| [berry patch](berry-patch.md) | A patch of soft soil on the map where berries are planted and picked; heard by its state. | berry tree, berry plant, soil |
| [furnishing](furnishing.md) | A PC, TV, bookshelf, trash can, fridge, sink, poster or wall map on the map, examined with A. | furniture, appliance, interactable |
| [thing to interact with](thing-to-interact-with.md) | Anything on the map examined with A that isn't a person, a map item or a sign: a furnishing, a statue, a painting, a machine, a book, a portal. | interactable, object, device |
| [person](person.md) | Anyone the game shows on the map, and any Pokémon walking on it out of a battle; heard by their looks or, when known, by their name. | NPC, character, event object, trainer |
| [point of interest](point-of-interest.md) | What J, K and L go through on a map: a place, a connection or a person; the code's word for the list's entries, never said to the player. | target, entry, item |
| [hidden path](hidden-path.md) | A connection the game keeps out of the outdoors until late; heard once opened. | secret path, locked connection |
| [step](step.md) | Moving one tile left, right, up or down, never diagonally; a place is heard with the steps to its nearest door. | tile, square, distance |
| [way](way.md) | The walking path to what J and L have selected, round what blocks it, said by G as its stretches in order. | route (a road of the game), directions |
| [gear](gear.md) | Which of its two speeds the bike goes at, the slow or the fast one; B changes it. | speed (how fast it goes at a moment), mode |
| [walk](walk.md) | The project moving the character along the way to what is selected, when the player presses Shift+G. | auto-walk, autopilot, teleport |
| [takeover](takeover.md) | The game having the character for a while during a walk, because of where the way goes: ashore, a move of the team's, a lift, a door. | interruption, event, task |
| [ledge](ledge.md) | A tile jumped over one way, carrying the player two tiles on; a wall from the other sides. | cliff, drop, slope |
| [bridge](bridge.md) | A walkway with a level of its own, got on only by its ends; what is under it is walked separately. | overpass, walkway, elevated path |
| [mailbox](mailbox.md) | The sign by a house's door that names who lives there; those houses are named as it does. | sign (any), nameplate, letterbox |
| [overworld](overworld.md) | The map the player walks around in, outside menus and battles. | world, map screen |
| [shop](shop.md) | A counter of the overworld that sells items for money: a Poké Mart, an item counter of the Veilstone Department Store or the herb shop. | store; not the seal, Underground goods, accessory or Battle Points counters |
| [clerk](clerk.md) | The person behind a shop who greets the player and shows the clerk's menu: buy, sell or leave. | shopkeeper, seller, vendor |
| [tool](tool.md) | The project as the player runs it: the BizHawk external tool, opened from BizHawk's menu or by the launcher. It "starts" when opened and again whenever a ROM is loaded or closed. | plugin, mod, addon |
| [tool's window](tools-window.md) | The tool's own window in BizHawk, holding the last message said, for a screen reader to find. | form, dialog; not "text box", which is the game's |
| [game's window](games-window.md) | BizHawk's main window, where the game runs and takes the player's keys; the project's shortcuts, such as T, work only there. | main form, emulator window; not the tool's window |
| [message](message.md) | Something the project itself says about the program (not the game's text, nor a prompt): a fixed text with one translation per language, such as "No puedo leer la memoria del juego". | string, announcement |
| [prompt](prompt.md) | What the project says so that the player can answer something the game is asking for right now, such as "Pulsa C para tocar la Poké Ball"; T repeats it while the game waits. | hint, message |
| [shortcut](shortcut.md) | One of the project's own keys, pressed alone or with Shift in the game's window: T repeats, C touches, J, K and L go through the places, or a move's data on its sheet, Shift+H says the player's Pokémon in battle. | hotkey (BizHawk's own), key binding, command |
| [top screen](top-screen.md) | The DS's top display, where the game shows its text boxes; on the left of the touch screen since ST-16. Not a screen in the game's sense. | upper screen, main screen, display (alone) |
| [touch screen](touch-screen.md) | The DS's bottom display, which the project touches for the player only on the shortcut for it; not a screen in the game's sense. | bottom screen, lower screen, display (alone) |
| [touch](touch.md) | A press on one point of the touch screen, which some screens wait for instead of a button. | tap, click |
| [game's memory](games-memory.md) | The running game's RAM, which the tool reads; never the ROM file. | RAM (in scenarios), buffer, bytes |
| [display language](display-language.md) | The language Windows shows its own interface in; the project's messages follow it until the ROM's language is known. | locale, culture |
| [launcher](launcher.md) | The program the player runs to play: it checks BizHawk, asks for the ROM and starts BizHawk with both the ROM and the tool loaded. | starter, loader, installer |
| [emulator](emulator.md) | The program that runs the ROM and loads the tool: BizHawk 2.11.1, which the player puts next to the launcher. | player, console |
| [ROM version](rom-version.md) | Which release of the game a ROM is, told by its game code and its revision; each supported one has its own address table. | edition, build, release |
| [game code](game-code.md) | The four letters in the ROM's header that name the game and its language ("CPUS": Platinum, Spanish); said letter by letter. | game ID, serial |
| [revision](revision.md) | The number in the ROM's header that tells apart corrected releases with the same game code; a new revision can move addresses, so it counts as a different ROM version. | version (ambiguous with ROM version), patch |
| [address table](address-table.md) | Where things live in one ROM version's memory, and the numbers the game gives them there, one entry for each thing a story needs to read; empty until a story adds its entry. | memory map, offsets, pointers |
| [save state](save-state.md) | A file in which the emulator keeps the running game at one moment, to resume from there; the end-to-end suite starts from one. Not the game's own save. | snapshot, savegame, save |
| [field move](field-move.md) | A move a Pokémon knows that can be used outside a battle; an option of its menu on the team screen. | HM move, overworld move |
| [team screen](team-screen.md) | The screen with up to six Pokémon and a button to leave that the start menu's "Pokémon" opens, and that a person or the Bag opens to choose a Pokémon. | party screen, party menu |
| [panel word](panel-word.md) | The word the team screen shows for a Pokémon in the place of the HP: whether it can learn a move, can't or knows it, or whether an evolution stone works. | label, tag, compatibility |
| [PC team window](pc-team-window.md) | The window of the PC's box screen with up to six Pokémon and a button to leave it; heard as the selected Pokémon with its position, or as the button's word. | party panel, party popup, team box |
| [Pokémon data](pokemon-data.md) | The pages the game opens with "Datos" about one Pokémon: information, trainer's notes, stats, moves and, later, contests and ribbons. | summary, status screen, card |
| [met location](met-location.md) | Where the game says a Pokémon was met or its egg was got, with a name in the game's texts; not a place of a map. | place (a map's) |

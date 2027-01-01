# User guide

[Docs](index.md) · [Español](user-guide.es.md)

Pokémon Platino accesible lets you play Pokémon Platinum without seeing the
screen: what the game shows is spoken by your screen reader, and a few keys
of the project's own help you find your way around the map. You hear what a
sighted player sees, with no cheats and no hidden information.

The project is still being built. A good part of the game can already be
played, but some screens aren't heard yet; they are listed in
[What isn't heard yet](#what-isnt-heard-yet).

The game speaks in the language of your ROM, so what you hear, quoted below,
is in Spanish.

## What you need

- **Windows 10 or 11.**
- **A screen reader**: NVDA (version 2026.3 or later is best), JAWS or
  another. With none running, the Windows voice speaks.
- **Your own copy of the Spanish Pokémon Platinum**, as a `.nds` file. The
  project neither provides nor modifies it: you need a legal copy. For now
  only the Spanish version of the game works.
- **BizHawk 2.11.1**, the emulator. It must be exactly that version.
- **A keyboard.**

## Installing it

1. Download the latest `AccessiblePlatinum-<version>.zip` from the
   project's [releases page](https://github.com/MiguelCoello37/pokemon-platino-accesible/releases).
2. Before extracting it, unblock it: select the zip in File Explorer, press
   Alt+Enter to open its properties, check "Unblock" and press OK. If you
   don't, Windows may stop BizHawk from loading the tool.
3. Extract it wherever you like, for example in Documents. You get an
   `AccessiblePlatinum` folder with the launcher
   (`AccessiblePlatinum.Launcher.exe`), a `Tool` folder and an empty
   `BizHawk` folder.
4. Download `BizHawk-2.11.1-win-x64.zip` from
   [BizHawk's 2.11.1 page](https://github.com/TASEmulators/BizHawk/releases/tag/2.11.1),
   unblock it the same way, and extract its contents into the `BizHawk`
   folder. Check that the file `AccessiblePlatinum\BizHawk\EmuHawk.exe`
   exists: if it ended up inside one more folder
   (`BizHawk\BizHawk-2.11.1\EmuHawk.exe`), move its contents one level up.
5. If BizHawk doesn't open, install the prerequisites its page asks for
   (BizHawk's prerequisites installer) and try again.

## Playing

1. Open `AccessiblePlatinum.Launcher.exe`. The first time, Windows may warn
   that the program is unrecognized: choose "More info" and then "Run
   anyway".
2. The launcher asks for the ROM in an open-file dialog: choose your `.nds`
   file. It asks every time you open it.
3. BizHawk opens with the game and you hear "Listo. Platino, español"
   ("Ready. Platinum, Spanish"). The game's window comes to the front and
   you can play.

The launcher tells you if BizHawk is missing, if its version isn't 2.11.1,
or if you didn't choose a ROM. If BizHawk is open when the tool has changed,
it asks you to close it.

Every time it starts, the launcher sets the game's sound to half volume, so
that it doesn't drown the speech. Your saved game is kept in
`AccessiblePlatinum\BizHawk\NDS\SaveRAM`: copy that folder now and then so
you don't lose it.

## The game's keys

They are BizHawk's, as it comes:

| Key | Console button |
|---|---|
| Arrows | The D-pad |
| X | A (accept, talk, go on with the text) |
| Z | B (back, cancel) |
| S | X (opens the menu) |

The other keys are shown and changed in BizHawk, in the *Config >
Controllers* menu. BizHawk also keeps the exact moment of the game in ten
slots: Shift+F1 to Shift+F10 save one, and F1 to F10 go back to it.

## The project's keys

They work with the game's window in front.

| Key | What it does |
|---|---|
| T | Repeats what is on screen: the text, or the question and the selected option. In a shop, the item's description. |
| C | Touches the touch screen where the game asks for it, such as Professor Rowan's Poké Ball. With nothing to touch, it says "Nada que tocar" ("Nothing to touch"). |
| L, J | Go through what is on the map: L the next thing, further away; J the one before. Each is said with the steps to it. |
| K | Says what J and L selected again, with the steps from where you are now. |
| Shift+L, Shift+J | Change what J and L go through: everything, connections, places, people, objects, obstacles, things to interact with… |
| Shift+K | Says what you are going through. |
| G | Says the way, turn by turn, to what J and L selected; where it jumps down a ledge it says "jump down" (or left, right, up) as a stretch of its own. While surfing, the way goes over the water, and where you go ashore it says "ashore up" (or left, right, down), also as a stretch of its own; a waterfall is a wall. On the bike, the way goes only where the bike can. From land, if you can use Surf (the badge, a Pokémon that knows it and nobody travelling with you), the way may also go into the water, whenever that is shorter, and says "surf up" (or left, right, down) there. If a Pokémon of your team knows Cut or Rock Smash and you have the badge it needs (the Forest Badge or the Coal Badge), the way may also go through a tree or a rock, counting it as one step, whenever that is shortest, and says "cut the tree" or "break the rock" there, with "on the left", "on the right", "above" or "below" when you have to turn to it. Otherwise it is a wall; when there is no other way and cutting or breaking would open one, it says what you need, for example "No way there, you need the HM Rock Smash" or "No way there, you need the HM Cut and the Forest Badge". A rock to push is a wall. |
| Shift+G | Walks your character to what J and L selected, jumping the ledges the way jumps. An arrow, or Shift+G again, stops it. While surfing, it goes over the water, goes ashore where the way says and walks on. Where the way goes into the water, it faces it, presses A, answers yes to the game's question and walks on once you are surfing; an arrow or Shift+G stops it before Surf is used. Where the way cuts a tree or breaks a rock, it faces it, presses A, answers yes to the game's question and walks on once it is gone; an arrow or Shift+G stops it before the move is used, and if you answer no it stops there. With no way, it says what G says. On the bike, it rides there, going round what the bike can't enter, and keeps the gear you are in; where the way goes into the water, the game puts the bike away and you go on on foot from the shore. In the fast gear, when you stop it, the bike can roll on up to two steps after "Parado" ("Stopped"), as when you let go of the arrow yourself; and on Cycling Road, on Route 206, the game takes the bike down the slope after "Has llegado" ("You have arrived"). |
| H | In a battle, says the opposing Pokémon: name, level, gender, HP as a percentage and status. |
| Shift+H | In a battle, says your Pokémon: name, level, gender, HP and status. |
| Shift+E | In a battle, says how much experience your Pokémon has toward its next level. |
| N | In a shop, says your money. In the Bag opened to cook Poffins, how many Poffins you have. |
| V | In the Veilstone Gym, says which punching bag to hit next and which way; in the Pastoria Gym, which button to step on. |

On a Pokémon's data screen, and when forgetting a move (in battle or
outside it), J, K and L go
through its data one by one.

When a key has nothing to say at that moment, you hear "Ahora no" ("Not
now").

## What is heard

- The title screen: "Pulsa Start" ("Press Start"), when the screen asks for
  it.
- The menu to start or continue a game: the selected option and its
  position; "Continuar" ("Continue") with the name, the time played, the
  badges and the Pokédex. On choosing "Partida nueva" ("New game") you hear
  the game's whole warning.
- The texts of conversations, signs and Professor Rowan, page by page, as
  they appear.
- The option lists of conversations, and the Yes/No questions, with their
  position: "Info. controles, 1 de 3" ("Controls info, 1 of 3").
- The Bag also when it opens to choose an item: to give it to a Pokémon of
  your team or of the PC, to plant a berry and to cook Poffins. And what the
  game answers when you give an item to a Pokémon of your team, with the
  question of swapping it when the Pokémon already holds one.
- The team when a person asks you for a Pokémon (the move deleter, a tutor, a
  trade, the Day Care) or when you use, give or teach something from the Bag:
  what the game asks and each Pokémon, the question of swapping its item or of
  forgetting a move, the moves whose PP an item restores or raises, and what
  happens.
  With a TM, an HM or an evolution stone you hear, instead of the HP, the
  game's word for whether it can learn the move or the stone works on it:
  "Torterra, APTO, nivel 38" ("Torterra, ABLE, level 38").
- The menu S opens, the Bag and its pockets, and the team: each Pokémon,
  its menu, changing the order, its information page and the trainer's
  notes: nature, when and where you met it (or where it hatched, if it came
  from an egg), characteristic and favourite flavour, and the stats page:
  HP, Attack, Defense, Special Attack, Special Defense, Speed and the ability
  with its description.
- The moves page of a Pokémon's data: each move with its type and PP; A on
  one says what it does (class, power, accuracy, PP and description), the
  arrows go through them, A again marks it to change its place, and what
  you hear next is the new order.
- Battles: what happens, the Fight, Bag, Pokémon and Run menu, the moves
  with their type and PP, each side's Poké Balls, and the screen to forget
  a move.
- When a Pokémon that already knows four moves wants to learn another outside
  a battle (on evolving, with a TM or from a tutor): the evolution's Yes/No
  and the page to choose which one it forgets. You hear everything the
  selected move does, the new one as "Nuevo" ("New"), and the warning if it
  can't be forgotten; T says it again. On its contest moves you hear each
  one with its PP. Also at the move deleter, where the fifth entry is "Salir"
  ("Leave").
- The PC's team window: each Pokémon of your team with its level, gender,
  the item it holds and its position, and the button that leaves, "Volver".
  When you deposit Pokémon, A on one opens its menu, which is heard too: the
  chosen option and its position, the marks and whether each is set, the
  question before releasing, the question of which box to leave it in, and
  what the PC answers.
- Shops: the clerk's menu, the items with their price, and your money.
- The map of Sinnoh, with Fly, with the Map in the Bag or on the wall of a
  Pokémon Center: when it opens and when the cursor moves you hear the place it
  is on ("Ciudad Rocavelo, estás aquí", "Veilstone City, you are here"), and
  for a city you can't fly to yet, "sin visitar" ("not visited"). T says it
  again.
- The map: the places, the exits to other routes, the people, the objects
  on the ground, and the trees and rocks, with J, K and L, and the way to
  them with G.
- What you examine with A, in the category "Para interactuar" ("To interact
  with"): PCs, TVs, bookshelves, trash cans, posters and other furniture, and
  statues, paintings, machines, books, portals and the rest, with J, K and L,
  and the way to them with G. Each is said by what it is; press A to learn what
  it says.
- The trainer rooms of the Hearthome Gym: the blue tile is one more place of
  the map, which J, K and L find from anywhere in the room, and stepping on it
  says its mark ("Blue tile: triangle"). The red doors are heard by their
  mark ("Triangle door"), all alike: the one that leads on is the one with the
  tile's mark.
- The Veilstone Gym: the punching bags and the stacks of tyres are obstacles.
  After the steps to a bag you hear where a hit would send it ("It moves:
  right 4 up to tyres") or that it doesn't move. Walk against a bag to hit it:
  when it stops you hear how far it went, and whether it knocked tyres down.
  Stuck? V says the next hit of a shortest way to the Leader: "Pista: Saco de
  boxeo 8, golpéalo hacia arriba" ("Hint: Punching bag 8, hit it up"), and
  when you can already reach her, "El camino a la líder está abierto".
- The Pastoria Gym: its buttons are places of the map, "Botón naranja 1"
  ("Orange button 1"), orange, green and blue, numbered from left to right.
  Step on one and, once the water stops, you hear it: "Botón naranja, agua
  baja" ("Orange button, low water"); orange takes the water down, green to
  the middle and blue up, and a button of the colour already pressed does
  nothing. G and Shift+G only give a way you can walk with the water as it is,
  which never steps on a button that would move it; "No hay camino" means the
  water has to change first.
  Stuck? V says the next button of a shortest way to the Leader: "Pista: Botón
  verde 2" ("Hint: Green button 2"), and when you can already reach him, "El
  camino al líder está abierto" ("The way to the Leader is open"). While the
  water moves it says "Ahora no" ("Not now").
- The Canalave Gym: its lifts and moving platforms are part of the way. G
  says each one as a stretch of its own, "ascensor sube", "ascensor baja" or
  "plataforma a la izquierda" ("lift goes up", "lift goes down", "platform
  left"; also right, up and down), and Shift+G rides them: as
  each ride starts you hear which one it is, "Ascensor sube" ("Lift goes up")
  for example, and the character walks on when it stops. An arrow during a ride says "Parado"
  ("Stopped"); the lift finishes its ride and the character stays there. The
  way is the shortest one and doesn't avoid the trainers: when one stops you
  to battle, press Shift+G again afterwards to go on.
- Iron Island's cave: three of its rooms have a lift, the only way between
  their high part and their low one. G says the ride on the way, "ascensor
  sube" or "ascensor baja" ("lift goes up", "lift goes down"), and Shift+G
  takes it, as in the Canalave Gym. You ride it by stepping on it, so to go
  back from on top of it the character steps off and on again. An arrow during
  the ride says "Parado" ("Stopped"); the lift finishes and you stay on it.
- The Snowpoint Gym: almost all its floor is ice, and a push sends the
  character sliding until something stops them. G says each slide by its
  direction alone, "desliza arriba" ("slide up"; also down, left and right),
  and the steps that don't slide as always. Slides in a row in the same
  direction, each with its own push, are said once: "desliza arriba 6 veces"
  ("slide up 6 times"). Shift+G goes that way, one push after another, and
  breaks the snowballs it needs to. An arrow while it slides you says
  "Parado" ("Stopped"), and the character stops where that slide ends. During a
  slide G says "Ahora no" ("Not now"), and so does Shift+G when the slide is
  your own. The way doesn't avoid the trainers: when one
  stops you to battle, press Shift+G again afterwards to go on.

## What isn't heard yet

- The beginning of a new game: choosing boy or girl, writing the name on
  the game's keyboard, the full-screen texts and the Yes/No answered by
  touching the screen. To begin, ask a sighted person for help or use a
  game already started.
- Buying several units in a shop, and selling.
- Choosing a Pokémon for a contest or for the Battle Frontier.
- The other pages of a Pokémon's data (condition, contest moves,
  ribbons…).
- On the map of Sinnoh, finding a place with J, K and L, and the descriptions
  of the places.
- Signs, mailboxes and berries with J and L.
- G's way doesn't push rocks yet, and on bridges it can
  mistake what is on top for what is underneath.
- The Pokédex, the PC's boxes (their names, moving between them and the
  Pokémon in them), and many other screens.

What comes next is in the [stories list](stories/index.md).

## If something goes wrong

- **Nothing is heard when the game opens:** check that you unblocked both
  zips before extracting them, and that `EmuHawk.exe` is right inside the
  `BizHawk` folder.
- **The game doesn't react to the keys:** press Alt+Tab until the game's
  window; the tool's window stays open behind it.
- **Something is said wrong or missing:** tell us in a
  [new issue](https://github.com/MiguelCoello37/pokemon-platino-accesible/issues/new):
  what you were doing, what you expected to hear and what you heard. English
  or Spanish are both fine.

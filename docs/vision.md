# Vision

[Docs](index.md)

## Mission

Let blind players play Pokémon Platinum on their own, with the same game a
sighted player gets, through speech and keyboard or gamepad alone.

## Users

**Blind players** who don't see the screen at all and play with a screen
reader or text-to-speech. Everything they need to play must reach them by
audio, and every action must be reachable without looking. Low-vision aids
(zoom, contrast) are out of scope unless a later decision brings them in.

## Where it is going

The game is made accessible incrementally, each step playable on its own:

1. **Dialogues and menus** — every text box, every menu and its selected
   option is read aloud: conversations, signs, the start menu, the bag, the
   party, the Pokédex, shops, the PC, and battle menus and messages.
2. **Exploration** — moving around the overworld without sight: where the
   player is, what is around them, how to reach doors, people and exits.
3. Later steps are decided as stories once the first two are played by
   blind players.

## Design principles

1. **Parity, no cheats.** The player hears what a sighted player sees, and
   nothing more: no hidden stats, no upcoming encounters, no information the
   screen doesn't show.
2. **Navigation aids are allowed.** Aids a sighted player doesn't need —
   describing the surroundings, guiding to a door or a person, warning about
   obstacles — are part of the product, as long as they only point at what
   is on screen (principle 1). One exception: the places of the map the
   player is on (buildings, caves, exits, stairs), its connections, its
   people and its visible objects can be pointed at from anywhere on it,
   because a sighted player finds them with a short walk, and walking blind
   to find out whether there is something is not the same game. What the
   screen never shows, such as hidden items, stays out.
   A second exception: the player may ask for a hint to a puzzle of the map
   that a sighted player solves by looking at it, such as which punching bag
   of the Veilstone Gym to hit next (ST-74). It is said only when asked.
   An aid may also move the character for the player, such as walking them to
   what they selected, only when they ask for it and can stop it.
3. **The original ROM stays intact.** The project never modifies or
   distributes the game; the player brings their own legal copy.
4. **Brief and under the player's control.** Speech is short, can be
   interrupted and repeated, and the player chooses how verbose it is.
5. **The game's own language.** The player hears the text in the language
   of the ROM they load; nothing assumes a single language. The project's
   own messages follow the same rule: the ROM's language once it is
   detected; before that, or with a ROM not supported, the Windows display
   language; English when no translation exists.

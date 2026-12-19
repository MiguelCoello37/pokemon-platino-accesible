# Check the tool by ear

[Docs](../index.md) · [Stack](index.md)

## Hear a new game

Since ST-07 the tool says each [page](../glossary/page.md) of a text box as the game starts writing it, once. With your Spanish Platinum, started from the launcher, and no save to continue from:

1. Start a new game. Every page of Professor Rowan's speech is heard, from the first to the first list of options, and not again while the game finishes writing it.
2. Press A (BizHawk's default for it is the X key) only when a page has been heard: the next page is heard.
3. Press A while a page is still being spoken: the next page interrupts it.
4. With NVDA, pressing X to hurry the writing cuts the page being spoken: NVDA stops its own speech at every key, before the tool knows of it (core plan, D1). With a gamepad, or with NVDA closed (SAPI), the page isn't cut.
5. The game runs as smoothly as before.

Since ST-08, T in the game's window says the page on screen again:

1. On a page, T repeats it whole, with no "t" before or after, and the game doesn't react. T while the repetition is spoken starts it over; held down, it repeats once.
2. At the first list of options, T repeats the question and then the selected option (since ST-09).
3. Shift+T (it opens BizHawk's tool box), Ctrl+T, Alt+T, NVDA+T, and T in another program repeat nothing. With BizHawk's menu open, T moves in the menu.
4. With the game paused (BizHawk's Pause key), and with NVDA closed (SAPI), T repeats the page.
5. On the keyboard for the name, T says nothing.

Since ST-09, the selected option of each of Rowan's [option lists](../glossary/option-list.md) is heard with its position, "Info. controles, 1 de 3". BizHawk's default keys for up and down are the arrows:

1. At the first list: the question, then its first option, without cutting the question. Down twice, down once more, up to the first, up once more: each press says its option once, at once; a press past either end says the same option again.
2. T there: the question and then the option.
3. B there says nothing and does nothing. Choose the third option with A: the next page interrupts.
4. After the first list the game asks for a touch on the Poké Ball; since ST-10, C opens it (below). Then the Yes/No of boy or girl, answered No with B and then Sí; the one of the name; the rival's five names; the one of the rival's name: each is heard the same way.
5. In the rival's names, an arrow held down: the list moves and each option is said; with NVDA the speech is cut until the key is released (core plan for ST-09, §4). With NVDA closed (SAPI), the first list is heard the same.

Since ST-10, C in the game's window touches the Poké Ball for you when Rowan asks for it. With NVDA, from the launcher and a new game:

1. Before the ball: C on a page says "Nada que tocar", with no "c" heard; T repeats the page.
2. At the ball: the page, then "Pulsa C para tocar la Poké Ball", once. T: the page and the prompt.
3. An arrow: the game asks again, interrupting, and the prompt is heard after it. C while that page is heard says "Nada que tocar": the game isn't waiting yet.
4. Shift+C, Ctrl+C, Alt+C, and C in another program: nothing is said or touched.
5. C, held down: the ball opens, no "Nada que tocar", and the next page is heard.
6. C on that page: "Nada que tocar".
7. Once with the game paused at the ball: C, then resume: it opens.
8. Once with NVDA closed (SAPI): steps 2 and 5.

If a page is missing by ear, start BizHawk with `ACCESSIBLE_PLATINUM_SPEECH_FILE` set to a file: the tool writes there what it said.

## Hear the start menu

Since ST-17 the selected option of the [start menu](../glossary/start-menu.md) is heard, alone, with no position. From the launcher, with NVDA, and the save state in slot 3 (F3), in the player's house. BizHawk's default key for the game's X is S; A is X, and B is Z:

1. S: the selected option, alone, with no position, as a word and not spelled.
2. Down until it has gone round, and up the same: each option at once. The player's name is heard as "…, ficha de entrenador".
3. T: the option again, interrupting.
4. The trainer card with A, then B: the option is heard again on the way back. The same with the Bag.
5. Closing with S, with B and with "Salir": nothing is said. T then says nothing.
6. "Guardar": the game's question is heard, uncut. B: the menu is heard again.
7. Once with NVDA closed (SAPI): 1 and 2, and closing with B in the middle of "…, ficha de entrenador" cuts it. With NVDA the key that closes the menu already cuts the speech, so only SAPI or a gamepad shows that the tool stops it.

The end-to-end suite has no scenario for it: it presses no keys.

## Hear the team screen

Since ST-52 each Pokémon of the [team screen](../glossary/team-screen.md) is heard. From the launcher, with NVDA, from a save state with the team screen open or with the start menu's "Pokémon":

1. Open the screen: the selected Pokémon, with its level, gender, HP, condition, whether it holds an item and its position, once.
2. Move over the team: only the new Pokémon, interrupting. Its data match the screen's.
3. Down to the button that leaves: the word it shows, with no position.
4. T: the selected entry again, interrupting.
5. Leave: nothing of the screen is heard any more, and the start menu's option is heard again.

## Hear the team in the PC

Since ST-68 each Pokémon of the [PC team window](../glossary/pc-team-window.md) is heard. From the launcher, with NVDA, from a save state with the PC open and the cursor in the team window (the deposit mode has it open from the start); a Pokémon with an item and an egg in the team help:

1. The selected Pokémon: name, level, gender, "sin objeto" or "lleva" and the item's name, and its position, once.
2. Move over the team, right and down: only the new Pokémon, interrupting, each with its own name, level, gender and item (never the name of one with the item of another, found by ear on 2026-12-19).
3. An egg: "Huevo" and its position, nothing else.
4. Down to the button that leaves: "Volver", with no position (the screen shows "SALIR"; the word is ours).
5. T: the selected entry again, interrupting.
6. B (or A on the button), in the deposit mode: the game's "¿Continuar operaciones?"; the window stays. Nothing of the menu of a Pokémon (A on it) is heard yet.

## Hear the Yes/No of saving and of conversations

Since ST-18 the selected answer of the overworld's Yes/No is heard after the question, with its position, as in Rowan's [option lists](../glossary/option-list.md); answering stops it. From the launcher, with NVDA. Saving replaces the saved game: first copy `NDS/SaveRAM` from the launcher's BizHawk folder, and put it back with BizHawk closed at the end. The save state in slot 3 (F3) is in Twinleaf Town and holds no saved game: its first save asks once, the second asks twice. BizHawk's default key for the game's X is S; A is X, and B is Z:

1. F3, S, GUARDAR: the question whole, then "SÍ, 1 de 2", as a word and not spelled. Up: again. Down: "NO, 2 de 2". T: the question and the answer.
2. X on NO: the answer stops, and the start menu's GUARDAR is heard.
3. GUARDAR and X on SÍ: the pages after it are heard whole, to the end.
4. GUARDAR again: "SÍ, 1 de 2" after each of the two questions.
5. A question, and Z while the answer is heard: it stops.
6. The nurse of a Pokémon Center, answered Yes and No.

The end-to-end suite has no scenario for it: it presses no keys.

## Hear the places

Since ST-19 J, K and L go through the [places](../glossary/place.md) of the map: L the next one further away, J the one before, K the selected one again, each with the steps to its door. From the launcher, with NVDA, and the save state in slot 3 (F3), outside in Twinleaf Town. The game's directions are BizHawk's arrow keys:

1. J, K and L: a place and its steps, with no letter heard from NVDA. Held, once.
2. Walk with K until the exit is "aquí", leave, and find the rival's door the same way.
3. The start menu open: L says a place, T the option. In the Bag: "Ahora no".
4. With Ctrl and Alt, and in another program: nothing.
5. The names of criterion 13 of [ST-19](../stories/st-19-places.md), as far as the player's game has got.
6. Once with NVDA closed (SAPI): 1.

Since ST-25 the [connections](../glossary/connection.md) of the map are among its places, with the steps to the nearest tile of each [access](../glossary/access.md). In Twinleaf Town, from the same save state:

7. L until "Ruta 201", and walk there with K. The last step is "1 arriba", never "aquí".
8. Across the edge, K: "Pueblo Hojaverde, 1 abajo".
9. On Route 201, L all around: "Orilla Veraz" with its three accesses, and "Pueblo Arena".

Since ST-26 Shift+L and Shift+J choose the [category](../glossary/category.md) J, K and L go through, "Todos", "Conexiones" or "Lugares", and Shift+K says it. From the same save state:

10. Shift+L: "Conexiones, 1", with no letter heard. L: "Ruta 201". Shift+L held: one category.
11. Shift+J and Shift+L all around, and Shift+K: the same category again.
12. In "Lugares", go into a house: Shift+K still says "Lugares", and L finds the exit.
13. The start menu open: Shift+K says the category, T the option. In the Bag: "Ahora no".
14. With Ctrl or Alt added, and in another program: nothing.

The end-to-end suite has no scenario for it: it presses no keys.

## Hear the moves in a battle

Since ST-20 the selected option of a battle's [moves menu](../glossary/moves-menu.md) is heard: a move with its type and its PP, "Vacío", or the button to go back. The words are read from the ROM the player loaded. From the launcher, with NVDA, and the save state in slot 5 (F5), in the first battle with the moves menu open. BizHawk's default keys for the game: the arrows, X for A, and Z for B:

1. F5: the selected move, with its type and its PP.
2. The arrows, all around: Turtwig's two moves, "Vacío" twice and "Salir", each at once. At an edge, silence.
3. T: never the move.
4. Z, and the menu again with X: the move again.
5. X on a move: nothing about the menu closing. In the next turn the move is heard with one PP less.
6. Back with Z, the menu opened by touching the screen with the mouse: silence until an arrow is pressed, and then the move.
7. Once with NVDA closed (SAPI): 1, and Z in the middle of the move cuts it.

The end-to-end suite has no scenario for it: it presses no keys.

## Hear the actions in a battle

Since ST-21 the selected option of a battle's [actions menu](../glossary/actions-menu.md) is heard once what is being spoken ends; moving the selection says the new one at once. The words are read from the ROM the player loaded. From the launcher, with NVDA 2026.3 or later, with the same keys:

1. The save state in slot 6 (F6), a wild Bidoof: "Luchar". The arrows, all around: "Bolsa", "Huir" and "Pokémon", each at once. At an edge, silence.
2. X on Luchar, and back with Z: "Luchar" again. The same after the Bag and the Pokémon screen, each with its option.
3. A whole turn: the option is heard after the turn's last text, without cutting it.
4. X before the option is heard: the text stops and the option is never heard.
5. T while the turn's last text is heard and the menu is already open: if a page is on screen, the page and then the option; if not, nothing changes. T once the option was heard never says it.
6. Fight opened by touching the screen with the mouse, and back by touching its button: silence until an arrow is pressed, and then the option.
7. The save state in slot 5 (F5), back with Z: "Luchar", and the arrows say nothing.
8. Once with NVDA closed (SAPI): 1 and 3.

With JAWS or an older NVDA the tool can't tell when the speech ends: the option goes to the screen reader's queue, and T pressed meanwhile loses it.

The end-to-end suite has no scenario for it: it presses no keys.

## Hear the opposing Pokémon

Since ST-24 H says the [opposing Pokémon](../glossary/opposing-pokemon.md) in battle as its box on the top screen shows it: the name, the level, the gender, the HP bar as a percentage, the status condition and "capturado". From the launcher, with NVDA. BizHawk's default keys for the game: the arrows, X for A, and Z for B:

1. The save state in slot 5 (F5), H: "Chimchar, nivel 5, macho, 100 por ciento", with no letter heard. Held, once.
2. A hit with X, and H in the next turn: a lower percentage.
3. H when Chimchar has fainted and left, and in the house after the battle: "Ahora no".
4. The save state in slot 6 (F6), a wild Bidoof: H, and again with the Bag and the Pokémon screen open.
5. With Ctrl and Alt, and in another program: nothing. With Shift, the player's Pokémon (below).
6. Once with NVDA closed (SAPI): 1.

The end-to-end suite has no scenario for it: it presses no keys.

## Hear your Pokémon in battle

Since ST-23 Shift+H says the player's Pokémon in battle as its box on the top screen shows it: the name, the level, the gender, the HP left and maximum, and the status condition. From the launcher, with NVDA, with the same keys:

1. The save state in slot 5 (F5), Shift+H: "Turtwig, nivel 5, macho, 20 de 20 PS", with no letter heard. Held, once.
2. Fight with X until Chimchar hits Turtwig, and Shift+H in the next turn: the new HP. Shift+H while the bar goes down: numbers between the old HP and the new.
3. H still says Chimchar. Ctrl+Shift+H, Ctrl+H and Alt+H: nothing. Shift+H in another program: nothing.
4. The save state in slot 6 (F6): Shift+H with the Bag and the Pokémon screen open. With a Potion in the Bag and HP lost, Shift+H after using it: the new HP.
5. Shift+H after the battle, in the overworld: "Ahora no".
6. Once with NVDA closed (SAPI): 1.

The end-to-end suite has no scenario for it: it presses no keys.

Since ST-51 Shift+E says how full the experience bar of the player's Pokémon is, in a single battle. With the same keys:

1. The save state in slot 5 (F5), Shift+E: "Turtwig, experiencia N por ciento", N matching the bar on screen, with no letter heard. Held, once.
2. Win the battle: the new percentage once the game shows the new bar, and a value between the two while it moves. In a level up, while its message and stat lists are shown, 100.
3. H and Shift+H say what they did. E alone, Ctrl+Shift+E, Ctrl+E and Alt+E: nothing. Shift+E in another program: nothing.
4. With the Bag and the Pokémon screen open from the battle: the same.
5. After the battle, in the overworld: "Ahora no".
6. Once with NVDA closed (SAPI): 1.

## Hear a shop

Since ST-48 the clerk's menu of a [shop](../glossary/shop.md) and its list of items on sale are heard, with each price and the money; T says the selected item's description and N the money. From the launcher, with NVDA, and the save state in slot 1 (F1), in front of a Poké Mart's counter. BizHawk's default keys for the game: the arrows, X for A, and Z for B:

1. The greeting, then "Comprar, 1 de 3"; down and up through the menu.
2. Buy: the money and the first entry. Down to the end and once more, up to the top and once more.
3. T on an item and on the entry that leaves. N: the money, with no letter heard.
4. Z: silence, the clerk's message and the menu. N: nothing. Leave. N walking: nothing.

The end-to-end suite has no scenario for it: it presses no keys.

## Forget a move

Since ST-62 the [forget-move screen](../glossary/forget-move-screen.md) of a battle is heard: the move selected in the list, the new one as "Nuevo", each sheet whole, and its data one by one with J, K and L. The words are read from the ROM the player loaded. From the launcher, with NVDA, and the save state in slot 1 (F1), Grotle wanting to learn Mordisco. BizHawk's default keys for the game: the arrows, X for A, and Z for B:

1. The selected move. Down to the new one: "Nuevo: Mordisco, Siniestro, 25 de 25 PP". All around, and "Salir".
2. X on one of the four: the whole sheet. Its two buttons. L, L, K and J: the data one by one. T: the question.
3. Z: the move again. X on the new one: its sheet, beginning with "Nuevo".
4. Z twice, and answer the two questions to open the screen again: nothing until a key is pressed, and then the move.
5. Forgetting a move: what was being spoken of the screen stops.

The end-to-end suite has no scenario for it: it presses no keys.

## Pokémon data

Since ST-54 the information page of a Pokémon's data is heard whole, and one datum at a time with J, K and L. From the launcher, with NVDA, and the save state in slot 1 (F1), on a Pokémon's information page. BizHawk's default keys for the game: the arrows, and Z for B:

1. The page: its title, the name, level, gender, ball and item, and then the number, species, types, trainer, ID and experience.
2. T: the whole page again. L, L, K and J: one datum at a time, going round.
3. Right: the next page's title alone. Left: the information page again.
4. Down: the same page of the next Pokémon.
5. Z: what was being spoken stops and the team screen's selected Pokémon is heard. T, J, K and L say nothing of the data.

The end-to-end suite has no scenario for it: it presses no keys.

## Pokémon data: the trainer's notes

Since ST-55 the page of the trainer's notes says, after its title and the data beside it, the sentence of the nature, the one of the characteristic and the one of the favourite flavour; since ST-67, between the nature and the characteristic, the one of when and where the Pokémon was met. J, K and L go through them with the others. From the launcher, with NVDA, and the save state in slot 1 (F1), which is on that page:

1. The page: its title, the name, level, gender, ball and item, and then four sentences: the nature; when and where it was met and at what level (or, if it hatched, the day and place of its egg and of its hatching), which the game writes as a date, a place and an origin and is said with commas between them; what the Pokémon is best at; and the flavour it likes. Compare them with the screen, which shows the same four. The one of a Pokémon you caught and the one of a Pokémon that hatched must be heard; so must the other origins (traded, a gift or event, from another game) on the Pokémon you have of them.
2. T: the whole page again. J: the flavour. K and L: one sentence at a time, going round, the first of them the data beside the page.
3. Down: the same page of the next Pokémon, with its own sentences. An egg says the title alone, and a Pokémon of a special egg has no flavour sentence.

The end-to-end suite has no scenario for it: it presses no keys.

## Pokémon data: the moves

Since ST-57 the moves page says, after its title and the data beside it, each move with its type and PP; with A on the page a move is selected and said with what it does. From the launcher, with NVDA, and the save state in slot 2 (F2), which is on that page (it may have changed: check what the slot holds first):

1. The page: its title, the data beside it and then each move, "Placaje, tipo normal, 30 de 35 PP", with no empty places. J, K and L go through the data with the others.
2. A: the first move is heard with its type, class, power, accuracy, PP and description; a dash in power or accuracy is "sin potencia" or "sin precisión". J, K and L go through those data; T says them all.
3. Up and down: each move said the same way, and, going round, the screen's own word for the entry that leaves ("Salir" in the Spanish ROM).
4. A on a move: "Moviendo" and its name. Up and down say each move passed over as in the list; A on another swaps them and says the move in its new place. B comes back to the selected move, and B again says the whole page, in its new order.

## Pokémon data: the stats

Since ST-56 the stats page says, after its title and the data beside it, the HP with its maximum, Attack, Defense, Special Attack, Special Defense and Speed, each with the game's label, and the ability with its description. From the launcher, with NVDA, and the save state in slot 1 (F1), with the data of a Pokémon open (S, Pokémon, Pokémon's menu, Data), and the right arrow twice to the stats page:

1. The page: its title, the data beside it and the seven data, "PS 17 de 23, Ataque 12, …" and "Habilidad: <name>. <description>". Compare the numbers and the ability with the screen. The game's labels are abbreviated ("At. Esp.", "Def. Esp.", "Veloc.", "Habilid."): say whether any sounds wrong.
2. T: the whole page again. J: the ability with its description. K and L: one datum at a time, going round, the first of them the data beside the page.
3. Down: the same page of the next Pokémon, with its own numbers. An egg says the title alone.

The end-to-end suite has no scenario for it: it presses no keys.

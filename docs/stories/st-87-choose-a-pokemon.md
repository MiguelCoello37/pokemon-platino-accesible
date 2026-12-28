---
id: ST-87
state: implemented
date: 2026-12-28
scenarios: tests/features/choose-pokemon.feature
plan: docs/plans/core/st-87-choose-a-pokemon.md
---
# ST-87 — Hear the team screen when a person or the Bag asks for a Pokémon

[Docs](../index.md) · [Stories](index.md)

As a player, I want to hear the team screen when a person asks me to choose a
Pokémon or I use, give or teach something from the Bag, so that I choose the
right one and know what happened.

Depends on ST-18, ST-27, ST-52, ST-53, ST-85 and
[ST-86](st-86-bag-from-other-screens.md), which brings the Yes/No of the team
screen when giving an item from it.

The game opens the same [team screen](../glossary/team-screen.md) as the start
menu's "Pokémon", which is the only one heard today, for:

- a person who asks for a Pokémon: the move deleter, the move reminder and the
  move tutors, the ones who look at one Pokémon, the trades and the Day Care;
- an item of the Bag that is used on a Pokémon or given to one;
- a TM or an HM, and an evolution stone. The screen then shows, in the place of
  the HP, a word for each Pokémon: whether it can learn the move, can't, or
  knows it already; or whether the stone makes it evolve.

Under the team it asks for the Pokémon: "Elige un Pokémon.", "¿Usar con qué
Pokémon?", "¿Dar a qué Pokémon?", "¿Enseñar a qué Pokémon?"
(`applications/party_menu` in `pret/pokeplatinum`).

## Gherkin

- [tests/features/choose-pokemon.feature](../../tests/features/choose-pokemon.feature)

## Acceptance criteria

1. When the team screen appears because a person asks for a Pokémon, or to use or
   give an item, the player hears what the screen asks and then the selected
   Pokémon as in [ST-52](st-52-party-screen.md): "Elige un Pokémon. Torterra,
   nivel 38, macho, 127 de 127 PS, 1 de 6" ("Choose a Pokémon. Torterra, level
   38, male, 127 of 127 HP, 1 of 6"). It is heard once while nothing moves.
2. When the selection moves, the player hears only the new entry, interrupting
   what was being spoken. The button that leaves is heard by its word. T says the
   selected entry again, without what the screen asks.
3. To teach a TM or an HM, or use an evolution stone, the word the screen shows
   for the Pokémon is heard right after its name, and the HP isn't: "Torterra,
   apto, nivel 38, macho, 1 de 6" ("Torterra, able, level 38, male, 1 of 6"). A
   status condition and a held item are heard after the gender, as in ST-52.
4. In that case an egg is heard with its word: "Huevo, no apto, 2 de 6". In the
   others it is heard as in ST-52, "Huevo, 2 de 6".
5. When the screen opens a menu, as the Day Care's for the chosen Pokémon or the
   moves whose PP an item restores or raises, the player hears its question and
   the selected option with its position, and moves through it as in
   [ST-53](st-53-party-pokemon-menu.md). When it closes without choosing, they
   hear the selected Pokémon again.
6. What the screen writes after choosing, such as that it would have no effect or
   that the PP were raised, is heard, and T says it again while it is on screen.
7. When the screen asks a Yes/No, as whether to swap the item the Pokémon already
   holds or to forget a move for the new one, the selected answer and its
   position ("Sí, 1 de 2") are heard after the question, without cutting it.
   Moving says the new answer, interrupting; T says the question and then the
   answer; answering stops the answer being spoken. It is as in the overworld
   ([ST-18](st-18-overworld-yes-no.md)).
8. When the screen comes back after choosing the move to forget, the player hears
   only what it writes, not the Pokémon nor a request to choose one.
9. When the screen closes, what is being spoken of it stops and T says nothing of
   it.
10. (no scenario: checked by ear, the game's text can't enter the repository)
    With the player's Spanish Platinum, from the save state of 2026-12-27 in
    BizHawk's slot 1 (the move deleter of Canalave City asking for a Pokémon),
    this is heard: the team and the button that leaves; and then, from the Bag, an
    Antidote with no effect, a PP Up and its moves, giving an Antidote to a
    Pokémon that holds an item, the TMs Tóxico and Excavar, on Pokémon that can
    and can't learn them, up to forgetting a move and up to giving up.

## Scenario delta

- + tests/features/choose-pokemon.feature: A person who asks for a Pokémon is heard with the selected one
- + tests/features/choose-pokemon.feature: Using an item asks for a Pokémon and says the selected one
- + tests/features/choose-pokemon.feature: Giving an item asks for a Pokémon and says the selected one
- + tests/features/choose-pokemon.feature: Moving while choosing a Pokémon says only the new one
- + tests/features/choose-pokemon.feature: The button that leaves is heard by its word while choosing a Pokémon
- + tests/features/choose-pokemon.feature: T says the selected Pokémon without what the screen asks
- + tests/features/choose-pokemon.feature: Teaching a move says whether each Pokémon can learn it
- + tests/features/choose-pokemon.feature: An evolution stone says whether it works on each Pokémon
- + tests/features/choose-pokemon.feature: A status condition and a held item are heard while teaching a move
- + tests/features/choose-pokemon.feature: An egg is heard with its word while teaching a move
- + tests/features/choose-pokemon.feature: An egg is heard as an egg when a person asks for a Pokémon
- + tests/features/choose-pokemon.feature: The Day Care's menu of a Pokémon is heard with its question
- + tests/features/choose-pokemon.feature: The moves whose PP an item restores are heard with the question
- + tests/features/choose-pokemon.feature: Leaving the list of moves says the Pokémon again
- + tests/features/choose-pokemon.feature: T says again what the screen writes after using an item
- + tests/features/choose-pokemon.feature: The Yes/No of swapping an item is heard after its question
- + tests/features/choose-pokemon.feature: Moving in the Yes/No of the team screen says the new answer at once
- + tests/features/choose-pokemon.feature: T says the team screen's question and then the selected answer
- + tests/features/choose-pokemon.feature: Answering the team screen's Yes/No stops the answer being spoken
- + tests/features/choose-pokemon.feature: Coming back to go on teaching a move says only what the screen writes
- + tests/features/choose-pokemon.feature: Closing the screen to choose a Pokémon stops it being spoken

## Out of scope

- The menu of an item in the Bag (use, give, trash): [ST-88](st-88-bag-item-menu.md).
- Giving an item from the team screen, through the Bag and back:
  [ST-86](st-86-bag-from-other-screens.md).
- Choosing a Pokémon for a contest: [ST-89](st-89-contest-pokemon.md); and for the
  Battle Frontier: [ST-90](st-90-frontier-pokemon.md).
- How much each stat rises with a Rare Candy: a
  [proposal](../proposals/index.md). That the level rises, and the moves it
  learns, are heard.
- The Poffin case, the ball capsules, the mail of the PC, and the Union Room.

## Notes for planning

- Traced on 2026-12-27 in the player's game, with the
  [trace kit](../implementation/trace-kit.md), from copies of slot 1: the move
  deleter (the `PartyMenu`'s mode is 3; everything else is where
  [party-screen.md](../implementation/party-screen.md) says), an item with no
  effect, PP Up and Ether and their moves, a TM on Pokémon that can and can't
  learn it, its Yes/No, forgetting a move and coming back, giving an item to a
  Pokémon that holds one and swapping it.
- Not seen in the game, only read in `pret/pokeplatinum`: the Day Care, the
  trades, the evolution stones, a move already known, an egg and the Yes/No that
  gives up learning. The saves at hand didn't reach them.
- The panels with the word go back to showing the HP when the screen comes back
  from choosing the move to forget.
- The user chose one story for the people and the Bag over two. If the plan
  doesn't fit the increment, the people (criteria 1, 2, 4, 5 and 9) and the Bag
  are where it splits.
- Settled with the user while planning, 2026-12-27: the list of moves counts only
  the moves the Pokémon knows ("1 de 2" with two), and the Sacred Ash, which asks
  nothing, is heard only by its messages. Unit tests cover both.
- Traced while planning, by rewriting what the screen opens for: the Day Care, a
  trade, a stone, a move already known and the Yes/No that gives up learning.
  Still not seen: an egg and a stone that works.

## Retro

- Corrections: the product owner recommended two stories, the people and the Bag;
  the user wanted both in one. The user left the Bag's item menu, contests and
  the Battle Frontier to stories of their own.
- Repeated questions: none.
- Escaped: another session was writing ST-86, on giving from the team screen, at the
  same time and in the same checkout; what both covered stays there.
- Gates: `scripts/sanchin check`.
- Friction: three traces at once, each in its own work folder, took 13 seconds.

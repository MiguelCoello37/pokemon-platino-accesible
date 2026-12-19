# Plan — the core says the switch screen and its menu (ST-69)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-69 — Hear the team in a battle and change Pokémon](../../stories/st-69-battle-switch.md)

## 1. Current state

- Nothing reads the switch screen. While it is open the battle's `BattleSubscreen` is gone, so
  `BattleSubscreen.Find` (`src/AccessiblePlatinum.Core/BattleSubscreen.cs:57`) is null and no battle menu speaks
  (traced: its pointer back to the battle didn't match while the screen ran, and did again after it closed).
- "Elige un Pokémon." is printed at once into a box at the bottom of the touch screen
  (`TEXT_SPEED_NO_TRANSFER`, `battle_party_text.c`), so `TextBoxSpeech` doesn't say it. The message of a switch that
  can't be made is a real text printer (`BattlePartyText_PrintToErrorMessageBox`), so `TextBoxSpeech` already says it
  and `RepeatPage` (`src/AccessiblePlatinum.Core/TextBoxSpeech.cs:89`) holds it.
- The screen is the task of [the forget-move screen](../../implementation/forget-move-screen.md): `ForgetMoveScreen.Find`
  (`src/AccessiblePlatinum.Core/ForgetMoveScreen.cs:53`) walks the main task manager
  (`MainTasks.Arguments`, `src/AccessiblePlatinum.Core/MainTasks.cs:23`) and keeps the `BattleParty` whose context is the
  battle's and whose mode is 3. Here the mode is 0 (1 is the same without the button to go back).
- `TeamSentence.Of` (`src/AccessiblePlatinum.Core/TeamSentence.cs:55`) says a member as ST-52 asks: heading, HP,
  condition, item. `TeamCondition` (`TeamScreenView.cs:89`) numbers the status icons 1 to 7, and `PokemonHeading`
  says the name, level and gender. `ForgetMoveSpeech` (`src/AccessiblePlatinum.Core/ForgetMoveSpeech.cs`) is a screen
  of the same task with a cursor that can hide, and `MoveWords.GoBack` is the arrow's word.
- `PartyPokemonBlocks.Decrypt` (`src/AccessiblePlatinum.Core/PartyPokemonBlocks.cs:47`) decrypts a Pokémon's blocks;
  `PokemonBlocks` reads no nickname yet.

The screen in memory, traced on 2026-12-19: [the battle's switch screen](../../implementation/battle-switch-screen.md).
**The tool doesn't change**: T is already `Shortcut.RepeatPage`.

## 2. Design

### Finding the screen

- `BattlePartyTask` (new, static; the walk and its offsets leave `ForgetMoveScreen`): `Find(memory, addresses, modes)`
  returns the `BattleParty` and its context, when the context's battle is the running screen's and its mode (+0x35) is
  one of `modes`. `ForgetMoveScreen` calls it with `{3}`, the switch screen with `{0, 1}`; mode 2, using an item, is out
  of scope and stays silent (D1).
- `BattleSwitchScreen.Find` (new, static) reads a `BattleSwitchView`:
  - **What is shown**, from the state (+0x2078), the one it changes to (+0x2079) and the screen (+0x207A): the list
    (state 1, screen 0); the menu (state 2, screen 1); a message (15, 17 and 18, screen 1, and 16, the clearing
    that goes back to 2); neither (anything else: setting up, changing). Closing: states 25 and 26, or 22 changing to 25.
  - **The cursor**, through the pointer at +0x2088: whether it shows (+0x08) and its position (+0x09): 0 to 5 the
    Pokémon and 6 the button to go back on the list; 0 `CAMBIAR`, 1 `DATOS`, 2 `MOVIMIENTOS`, 3 go back on the menu.
    A position out of range is no view.
  - **The chosen Pokémon** (context +0x11), and **who fights**: the party slots in the context at +0x14 (the player's)
    and +0x15 (the partner's), against each member's slot in `pokemonPartySlots` (+0x2C, six bytes).
  - **The members**, each `BattlePartyPokemon` of 0x50 bytes from +0x04: its `Pokemon` pointer (+0x00), species
    (+0x04, 0 is no Pokémon), HP (+0x10), maximum (+0x12), level (+0x16 bits 0 to 6, bit 7 hides the gender), and the
    byte at +0x17: gender (bits 0 to 2), status icon (bits 3 to 6, the numbers of `TeamCondition`) and egg (bit 7). The
    name is the nickname of block C of the `Pokemon` at the pointer: `PokemonBlocks` gains `Nickname`, and
    `PartyPokemonBlocks.Read` takes an address. An unreadable name stays null.

  The list's cursor is not the context's selected index (+0x11): that one only changes on A (traced).

### What is said

- `BattleSwitchSentence` (new): a member's entry is the part ST-52 shares with this screen — extracted from
  `TeamSentence` as `MemberLine` (heading, HP, condition; an egg is `Egg`) — then `MessageId.InBattle` for who fights,
  then the position (`ListOption`). `TeamSentence` keeps its item and its leave button.
- `BattleSwitchWords` (new, in `RomTable` as `BattleSwitchTexts`): bank 3 — the question (entry 6), `CAMBIAR` (15),
  `DATOS` (18) and `MOVIMIENTOS` (19); the arrow is `MoveWords.GoBack`, with no position. The words of an egg's two
  small buttons are read the same way, though the game prints none (D2).
- `BattleSwitchSpeech` (new), keeping what it last saw shown, like `ForgetMoveSpeech`:

| Frame | Said |
|---|---|
| The screen appears | the question, then the selected entry, neither interrupting (D3) |
| The list's cursor moves or shows | the entry, interrupting |
| The list comes back from the menu | the entry, interrupting |
| The menu appears | its selected button, interrupting |
| The menu's cursor moves | the button, interrupting |
| The menu comes back from a message | the button, interrupting |
| A message | nothing: `TextBoxSpeech` says it |
| Closing, or the screen gone | `Silence()`; nothing is kept |

  A press that doesn't move the cursor changes nothing, so nothing is said (criteria 4 and 7). With the cursor hidden,
  the question is said and nothing else until it shows (D3). `Repeat()`: the entry on the list, the button in the menu,
  the page over a message, nothing otherwise; `OnScreen` while it isn't closing.
- `GameSpeech`: `BattleSwitchSpeech.AfterFrame` beside the forget-move screen, before the text boxes; `Repeat` asks it
  first, before the team screen.

| New `MessageId` | es | en |
|---|---|---|
| `InBattle` | en combate | in battle |

## 3. Constitution checklist

- atdd: ok — the story's fifteen scenarios
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "switch screen" and "switch menu" are in the glossary; the reading keeps the game's `BattleParty`
- fallos-esperados-sin-excepciones: ok — a screen that can't be read is no screen; a name or word that can't is `MemoryUnreadable`
- solid: ok — new modules; `GameSpeech`, the composition point, `ForgetMoveScreen` and `TeamSentence` are edited to share
- god-module: ok — finding the task, reading the screen, its words, its sentences and what is said are apart
- magic-address: ok — offsets, states and positions named and cited; the bank and entries in the version's table
- literal-speech-text: ok — message ids; names, buttons and the question are the game's

## 4. Risks

- **Not traced: an egg, a status condition, a double battle.** The egg bit (+0x17 bit 7) and the bit order of the
  bitfield come from the decompilation and agree with the three traced values (female 0x39 and 0x31, male 0x38, status 7
  and 6). The by-ear check covers what the save state has; an egg isn't in it.
- **A hidden cursor** (the screen opened by touch, `isCursorEnabled` 0) is not in the story: it follows ST-62's D4, the
  question only, and the entry when a key shows the cursor.
- **Freed memory.** Closing leaves other values for a few frames, as ST-62 found: `Find` checks the context, the state
  and every index before reading, and a state out of the table is "neither".
- **The question's timing.** It is said by the screen, not by the text box, so a page still being written when the
  screen appears is not cut and the question waits behind it.

## 5. Tests

The fifteen scenarios of `tests/features/battle-switch.feature` (`@pending` off at close), with two new files:

- `BattleSwitchGame` — the task list with the `BattleParty`, its context, six members of 0x50 bytes with their
  `Pokemon` blocks (encrypted, as `EncryptedPokemon` does), the cursor, the states, and a message printer on the
  touch screen's box; the battle's subscreen gone while it runs. Plain numbers, the other bytes not zero. Where
  `ForgetMoveGame` builds the same task list, the two share it.
- `BattleSwitchSteps` — reusing the steps of speech, keys and text boxes.

NUnit, `BattleSwitchTests`: no screen with another mode, another battle or a state out of the table; a hidden cursor says
only the question, and the key that shows it says the entry; the question isn't said again when the list comes back from
the menu; a press that doesn't move the cursor says nothing; closing silences once; a message then A says the button
again; T over a message says the page; an unreadable name or word says `MemoryUnreadable`; the status numbers and the
fighting Pokémon; the new message in English. `ForgetMoveTests` stay green after `BattlePartyTask`, and
`TeamTests` after `MemberLine`.

By ear, criterion 11, with the user's save in BizHawk's slot 3 (check what it holds first): the six Pokémon and the
button to go back, the menu of Shinx and of one that can fight, the message of a switch that can't be made, T, and
leaving.

## 6. Steps

- [x] 1 — `BattleSwitchGame` and `BattleSwitchSteps`; the scenarios run and are red because nothing is said.
- [x] 2 — `BattlePartyTask` out of `ForgetMoveScreen`, with its tests green.
- [x] 3 — `BattleSwitchScreen` and its view: the state, the cursor, the members, the nickname.
- [x] 4 — `MemberLine` out of `TeamSentence`, `MessageId.InBattle`, `BattleSwitchTexts`, `BattleSwitchWords` and
  `BattleSwitchSentence`.
- [x] 5 — `BattleSwitchSpeech` and `GameSpeech`: every scenario green, without `@pending`.
- [x] 6 — `BattleSwitchTests`, the stack docs' check of §5, the glossary's "status condition" if it needs it, and the
  check by ear with the user.

They fit the 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — Modes 0 and 1 are spoken, 2 and 3 are not: the story's out of scope leaves the item's team screen to a
  proposal, and mode 1 (a Pokémon fainted) is the same screen, checked when the player gets there.
- **D2** — The egg's `DATOS` and `MOVIMIENTOS` are heard with the game's words from the ROM, as the story asks, though the
  game prints none on them.
- **D3** — The first entry follows the question without interrupting it, and a hidden cursor says only the question, as
  ST-62's D4 does for its list.
- **D4** — The member line shared with the team screen is extracted, not copied: the two would drift, as ST-52's D2.

## 9. Implementation

Built as the plan says; the deviations:

- **The chosen Pokémon (+0x11) is not read.** The speech never needs it: the menu's buttons are the same for every
  Pokémon, an egg's included, and the list's cursor is the position. `BattleSwitchView` holds the state, the cursor and
  the members only.
- **The members reuse `TeamMemberView`** (with no item), so `TeamSentence.MemberLine` is shared as it stands, and
  `BattleSwitchMember` adds only whether it fights.
- **`pokemonPartySlots` (+0x2C) is not read.** The first version read it as the order of the list; the check by ear
  found the order wrong after a switch, and a trace of the user's slot 3 showed the list is the party's own order
  (place *n* is party slot *n*) and +0x2C holds where each battler stands. Who fights is +0x14 and +0x15 against the
  party slot. The design's "who fights" paragraph and §2's fighting line are corrected by this.
- **The list is the party up to the first slot with no Pokémon**, so the count in "1 de 3" is the team's size. A cursor
  past them, other than the button to go back, is no view.
- **A message state includes 15** (the switch menu's own message, as the plan lists it) **and 16** (the clearing): the
  menu coming back from any of them says its button.
- **The fakes share the task list** in `BattlePartyTasks`, as the plan asks; `Slot` in `TeamSteps` gained "third",
  and `SpeechSteps` gained the story's wording ("is heard", "is heard after", "what the player was hearing stops", "the
  player hears nothing more").

## 10. Review

Two reviews over the first commit: the generic one and the project's. Each finding, with its source and outcome.

- **generic-standards, project-standards** — a frame that can't be read cut the speech and said the question again.
  *Fixed* (the user chose it): an unreadable frame is `Unreadable`, neither closing nor new; the menu no longer needs
  the six Pokémon to be readable. Test: `AFrameThatCantBeReadNeitherStopsNorRepeatsAnything`.
- **generic-standards** — T said nothing over the screens between the list and the menu. *Fixed*: `OnScreen` is only
  the list, the menu or a message.
- **generic-standards** — coming back from the data or moves of a Pokémon said nothing. *Fixed* (the user chose it):
  the button is said again. Tests for it and for the menu's own message (state 15).
- **generic-spec** — with the cursor hidden, the key that shows it could cut the question. *Fixed* (the user chose
  it): the first entry waits behind it.
- **project-standards** — the numbers weren't in the implementation note, and the `BattleParty` layout was written in
  two modules. *Fixed*: the note's table (traced or not) and the layout in `BattlePartyTask`.
- **project-standards** — the fake wrote the list's places as identity, so the order read from +0x2C was unguarded.
  The check by ear then found it wrong (see §9). *Fixed*: no +0x2C; the fake writes +0x2C as the battlers' places and a
  test has a Pokémon other than the first fight.
- **project-spec** — the scenario of criterion 6 didn't say the name isn't said again; the egg's buttons were tagged
  for criterion 6, not 7. *Fixed*.
- **generic-standards** — bounds of the entry, and the Pokémon's pointer in main RAM. *Fixed*.
- Not changed: a short party with holes in the list's places (the trace shows none; it stops at the first empty place).
- Deviations the project review found missing: `TeamSentence.Join` is public for the extra "en combate"; the menu's cursor
  accepts 0 to 3; state 15 is untraced.

## 11. Retro

### Planning

- Corrections: the story said the question was on the top screen and that the switch menu had a question; the trace
  found neither, and a scenario that took the question for a text printer's page. The user chose to send both back to
  the product owner.
- Repeated questions: none.
- Escaped: the story ready the first time was never checked against the screen; only the picture of the save state was
  looked at.
- Gates: `scripts/sanchin check`.
- Friction: the first claim had to be redone after each return to the product owner.

### Delivery

- Corrections: from the reviews, the user chose to keep going through an unreadable frame, to say the button again
  coming back from a Pokémon's data, and not to cut the question with the first entry; by ear, that the list follows
  the team's order after a switch.
- Repeated questions: none.
- Escaped: the order of the list. The plan took it from an untraced offset (+0x2C) and both reviews flagged the fake's
  identity order as a weak guard, but only the check by ear found it wrong, after a Pokémon had been swapped in. The
  design's risks named the egg and the double battle, not the order.
- Gates: `scripts/sanchin check`, `scripts/sanchin git-hook pre-push`, `dotnet format --verify-no-changes`.
- Friction: the `sanchin:developer` skill was not installed in the desktop session; its files were read from the
  plugin cache. `dotnet test` with `ACCESSIBLE_PLATINUM_RUN_PENDING=1` over the whole suite runs other stories' pending
  scenarios, so the story's runs were filtered by feature.

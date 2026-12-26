# Plan — the core says the title screen, the main menu and New Game's warning (ST-13)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-13 — Hear the title screen and the main menu](../../stories/st-13-main-menu.md)

## 1. Current state

- Nothing reads these screens. The core finds a screen through `gSystem` + 0x04
  (`src/AccessiblePlatinum.Core/AddressTable.cs:34`), the main task list or the `FieldSystem`; none leads to the main
  menu's data. Their texts are written at once, with no text printer left to read.
- The screens in memory, traced on 2026-12-25: [the title screen and the main menu](../../implementation/main-menu.md).
  The running application tells which one is on, and its state tells when it takes keys.
- `StartMenuSpeech` (`src/AccessiblePlatinum.Core/StartMenuSpeech.cs:28`) is the closest model: interrupts when it appears
  and moves, `Silence()` once on closing. `ListSpeech` (`src/AccessiblePlatinum.Core/ListSpeech.cs:46`) says the same
  option again when a press goes past an end.
- `MessageId.ListOption` is already "{0}, {1} de {2}" (`src/AccessiblePlatinum.Core/Messages.cs:191`).
- `RomWords.Text` (`src/AccessiblePlatinum.Core/RomWords.cs:16`) reads a text of the cartridge, but turns every line break
  into a space, so the warning's last two lines would run together.
- `PokemonDataWords.SinnohNumber` (`src/AccessiblePlatinum.Core/PokemonDataWords.cs`) reads a species' number in
  Sinnoh's Pokédex, which the count of seen Pokémon needs too.

**The tool doesn't change**: T is already `Shortcut.RepeatPage`.

## 2. Design

### Finding the screens

- `RunningApplication.Find(memory, addresses, application)` (new, static): the state and the data's address of the
  application running, or null when it is another one, isn't in its main phase (`execState` 2) or can't be read.
  `AddressTable` gains `RunningApplication` (`0x02101F28`) and two `GameApplication` values (overlay and main
  function): `TitleScreen` and `MainMenu`.
- `TitleScreen.IsAsking` (new, static): the title screen in state 3.
- `MainMenuScreen.Find` (new, static) returns a `MainMenuView` or null:

| State, alerts state | View |
|---|---|
| 5, 15, no alert pending | the option: which one, its position and count among those shown, whether it is the first or the last |
| 6, 18 | the warning |
| 5 or 6, any other | between: nothing new is on screen |
| any other | null: loading, fading or leaving |

  A selected option that isn't shown, or a number out of range, is null.
- `ContinueData.Read` (new): the name, hours, minutes, badges and, with the Pokédex, the seen count, read only when
  Continue is said. The count is `SeenPokemon` (new): species 1 to 493 seen, those with a Sinnoh number, or all with the
  national Pokédex. The table's reading moves out of `PokemonDataWords` to `SinnohNumbers` (new), used by both.

### What is said

New messages; the rest of the options go through `ListOption`:

| New `MessageId` | es | en |
|---|---|---|
| `PressStart` | Pulsa Start | Press Start |
| `MainMenuContinue` | Continuar. Jugador {0}, tiempo de juego {1}, medallas {2}, Pokédex {3}. {4} de {5} | Continue. Player {0}, time {1}, badges {2}, Pokédex {3}. {4} of {5} |
| `MainMenuContinueWithoutPokedex` | Continuar. Jugador {0}, tiempo de juego {1}, medallas {2}. {3} de {4} | Continue. Player {0}, time {1}, badges {2}. {3} of {4} |
| `MainMenuNewGame` | Partida nueva | New game |
| `MainMenuMysteryGift` | Regalo misterioso | Mystery Gift |
| `MainMenuRanger` | Conectar con Ranger | Link with Pokémon Ranger |
| `MainMenuMigrateRuby`, `…Sapphire`, `…LeafGreen`, `…FireRed`, `…Emerald` | Transferir desde Rubí, Zafiro, Verde Hoja, Rojo Fuego, Esmeralda | Migrate from Ruby, Sapphire, LeafGreen, FireRed, Emerald |
| `MainMenuConnectToWii` | Conectar con Wii | Connect to Wii |
| `MainMenuWfcSettings` | Configuración de la Conexión Wi-Fi de Nintendo | Nintendo Wi-Fi Connection settings |
| `MainMenuWiiMessages` | Configuración de mensajes de Wii | Wii message settings |

- `MainMenuSentence` (new) builds the option and the warning. What can't be read is `MemoryUnreadable`.
- `NewGameWarning` (new, pure) turns the warning's characters into speech, from the cartridge (`MainMenuTexts` in
  `RomTable`: bank 14, entry 5): a line break is a space, or a full stop and a space when the line before ends in a letter
  or a digit and the next one starts with a capital (D3); the first `+` is left out (D4).
- `TitleScreenSpeech` (new): says "Pulsa Start" when the screen starts asking, without interrupting; `Silence()` once when
  it stops asking; T says it again, interrupting.
- `MainMenuSpeech` (new), keeping the last view that wasn't "between":

| Frame | Said, interrupting |
|---|---|
| The option, after no view or the warning | the option |
| The option, another than before | the option |
| The same option, with Up pressed on the first or Down on the last | the option again |
| The warning, after no view or the option | the warning |
| Between | nothing, and nothing is stopped: what follows interrupts |
| No view, after one | `Silence()` once; nothing is kept |

  Options are compared by which one they are, not by position, so one that appears above isn't a move. T says the last
  view again.
- `GameSpeech`: both `AfterFrame` go before everything else, so stopping them never cuts what follows; `Repeat` asks them
  first.

## 3. Constitution checklist

- atdd: ok — the story's scenarios; the warning's joining and the seen count are pure logic with unit tests
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — "main menu" is in the glossary; "title screen" is added in step 5
- fallos-esperados-sin-excepciones: ok — a screen that can't be read is no screen (ISSUE-02); a datum or text that can't
  is `MemoryUnreadable`
- solid: ok — new modules; `GameSpeech` and `RomVersions` are the composition points, `PokemonDataWords` only gives up a
  reading that now has two users
- god-module: ok — finding, reading, wording and what is said are apart
- magic-address: ok — addresses in the version's table, offsets and states named, cited from the implementation note
- literal-speech-text: ok — message ids; the warning is the game's

## 4. Risks

- **Not traced:** the options shown only when available, the national Pokédex's count, and the menu with no saved game.
  They come from the decompilation; the layout around each was traced. The position and Mystery Gift have a scenario; the
  national Pokédex, a unit test.
- **Start pressed at once.** The game asks for Start half a second to a second before it takes it. Saying it takes about
  as long; no wait is added.
- **The first "Pulsa Start"** waits for the tool's own message at the start instead of cutting it (D2).
- **Another screen seen under these.** The other readers look at the running screen's data, which here is a BgConfig, and
  a stale page may be left after a reset: T asks these two first.
- **Moving `SinnohNumber`** touches the data screen (ST-54): its tests stay green unchanged.

## 5. Tests

The scenarios of `tests/features/main-menu.feature`, with:

- `MainMenuGame`, an `IMenuGame` registered as "main menu" in `Menus`: the application, its data, the options shown, the
  saved game's data and the warning, through every state of the note, the ones between included; other bytes not zero.
  Its warning is written as the game does: line breaks, an empty line, color codes and no stop between the two buttons.
- `TitleScreenGame`: the application's states, the blinking (which changes no state), the opening and the way out.
- `MainMenuSteps` and `TitleScreenSteps`; moving, closing and speech reuse `MenuSteps` and `SpeechSteps`.

NUnit, `MainMenuTests`: the opening and another application with the main menu's overlay are no screen; a notice up says
nothing; an option that appears above isn't a move; a press in the middle of the menu says nothing twice; the hours over
99 and minutes under 10; each Game Boy Advance game; an unreadable name or number table says `MemoryUnreadable`; the
title screen heard again from the main menu. `NewGameWarningTests`: a stop added only where it is missing, an empty line,
the first `+` left out and the others kept, with invented texts. `SeenPokemonTests`: only Sinnoh's, all with the national
Pokédex, and the bits past 493.

By ear, criterion 10, with the user's slot 3 (the main menu on 2026-12-25; check it first).

## 6. Steps

- [x] 1 — The two fakes and their steps; the scenarios run and are red because nothing is said.
- [x] 2 — `RunningApplication`, the addresses, `TitleScreen` and `TitleScreenSpeech`: the title screen's scenarios green.
- [x] 3 — `SinnohNumbers`, `SeenPokemon`, `ContinueData`, `MainMenuScreen`, the messages, `MainMenuSentence` and
  `MainMenuSpeech` for the options: their scenarios green.
- [x] 4 — `MainMenuTexts`, `NewGameWarning` and the warning: every scenario green (`@pending` comes off at the close).
- [x] 5 — The user guide in both languages (what is heard, and the line of what isn't yet), "title screen" in the
  glossary, and the check by ear with the user.

They fit the 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — The screens are told by the running application, its overlay and main function, not by `gSystem` + 0x04: the
  opening shares the title screen's overlay, and the menu's data isn't reachable from there.
- **D2** — "Pulsa Start" doesn't interrupt when it appears: the only thing before it is the tool's own message.
- **D3** — The warning's last two lines are heard with a stop between them, which the game doesn't write (the user,
  2026-12-25).
- **D4** — The warning's first `+`, the drawing of the D-pad, isn't said; those that join buttons are (the user,
  2026-12-25). It is the Spanish text's: a new ROM version checks it.
- **D5** — The options' names are message ids, not the cartridge's texts: those are in capitals and one is abbreviated.
  The warning is read from the cartridge, since the game's text can't enter the repository.
- **D6** — The option isn't stopped between choosing New Game and the warning: the warning interrupts it (criterion 7).

## 9. Implementation

Built as designed. Small differences:

- `GameApplication` is a class of its own, and the finding returns the state and the data's address as a pair.
- `PokemonDataWords.SinnohNumber` stays, passing to `SinnohNumbers`, so its callers don't change.
- The suite's `ApplicationManager` fake, shared by the title screen's and the main menu's fakes, writes the running application.
- The fake character table gained `:` and `+`, which the warning uses.

## 10. Review

2026-12-26, two sub-agents (standards and spec) and the project's review in the delivery session. The user left the
decisions to the developer: nothing found changes what the player hears.

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| 1 | generic-standards | hard | `MainMenuSpeech`, `MainMenuSentence` | Two members took the whole view for two of its values (solid, I) | Fixed |
| 2 | generic-standards | judgement | `ContinueData` | Reading the name repeated `GameString.Name` | Fixed |
| 3 | generic-standards | judgement | `ContinueData` | A comment that said what, not why | Fixed |
| 4 | generic-standards | judgement | `MainMenuView` | Fields that only mean something in the option phase | Kept: one record of one screen, and its comment says so |
| 5 | generic-standards | judgement | `GameSpeech`, `PokemonDataWords` | Two `SinnohNumbers` over the same table | Kept: it holds no state |
| 6 | generic-standards | judgement | `MainMenuSentence` | Words and asks for the saved game's data | Kept: the layout stays in `ContinueData` |
| 7 | generic-standards | judgement | `MainMenuSentence.Name` | Default arms for Emerald and the Wii messages | Kept: the reader rejects numbers out of range |
| 8 | generic-standards | judgement | `MainMenuSteps` | A step parameter that isn't used | Kept: the game keeps its own order, as the comment says |
| 9 | generic-spec | judgement | `MainMenuTests` | No test took the national Pokédex through the menu's data | Fixed |
| 10 | generic-spec | judgement | `NewGameWarning` | A wrapped sentence could be split before a capital | Checked against the user's ROM: the only stop added is between the two buttons |
| 11 | generic-spec | judgement | `ContinueData` | A name with no letter that decodes says the memory can't be read | Kept: the game's keyboard characters are in the table |
| 12 | generic-spec | judgement | `MainMenuGame` | The fake skipped a frame of the way back from the warning | Fixed |
| 13 | generic-spec | judgement | `MainMenuScreen` | Another option might pass through the warning's state | Kept: nothing is said or stopped there, and leaving stops it |

The project's review added nothing to these.

## 11. Retro

### Planning

- Corrections: none; the user chose how two details of the warning sound (D3, D4).
- Repeated questions: none.
- Escaped: the warning's missing stop and the D-pad's `+` weren't in the story; reading the ROM's text showed them.
- Gates: `scripts/sanchin check`.
- Friction: the menu runs every two emulated frames, so the first trace's one-frame presses were lost and it was run again.

### Delivery

- Corrections: none; the check by ear passed at the first try (2026-12-26).
- Repeated questions: none.
- Escaped: moving `SinnohNumber` broke a line the plan cited, found by `check`; the review found two members taking the
  whole view and a name read written twice.
- Gates: `dotnet test`, `dotnet format`, `scripts/sanchin check`.
- Friction: the suite's character table had no `:` or `+`; `install-tool.ps1` on a worktree's `\\wsl.localhost` path
  can't read the commit and exits with an error although it installs.

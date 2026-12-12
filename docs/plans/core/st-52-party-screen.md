# Plan — the team screen says the selected Pokémon (ST-52)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-52 — Hear the Pokémon of the team screen](../../stories/st-52-party-screen.md)

## 1. Current state

- The team screen is silent: nothing reads it. Its messages are printed at once, with no text printer, so
  `TextBoxSpeech` doesn't say them.
- `BagScreen.Find` (`src/AccessiblePlatinum.Core/BagScreen.cs:58`) already follows the `FieldSystem` to an application
  run over the overworld and checks that it is the running screen.
- `StartMenu.Find` (`src/AccessiblePlatinum.Core/StartMenu.cs:32`) is null while an option's screen runs, so the start
  menu says its option again when the player comes back.
- `GameSpeech.AfterFrame` (`src/AccessiblePlatinum.Core/GameSpeech.cs:58`) runs each speech in order, and
  `GameSpeech.Repeat` (`:91`) knows nothing of the team screen.
- `BattlePokemonSentence.Of` (`src/AccessiblePlatinum.Core/BattlePokemonSentence.cs:21`) says a name, level and gender
  as ST-52 asks, taking the gender from the name's symbol, but only of a `BattlePokemonView`, with `BoxGender`
  (`src/AccessiblePlatinum.Core/BattlePokemonView.cs:54`).
- `GameString.Read` (`src/AccessiblePlatinum.Core/GameString.cs`) reads the member's name, and `RomWords.Text`
  (`src/AccessiblePlatinum.Core/RomWords.cs:15`) the button's word; `RomTable` names no bank for this screen.

The screen in memory, traced: [the team screen](../../implementation/party-screen.md).

## 2. Design

No change to the contract with the tool: the screen is found each frame, and T is already `Shortcut.RepeatPage`.

### Reading

- `PartyScreen.Find(IMemory, AddressTable)` (new) returns a `PartyScreenView`, or null. It is the team screen when the
  overworld's child application runs (`execState` 2), its data is the running screen's data, the data points to the
  application's own arguments at +0x5A4, those point to the `FieldSystem`, and `mode` is 0; and `procState` isn't 32
  or 33 (D1). Also null with no member, or a cursor that is neither a member nor the leave button.
- `PartyScreenView`: the members, in order, and the cursor (the leave button when it is 7).
- `PartyMemberView`: name characters (null when the `String` can't be read), level, HP, maximum, `PokemonGender`
  (`None` when hidden), `PartyCondition` (none, the five status conditions, fainted), whether it holds an item, whether
  it is an egg.

### What is said

- `PokemonHeading` (new, shared): name, level and gender of a Pokémon, with the name's symbol as its gender when it has
  none of its own; null when the name says nothing. `BattlePokemonSentence` uses it, and `BoxGender` becomes
  `PokemonGender` (D2).
- `PartySentence`: for a member, the heading, `HpOf`, the condition, `HoldsItem` and the position
  (`ListOption`); for an egg, `Egg` and the position. An unreadable name is `MemoryUnreadable`, as in ST-24. The leave
  button is the game's word, `RomWords.Text(453, 1)`, with no position; `MemoryUnreadable` when the ROM can't be read.
  The bank is a new `RomTable.PartyMenuBank`.
- `PartySpeech`: says the entry, interrupting, when the screen appears and when the cursor moves; silences when the
  screen goes; `Repeat()` says it again, interrupting; `OnScreen`.
- `GameSpeech`: `PartySpeech.AfterFrame` before the start menu's, so closing never cuts the option that follows (D3);
  `Repeat` answers with the team screen first.

| New `MessageId` | es | en |
|---|---|---|
| `Fainted` | debilitado | fainted |
| `HoldsItem` | lleva objeto | holds an item |
| `Egg` | Huevo | Egg |

## 3. Constitution checklist

- atdd: ok — the story's eight scenarios
- core-puro: ok — only `IMemory`, `IRom` and `ISpeech`
- adaptadores-finos: n/a — the tool and the launcher don't change
- lenguaje-del-dominio: ok — scenarios and speech say "team screen"; the reading module keeps the game's `Party`
- fallos-esperados-sin-excepciones: ok — a screen that can't be read is no screen; a name or word that can't is said as `MemoryUnreadable`
- solid: ok — new modules; `GameSpeech`, the composition point, and `BattlePokemonSentence` are edited
- god-module: ok — where the screen is, what is said and when it speaks are separate
- magic-address: ok — offsets, states and codes named and cited; the bank in the version's table
- literal-speech-text: ok — message ids; the names and the button's word are the game's

## 4. Risks

- **The menu of a Pokémon** (`procState` 2) keeps the cursor still, so nothing new is said and T says the Pokémon.
  Its own speech is ST-53's, which also has to say a Pokémon that changes place under a still cursor.
- **Fading in** (`procState` 0) is spoken: the members are already loaded. A frame between the data's creation and its
  loading fails the checks or finds no member.
- **The other modes** of the same application (using or giving an item, choosing for a script) stay silent: `mode`
  isn't 0.
- **The button's word** wasn't read from the Spanish ROM: checked by ear.

## 5. Tests

The eight ST-52 scenarios of `tests/features/party.feature` (ST-53's stay pending), with two new files:

- `PartyGame` (an `IMenuGame`) — the `FieldSystem`, its process manager, the child, the arguments, the application with
  its members and cursor, and the names; `FakeRom` gets bank 453. Plain numbers, as in the others.
- `PartySteps` — reusing the steps of speech, time and keys.

NUnit, `PartyTests`: no screen with another `mode`, state 32, data that isn't the running screen's or a cursor on an
empty slot; each status icon's condition; a hidden gender said from the name's symbol; `MemoryUnreadable` for a name
and for the button's word; T interrupts (criterion 6); the new messages in English. `BattlePokemonTests` stay green after `PokemonHeading`.

By ear, criterion 8, from the launcher with NVDA, from a save with the team screen open or the start menu's "Pokémon":
each Pokémon, the button, T, and leaving (the start menu's option is heard again).

## 6. Steps

- [x] 1 — `PartyGame` and `PartySteps`; ST-52's scenarios run and are red because nothing of the screen is heard.
- [x] 2 — `PokemonHeading` and `PokemonGender`, with the battle's tests green.
- [x] 3 — `PartyScreen` and its views, the messages, `PartySentence`, `PartySpeech` and `GameSpeech`: every ST-52
  scenario green, without `@pending`.
- [x] 4 — `PartyTests`, `stack.md` (the check of §5), the glossary's "status condition" (the team screen shows it, and
  fainted), and the check by ear with the user.

They fit the 2 days.

## 7. Open questions

None.

## 8. Decisions

- **D1** — The screen is known by its structures pointing to each other, as the start menu in ST-17: an application's
  data alone says nothing of which application it is.
- **D2** — The name, level and gender are shared with the battle's box rather than copied: ST-52 asks to say them "as
  in ST-23", and two copies would drift.
- **D3** — The team screen's speech runs before the start menu's: its silence comes first.

## 9. Implementation

- The bank and the button's entry are a `PartyTexts` in `RomTable`, as the battle's and the items' words are, instead
  of a lone `PartyMenuBank`: the entry's number needed a place in the version's table too (magic-address).
- `NameOf` moved with the heading to `PokemonHeading`; the experience bar uses it from there.
- The glossary already had "team screen"; only "status condition" changed.
- The review renamed every new `Party…` type and file to `Team…`, against §2 and §3 (user, finding 2). Comments
  still quote the decompilation's `PartyMenu`.
- `OverworldApplication` reads the application run over the overworld, for the Bag and the team screen (finding 1).
- The button's word, bank 453 entry 1, was confirmed by ear with the Spanish ROM (criterion 8).
- The fake of the team screen isn't an `IMenuGame`, against §5: no scenario used it (finding 9).

## 10. Review

No hard finding in the project's review. The user chose on each one.

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| 1 | generic-standards | judgement | `TeamScreen.cs` | The application over the overworld was read twice, here and for the Bag | Fixed: `OverworldApplication` |
| 2 | generic-standards | hard | `Party*.cs` | Names say "party", which the glossary avoids | Fixed: `Team…` |
| 3 | generic-standards | judgement | `TeamSentence.cs` | Condition to message mapped twice | Kept: the game numbers the two differently |
| 4 | generic-standards | judgement | `TeamGame.cs` | A property only re-exposed a constant | Fixed |
| 5 | generic-standards | judgement | `FakeOptions.cs` | Missing blank line | Fixed with 6 |
| 6 | standards-core | judgement | `FakeOptions.cs` | Two reasons to change: options and `String` layout | Fixed: `FakeStrings` |
| 7 | standards-core | judgement | `PokemonHeading.cs` | The readers' gender type in the wording file | Fixed: `PokemonGender.cs` |
| 8 | standards-core | judgement | `TeamScreen.cs` | Unreadable members are silence | Kept: as the other screens |
| 9 | standards-core | judgement | `Menus.cs` | `IMenuGame` members no scenario reaches | Fixed: removed |
| 10 | spec | judgement | `TeamTests.cs` | The gender symbol has only a unit test | Kept: the sentence's part is ST-23's, with its scenarios |
| 11 | spec | judgement | `party.feature` | The scenario of T didn't say it interrupts | Fixed |
| 12 | spec | judgement | `GameSpeech.cs` | Nothing tested D3 | Fixed: `LeavingTheScreenDoesntCutTheStartMenusOption` |
| 13 | generic-spec | judgement | `TeamScreen.cs` | Silent after giving an item until a key; T doesn't repeat the screen's messages | Noted in ST-53 |

## 11. Retro

### Planning

- Corrections: none. No functional question and no technical choice needed the user.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

### Delivery

- Corrections: the user chose at review to rename the new `Party…` names to `Team…`, against the plan, and checked
  criterion 8 by ear with nothing wrong.
- Repeated questions: none.
- Escaped: the plan kept the game's `Party` for names the glossary says to avoid, and didn't see that the Bag's reader
  of the application over the overworld would be copied; the review found both.
- Gates: `dotnet test`, the story's scenarios with `@pending` run on their own, `scripts/sanchin git-hook pre-push`.
- Friction: none.

# Plan — The places and categories take a direction, not a shortcut (ST-29)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-29 — A new shortcut is added at its key and at what it does](../../stories/st-29-shortcuts-as-intents.md) ·
**Other plans:** none; the tool's keys (`src/AccessiblePlatinum.Tool/ShortcutKeys.cs:31-43`) don't change

## 1. Current state

- `GameSession.Press` (`src/AccessiblePlatinum.Core/GameSession.cs:59-80`) is the composition point: one switch
  from each `Shortcut` to what it does. Two of its arms pass the shortcut on whole:
  `_speech.Place(shortcut)` and `_speech.Category(shortcut)` (`GameSession.cs:70-71`).
- `GameSpeech.Place` and `GameSpeech.Category` (`src/AccessiblePlatinum.Core/GameSpeech.cs:87`, `:90`) pass it to
  `PlaceSpeech.Press` and `PlaceSpeech.PressCategory` (`src/AccessiblePlatinum.Core/PlaceSpeech.cs:42`, `:84`).
- `PlaceSpeech` switches on `Shortcut` a second time (`PlaceSpeech.cs:62-67`, `:91-93`). Any shortcut reaches it:
  T or H would be taken as K, or as Shift+J. A new shortcut that goes through a list would edit this switch too.
- In the suite, `PlacesSteps.Press` (`tests/AccessiblePlatinum.Core.Acceptance/PlacesSteps.cs:339-351`) turns
  any key it doesn't know into Shift+L (`:348`). `ListSteps.Button` (now `Pad.Button`, `Pad.cs`) already fails instead.

## 2. Design

- New core enum `Direction { Previous, Current, Next }` (`src/AccessiblePlatinum.Core/Direction.cs`): which way
  J, K and L, with or without Shift, go through what they go through (D1).
- `PlaceSpeech.Press(Direction)` and `PlaceSpeech.PressCategory(Direction)`; `GameSpeech.Place(Direction)` and
  `GameSpeech.Category(Direction)`. Their switches are over `Direction`'s three values, which no new shortcut
  adds to.
- `GameSession.Press` gives each shortcut its own arm with its direction:
  `Shortcut.PreviousPlace => _speech.Place(Direction.Previous)`, and so on for the six. That is the one switch
  on `Shortcut` in the core; adding a shortcut adds an entry to `Shortcut`, its key in `ShortcutKeys` and its arm
  here (criterion 2).
- `PlacesSteps.Press` maps its six keys and throws `ArgumentException("The test has no key …")` for any other,
  as `ListSteps.Button` does (criterion 3).

Why not one shortcut per place action object (a command per key): six arms of one line each are the table the
[solid](../../architecture/standards/solid.md) standard asks for; a class per shortcut would add modules with no
logic of their own.

## 3. Constitution checklist

- atdd: n/a — nothing the player hears changes; the scenarios of `places.feature`, `categories.feature`,
  `connections.feature` and `battle-pokemon.feature` check it stays so
- core-puro: ok — `Direction` is a plain enum in the core
- adaptadores-finos: n/a — the tool doesn't change
- lenguaje-del-dominio: ok — "shortcut", "place" and "category" are in the glossary; `Direction` is an internal
  type the player never hears, and says what J, K and L already mean there
- fallos-esperados-sin-excepciones: ok — `GameSession.Press`'s default arm keeps throwing for a value outside the
  enum, a programming error; no expected failure becomes an exception
- god-module: n/a — no module gains a responsibility
- solid: ok — `PlaceSpeech` takes the narrowest type it handles, and the only switch on `Shortcut` is the
  composition point (decision 0004)
- magic-address: n/a
- literal-speech-text: n/a

## 4. Risks

- `PlaceSpeech.Press` treats the first press after a map change specially (`current < 0`, `PlaceSpeech.cs:62`);
  its arms must keep the same values for `Current`. `places.feature`'s scenarios on a new map cover it.

## 5. Tests

- No new scenario. Every scenario and test of the places, categories, connections and hidden paths, unchanged
  (criterion 4).
- `PlacesSteps.Press` with an unknown key throws: shown once by hand while developing, as the step's regex
  only lets J, K and L through; no test keeps it.

## 6. Steps

- [x] 1 — `Direction`, and `PlaceSpeech`, `GameSpeech` and `GameSession` through it. `dotnet test` green.
- [x] 2 — `PlacesSteps.Press` fails on an unknown key. `dotnet test` and `scripts/check` green.

They fit in half a day.

## 7. Open questions

None.

## 8. Decisions

- **D1** — One `Direction` for places and categories, not one enum each: both are a list J, K and L go through,
  and the core says so in one word.

## 9. Implementation

- As planned. The only references to `Shortcut` left in the core are its enum and `GameSession.Press`.
- `PlacesSteps.Press`'s throw wasn't shown by hand: the step's regex lets only J, K and L through, so no
  scenario can reach it, and the arm is the same one `ListSteps.Button` already has. The regex is
  `(?:Shift\+)?[JKL]`, so it also lets Shift+J, Shift+K and Shift+L through, and all six have their arm.

## 10. Review

One reviewer, spec and standards together.

- Reviewer, doc, this plan's §9: written twice, the second time with broken escaping. Removed the broken copy.
- Reviewer, nit, `PlacesSteps.cs:349`: is the regex covering the Shift keys? Yes; §9 now says so.
- No finding on the code: `GameSession.Press` is the only switch on `Shortcut` in the core, and the comments hold.

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/sanchin check`.
- Friction: none.

### Delivery

- Corrections: none.
- Repeated questions: none.
- Escaped: none.
- Gates: `scripts/check`.
- Friction: none.

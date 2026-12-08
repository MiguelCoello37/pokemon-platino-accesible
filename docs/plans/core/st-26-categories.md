# Plan — J, K and L go through the current category (ST-26)

[Docs](../../index.md) · [Plans](../index.md)

**Story:** [ST-26 — Choose what J and L go through, by category](../../stories/st-26-categories.md) · **Other plans:** [tool](../tool/st-26-categories.md)

## 1. Current state

- `PlaceSpeech.Press` (`src/AccessiblePlatinum.Core/PlaceSpeech.cs:39`) reads the overworld, joins doors and connections in one
  list (`:57`), orders it by distance (`:60`), and selects and says one. With an empty list it says `NoPlaces` (`:66`).
  `Follow` (`:87`) leaves nothing selected on another map.
- Each `Place` carries its kind, door or connection, in its key (`src/AccessiblePlatinum.Core/Place.cs:7`). Its number is given
  when the map's list is made, in `MapPlaces` and `MapConnections`, so filtering afterwards changes no name.
- `MapConnections.Of` gives one `Place` per access and leaves out the paths the game still hides: its count is criterion 3's.
- `GameSession.Press` (`src/AccessiblePlatinum.Core/GameSession.cs:56`) already drops held keys and versions that aren't
  supported, and sends J, K and L to `GameSpeech.Place` (`:67`).
- Missing: a current category, the three shortcuts, and their messages.

## 2. Design

**Contract with the tool.** `Shortcut` gets `PreviousCategory` (Shift+J), `CurrentCategory` (Shift+K) and `NextCategory`
(Shift+L), passed to `GameSession.Press` as the others. Its summary gets an item for them.

**`Category`** (new, internal, sealed class): one row per category, in the order of criterion 1, in a static list. A row has
the `MessageId` of its name, the one said when it is empty, and which `PlaceKind`s it holds:

| Category | Name | Empty | Holds |
|---|---|---|---|
| `All` | `AllCategory` | `NoPlaces` | `Door`, `Connection` |
| `Connections` | `ConnectionsCategory` | `NoConnections` | `Connection` |
| `Places` | `PlacesCategory` | `NoPlaces` | `Door` |

`Next` and `Previous` go round the list; `Holds(Place)` filters. A later story adds people or objects with a row. A class and
not a record: it needs no value equality.

**`PlaceSpeech`** keeps `_category`, `Category.All` at first. A new `GameSpeech` is made each time the tool starts, so
criterion 7 needs nothing else, and `Follow` doesn't touch it.

- The reading that `Press` does today moves to a private method that both presses use. It gives the view and the whole map's
  list, or the message to say instead: `MemoryUnreadable` or `NotNow`.
- `Press` (J, K, L) filters that list by `_category` before ordering it, and says the category's empty message when nothing is
  left.
- `PressCategory` (Shift+J, K, L) reads first. Only with the list read does it change `_category` and leave nothing selected,
  for the next and the previous one. Then it says `Joined` (`"{0}, {1}"`) with the name and the count, interrupting.

`GameSpeech.Category(Shortcut)` passes it on, as `Place` does. T doesn't go through `PlaceSpeech`, so it never says one.

**Messages** (Spanish, English): `AllCategory` "Todos", "All"; `ConnectionsCategory` "Conexiones", "Connections";
`PlacesCategory` "Lugares", "Places"; `NoConnections` "No hay conexiones", "No connections".

## 3. Constitution checklist

- atdd: ok — the sixteen scenarios of `categories.feature` first, red
- core-puro: ok — no new reference
- adaptadores-finos: n/a — in the tool's plan
- lenguaje-del-dominio: ok — "category" is in the glossary
- fallos-esperados-sin-excepciones: ok — the reading's failures are the messages of today, said by the six keys
- god-module: ok — `PlaceSpeech` still changes only with what J, K and L do; what a category is goes to `Category`
- magic-address: n/a — no new read
- literal-speech-text: ok — every text is a `MessageId`

## 4. Risks

- **Doors or land that can't be read** silence the connections too, also in their own category. It is what "Todos" does since
  ST-25 (its plan's R7); a map's doors failing alone isn't expected.
- **The scenarios of ST-19 and ST-25** run in "Todos" and must stay green unchanged.

## 5. Tests

- `categories.feature`, whole. The steps that press J, K and L (`PlacesSteps.cs:151`, `:156`, `:164`) accept `Shift+` before
  the letter, and `Press` (`:339`) maps the three new keys. Every other step exists. The two made-up towns, Canalave and
  Veilstone, have no connections, so the scenarios' counts are only their doors.
- Units, in a new `CategoriesTests`:
  - With the memory unreadable, Shift+L keeps the category and what is selected (D1).
  - On a route with a path still hidden, "Conexiones" doesn't count it, and counts it once the game opens it.
- `MessagesTests`: the English of criteria 1, 3 and 5.

## 6. Steps

- [x] 1 — The steps accept the Shift keys, with the three `Shortcut`s and a `Press` that does nothing yet: the scenarios red
  because nothing is said.
- [x] 2 — `PlaceSpeech`'s reading apart, with no change in behaviour: all of ST-19 and ST-25 green.
- [x] 3 — `Category`, the messages, `PressCategory` and the filter: `categories.feature` green.
- [x] 4 — The units of §5 and the summaries that name the keys (`PlaceSpeech`, `GameSpeech`, `GameSession`).
- [x] 5 — The [tool's plan](../tool/st-26-categories.md).

## 7. Open questions

None.

## 8. Decisions

- **D1** — With the memory unreadable, Shift+J and Shift+L keep the category and what is selected, as outside the overworld
  (criterion 9): the player hears no new category, so none is set. The user agreed on 2026-12-08.
- **D2** — A row per category in `Category`, and not an enum with a switch for each of its facts: a new category is one line in one place.
- **D3** — The Shift keys live in `PlaceSpeech` and not in a class of their own: both groups of keys read the same list, and
  changing category has to clear what is selected.

## 9. Implementation

- In red, 35 of the 36 runs of `categories.feature` failed because nothing was said. The example "Shift+L, L" of "J, K and L
  stay in the category" passed: "Ruta 201" is also the nearest entry in "Todos". Its sibling examples fail without the filter,
  so the outline still guards criterion 4; the example is kept as the first of its series.
- Steps 2 and 3 went in together: the reading apart is `TryReadMap`, which gives the view and every place of the map, or the
  text to say instead. The whole suite, ST-19's and ST-25's scenarios unchanged, was green after it.
- After the review, with the user, a seventeenth scenario: "Indoors, the places have the exit and the stairs", for the part of
  criterion 4 no scenario covered. It is in the story's delta. It hears "Lugares, 2" first, so it fails without the story.

## 10. Review

Generic review (`/mattpocock-skills:code-review`, two sub-agents) and the project's review folded into them.

| # | Source | Kind | Where | Finding | Outcome |
|---|---|---|---|---|---|
| 1 | spec, generic-standards | hard | plans §6, §9 | The tool plan's steps 1–2 and this plan's step 5 unticked; the tool's Implementation empty; no blank line before §10. | Fixed. |
| 2 | spec | hard | `CategoriesTests.cs` | The D1 unit passed with the selection cleared: "Ruta 201" is the only connection in Twinleaf Town. | Fixed: it selects the house, the second entry of "Todos", and checks it is kept. |
| 3 | spec | judgement | story, criterion 4 | No scenario had "Lugares" indoors, with the exit and the stairs. | Fixed with the user: a new scenario (§9). |
| 4 | spec | judgement | `connections.feature`, `places.feature:45` | Scenarios still trace to criterion 1 of ST-25, superseded. | Justified: they run in "Todos", which criterion 4 of ST-26 keeps "as before"; superseding the old criterion keeps its scenarios. |
| 5 | generic-standards, spec | judgement | `CategoriesTests.cs` | Route 214 looked up with a fallback to a made-up map. | Fixed: indexed directly. |
| 6 | generic-standards | judgement | `PlaceSpeech.TryReadMap` | Three `out`s that travel together (data clump). | Justified: the same shape as `Overworld.TryRead`; two callers in one class. |
| 7 | generic-standards | judgement | `PlaceSpeech.PressCategory` | The shortcut is switched on in `GameSession` and again here (repeated switches). | Justified: the pattern `Place` set in ST-19. |
| 8 | generic-standards | judgement | `GameSpeech.Category` | Pure delegation (middle man). | Justified: `GameSpeech` is the session's one door to every speaker, as `Place`. |
| 9 | standards-core | judgement | §3, god-module | `PlaceSpeech` also puts the map's list together. | Justified: it has done so since ST-25; the checklist's line is right about this story, which adds no reason to change. |
| 10 | standards-core | hard | `CategoriesTests.cs` (atdd) | Units that drive `GameSession` and assert speech. | Justified: §5 asks for them, as cases the scenarios don't show, as `BattlePokemonTests` does. |
| 11 | standards-core | hard | `Shortcut.cs`, `MessageId.cs`, `PlaceSpeech.cs` (lenguaje-del-dominio) | "entries" isn't in the glossary. | Fixed: "how many of the map's places it holds". |

## 11. Retro

### Planning

- Corrections: none.
- Repeated questions: none.
- Escaped: the story didn't say whether the category changes when the memory can't be read (D1); settled with the user here.
- Gates: `scripts/sanchin check`.
- Friction: none; the code of ST-25 already told doors from connections. The cross-check of story, scenarios and plans was
  done in the session, with no sub-agent, and found nothing else.

### Delivery

- Corrections: the user wanted the indoor part of criterion 4 as a scenario, not only checked by ear; written in delivery,
  with the user's leave, as a product-owner change of coverage, not of the criterion.
- Repeated questions: none.
- Escaped: the planning cross-check missed that no scenario had "Lugares" indoors, and that one example of "J, K and L stay
  in the category" passes in red; the review found the first, red found the second. The D1 unit first checked a selection
  that a cleared one would also give.
- Gates: `dotnet test` (949 with the pending scenarios), `dotnet format`, `scripts/sanchin check`; on Windows the launcher's
  build, format of the tool and the launcher, and the end-to-end suite (21). The e2e suite failed in the worktree until
  `e2e.local.json`, which git ignores, was copied from the main checkout.
- Friction: the review's two sub-agents carried both the generic and the project brief, for the cost of two.

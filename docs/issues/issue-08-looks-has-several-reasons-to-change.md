---
id: ISSUE-08
state: resolved
date: 2026-12-26
---
# ISSUE-08 — `Looks` changes for more than one reason (god-module)

[Docs](../index.md) · [Issues](index.md)

## Symptom

Found by the reviews of [ST-82](../stories/st-82-things-to-examine.md). `Looks` says who a person or a Pokémon is by
its looks, and also the wording of the obstacles and of the things to interact with, and which looks are a leaf of a
door. No player hears a difference.

## Root cause

`Looks` was where the game's ids of looks were told apart, so each story that needed to tell an object by its looks added
it there: whether it is the Poké Ball ([ST-36](../stories/st-36-map-items.md)), the wording of the obstacles
([ST-37](../stories/st-37-obstacles.md)), and the wording of the things to interact with and the leaf of a door
([ST-82](../stories/st-82-things-to-examine.md)).

Seen from the code, the two halves share no code: `Looks.Of`, with its tables of Pokémon and of things that aren't a
person, is used only by `PeopleOfMap`; `ObstacleName`, `ExaminedName`, `IsInnerDoor` and `IsPokeBall` only by
`ObstaclesOfMap`, `ExaminedObjects` and `MapItemsOfMap`.

There is no red scenario: the player hears nothing wrong, so none could fail because of this. The existing tests hold
what is said of each looks that moves, except two whose wording no test heard: the cave painting (203) and the second
painting remains (251).

## Workaround

None needed.

## Goal

One module says who a person is and another what an object is.

## Resolution

`Looks` says who a person or a Pokémon is. What an object is by its looks moved, unchanged, to `ObjectLooks`: the wording
of the obstacles and of the things to interact with, the leaf of a door and the Poké Ball. `ExaminedObjects`,
`ObstaclesOfMap` and `MapItemsOfMap` ask it. No expectation changed. `ExaminedTests` now hears the two looks no test
heard; that test passed before the move too.

Review findings:

| Source | Kind | Where | Finding | Action |
|---|---|---|---|---|
| spec | hard | this issue | The root cause said no test put looks 203 and 251 on a map: one does, without hearing their wording. | fixed |
| spec | hard | this issue | The root cause said only `Looks` knew the ids: `PersonLooks` does too. | fixed |
| generic-standards, spec | judgement | `Looks.cs`, `ObjectLooks.cs` | The looks of the objects are also in `Looks`'s list of what isn't a person, so a new one means editing both. | left: it was so before, and the game's ids are fixed |
| standards-core | judgement | `ObjectLooks.cs` | Some ids are bare numbers and others named. | left: each is named by its message and the source is cited |

## Retro

- Corrections: none.
- Repeated questions: none.
- Escaped: three stories grew `Looks` before the review of ST-82 flagged it; each addition was small on its own.
- Gates: `scripts/check --no-pending`.
- Friction: none.
